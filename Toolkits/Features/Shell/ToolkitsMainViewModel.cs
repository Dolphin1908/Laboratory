using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Core.Interfaces;
using Core.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Toolkits.Features.Shell
{
    public partial class ToolkitsMainViewModel : ObservableObject
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Stack<ObservableObject> _navigationHistory = new();

        [ObservableProperty]
        private object? _currentVM;

        public ToolkitsMainViewModel(IServiceProvider serviceProvider, IMessenger messenger)
        {
            
        }
    }
}
