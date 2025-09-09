using TCPEchoServer;

Console.WriteLine("Hello, World!");

EchoServer server = new EchoServer("rami", 7007);
server.Start();