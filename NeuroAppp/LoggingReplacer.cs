using System;
using System.IO;
using System.Text.RegularExpressions;

// Helper script to replace logging calls with Serilog
public class LoggingReplacer
{
    public static void ReplaceLoggingInFile(string filePath)
    {
        var content = File.ReadAllText(filePath);
        
        // Replace Console.WriteLine with simple string
        content = Regex.Replace(content, @"Console\.WriteLine\(""([^""]*)""\);", "Logger.Information(\"$1\");");
        
        // Replace Console.WriteLine with interpolated string
        content = Regex.Replace(content, @"Console\.WriteLine\(\$""([^""]*)""\);", "Logger.Information(\"$1\");");
        
        // Replace DebugWindow.Log with simple string
        content = Regex.Replace(content, @"DebugWindow\.Log\(""([^""]*)""\);", "Logger.Debug(\"$1\");");
        
        // Replace DebugWindow.Log with interpolated string
        content = Regex.Replace(content, @"DebugWindow\.Log\(\$""([^""]*)""\);", "Logger.Debug(\"$1\");");
        
        File.WriteAllText(filePath, content);
    }
}
