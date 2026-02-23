using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

class TestPipeConnection
{
    static async Task Main()
    {
        Console.WriteLine("=== Testing Pipe Connection ===");
        
        try
        {
            // Test sending a "connected" message to the pipe server
            using (var pipeClient = new NamedPipeClientStream(".", "NeuroApppBlePipe", PipeDirection.Out))
            {
                Console.WriteLine("Attempting to connect to NeuroApppBlePipe...");
                await pipeClient.ConnectAsync(5000); // Wait up to 5 seconds
                
                using (var writer = new StreamWriter(pipeClient) { AutoFlush = true })
                {
                    Console.WriteLine("Connected! Sending 'connected' message...");
                    await writer.WriteLineAsync("connected");
                    Console.WriteLine("Message sent successfully!");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
