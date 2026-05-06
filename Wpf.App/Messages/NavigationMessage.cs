using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Wpf.App.Messages
{
    public class NavigationMessage : ValueChangedMessage<string>
    {
        public NavigationMessage(string targetView) : base(targetView) { }
    }
}
