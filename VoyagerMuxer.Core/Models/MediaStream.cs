namespace VoyagerMuxer.Core.Models;

public class MediaStream
{
    public int Index { get; set; }

    public string Type { get; set; } = "";

    public string Codec { get; set; } = "";

    public string Language { get; set; } = "";

    public string Channels { get; set; } = "";

    public string Resolution { get; set; } = "";

    public string FrameRate { get; set; } = "";

    public string Title { get; set; } = "";

    public bool Default { get; set; }

    public string SampleRate { get; set; } = "";
    public string BitRate { get; set; } = "";
    public string StartTime { get; set; } = "";

    public string Duration { get; set; } = "";
}