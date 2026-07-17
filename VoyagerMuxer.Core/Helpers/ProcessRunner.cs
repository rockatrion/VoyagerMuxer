using System.Diagnostics;

namespace VoyagerMuxer.Core.Helpers;

public class ProcessRunner
{
    public string Execute(string executable, string arguments)
    {
        using var process = new Process();

        process.StartInfo.FileName = executable;
        process.StartInfo.Arguments = arguments;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.CreateNoWindow = true;

        process.Start();

        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();

        process.WaitForExit();

        return string.IsNullOrWhiteSpace(output)
            ? error
            : output;
    }
}