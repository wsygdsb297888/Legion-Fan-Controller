using Microsoft.UI.Xaml.Controls;
using Microsoft.Win32;
using System;
using System.Threading.Tasks;

namespace Lenovo_Fan_Controller
{
    public static class FirstRunHelper
    {
        private const string RegistryKeyPath = @"Software\LegionFanController";
        private const string FirstRunValueName = "HasShownWarning";

        /// <summary>
        /// Checks if this is the first time the application is running
        /// </summary>
        public static bool IsFirstRun()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath);
                bool keyExists = key?.GetValue(FirstRunValueName) != null;
                bool isFirstRun = !keyExists;
                
                
                return isFirstRun;
            }
            catch (Exception ex)
            {
                return false; 
            }
        }

        /// <summary>
        /// Marks that the first run warning has been shown
        /// </summary>
        public static void MarkFirstRunComplete()
        {
            try
            {
                using var key = Registry.CurrentUser.CreateSubKey(RegistryKeyPath);
                key?.SetValue(FirstRunValueName, 1, RegistryValueKind.DWord);
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// Shows the first-run warning dialog if needed
        /// </summary>
        public static async Task<bool> ShowFirstRunWarning(Microsoft.UI.Xaml.Window window)
        {
            if (!IsFirstRun())
            {
                return false; // Not first run, dialog not shown
            }

            
            // Show the warning dialog
            await ShowWarningDialog(window);
            
            // Mark as complete
            MarkFirstRunComplete();
            
            return true; // Dialog was shown
        }

        /// <summary>
        /// Shows the warning dialog (same pattern as ShowDialogSafeAsync)
        /// </summary>
        private static async Task ShowWarningDialog(Microsoft.UI.Xaml.Window window)
        {
            try
            {
                var dialog = new ContentDialog
                {
                    Title = "⚠️ 重要警告",
                    Content = CreateWarningContent(),
                    PrimaryButtonText = "我已了解",
                    DefaultButton = ContentDialogButton.Primary,
                    XamlRoot = window.Content?.XamlRoot
                };

                if (dialog.XamlRoot == null)
                {
                    await Task.Delay(100);
                    dialog.XamlRoot = window.Content?.XamlRoot;
                }

                if (dialog.XamlRoot != null)
                {
                    await dialog.ShowAsync();
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// Creates the warning content for the dialog
        /// </summary>
        private static StackPanel CreateWarningContent()
        {
            var stackPanel = new StackPanel
            {
                Spacing = 16
            };

            // Warning text
            var warningText = new TextBlock
            {
                Text = "Legion 风扇控制器允许你修改笔记本的风扇曲线和温度节点。",
                TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap
            };

            var dangerText = new TextBlock
            {
                Text = "⚠️ 危险：错误的风扇设置可能导致过热，甚至造成永久硬件损坏！",
                TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap,
                Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(
                    Microsoft.UI.Colors.OrangeRed),
                FontWeight = Microsoft.UI.Text.FontWeights.Bold
            };

            var instructionsText = new TextBlock
            {
                Text = "仅在以下情况下修改这些设置：\n" +
                       "• 了解风扇曲线和散热管理\n" +
                       "• 清楚你笔记本的散热上限\n" +
                       "• 测试时持续监控温度\n" +
                       "• 愿意自行承担风险",
                TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap
            };

            var disclaimerText = new TextBlock
            {
                Text = "因修改设置产生的一切后果由你自行承担。",
                TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap,
                FontStyle = Windows.UI.Text.FontStyle.Italic,
                Opacity = 0.8
            };

            stackPanel.Children.Add(warningText);
            stackPanel.Children.Add(dangerText);
            stackPanel.Children.Add(instructionsText);
            stackPanel.Children.Add(disclaimerText);

            return stackPanel;
        }

        /// <summary>
        /// Resets the first run flag
        /// </summary>
        public static void ResetFirstRun()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, writable: true);
                if (key != null)
                {
                    var value = key.GetValue(FirstRunValueName);
                    if (value != null)
                    {
                        key.DeleteValue(FirstRunValueName);
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}

