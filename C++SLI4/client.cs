using System;
using System.Net;
using System.Net.Sockets;
using System.Text;


class ClientTask1
{
    static void Main()
    {
        try
        {
            using (TcpClient client = new TcpClient())
            {
                client.Connect("192.168.88.102", 8888);
                using (NetworkStream stream = client.GetStream())
                {
                    string message = "БАН";
                    byte[] data = Encoding.UTF8.GetBytes(message);
                    stream.Write(data, 0, data.Length);
                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string reseved = Encoding.UTF8.GetString(buffer, 0, buffer.Length);
                    string serverIP = ((System.Net.IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
                    Console.WriteLine($"Клиент: \nB {DateTime.Now:HH:mm} от [{serverIP}] получена строка {reseved}");
                }

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }
}