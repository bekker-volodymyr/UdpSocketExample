using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public class Program
    {
        private const int PORT = 5001;

        static async Task Main(string[] args)
        {
            Socket server = new Socket(AddressFamily.InterNetwork,
                SocketType.Dgram, ProtocolType.Udp);

            server.Bind(new IPEndPoint(IPAddress.Any, PORT));

            Console.WriteLine($"Server is running. Port: {PORT}");

            byte[] buffer = new byte[1024];
            EndPoint clientEP = new IPEndPoint(IPAddress.Any, 0);

            while(true)
            {
                //int received = server.ReceiveFrom(buffer, ref clientEP);
                SocketReceiveFromResult received = await server.ReceiveFromAsync(buffer, SocketFlags.None, clientEP);

                clientEP = received.RemoteEndPoint;

                string request = Encoding.UTF8.GetString(buffer, 0, received.ReceivedBytes);
                Console.WriteLine($"Request: {request} from client {clientEP}");

                //Thread.Sleep(5000);

                byte[] reply = Encoding.UTF8.GetBytes("Echo: " + request);
                server.SendTo(reply, clientEP);
            }
        }
    }
}
