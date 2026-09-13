using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using Core.Messages;

namespace Wpf.App.Features.Navigation
{
    public partial class NavigationViewModel
    {
        private readonly IMessenger _messenger;

        public NavigationViewModel(IMessenger messenger)
        {
            _messenger = messenger;
        }

        [RelayCommand]
        public void NavigateToDashboard()
        {
            _messenger.Send(new NavigationMessage("Dashboard"));
        }

        [RelayCommand]
        public void NavigateToAuthView()
        {
            _messenger.Send(new NavigationMessage("Authentication"));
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
