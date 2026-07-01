using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using Wpf.App.Messages;

namespace Wpf.App.Features.Dashboard
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly IMessenger _messenger;

        public DashboardViewModel(IMessenger messenger)
        {
            _messenger = messenger;
        }

        [RelayCommand]
        public void NavigateToChemistryMainView()
        {
            _messenger.Send(new NavigationMessage("Chemistry"));
        }

        [RelayCommand]
        public void NavigateToPhysicsMainView()
        {
            _messenger.Send(new NavigationMessage("Physics"));
        }
    }
}
