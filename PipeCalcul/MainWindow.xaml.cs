using System.Windows;
using System.Windows.Controls;
using PipeCalcul.ViewModels;
using PipeCalcul.Views;

namespace PipeCalcul
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel, 
                        FlangeQueryView flangeQueryView, 
                        PipeCalculationView pipeCalculationView,
                        TeeCalculationView teeCalculationView,
                        ReducerCalculationView reducerCalculationView)
        {
            InitializeComponent();
            this.DataContext = viewModel;

            // 通过代码添加视图（避免XAML依赖注入问题）
            var tabControl = this.FindName("MainTabControl") as TabControl;
            if (tabControl != null)
            {
                // 清除XAML中的TabItem
                tabControl.Items.Clear();

                // 添加依赖注入创建的视图
                var tab1 = new TabItem { Header = "法兰查询", Content = flangeQueryView };
                var tab2 = new TabItem { Header = "弯头计算", Content = pipeCalculationView };
                var tab3 = new TabItem { Header = "三通计算", Content = teeCalculationView };
                var tab4 = new TabItem { Header = "大小头计算", Content = reducerCalculationView };

                tabControl.Items.Add(tab1);
                tabControl.Items.Add(tab2);
                tabControl.Items.Add(tab3);
                tabControl.Items.Add(tab4);
            }
        }
    }
}
