using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Messages
{
    public record AuthStateChangedMessage(bool IsAuthenticated);
}
