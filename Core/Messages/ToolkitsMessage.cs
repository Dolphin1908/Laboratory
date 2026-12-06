using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Messages
{
    // 1. Enum các trang con nằm BÊN TRONG ToolkitShell
    public enum ToolkitViewKey
    {
        GoBack,
        Dashboard
    }

    // 2. Enum các cửa sổ ĐỘC LẬP (Window mới)
    public enum AppWindowKey
    {
        Calculator
    }

    // Message 1: Yêu cầu chuyển trang nội bộ trong phân hệ Toolkits
    public record ToolkitsNavigationMessage(
        ToolkitViewKey ViewKey,
        object? Parameter = null
    );

    // Message 2: Yêu cầu mở một Window mới (dùng chung cho toàn App)
    public record OpenWindowMessage(
        AppWindowKey WindowKey,
        object? Parameter = null,
        bool IsSingleInstance = true, // true: chỉ mở 1 cửa sổ (vd: Máy tính), bấm lại sẽ focus
        bool IsDialog = false         // true: ShowDialog() chặn cửa sổ chính; false: Show() mở song song
    );
}
