using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class ServerTask1
{
    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 8888);
        server.Start();
        Console.WriteLine("Сервер запущен! Ожидание клиента");


        try
        {
            using (TcpClient client = server.AcceptTcpClient())
            using (NetworkStream stream = client.GetStream())
            {
                byte[] buffer = new byte[1024];
                int byteread = stream.Read(buffer, 0, buffer.Length);
                string received = Encoding.UTF8.GetString(buffer, 0, buffer.Length);
                string clientIP = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
                Console.WriteLine($"Сервер: \nB {DateTime.Now:HH:mm} от [{clientIP}] получена строка: {received}");
                string respons = "Привет, клиент";
                byte[] responsBytes = Encoding.UTF8.GetBytes(respons);
                stream.Write(responsBytes, 0, responsBytes.Length);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            server.Stop();
        }
    }
}