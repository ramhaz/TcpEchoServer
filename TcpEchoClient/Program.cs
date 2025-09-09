using TcpEchoClient;

Console.WriteLine("Hello, World! EHCOEHCO");
EchoClient client = new EchoClient();

var client1 = new EchoClient();
var client2 = new EchoClient(); 

Task.Run(() => client1.Start());
Task.Run(() => client2.Start());

client.Start();

Console.ReadLine();