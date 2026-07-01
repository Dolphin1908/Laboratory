using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

using Wpf.App.Messages;

namespace Wpf.App.Features.ControlBar
{
    public partial class ControlBarViewModel
    {
        private readonly IMessenger _messenger;

        public ControlBarViewModel(IMessenger messenger)
        {
            _messenger = messenger;
        }

        [RelayCommand]
        public void NavigateBack()
        {
            _messenger.Send(new NavigationMessage("GoBack"));
        }

        [RelayCommand]
        public void MinimizeWindow(Window? window)
        {
            if (window != null)
            {
                window.WindowState = WindowState.Minimized;
            }
        }

        [RelayCommand]
        public void MaximizeWindow(Window? window)
        {
            if (window != null)
            {
                window.WindowState = window.WindowState == WindowState.Maximized
                    ? WindowState.Normal
                    : WindowState.Maximized;
            }
        }

        [RelayCommand]
        public void CloseWindow(Window? window)
        {
            if (window != null)
            {
                window.Close();
            }
        }
    }
}
