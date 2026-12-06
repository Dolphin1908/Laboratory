using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Core.Interfaces;
using Core.Messages;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Toolkits.Features.Dashboard;

namespace Toolkits.Features.Shell
{
    public partial class ToolkitsMainViewModel : ObservableObject
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Stack<ObservableObject> _navigationHistory = new();

        [ObservableProperty]
        private ObservableObject _currentVM;

        public ToolkitsMainViewModel(IServiceProvider serviceProvider, IMessenger messenger)
        {
            _serviceProvider = serviceProvider;

            messenger.Register<ToolkitsNavigationMessage>(this, (recipient, message) =>
            {
                SwitchView(message.ViewKey, message.Parameter);
            });
            SwitchView(ToolkitViewKey.Dashboard);
        }

        public bool CanGoBack() => _navigationHistory.Count > 0;

        public void GoBack()
        {
            if (CanGoBack())
            {
                CurrentVM = _navigationHistory.Pop();
            }
        }

        public void Reset()
        {
            _navigationHistory.Clear();
            if (CurrentVM is not ToolkitsDashboardViewModel)
            {
                CurrentVM = _serviceProvider.GetRequiredService<ToolkitsDashboardViewModel>();
            }
        }

        private void SwitchView(ToolkitViewKey targetView, object? parameter = null)
        {
            if (targetView == ToolkitViewKey.GoBack)
            {
                GoBack();
                return;
            }

            if (targetView == ToolkitViewKey.Dashboard && CurrentVM != null)
            {
                Reset();
                return;
            }

            Type? targetType = targetView switch
            {
                ToolkitViewKey.Dashboard => typeof(ToolkitsDashboardViewModel),

                _ => null
            };

            if (targetType == null) return;

            if (CurrentVM?.GetType() == targetType)
            {
                if (parameter != null && CurrentVM is IParameterReceiver currentReceiver)
                    currentReceiver.ReceiveParameter(parameter);
                return;
            }

            var nextVM = (ObservableObject)_serviceProvider.GetRequiredService(targetType);

            if (parameter != null && nextVM is IParameterReceiver nextReceiver)
                nextReceiver.ReceiveParameter(parameter);

            if (CurrentVM != null)
            {
                _navigationHistory.Push(CurrentVM);
            }

            CurrentVM = nextVM;
        }
    }
}
