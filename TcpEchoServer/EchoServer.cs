using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

using ServerFramework;

namespace TCPEchoServer
{
    public class EchoServer : AbstractTcpClass
    {
        private const int PORT = 7007;
        
        public EchoServer(string name ,int port):base (name, port)
        {
        }


        protected override void TcpServerWork(StreamReader sr, StreamWriter sw)
        {
            Console.WriteLine("TcpServerWork invoked");
 
            // Echo logic   
            string? input = sr.ReadLine();
            if (input != null)
            {
                sw.WriteLine(input);
            }
        }


    }
}