using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Toolkits.Features.Dashboard
{
    public partial class ToolkitsDashboardViewModel : ObservableObject
    {
        private readonly IMessenger _messenger;

        public ToolkitsDashboardViewModel(IMessenger messenger)
        {
            _messenger = messenger;
        }

        [RelayCommand]
        private void OpenCalculator()
        {

        }
    }
}
