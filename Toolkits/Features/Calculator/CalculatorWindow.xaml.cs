using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Toolkits.Features.Calculator
{
    /// <summary>
    /// Interaction logic for CalculatorWindow.xaml
    /// </summary>
    public partial class CalculatorWindow : Window
    {
        public CalculatorWindow(CalculatorViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void OnWindowPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (DataContext is CalculatorViewModel vm && !string.IsNullOrEmpty(e.Text))
            {
                vm.ProcessKeyboardTextCommand.Execute(e.Text);
                e.Handled = true;
            }
        }

        private void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (DataContext is not CalculatorViewModel vm)
                return;

            // Xử lý tổ hợp phím Ctrl + C / Ctrl + V
            if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (e.Key == Key.C)
                {
                    vm.CopyResultCommand.Execute(null);
                    e.Handled = true;
                }
                else if (e.Key == Key.V && Clipboard.ContainsText())
                {
                    vm.ProcessKeyboardTextCommand.Execute(Clipboard.GetText());
                    e.Handled = true;
                }
                return;
            }

            switch (e.Key)
            {
                case Key.Enter:
                    vm.EvaluateCommand.Execute(null);
                    e.Handled = true; // Chặn Enter kích hoạt lại nút đang có focus
                    break;

                case Key.Back:
                    vm.BackspaceCommand.Execute(null);
                    e.Handled = true;
                    break;

                case Key.Escape:
                case Key.Delete:
                    vm.ClearAllCommand.Execute(null);
                    e.Handled = true;
                    break;
            }
        }
    }
}
