using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Core.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Toolkits.Features.Dashboard
{
    public partial class ToolkitsDashboardViewModel : ObservableObject
    {
        private readonly IMessenger _messenger;

        [ObservableProperty]
        private string _quickExpression = string.Empty;

        public ToolkitsDashboardViewModel(IMessenger messenger)
        {
            _messenger = messenger;
        }

        [RelayCommand]
        private void OpenCalculator(string? mode)
        {
            _messenger.Send(new OpenWindowMessage(
                WindowKey: AppWindowKey.Calculator,
                Parameter: string.IsNullOrWhiteSpace(mode) ? "Basic" : mode,
                IsDialog: false,
                IsSingleInstance: true));
        }
    }
}
