using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Client
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

            string serverIp = txtServerIP.Text;

            if (string.IsNullOrEmpty(serverIp))
            {
                serverIp = "127.0.0.1";
            }

            int port = int.Parse(txtServerPort.Text);

            EndPoint serverEP = new IPEndPoint(IPAddress.Parse(serverIp), port);

            try
            {
                string msg = txtMessage.Text;
                byte[] data = Encoding.UTF8.GetBytes(msg);

                await socket.SendToAsync(data, serverEP);

                byte[] buffer = new byte[1024];
                //int received = socket.ReceiveFrom(buffer, ref serverEP);
                SocketReceiveFromResult received = await socket.ReceiveFromAsync(buffer, SocketFlags.None, serverEP);
                serverEP = received.RemoteEndPoint;
                string reply = Encoding.UTF8.GetString(buffer, 0, received.ReceivedBytes);
                txtAnswer.Text = reply;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
