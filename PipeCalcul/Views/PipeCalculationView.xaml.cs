using System.Windows.Controls;
using PipeCalcul.ViewModels;

namespace PipeCalcul.Views
{
    /// <summary>
    /// PipeCalculationView.xaml 的交互逻辑
    /// </summary>
    public partial class PipeCalculationView : UserControl
    {
        public PipeCalculationView(PipeCalculationViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
    }
}
