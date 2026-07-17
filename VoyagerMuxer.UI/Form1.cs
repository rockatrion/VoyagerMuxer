using VoyagerMuxer.Core.Models;
using VoyagerMuxer.Core.Services;

namespace VoyagerMuxer.UI;

public partial class Form1 : Form
{
    private readonly FFprobeService _ffprobe;
    private readonly FFmpegService _ffmpeg;
    private readonly AudioConverterService _audioConverter;

    private string? _videoFile;
    private string? _audioFile;

    private MediaInfo? _videoInfo;
    private MediaInfo? _audioInfo;

    private string FormatFrameRate(string value)
    {
        return value switch
        {
            "24000/1001" => "23.976 fps (NTSC Film)",
            "30000/1001" => "29.970 fps (NTSC)",
            "25/1" => "25 fps (PAL)",
            _ => value + " fps"
        };
    }

    private bool IsNtscCompatible(
    MediaStream video,
    MediaStream audio)
    {
        bool fpsOk =
            video.FrameRate == "24000/1001" ||
            video.FrameRate == "30000/1001";

        bool audioOk =
            audio.SampleRate == "48000";

        return fpsOk && audioOk;
    }

    public Form1()
    {
        InitializeComponent();

        _ffprobe = new FFprobeService(
            @"C:\ffmpeg\bin\ffprobe.exe"
        );

        _ffmpeg = new FFmpegService(
            @"C:\ffmpeg\bin\ffmpeg.exe"
        );
        _audioConverter = new AudioConverterService(
            @"C:\ffmpeg\bin\ffmpeg.exe"
  );
    }



    private void button1_Click(object sender, EventArgs e)
    {

    }

    private void btnAnalizar_Click(object sender, EventArgs e)
    {
        using OpenFileDialog dialog = new();

        dialog.Filter = "Archivos de video|*.mkv;*.mp4;*.avi";

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                var info = _ffprobe.Analyze(dialog.FileName);

                /*MessageBox.Show(
                    $"Archivo: {info.FileName}\n\n" +
                    $"Duración: {info.Duration}\n" +
                    $"Video: {info.VideoCodec}\n" +
                    $"Resolución: {info.Resolution}\n" +
                    $"Audio: {info.AudioCodec}",
                    "Información del archivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                var texto =
    $"Archivo: {info.FileName}\r\n\r\n" +
    $"Duración: {info.Duration}\r\n" +
    $"Video: {info.VideoCodec}\r\n" +
    $"Resolución: {info.Resolution}\r\n" +
    $"Audio: {info.AudioCodec}";


                Form ventana = new Form
                {
                    Text = "Información del archivo",
                    Width = 500,
                    Height = 300
                };

                TextBox txtInfo = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Dock = DockStyle.Fill,
                    Text = texto
                };

                ventana.Controls.Add(txtInfo);

                ventana.ShowDialog();
                */
                var texto =
                    $"Archivo: {info.FileName}\r\n" +
                    $"Duración: {info.Duration}\r\n\r\n";


                foreach (var stream in info.Streams)
                {
                    texto +=
                        $"Track {stream.Index}\r\n" +
                        $"Tipo: {stream.Type}\r\n" +
                        $"Codec: {stream.Codec}\r\n" +
                        $"Idioma: {stream.Language}\r\n" +
                        $"Canales: {stream.Channels}\r\n" +
                        $"Resolución: {stream.Resolution}\r\n\r\n";
                }
                Form ventana = new Form
                {
                    Text = "Información del archivo",
                    Width = 600,
                    Height = 400
                };


                TextBox txtInfo = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Dock = DockStyle.Fill,
                    Text = texto
                };


                ventana.Controls.Add(txtInfo);

                ventana.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error analizando archivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }

    private void btnMux_Click(object sender, EventArgs e)
    {
        /*
        _ffmpeg.Mux(
        @"D:\video.mkv",
        @"D:\audio.ac3",
        @"D:\resultado.mkv"
    );

        MessageBox.Show("Mux terminado");*/
        if (string.IsNullOrEmpty(_videoFile))
        {
            MessageBox.Show(
                "Seleccione un video primero."
            );
            return;
        }


        if (string.IsNullOrEmpty(_audioFile))
        {
            MessageBox.Show(
                "Seleccione un audio primero."
            );
            return;
        }


        using SaveFileDialog dialog = new();

        dialog.Filter = "MKV|*.mkv";

        dialog.FileName = "resultado.mkv";


        if (dialog.ShowDialog() != DialogResult.OK)
            return;


        var video = _videoInfo.Streams
            .First(x => x.Type == "video");


        var audio = _audioInfo.Streams
            .First(x => x.Type == "audio");


        if (!IsAudioCompatible(video, audio))
        {
            MessageBox.Show("Audio incompatible. Se realizará conversión.");
            try
            {

                if (_audioConverter == null)
                {
                    MessageBox.Show("AudioConverter no inicializado");
                    return;
                }

                if (string.IsNullOrEmpty(_audioFile))
                {
                    MessageBox.Show("No hay audio seleccionado");
                    return;
                }

                _audioFile = _audioConverter.Convert(
                    _audioFile!,
                    0.95904
                );


                _audioInfo = _ffprobe.Analyze(_audioFile);


                var audioTmp = _audioInfo.Streams
                    .First(x => x.Type == "audio");


                lblAudioFR.Text =
                    $"Audio: {audioTmp.SampleRate} Hz";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error convirtiendo audio:\n\n" + ex.Message,
                    "Conversión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }
        }

        MessageBox.Show(
            $"VIDEO:\n{_videoFile}\n\n" +
            $"Existe: {File.Exists(_videoFile)}\n\n" +
            $"AUDIO:\n{_audioFile}\n\n" +
            $"Existe: {File.Exists(_audioFile)}",
            "Archivos usados en MUX",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );

        try
        {
            _ffmpeg.Mux(
                _videoFile,
                _audioFile,
                dialog.FileName
            );


            MessageBox.Show(
                "Mux terminado correctamente."
            );
        }
        catch (Exception ex)
        {/*
            MessageBox.Show(
                ex.Message,
                "Error de Mux",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );*/
            using (Form errorForm = new Form())
            {
                errorForm.Text = "Error de Mux";
                errorForm.Width = 900;
                errorForm.Height = 600;

                TextBox txtError = new TextBox();
                txtError.Multiline = true;
                txtError.ScrollBars = ScrollBars.Both;
                txtError.ReadOnly = true;
                txtError.Dock = DockStyle.Fill;
                txtError.Text = ex.Message;

                errorForm.Controls.Add(txtError);

                errorForm.ShowDialog();
            }

        }
    }

    private void btnVideo_Click(object sender, EventArgs e)
    {
        using OpenFileDialog dialog = new();
        dialog.Filter =
            "Video|*.mkv;*.mp4";


        if (dialog.ShowDialog() == DialogResult.OK)
        {
            _videoFile = dialog.FileName;

            _videoInfo = _ffprobe.Analyze(_videoFile);


            var video = _videoInfo.Streams
                .FirstOrDefault(x => x.Type == "video");


            if (video != null)
            {
                lblVideoFR.Text =
                    $"Video FPS: {FormatFrameRate(video.FrameRate)}";
            }
        }
    }

    private void btnAudio_Click(object sender, EventArgs e)
    {
        using OpenFileDialog dialog = new();

        dialog.Filter =
            "Audio|*.ac3;*.dts;*.aac;*.flac";


        if (dialog.ShowDialog() == DialogResult.OK)
        {
            _audioFile = dialog.FileName;

            _audioInfo = _ffprobe.Analyze(_audioFile);


            var audio = _audioInfo.Streams
                .FirstOrDefault(x => x.Type == "audio");


            if (audio != null)
            {
                lblAudioFR.Text =
                    $"Audio: {audio.SampleRate} Hz";
            }
        }
    }

    private bool IsAudioCompatible(
    MediaStream video,
    MediaStream audio)
    {
        if (audio.SampleRate != "48000")
            return false;


        if (!double.TryParse(
            video.Duration,
            out double videoDuration))
        {
            return false;
        }


        if (!double.TryParse(
            audio.Duration,
            out double audioDuration))
        {
            return false;
        }


        double diff =
            Math.Abs(videoDuration - audioDuration);


        return diff < 1.0;
    }
}