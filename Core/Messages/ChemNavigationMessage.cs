using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Messages
{
    public class ChemNavigationMessage : ValueChangedMessage<string>
    {
        public ChemNavigationMessage(string targetView) : base(targetView)
        {
        }
    }
}
