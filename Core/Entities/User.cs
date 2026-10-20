using Core.Attributes;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    [MongoStorage("Authentication", "Users")]
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // Hash mật khẩu, không lưu trữ mật khẩu gốc

        public string FullName { get; set; } = string.Empty;
        public DateTime? Birthday { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.Guest;
    }
}
