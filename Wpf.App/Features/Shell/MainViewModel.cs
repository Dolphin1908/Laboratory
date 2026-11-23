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
using Teacher.Features.Dashboard;
using Toolkits.Features.Dashboard;

namespace Wpf.App.Features.Shell
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IAuthService _authService;

        [ObservableProperty]
        private ObservableObject _currentVM;

        private readonly Stack<ObservableObject> _navigationHistory = new();

        public ControlBarViewModel ControlBarVM { get; }
        public NavigationViewModel NavigationVM { get; }


        public MainViewModel(IServiceProvider serviceProvider,
                             IAuthService authService,
                             IMessenger messenger,
                             ControlBarViewModel controlBarVM,
                             NavigationViewModel navigationVM)
        {
            _serviceProvider = serviceProvider;
            _authService = authService;

            ControlBarVM = controlBarVM;
            NavigationVM = navigationVM;

            messenger.Register<NavigationMessage>(this, (recipient, message) =>
            {
                SwitchView(message.Value);
            });
            messenger.Register<AuthStateChangedMessage>(this, (recipient, message) =>
            {
                if (message.IsAuthenticated)
                {
                    SwitchView("Dashboard");
                }
                else
                {
                    SwitchView("Authentication");
                }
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

            CurrentVM = targetView switch
            {
                "Dashboard"         => _serviceProvider.GetRequiredService<DashboardViewModel>(),
                "Authentication"    => _serviceProvider.GetRequiredService<AuthViewModel>(),
                "Chemistry"         => _serviceProvider.GetRequiredService<ChemMainViewModel>(),
                "TeacherDashboard"  => _serviceProvider.GetRequiredService<TeacherDashboardViewModel>(),
                "ToolkitsDashboard" => _serviceProvider.GetRequiredService<ToolkitsDashboardViewModel>(),
                _ => _serviceProvider.GetRequiredService<DashboardViewModel>()
            };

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
