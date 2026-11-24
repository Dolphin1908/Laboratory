using Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Shared.Wpf.Services
{
    public class ThemeServices : IThemeService
    {
        public bool IsDarkTheme { get; private set; }

        public void SetTheme(bool isDark)
        {
            IsDarkTheme = isDark;

            var themeUri = isDark
                ? new Uri("pack://application:,,,/Themes/Dark.xaml", UriKind.Absolute)
                : new Uri("pack://application:,,,/Themes/Light.xaml", UriKind.Absolute);

            var newThemeDict = new ResourceDictionary { Source = themeUri };
            var mergedDictionaries = Application.Current.Resources.MergedDictionaries;

            for (int i = 0; i < mergedDictionaries.Count; i++)
            {
                var dict = mergedDictionaries[i];
                if (dict.Source != null && (dict.Source.OriginalString.EndsWith("Light.xaml", StringComparison.OrdinalIgnoreCase) 
                                        || dict.Source.OriginalString.EndsWith("Dark.xaml", StringComparison.OrdinalIgnoreCase)))
                {
                    mergedDictionaries[i] = newThemeDict;
                    return;
                }
            }

            mergedDictionaries.Add(newThemeDict);
        }

        public void ToggleTheme() => SetTheme(!IsDarkTheme);
    }
}
