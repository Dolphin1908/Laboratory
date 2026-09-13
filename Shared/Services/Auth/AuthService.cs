using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Shared.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Services.Auth
{
    public class AuthService : IAuthService
    {
        // Lưu trữ thông tin người dùng đang đăng nhập
        public User? CurrentUser { get; private set; }

        public bool IsAuthenticated => CurrentUser != null;

        // Tài khoản Admin mặc định để Test (Tên: admin, Pass: 123456)
        // Mật khẩu đã được băm sẵn bằng hàm PasswordHasher.HashPassword("123456")
        private readonly User _mockAdminUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            Password = "100000.b12x... (đây là chuỗi hash, ở dưới tôi sẽ tạo hash thật).",
            FullName = "Administrator",
            Role = UserRole.Admin | UserRole.Teacher // Vừa là Admin vừa là Giáo viên
        };

        public AuthService()
        {
            _mockAdminUser.Password = PasswordHasher.HashPassword("123456"); // Băm mật khẩu
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            // Giả lập việc kiểm tra thông tin đăng nhập từ cơ sở dữ liệu
            await Task.Delay(1000); // Giả lập độ trễ
            
            var user = username == "admin" ? _mockAdminUser : null;
            if (user == null)
            {
                return false;
            }

            // Kiểm tra mật khẩu
            bool isPasswordCorrect = PasswordHasher.VerifyPassword(user.Password, password);

            if (isPasswordCorrect)
            {
                CurrentUser = user; // Đăng nhập thành công, lưu lại phiên
                return true;
            }

            return false; // Sai mật khẩu
        }

        public void Logout()
        {
            CurrentUser = null; // Xóa thông tin người dùng hiện tại
        }

        public bool HasRole(UserRole requiredRole)
        {
            if (CurrentUser == null) return false;

            // Dùng hàm HasFlag để check quyền dựa trên Enum Bitwise cực chuẩn
            return CurrentUser.Role.HasFlag(requiredRole);
        }
    }
}
