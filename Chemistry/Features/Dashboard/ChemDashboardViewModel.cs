using Chemistry.Features.PeriodicTable.Main;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Core.Messages;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.Dashboard
{
    public partial class ChemDashboardViewModel : ObservableObject
    {
        private readonly IMessenger _messenger;

        public ChemDashboardViewModel(IMessenger messenger)
        {
            _messenger = messenger;
        }

        [RelayCommand]
        private void NavigateToPeriodicTable()
        {
            _messenger.Send(new ChemNavigationMessage("PeriodicTable"));
        }

        [RelayCommand]
        private void NavigateToCompound()
        {
            _messenger.Send(new ChemNavigationMessage("Compound"));
        }

        [RelayCommand]
        private void GoBack()
        {
            _messenger.Send(new ChemNavigationMessage("GoBack"));
        }
    }
}
