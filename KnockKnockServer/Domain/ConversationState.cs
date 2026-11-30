using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnockKnockServer.Domain
{
    // Represents the state of a conversation in the Knock Knock joke protocol.
    public enum ConversationState
    {
        WaitingForWhosThere,
        WaitingForWho,
        Finished
    }
}
