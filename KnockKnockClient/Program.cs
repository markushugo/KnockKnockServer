using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;


namespace KnockKnockClient
{
    internal class Program
    {

        static void Main(string[] args)
        {
            // Connect to the server on localhost at port 5000
            int port = 5000;
            using TcpClient client = new TcpClient();
            client.Connect("localhost", port);

            // Inform the user that the connection was successful
            Console.WriteLine("Connected to server.");

            // Get the network stream for reading and writing
            using NetworkStream stream = client.GetStream();

            // Create a UTF-8 encoder without a byte order mark (BOM) for consistent encoding
            UTF8Encoding encoder = new UTF8Encoding(false);
            
            // Create a StreamWriter and StreamReader for sending and receiving messages
            StreamWriter writer = new StreamWriter(stream, encoder) { AutoFlush = true };
            StreamReader reader = new StreamReader(stream, encoder);


            try
            {
                // Main loop for sending and receiving messages
                while (true)
                {
                    // Read a line of response from the server
                    string? response = reader.ReadLine();

                    // If the response is null, there is no more data to read, so inform the user and break the loop
                    if (response == null)
                    {
                        Console.WriteLine("Connection to the server was disconnected..");
                        break;
                    }

                    // Store the server's message for display
                    string serverMessage = response;

                    // Check for end of conversation signal to close the conversation
                    if (response == "THEMEGASECRETKEYTOCLOSE")
                    {
                        string? punchLine = reader.ReadLine();
                        Console.WriteLine(punchLine);
                        Console.WriteLine("Conversation finished.");
                        break;
                    }

                    // Display the server's message to the user
                    Console.WriteLine("Server: " + serverMessage);

                    // Prompt the user for their response and read it from the console
                    Console.Write("Your response: ");
                    response = Console.ReadLine();

                    // If the user input is null, break the loop to end the conversation
                    if (response == null)
                    {
                        break;
                    }

                    // Send the user's response to the server
                    writer.WriteLine(response);
                }
            }
            // Catch any IOException that may occur during communication with the server and inform the user
            catch (IOException)
            {
                Console.WriteLine("Connection to server was interrupted.");
            }
        }
    }
}