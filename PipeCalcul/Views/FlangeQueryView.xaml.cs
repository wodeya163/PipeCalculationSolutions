using System.Windows.Controls;
using System.Windows.Input;
using PipeCalcul.ViewModels;

namespace PipeCalcul.Views
{
    /// <summary>
    /// FlangeQueryView.xaml 的交互逻辑
    /// </summary>
    public partial class FlangeQueryView : UserControl
    {
        private FlangeQueryViewModel? _viewModel;

        public FlangeQueryView(FlangeQueryViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            this.DataContext = viewModel;
        }

        /// <summary>
        /// DataGrid双击事件处理
        /// </summary>
        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_viewModel != null && _viewModel.SelectedFlange != null)
            {
                _viewModel.ShowFlangeDetailCommand.Execute(null);
            }
        }
    }
}
