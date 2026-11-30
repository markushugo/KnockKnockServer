using KnockKnockServer.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnockKnockServer.Selection
{
    internal class SequentialJokeSelector : IJokeSelector
    {
        //Declare a private readonly list of KnockKnockJoke objects to store the jokes and an integer variable to keep track of the current index in the list
        private readonly List<KnockKnockJoke> _jokes;
        private int _currentIndex;
        //Constructor that takes a list of KnockKnockJoke objects as a parameter and initializes the _jokes field with the provided list. It also sets the _currentIndex to 0,
        //indicating that the first joke in the list will be selected initially.
        public SequentialJokeSelector(List<KnockKnockJoke> jokes)
        {
            _jokes = jokes;
            _currentIndex = 0;
        }
        //SelectJoke method that returns the sequential next joke in the list based on the current index. It checks if there are any jokes available, and if not, it throws an InvalidOperationException.
        public KnockKnockJoke SelectJoke()
        {
            if (_jokes.Count == 0)
            {
                throw new InvalidOperationException("No jokes available.");
            }
            KnockKnockJoke selectedJoke = _jokes[_currentIndex];
            _currentIndex = (_currentIndex + 1) % _jokes.Count; // Move to the next joke, wrap around if needed
            return selectedJoke;
        }
    }
}
