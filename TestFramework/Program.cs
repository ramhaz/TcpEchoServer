// See https://aka.ms/new-console-template for more information
using TestFramework;
Console.WriteLine("Hello, World! this it my TestFramwork");

MyServer server = new MyServer("rami", 7007);
server.Start();
