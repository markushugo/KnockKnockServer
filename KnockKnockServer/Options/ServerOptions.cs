using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnockKnockServer.Options
{
    internal class ServerOptions
    {
        // The port number on which the server will listen for incoming connections. It must be between 1 and 65535.
        [Range(1, 65535)]
        public int Port { get; set; }

        // The maximum number of clients that can connect to the server simultaneously. It must be between 1 and 100.
        [Range(1, 100)]
        public int MaxClients { get; set; }
    }
}
