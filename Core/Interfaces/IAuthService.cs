using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces
{
    public interface IAuthService
    {
        User? CurrentUser { get; }
        bool IsAuthenticated { get; }

        Task<bool> LoginAsync(string username, string password);
        Task<(bool IsSuccess, string ErrorMessage)> RegisterAsync(User newUser, string rawPassword);
        void Logout();

        bool HasRole(UserRole requiredRole);
    }
}
