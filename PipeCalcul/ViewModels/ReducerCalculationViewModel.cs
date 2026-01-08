using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PipeCalcul.Models;
using PipeCalcul.Services;

namespace PipeCalcul.ViewModels
{
    /// <summary>
    /// 大小头计算ViewModel
    /// </summary>
    public partial class ReducerCalculationViewModel : ObservableObject
    {
        private readonly IPipeCalculationService _calculationService;

        [ObservableProperty]
        private ReducerCalculationInput _reducerInput = new();

        [ObservableProperty]
        private ReducerCalculationResult? _reducerResult;

        [ObservableProperty]
        private bool _isCalculating;

        [ObservableProperty]
        private string _statusMessage = "请输入计算参数";

        public ReducerCalculationViewModel(IPipeCalculationService calculationService)
        {
            _calculationService = calculationService;
            InitializeDefaults();
        }

        private void InitializeDefaults()
        {
            ReducerInput = new ReducerCalculationInput
            {
                LargeDiameter = 150,
                SmallDiameter = 100,
                LargeWallThickness = 6.0,
                SmallWallThickness = 5.0,
                Length = 150,
                ReducerType = "同心大小头"
            };
        }

        /// <summary>
        /// 计算大小头命令
        /// </summary>
        [RelayCommand]
        private void CalculateReducer()
        {
            if (!ValidateReducerInput())
            {
                return;
            }

            IsCalculating = true;
            StatusMessage = "计算中...";

            try
            {
                ReducerResult = _calculationService.CalculateReducer(ReducerInput);
                StatusMessage = "计算完成";
            }
            catch (Exception ex)
            {
                StatusMessage = $"计算失败: {ex.Message}";
            }
            finally
            {
                IsCalculating = false;
            }
        }

        /// <summary>
        /// 清除结果命令
        /// </summary>
        [RelayCommand]
        private void ClearResults()
        {
            ReducerResult = null;
            StatusMessage = "请输入计算参数";
        }

        private bool ValidateReducerInput()
        {
            if (ReducerInput.LargeDiameter <= 0)
            {
                StatusMessage = "大端公称直径必须大于0";
                return false;
            }

            if (ReducerInput.SmallDiameter <= 0)
            {
                StatusMessage = "小端公称直径必须大于0";
                return false;
            }

            if (ReducerInput.LargeDiameter <= ReducerInput.SmallDiameter)
            {
                StatusMessage = "大端直径必须大于小端直径";
                return false;
            }

            if (ReducerInput.LargeWallThickness <= 0)
            {
                StatusMessage = "大端壁厚必须大于0";
                return false;
            }

            if (ReducerInput.SmallWallThickness <= 0)
            {
                StatusMessage = "小端壁厚必须大于0";
                return false;
            }

            if (ReducerInput.Length <= 0)
            {
                StatusMessage = "长度必须大于0";
                return false;
            }

            return true;
        }
    }
}
