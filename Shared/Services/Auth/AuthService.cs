using CommunityToolkit.Mvvm.Messaging;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Messages;
using Shared.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IDataRepository<User> _userRepository;
        private readonly IMessenger _messenger;

        // Lưu trữ thông tin người dùng đang đăng nhập
        public User? CurrentUser { get; private set; }
        public bool IsAuthenticated => CurrentUser != null;

        public AuthService(IDataRepository<User> userRepository,
                           IMessenger messenger)
        {
            _userRepository = userRepository;
            _messenger = messenger;
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            var user = await _userRepository.FindOneAsync(u => u.Username == username && !u.IsDeleted);

            if (user != null && PasswordHasher.VerifyPassword(password, user.Password))
            {
                CurrentUser = user; // Lưu thông tin người dùng hiện tại

                _messenger.Send(new AuthStateChangedMessage(true));
                return true;
            }

            return false;
        }

        public async Task<(bool IsSuccess, string ErrorMessage)> RegisterAsync(User newUser, string rawPassword)
        {
            var existingUser = await _userRepository.FindOneAsync(u => u.Username == newUser.Username);
            if (existingUser != null)
            {
                return (false, "Username already exists.");
            }

            newUser.Password = PasswordHasher.HashPassword(rawPassword);
            if (newUser.Role == UserRole.None) newUser.Role = UserRole.User;

            await _userRepository.AddAsync(newUser);
            return (true, string.Empty);
        }
        public void Logout()
        {
            CurrentUser = null; // Xóa thông tin người dùng hiện tại

            _messenger.Send(new AuthStateChangedMessage(false));
        }

        public bool HasRole(UserRole requiredRole) => CurrentUser != null && CurrentUser.Role.HasFlag(requiredRole);
    }
}
