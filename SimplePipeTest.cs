using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

class SimplePipeTest
{
    static async Task Main()
    {
        Console.WriteLine("=== Simple Pipe Test ===");
        
        await Task.Delay(2000); // Wait 2 seconds for app to fully start
        
        try
        {
            using (var pipeClient = new NamedPipeClientStream(".", "NeuroApppBlePipe", PipeDirection.Out))
            {
                Console.WriteLine("Connecting to NeuroApppBlePipe...");
                await pipeClient.ConnectAsync(5000);
                
                using (var writer = new StreamWriter(pipeClient))
                {
                    writer.AutoFlush = true;
                    Console.WriteLine("Sending 'connected' message...");
                    await writer.WriteLineAsync("connected");
                    Console.WriteLine("Message sent!");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
