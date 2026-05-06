using Chemistry.Features.Main;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Wpf.App.Messages;

namespace Wpf.App.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IServiceProvider _serviceProvider;

        [ObservableProperty]
        private ObservableObject _currentVM;

        private readonly Stack<ObservableObject> _navigationHistory = new();

        public ControlBarViewModel ControlBarVM { get; }
        public NavigationViewModel NavigationVM { get; }


        public MainViewModel(IServiceProvider serviceProvider,
                             IMessenger messenger,
                             ControlBarViewModel controlBarVM,
                             NavigationViewModel navigationVM)
        {
            _serviceProvider = serviceProvider;

            ControlBarVM = controlBarVM;
            NavigationVM = navigationVM;

            messenger.Register<NavigationMessage>(this, (recipient, message) =>
            {
                SwitchView(message.Value);
            });

            SwitchView("Dashboard");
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
                case "Dashboard":
                    nextVM = _serviceProvider.GetRequiredService<DashboardViewModel>();
                    break;
                case "Chemistry":
                    nextVM = _serviceProvider.GetRequiredService<ChemMainViewModel>();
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
