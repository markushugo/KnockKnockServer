using KnockKnockServer.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnockKnockServer.Selection
{
    internal class RandomJokeSelector : IJokeSelector
    {
        //Declare a private readonly list of KnockKnockJoke objects to store the jokes and a Random object to generate random numbers
        private readonly List<KnockKnockJoke> _jokes;
        private readonly Random _random;
        //Constructor that takes a list of KnockKnockJoke objects as a parameter and initializes the _jokes field with the provided list.
        //It also initializes the _random field with a new instance of the Random class.
        public RandomJokeSelector(List<KnockKnockJoke> jokes)
        {
            _jokes = jokes;
            _random = new Random();
        }
        //SelectJoke method that returns a random joke from the list of jokes. It generates a random index using the Random object and retrieves the joke at that index.
        public KnockKnockJoke SelectJoke()
        {
            if (_jokes.Count == 0)
            {
                throw new InvalidOperationException("No jokes available.");
            }
            int index = _random.Next(_jokes.Count);
            return _jokes[index];
        }
    }
}
