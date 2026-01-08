using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace PipeCalcul.ViewModels
{
    /// <summary>
    /// 主窗口ViewModel
    /// </summary>
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _title = "法兰查询与管件计算";

        [ObservableProperty]
        private string _version = "v1.0.0";

        [ObservableProperty]
        private int _selectedTabIndex;

        [ObservableProperty]
        private string _statusMessage = "就绪";

        /// <summary>
        /// 关于命令
        /// </summary>
        [RelayCommand]
        private void ShowAbout()
        {
            MessageBox.Show(
                $"法兰查询与管件计算 {Version}\n\n" +
                "法兰查询与管件计算工具\n" +
                "支持标准: GB/T, HG/T, SH/T, ASME\n\n" +
                "© 2024 PipeCalculation Solutions",
                "关于",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        /// <summary>
        /// 退出命令
        /// </summary>
        [RelayCommand]
        private void Exit()
        {
            Application.Current.Shutdown();
        }
    }
}
