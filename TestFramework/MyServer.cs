using ServerFramework;

namespace TestFramework;

public class MyServer : AbstractTcpClass
{
    public MyServer(string name ,int port) :base (name, port)
    {
        
    }
    
    // Echo logic
    // i guess that this string is the input that i give the server. 
    // which it then responds to. 
    // so buy typing "string? input = sr.ReadLine();" it reads the line that     give it.
    //her kan vi skrive alle vores funktioner. 
    
    // vi startede med at have en while loop der kørte hele tiden.
    // nu har vi sat den ind i abstractTcpClass
    
   protected override void TcpServerWork(StreamReader sr, StreamWriter sw)
      {
          while (true)
          {
              string? line = sr.ReadLine();
              if (line != null)
              {
                  sw.WriteLine(line.ToUpper());
              }

              sr.ReadLine(); 
          }
          
      }
}