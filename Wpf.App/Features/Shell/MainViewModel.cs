using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Text;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;

using Microsoft.Extensions.DependencyInjection;

using Core.Messages;
using Core.Interfaces;

using Wpf.App.Features.ControlBar;
using Wpf.App.Features.Navigation;
using Wpf.App.Features.Dashboard;

using Chemistry.Features.Shell;
using Physics.Features.Main;
using Wpf.App.Features.Auth;

namespace Wpf.App.Features.Shell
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
                if (CurrentVM is INestedNavigation nestedNavigation && nestedNavigation.CanGoBack())
                {
                    nestedNavigation.GoBack();
                    return;
                }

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
                case "Authentication":
                    nextVM = _serviceProvider.GetRequiredService<AuthViewModel>();
                    break;
                case "Chemistry":
                    nextVM = _serviceProvider.GetRequiredService<ChemMainViewModel>();
                    break;
                case "Physics":
                    nextVM = _serviceProvider.GetRequiredService<PhysicsMainViewModel>();
                    break;
            }

            if (nextVM != null)
            {
                // LUỒNG 1: Chuyển sang module mới (Ví dụ từ Lý sang Hóa)
                if (CurrentVM == null || CurrentVM.GetType() != nextVM.GetType())
                {
                    if (CurrentVM != null)
                    {
                        _navigationHistory.Push(CurrentVM);
                    }

                    CurrentVM = nextVM;
                }

                // LUỒNG 2: Bấm lại vào module đang mở (Ví dụ: Đang ở Hóa, bấm Hóa)
                else
                {
                    if (CurrentVM is INestedNavigation nestedNav)
                    {
                        nestedNav.Reset(); // Ép lớp con tự reset về trang chủ của nó
                    }
                }
            }
        }
    }
}
