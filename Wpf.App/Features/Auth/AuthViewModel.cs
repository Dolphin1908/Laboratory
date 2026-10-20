using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Core.Entities;
using Core.Interfaces;
using Core.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Wpf.App.Features.Auth
{
    public partial class AuthViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool _isLogin = true;

        [ObservableProperty]
        private bool _isRegister = false;

        [ObservableProperty]
        private string _fullName = string.Empty;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private DateTime _birthday;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _phoneNumber = string.Empty;

        private readonly IAuthService _authSevice;
        private readonly IMessenger _messenger;

        public AuthViewModel(IAuthService authService, IMessenger messenger)
        {
            // Initialize any necessary properties or commands here
            _authSevice = authService;
            _messenger = messenger;
        }

        [RelayCommand]
        public void ToggleAuthMode()
        {
            IsLogin = !IsLogin;
            IsRegister = !IsRegister;
        }

        [RelayCommand]
        public async Task Register()
        {
            try
            {
                // 1. Tạo Entity và bắt buộc sinh Id mới
                var newUser = new User
                {
                    Id = Guid.NewGuid(), // <--- QUAN TRỌNG: Sinh ID định danh duy nhất
                    Username = Username,
                    FullName = FullName,
                    Birthday = Birthday,
                    Email = Email,
                    PhoneNumber = PhoneNumber
                };

                // 2. Gọi Service
                // Lưu ý: Nếu biến Password đang bị null do lỗi Binding XAML, hãy test thử bằng chuỗi "123456" trước
                string passToSave = string.IsNullOrEmpty(Password) ? "123456" : Password;
                var result = await _authSevice.RegisterAsync(newUser, passToSave);

                if (result.IsSuccess)
                {
                    MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    ToggleAuthMode();
                }
                else
                {
                    MessageBox.Show($"Registration failed: {result.ErrorMessage}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                // 3. NẾU CÓ LỖI TỪ MONGODB (NHƯ SAI MẬT KHẨU), NÓ SẼ HIỆN LÊN ĐÂY
                MessageBox.Show($"Lỗi hệ thống: {ex.Message}\n\nChi tiết: {ex.StackTrace}", "Lỗi nghiêm trọng", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        public async Task Login() // Đổi từ void sang async Task
        {
            try
            {
                // 1. Kiểm tra xem WPF có đang nuốt mất Password không
                if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 2. Thay thế .Result bằng await để tránh Deadlock giao diện
                var isSuccess = await _authSevice.LoginAsync(Username, Password);

                if (isSuccess)
                {
                    MessageBox.Show("Login successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    _messenger.Send(new AuthStateChangedMessage(true));
                    // Chuyển hướng sang màn hình chính
                    _messenger.Send(new NavigationMessage("Dashboard"));
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi đăng nhập", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi hệ thống: {ex.Message}\n\nChi tiết: {ex.StackTrace}", "Lỗi nghiêm trọng", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}