using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces
{
    public interface IThemeService
    {
        bool IsDarkTheme { get; }
        void SetTheme(bool isDark);
        void ToggleTheme();
    }
}
