using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;

class Server
{
    static void Main()
    {
        using (AnonymousPipeServerStream pipeServer = new AnonymousPipeServerStream(PipeDirection.Out, HandleInheritability.Inheritable))
        {
            Console.WriteLine("Server start.");

            Process clientProcess = new Process();
            clientProcess.StartInfo.FileName = "C:\\Users\\vlady\\source\\repos\\Task5_primer5.4-client_Yatsenko\\Task5_primer5.4-client_Yatsenko\\bin\\Debug\\net10.0\\Task5_primer5.4-client_Yatsenko.exe";
            clientProcess.StartInfo.Arguments = pipeServer.GetClientHandleAsString();
            clientProcess.Start();

            pipeServer.DisposeLocalCopyOfClientHandle();

            using (StreamWriter writer = new StreamWriter(pipeServer))
            {
                writer.AutoFlush = true;

                Console.Write("Enter the string: ");
                string message = Console.ReadLine();

                Console.Write("Enter the number of repetitions: ");
                int count = int.Parse(Console.ReadLine());

                // Отправляем данные клиенту
                writer.WriteLine(count);
                writer.WriteLine(message);
            }

            clientProcess.WaitForExit();
        }

        Console.WriteLine("Server ended.");
    }
}
