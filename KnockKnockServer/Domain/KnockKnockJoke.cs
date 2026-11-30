using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnockKnockServer.Domain
{
    public class KnockKnockJoke
    {
        // The setup line of the joke. It is a required field and must be a non-empty string.
        [Required]
        public required string Who { get; set; }
        [Required]
        public required string Punchline { get; set; }
    }
}
