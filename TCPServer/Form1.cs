using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace TCPServer
{
    public partial class Form1 : Form
    {
        TcpListener Server;
        TcpClient Client;

        NetworkStream Stream;
        StreamReader Reader;
        StreamWriter Writer;

        Thread listenThread;
        Thread receiveThread;

        private delegate void AddTextDelegate(string text);

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_MultilineChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if(Writer != null && Client != null && Client.Connected)
            {
                try
                {
                    string message = txtSend.Text;
                    Writer.WriteLine(message);
                    txtView.AppendText("나 : " + message + Environment.NewLine);
                    txtSend.Clear();
                }
                catch(Exception ex) 
                {
                    txtView.AppendText("전송 오류" + Environment.NewLine);
                }
            }
            else
            {
                txtView.AppendText("클라이언트와 연결되어 있지 않습니다." + Environment.NewLine);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listenThread = new Thread(Listen);
            listenThread.IsBackground = true;
            listenThread.Start();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void Listen()
        {
            AddTextDelegate AddText = new AddTextDelegate(txtView.AppendText);

            try
            {
                IPAddress addr = IPAddress.Any;
                int port = 9001;
                Server = new TcpListener(addr, port);
                Server.Start();

                Invoke(AddText, "서버가 시작되었습니다." + Environment.NewLine);

                while (true)
                {
                    try
                    {
                        Client = Server.AcceptTcpClient();
                        Invoke(AddText, "새 클라이언트가 연결되었습니다." + Environment.NewLine);

                        Stream = Client.GetStream();
                        Reader = new StreamReader(Stream);
                        Writer = new StreamWriter(Stream);

                        receiveThread = new Thread(Receive);
                        receiveThread.IsBackground = true;
                        receiveThread.Start();
                    }
                    catch(SocketException)
                    {
                        Invoke(AddText, "클라이언트 접속 오류 발생." + Environment.NewLine);
                    }
                }
            }
            catch (Exception ex) 
            {
                Invoke(AddText, "서버 오류" + Environment.NewLine);
            }
        }

        private void Receive()
        {
            AddTextDelegate AddText = new AddTextDelegate(txtView.AppendText);

            try
            {
                while (true)
                {
                    string msg = Reader.ReadLine();
                    if (msg == null) break;
                    Invoke(AddText, "상대방 : " + msg + Environment.NewLine);
                }
            }
            catch (IOException)
            {
                Invoke(AddText, "수신 오류 발생 : " + Environment.NewLine);
            }
            finally
            {
                if(Reader != null)
                {
                    Reader.Close();
                    Reader = null;
                }
                if (Writer != null)
                {
                    Writer.Close();
                    Writer = null;
                }
                if (Stream != null)
                {
                    Stream.Close();
                    Stream = null;
                }
                if (Client != null)
                {
                    Client.Close();
                    Client = null;
                }
                Invoke(AddText, "클라이언트 연결이 종료되었습니다." + Environment.NewLine);
            }
        }
    }
}
