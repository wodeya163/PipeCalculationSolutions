using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PipeCalcul.Models;
using PipeCalcul.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;

namespace PipeCalcul.ViewModels
{
    /// <summary>
    /// 法兰查询ViewModel
    /// </summary>
    public partial class FlangeQueryViewModel : ObservableObject
    {
        private readonly IFlangeService _flangeService;

        [ObservableProperty]
        private ObservableCollection<Flange> _flanges = new();

        [ObservableProperty]
        private ObservableCollection<string> _standards = new();

        [ObservableProperty]
        private ObservableCollection<string> _pressureRatings = new();

        [ObservableProperty]
        private ObservableCollection<string> _flangeTypes = new();

        [ObservableProperty]
        private ObservableCollection<string> _sealingFaceTypes = new();

        [ObservableProperty]
        private string? _selectedStandard;

        [ObservableProperty]
        private string? _selectedPressureRating;

        [ObservableProperty]
        private string? _selectedFlangeType;

        [ObservableProperty]
        private string? _selectedSealingFaceType;

        [ObservableProperty]
        private int? _selectedDiameter;

        [ObservableProperty]
        private ObservableCollection<int> _diameters = new();

        [ObservableProperty]
        private Flange? _selectedFlange;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private string _statusMessage = "请输入查询条件";

        public FlangeQueryViewModel(IFlangeService flangeService)
        {
            _flangeService = flangeService;
            InitializeData();
        }

        private async void InitializeData()
        {
            IsLoading = true;
            try
            {
                await LoadFilters();
                await LoadAllFlanges();
            }
            catch (Exception ex)
            {
                StatusMessage = $"加载失败: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadFilters()
        {
            var standardsTask = _flangeService.GetStandardsAsync();
            var pressuresTask = _flangeService.GetPressureRatingsAsync();
            var sealingFacesTask = _flangeService.GetSealingFaceTypesAsync();

            await Task.WhenAll(standardsTask, pressuresTask, sealingFacesTask);

            Standards.Clear();
            foreach (var standard in await standardsTask)
            {
                Standards.Add(standard);
            }

            PressureRatings.Clear();
            foreach (var pressure in await pressuresTask)
            {
                PressureRatings.Add(pressure);
            }

            // 常用法兰类型
            FlangeTypes.Clear();
            foreach (var type in new[] { "板式平焊", "带颈平焊", "带颈对焊", "整体法兰", "承插焊", "螺纹法兰" })
            {
                FlangeTypes.Add(type);
            }

            // 密封面型式
            SealingFaceTypes.Clear();
            foreach (var type in new[] { "RF", "FF", "FM", "M", "TG", "RJ", "LF" })
            {
                SealingFaceTypes.Add(type);
            }

            // 常用直径
            Diameters.Clear();
            foreach (var d in new[] { 15, 20, 25, 32, 40, 50, 65, 80, 100, 125, 150, 200, 250, 300, 350, 400, 450, 500, 600 })
            {
                Diameters.Add(d);
            }
        }

        /// <summary>
        /// 搜索命令
        /// </summary>
        [RelayCommand]
        private async Task SearchAsync()
        {
            IsLoading = true;
            StatusMessage = "查询中...";

            try
            {
                var results = await _flangeService.SearchFlangesAsync(
                    SelectedStandard,
                    SelectedPressureRating,
                    SelectedDiameter,
                    SelectedFlangeType,
                    SelectedSealingFaceType);

                Flanges.Clear();
                foreach (var flange in results)
                {
                    Flanges.Add(flange);
                }

                StatusMessage = $"查询完成,共找到 {results.Count} 条记录";
            }
            catch (Exception ex)
            {
                StatusMessage = $"查询失败: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 重置命令
        /// </summary>
        [RelayCommand]
        private void Reset()
        {
            SelectedStandard = null;
            SelectedPressureRating = null;
            SelectedFlangeType = null;
            SelectedSealingFaceType = null;
            SelectedDiameter = null;
            Flanges.Clear();
            StatusMessage = "请输入查询条件";
        }

        private async Task LoadAllFlanges()
        {
            var allFlanges = await _flangeService.GetAllFlangesAsync();
            Flanges.Clear();
            foreach (var flange in allFlanges)
            {
                Flanges.Add(flange);
            }
        }

        /// <summary>
        /// 显示法兰详情窗口
        /// </summary>
        [RelayCommand]
        private void ShowFlangeDetail()
        {
            if (SelectedFlange == null)
                return;

            var detailWindow = new Views.FlangeDetailWindow();
            var viewModel = detailWindow.DataContext as ViewModels.FlangeDetailViewModel;
            if (viewModel != null)
            {
                viewModel.Flange = SelectedFlange;
            }
            detailWindow.Owner = Application.Current.MainWindow;
            detailWindow.ShowDialog();
        }
    }
}
