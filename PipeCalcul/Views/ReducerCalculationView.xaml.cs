using System.Windows.Controls;
using PipeCalcul.ViewModels;

namespace PipeCalcul.Views
{
    /// <summary>
    /// ReducerCalculationView.xaml 的交互逻辑
    /// </summary>
    public partial class ReducerCalculationView : UserControl
    {
        public ReducerCalculationView(ReducerCalculationViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
    }
}
