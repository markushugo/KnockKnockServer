using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnockKnockServer.Options
{
    internal class JokeSelectionOptions
    {
        // The strategy to use for selecting jokes. It is a required field and must be a non-empty string.
        [Required]
        public string Strategy { get; set; } = "";
    }
}
