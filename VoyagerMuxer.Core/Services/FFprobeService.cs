using System.Diagnostics;
using System.Text.Json;
using VoyagerMuxer.Core.Models;

namespace VoyagerMuxer.Core.Services;



public class FFmpegService
{
    private readonly string _ffmpegPath;




    public FFmpegService(string ffmpegPath)
    {
        _ffmpegPath = ffmpegPath;
    }


    public void Mux(
        string videoFile,
        string audioFile,
        string outputFile)
    {
        if (!File.Exists(videoFile))
        {
            throw new FileNotFoundException(
                "El archivo de video no existe.",
                videoFile
            );
        }


        if (!File.Exists(audioFile))
        {
            throw new FileNotFoundException(
                "El archivo de audio no existe.",
                audioFile
            );
        }


        if (!File.Exists(_ffmpegPath))
        {
            throw new FileNotFoundException(
                "No se encontró FFmpeg. Verifica la ruta configurada.",
                _ffmpegPath
            );
        }


        var psi = new ProcessStartInfo
        {
            FileName = _ffmpegPath,
            Arguments =
                $"-i \"{videoFile}\" " +
                $"-i \"{audioFile}\" " +
                "-map 0:v " +
                "-map 0:a " +
                "-map 1:a " +
                "-map 0:s? " +
                "-c copy " +
                "-metadata:s:a:0 language=eng " +
                "-metadata:s:a:0 title=\"English AC3 5.1\" " +
                "-metadata:s:a:1 language=spa " +
                "-metadata:s:a:1 title=\"Spanish AC3 5.1\" " +
                $"\"{outputFile}\"",

            RedirectStandardOutput = true,
            RedirectStandardError = true,

            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi);


        if (process == null)
        {
            throw new Exception(
                "No se pudo iniciar FFmpeg."
            );
        }


        string error = process.StandardError.ReadToEnd();

        process.WaitForExit();


        if (process.ExitCode != 0)
        {
            throw new Exception(
                $"FFmpeg terminó con error:\n\n{error}"
            );
        }
    }
}

public class FFprobeService
{
    private readonly string _ffprobePath;


    public FFprobeService(string ffprobePath)
    {
        _ffprobePath = ffprobePath;
    }


    public MediaInfo Analyze(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "El archivo seleccionado no existe.",
                filePath
            );
        }


        if (!File.Exists(_ffprobePath))
        {
            throw new FileNotFoundException(
                "No se encontró FFprobe. Verifica la ruta configurada.",
                _ffprobePath
            );
        }


        var info = new MediaInfo
        {
            FileName = Path.GetFileName(filePath)
        };


        var psi = new ProcessStartInfo
        {
            FileName = _ffprobePath,

            Arguments =
                $"-v quiet -print_format json -show_format -show_streams \"{filePath}\"",

            RedirectStandardOutput = true,
            RedirectStandardError = true,

            UseShellExecute = false,
            CreateNoWindow = true
        };


        using var process = Process.Start(psi);


        if (process == null)
        {
            throw new Exception(
                "No se pudo iniciar FFprobe."
            );
        }


        string output = process.StandardOutput.ReadToEnd();

        string error = process.StandardError.ReadToEnd();

        process.WaitForExit();


        if (process.ExitCode != 0)
        {
            throw new Exception(
                $"FFprobe terminó con error:\n{error}"
            );
        }


        if (string.IsNullOrWhiteSpace(output))
        {
            throw new Exception(
                "FFprobe no devolvió información del archivo."
            );
        }


        using JsonDocument doc = JsonDocument.Parse(output);



        // ==========================
        // INFORMACIÓN DEL CONTENEDOR
        // ==========================

        if (doc.RootElement.TryGetProperty("format", out var format))
        {
            if (format.TryGetProperty("duration", out var duration))
            {
                info.Duration =
                    duration.GetString() ?? "";
            }
        }



        // ==========================
        // STREAMS
        // ==========================

        if (doc.RootElement.TryGetProperty("streams", out var streams))
        {
            foreach (var stream in streams.EnumerateArray())
            {
                var item = new MediaStream();


                if (stream.TryGetProperty("index", out var index))
                {
                    item.Index = index.GetInt32();
                }


                if (stream.TryGetProperty("codec_type", out var type))
                {
                    item.Type =
                        type.GetString() ?? "";
                }


                if (stream.TryGetProperty("codec_name", out var codec))
                {
                    item.Codec =
                        codec.GetString() ?? "";
                }



                // Idioma
                if (stream.TryGetProperty("tags", out var tags))
                {
                    if (tags.TryGetProperty("language", out var language))
                    {
                        item.Language =
                            language.GetString() ?? "";
                    }
                }



                // Video
                if (item.Type == "video")
                {
                    if (stream.TryGetProperty("width", out var width) &&
                        stream.TryGetProperty("height", out var height))
                    {
                        item.Resolution =
                            $"{width.GetInt32()}x{height.GetInt32()}";
                    }


                    if (stream.TryGetProperty("r_frame_rate", out var fps))
                    {
                        item.FrameRate =
                            fps.GetString() ?? "";
                    }
                }



                // Audio
                if (item.Type == "audio")
                {
                    if (stream.TryGetProperty("channels", out var channels))
                    {
                        item.Channels =
                            channels.GetInt32().ToString();
                    }


                    if (stream.TryGetProperty("sample_rate", out var sample))
                    {
                        item.SampleRate =
                            sample.GetString() ?? "";
                    }
                }



                info.Streams.Add(item);
            }
        }


        return info;
    }
}