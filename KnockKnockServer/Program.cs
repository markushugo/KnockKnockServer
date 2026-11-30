using System.Net;
using System.Net.Sockets;
using System.Text;
using KnockKnockServer.Domain;
using KnockKnockServer.Selection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using KnockKnockServer.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KnockKnockServer
{
    public class Program
    {
        //fields to track the current number of clients, a list of connected clients, a lock object for thread safety, and a flag to indicate if the server is shutting down
        private static int currentClients = 0;
        private static List<TcpClient> connectedClients = new List<TcpClient>();
        private static readonly object clientLock = new object();
        private static bool isShuttingDown = false;


        static void Main(string[] args)
        {
            // Create an application builder to manage configuration and dependency injection
            var hostBuilder = Host.CreateApplicationBuilder(args);

            IConfiguration configuration = hostBuilder.Configuration;

            hostBuilder.Services.Configure<ServerOptions>(configuration.GetSection("Server"));
            hostBuilder.Services.AddOptions<ServerOptions>().ValidateDataAnnotations();

            hostBuilder.Services.Configure<JokeSelectionOptions>(configuration.GetSection("JokeSelection"));
            hostBuilder.Services.AddOptions<JokeSelectionOptions>().ValidateDataAnnotations();

            hostBuilder.Services.Configure<JokesOptions>(configuration.GetSection("Jokes"));
            hostBuilder.Services.AddOptions<JokesOptions>().ValidateDataAnnotations();

            // Register singleton factory for IJokeSelector based on the configured strategy (Sequential or Random)
            hostBuilder.Services.AddSingleton<IJokeSelector>(services => 
            {
                var selectionOptions = services.GetRequiredService<IOptions<JokeSelectionOptions>>().Value;
                var jokeOptions = services.GetRequiredService<IOptions<JokesOptions>>().Value;

                if (selectionOptions.Strategy == "Sequential")
                {
                    return new SequentialJokeSelector(jokeOptions.Items);
                }
                if (selectionOptions.Strategy == "Random")
                {
                    return new RandomJokeSelector(jokeOptions.Items);
                }
                throw new InvalidOperationException("Invalid joke selection strategy specified in configuration.");
            });

            // Build the host to finalize configuration and service registration
            var host = hostBuilder.Build();

            // Retrieve the server options and joke selector from the service provider
            ServerOptions serverOptions;
            IJokeSelector jokeSelector;
            try
            {
                serverOptions = host.Services.GetRequiredService<IOptions<ServerOptions>>().Value;
                jokeSelector = host.Services.GetRequiredService<IJokeSelector>();
            }
            catch (OptionsValidationException ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }

            // Retrieve the maximum number of clients from the server options
            var maxClients = serverOptions.MaxClients;



            // Create a TcpListener to listen for incoming client connections on the specified port
            TcpListener listener = new TcpListener(IPAddress.Any, serverOptions.Port);
            // Start the listener to begin accepting client connections
            listener.Start();

            // Handle Ctrl+C to prevent immediate termination of the server and gracefully shut down by closing all connected clients and stopping the listener
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true; // Prevent the process from terminating immediately
                Console.WriteLine("Shutting down server...");
                lock (clientLock)
                {
                    isShuttingDown = true;
                    foreach (var client in connectedClients)
                    {
                        client.Close();
                    }
                    connectedClients.Clear();
                }
                listener.Stop();
            };


            // Log that the server has started and is waiting for client connections
            Console.WriteLine("Server started. Waiting for client...");
            

            while (true)
            {
                TcpClient client;
                try
                {
                    client = listener.AcceptTcpClient();
                }
                // Handle exception if the listener is stopped while waiting for a client connection, and check if the server is shutting down, then break the loop to exit gracefully
                catch (SocketException)
                {
                    lock (clientLock)
                    {
                        if (isShuttingDown == true)
                        {
                            break;
                        }
                    }
                    throw;
                }
                // Handle exception if the listener is stopped while waiting for a client connection, and check if the server is shutting down, then break the loop to exit gracefully
                catch (InvalidOperationException)
                {
                    lock (clientLock)
                    {
                        if (isShuttingDown == true)
                        {
                            break;
                        }
                    }
                    throw;
                }

                // If a client connects, check if the maximum number of clients has been reached
                if (Volatile.Read(ref currentClients) >= maxClients)
                {
                    Console.WriteLine("Maximum number of clients reached. Waiting for a client to disconnect...");
                    client.Close();
                    continue;
                }

                // Select a joke for the connected client and create a new thread to handle the client's conversation
                KnockKnockJoke noClue = jokeSelector.SelectJoke();
                Thread handleClientThread = new Thread(() => HandleClient(client, noClue));
                Interlocked.Increment(ref currentClients);

                // Add the client to the list of connected clients in a thread-safe manner
                lock (clientLock)
                {
                    if (isShuttingDown)
                    {
                        Console.WriteLine("Server is shutting down. Rejecting new client connection.");
                        client.Close();
                        Interlocked.Decrement(ref currentClients);
                        break;
                    }

                    connectedClients.Add(client);
                }
                // Start the thread to handle the client's conversation
                handleClientThread.Start();
                Console.WriteLine("Client connected.");
            }
            // Stop the listener when the server is shutting down
            listener.Stop();
        }

        public static void HandleClient(TcpClient client, KnockKnockJoke joke)
        {
            try
            {
                // Create a UTF8Encoding instance without a byte order mark (BOM) for consistent encoding
                UTF8Encoding encoder = new UTF8Encoding(false);
                // Get the network stream for reading and writing data to the client
                NetworkStream stream = client.GetStream();
                // Create StreamWriter and StreamReader for writing to and reading from the client
                StreamWriter writer = new StreamWriter(stream, encoder) { AutoFlush = true };
                StreamReader reader = new StreamReader(stream, encoder);

                // Create a KnockKnockConversation instance to manage the conversation state with the client
                KnockKnockConversation conversation = new KnockKnockConversation(joke);

                // Send the initial "Knock Knock!" message to the client
                string message = "Knock Knock!";
                writer.WriteLine(message);



                while (conversation.State != ConversationState.Finished)
                {
                    var result = reader.ReadLine();

                    // Check if there is no more data to read (result is null), then break the loop to exit the conversation
                    if (result == null)
                    {
                        Console.WriteLine($"Client closed the connection.");
                        break;
                    }

                    // Process the client's response and generate the server's response based on the conversation state
                    string clientResponse = result.Trim();
                    string serverResponse = conversation.ProcessResponse(clientResponse);

                    // Checks if conversation has finished and sends a end of conversation signal to the client to end the conversation
                    if (ConversationState.Finished == conversation.State)
                    {
                        Console.WriteLine("Client finished the conversation.");
                        writer.WriteLine("THEMEGASECRETKEYTOCLOSE");
                    }

                    // Send the server's response to the client
                    writer.WriteLine(serverResponse);

                }
            }

            //Handle exception if the client closes the connection unexpectedly or if the stream is disposed while shutting down
            catch (IOException ex)
            {
                Console.WriteLine("Connection to client closed : " + ex.Message);
            }
            catch (ObjectDisposedException)
            {
                lock  (clientLock)
                {
                    if (isShuttingDown == false)
                    {
                        throw;
                    }
                }
            }
            // Sends connection closed message to the console and decrements the currentClients count,
            // closes the client connection, and removes the client from the connectedClients list in a thread-safe manner
            finally
            {
                Console.WriteLine("Connection to client closed.");

                Interlocked.Decrement(ref currentClients);
                client.Close();
                lock (clientLock)
                {
                    connectedClients.Remove(client);
                }
            }

        }
    }
}