using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Enums
{
    [Flags]
    public enum UserRole
    {
        None = 0,
        Guest = 1 << 0,     // 1 (Khách xem ẩn danh)
        User = 1 << 1,      // 2 (Người dùng đã đăng ký)
        Teacher = 1 << 2,   // 4 (Giáo viên)
        Manager = 1 << 3,   // 8 (Quản lý)
        Admin = 1 << 4,     // 16 (Quản trị viên)

        // Các vai trò có thể kết hợp với nhau
        Staff = Teacher | Manager | Admin
    }
}
