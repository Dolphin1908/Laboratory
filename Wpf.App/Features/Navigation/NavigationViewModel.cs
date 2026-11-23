using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Core.Enums;
using Core.Interfaces;
using Core.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Wpf.App.Features.Navigation
{
    public partial class NavigationViewModel : ObservableObject, IRecipient<AuthStateChangedMessage>
    {
        private readonly IAuthService _authService;
        private readonly IMessenger _messenger;

        [ObservableProperty]
        private bool _isAuthenticated;
        [ObservableProperty]
        private bool _isUnauthenticated = true;
        [ObservableProperty]
        private string _currentUserName = "Khách";
        [ObservableProperty]
        private bool _isTeacher;
        [ObservableProperty]
        private bool _isManager;
        [ObservableProperty]
        private bool _isAdmin;

        public NavigationViewModel(IAuthService authService, IMessenger messenger)
        {
            _authService = authService;
            _messenger = messenger;

            _messenger.Register<AuthStateChangedMessage>(this);
            UpdateAuthUI();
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

        [RelayCommand]
        public void NavigateToTeacherDashboard()
        {
            _messenger.Send(new NavigationMessage("TeacherDashboard"));
        }

        [RelayCommand]
        public void NavigateToToolkitsDashboard()
        {
            _messenger.Send(new NavigationMessage("ToolkitsDashboard"));
        }

        [RelayCommand]
        public void Logout()
        {
            _authService.Logout();
        }

        // Hàm này tự động chạy khi nhận được AuthStateChangedMessage từ AuthViewModel
        public void Receive(AuthStateChangedMessage message)
        {
            UpdateAuthUI();
        }

        private void UpdateAuthUI()
        {
            IsAuthenticated = _authService.IsAuthenticated;
            IsUnauthenticated = !_authService.IsAuthenticated;

            if (IsAuthenticated && _authService.CurrentUser != null)
            {
                // Hiển thị FullName, nếu trống thì hiện Username
                CurrentUserName = string.IsNullOrWhiteSpace(_authService.CurrentUser.FullName)
                    ? _authService.CurrentUser.Username
                    : _authService.CurrentUser.FullName;

                // Kiểm tra quyền Admin/Teacher (Tuỳ chỉnh theo Enum UserRole của bạn)
                IsTeacher = _authService.HasRole(UserRole.Teacher);
                IsManager = _authService.HasRole(UserRole.Manager);
                IsAdmin = _authService.HasRole(UserRole.Admin);
            }
            else
            {
                CurrentUserName = "Khách";
                IsTeacher = false;
                IsManager = false;
                IsAdmin = false;
            }
        }
    }
}
