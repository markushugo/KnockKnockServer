using KnockKnockServer.Domain;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnockKnockServer.Options
{
    internal class JokesOptions
    {
        // The strategy to use for selecting jokes. It is a required field and must be a non-empty string.
        [Required]
        [MinLength(5)]
        [ValidateEnumeratedItems]
        public List<KnockKnockJoke> Items { get; set; } = new List<KnockKnockJoke>();
    }
}
