using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnockKnockServer.Domain
{
    
    public class KnockKnockConversation
    {
        // Enum representing the different states of the conversation.
        public ConversationState State { get; private set; } = ConversationState.WaitingForWhosThere;

        // The joke associated with this conversation.
        private readonly KnockKnockJoke _joke;

        /// Constructor that initializes the conversation with a specific joke.
        public KnockKnockConversation(KnockKnockJoke joke)
        {
            _joke = joke;
        }

        /// Processes the client's response and returns the appropriate server response based on the current state of the conversation.
        public string ProcessResponse(string response)
        {
            switch (State)
            {
                // If the conversation is waiting for "Who's there?", check if the response is valid and transition to the next state.
                case ConversationState.WaitingForWhosThere:
                    if (IsWhoQuestion(response))
                    {
                        State = ConversationState.WaitingForWho;
                        return _joke.Who;
                    }
                    else
                    {
                        return "Please respond with 'Who's there?'";
                    }
                // If the conversation is waiting for the "Who" answer, check if the response matches the expected answer and transition to the finished state.
                case ConversationState.WaitingForWho:
                    if (_joke != null && IsWhoAnswer(response, _joke.Who))
                    {
                        State = ConversationState.Finished;
                        return _joke.Punchline;
                    }
                    else
                    {
                        return $"Please respond with '{_joke?.Who} who?'";
                    }
                // If the conversation is finished, inform the client that the conversation is over.
                case ConversationState.Finished:
                    return "The conversation is finished.";
                default:
                    throw new InvalidOperationException("Invalid conversation state.");
            }
        }



        // Checks if the client's response is a valid "Who's there?" question, ignoring case and punctuation.
        private static bool IsWhoQuestion(string response) =>
        response.Equals("who's there?", StringComparison.OrdinalIgnoreCase) ||
        response.Equals("whos there?", StringComparison.OrdinalIgnoreCase) ||
        response.Equals("who's there", StringComparison.OrdinalIgnoreCase) ||
        response.Equals("who there", StringComparison.OrdinalIgnoreCase) ||
        response.Equals("whos there", StringComparison.OrdinalIgnoreCase) ||
        response.Equals("whom dis", StringComparison.OrdinalIgnoreCase) ||
        response.Equals("who dis", StringComparison.OrdinalIgnoreCase);


        // Checks if the client's response matches the expected "Who" answer, ignoring case and punctuation.
        private static bool IsWhoAnswer(string response, string who) =>
        response.Equals($"{who} who?", StringComparison.OrdinalIgnoreCase) ||
        response.Equals($"{who} whom?", StringComparison.OrdinalIgnoreCase) ||
        response.Equals($"{who} whom", StringComparison.OrdinalIgnoreCase) ||
        response.Equals($"{who} who", StringComparison.OrdinalIgnoreCase);
    }
}
