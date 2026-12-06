using CommunityToolkit.Mvvm.Messaging;
using Core.Interfaces;
using Core.Messages;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Shared.Wpf.Windowing
{
    public class WindowManager : IRecipient<OpenWindowMessage>
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Dictionary<AppWindowKey, Type> _windowTypes;
        private readonly Dictionary<AppWindowKey, Window> _activeSingleWindows = new();
        private readonly Dictionary<AppWindowKey, WindowRegistration> _registrations;

        public WindowManager(IServiceProvider serviceProvider,
                             IMessenger messenger,
                             IEnumerable<WindowRegistration> registrations)
        {
            _serviceProvider = serviceProvider;
            _registrations = registrations.ToDictionary(r => r.Key);

            messenger.Register(this);
        }

        public void Receive(OpenWindowMessage message)
        {
            Application.Current.Dispatcher.Invoke(() => OpenWindow(message));
        }

        private void OpenWindow(OpenWindowMessage message)
        {
            if (message.IsSingleInstance && _activeSingleWindows.TryGetValue(message.WindowKey, out var existing))
            {
                if (existing.WindowState == WindowState.Minimized)
                    existing.WindowState = WindowState.Normal;

                PassParameter(existing, message.Parameter);
                existing.Activate();
                return;
            }

            if (!_registrations.TryGetValue(message.WindowKey, out var registration))
                throw new InvalidOperationException($"Chưa đăng ký Window cho key '{message.WindowKey}'.");

            var window = (Window)_serviceProvider.GetRequiredService(registration.WindowType);

            if (registration.ViewModelType is not null)
            {
                window.DataContext = _serviceProvider.GetRequiredService(registration.ViewModelType);
            }

            PassParameter(window, message.Parameter);

            if (message.IsSingleInstance)
            {
                _activeSingleWindows[message.WindowKey] = window;
                window.Closed += (_, _) =>
                {
                    if (message.IsSingleInstance)
                        _activeSingleWindows.Remove(message.WindowKey);

                    window.DataContext = null;
                };
            }

            if (message.IsDialog)
            {
                window.Owner = Application.Current.MainWindow;
                window.ShowDialog();
            }    
            else
            {
                window.Show();
            }    
        }

        private static void PassParameter(Window window, object? parameter)
        {
            if (parameter is null) return;

            if (window.DataContext is IParameterReceiver vmReceiver)
                vmReceiver.ReceiveParameter(parameter);
            else if (window is IParameterReceiver winReceiver)
                winReceiver.ReceiveParameter(parameter);
        }
    }
}
