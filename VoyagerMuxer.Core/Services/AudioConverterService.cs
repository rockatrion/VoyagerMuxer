using System.Diagnostics;

namespace VoyagerMuxer.Core.Services;

public class AudioConverterService
{
    private readonly string _ffmpegPath;


    public AudioConverterService(string ffmpegPath)
    {
        _ffmpegPath = ffmpegPath;
    }


    public string Convert(
        string inputFile,
        double tempo)
    {
        string directory =
        Path.GetDirectoryName(inputFile)!;

        string name =
            Path.GetFileNameWithoutExtension(inputFile);

        string extension =
            Path.GetExtension(inputFile);


        string outputFile =
            Path.Combine(
                directory,
                $"{name}_TMP{extension}"
            );

        var psi = new ProcessStartInfo
        {
            FileName = _ffmpegPath,

            Arguments =
                $"-i \"{inputFile}\" " +
                $"-filter:a \"atempo={tempo}\" " +
                "-c:a ac3 " +
                "-ar 48000 " +
                $"\"{outputFile}\"",

            RedirectStandardError = true,

            UseShellExecute = false,

            CreateNoWindow = true
        };


        using var process = Process.Start(psi);

        string error =
            process!.StandardError.ReadToEnd();

        process.WaitForExit();


        if (process.ExitCode != 0)
        {
            throw new Exception(error);
        }


        return outputFile;
    }
}