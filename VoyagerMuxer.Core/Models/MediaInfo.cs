namespace VoyagerMuxer.Core.Models;

public class MediaInfo
{
    public string FileName { get; set; } = "";
    public string Duration { get; set; } = "";

    public List<MediaStream> Streams { get; set; } = new();

    public IEnumerable<MediaStream> VideoStreams =>
    Streams.Where(x => x.Type == "video");

    public IEnumerable<MediaStream> AudioStreams =>
        Streams.Where(x => x.Type == "audio");

    public IEnumerable<MediaStream> SubtitleStreams =>
        Streams.Where(x => x.Type == "subtitle");

    public string Bitrate { get; set; } = "";
}