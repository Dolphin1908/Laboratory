using Chemistry.Features.Compounds.Main;
using Chemistry.Features.Dashboard;
using Chemistry.Features.PeriodicTable.Main;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Core.Interfaces;
using Core.Messages;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.Shell
{
    public partial class ChemMainViewModel : ObservableObject, INestedNavigation
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Stack<ObservableObject> _navigationHistory = new();

        [ObservableProperty]
        private ObservableObject _currentVM;
         

        public ChemMainViewModel(IServiceProvider serviceProvider, IMessenger messenger)
        {
            _serviceProvider = serviceProvider;

            messenger.Register<ChemNavigationMessage>(this, (recipient, message) =>
            {
                SwitchView(message.Value);
            });

            SwitchView("ChemDashboard");
        }

        public bool CanGoBack()
        {
            return _navigationHistory.Count > 0;
        }

        public void GoBack()
        {
            if (CanGoBack())
            {
                CurrentVM = _navigationHistory.Pop();
            }
        }

        public void Reset()
        {
            _navigationHistory.Clear();
            SwitchView("ChemDashboard");
        }

        private void SwitchView(string targetView)
        {
            if (targetView == "GoBack")
            {
                if (_navigationHistory.Count > 0)
                {
                    CurrentVM = _navigationHistory.Pop();
                }
                return;
            }

            ObservableObject? nextVM = null;

            switch (targetView)
            {
                case "ChemDashboard":
                    nextVM = _serviceProvider.GetRequiredService<ChemDashboardViewModel>();
                    break;
                case "PeriodicTable":
                    nextVM = _serviceProvider.GetRequiredService<PeriodicTableViewModel>();
                    break;
                case "Compound":
                    nextVM = _serviceProvider.GetRequiredService<CompoundViewModel>();
                    break;
            }

            if (nextVM != null && (CurrentVM == null || CurrentVM.GetType() != nextVM.GetType()))
            {
                if (CurrentVM != null)
                {
                    _navigationHistory.Push(CurrentVM);
                }

                CurrentVM = nextVM;
            }
        }
    }
}
