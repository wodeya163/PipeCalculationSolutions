using System.Windows.Controls;
using PipeCalcul.ViewModels;

namespace PipeCalcul.Views
{
    /// <summary>
    /// TeeCalculationView.xaml 的交互逻辑
    /// </summary>
    public partial class TeeCalculationView : UserControl
    {
        public TeeCalculationView(TeeCalculationViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
    }
}
