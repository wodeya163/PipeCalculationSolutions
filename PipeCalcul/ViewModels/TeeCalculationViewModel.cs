using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PipeCalcul.Models;
using PipeCalcul.Services;
using System.Collections.ObjectModel;

namespace PipeCalcul.ViewModels
{
    /// <summary>
    /// 三通计算ViewModel
    /// </summary>
    public partial class TeeCalculationViewModel : ObservableObject
    {
        private readonly IPipeCalculationService _calculationService;

        // 三通计算参数
        [ObservableProperty]
        private int _mainPipeDiameter = 100;

        [ObservableProperty]
        private double _mainPipeWallThickness = 6.0;

        [ObservableProperty]
        private int _branchPipeDiameter = 80;

        [ObservableProperty]
        private double _branchPipeWallThickness = 5.0;

        [ObservableProperty]
        private string _standard = "GB/T 12459";

        [ObservableProperty]
        private TeeCalculationResult? _teeResult;

        [ObservableProperty]
        private bool _isCalculating;

        [ObservableProperty]
        private string _statusMessage = "请输入计算参数";

        [ObservableProperty]
        private ObservableCollection<CalculationResult> _calculationHistory = new();

        public TeeCalculationViewModel(IPipeCalculationService calculationService)
        {
            _calculationService = calculationService;
        }

        /// <summary>
        /// 计算三通命令
        /// </summary>
        [RelayCommand]
        private void CalculateTee()
        {
            if (!ValidateTeeInput())
            {
                return;
            }

            IsCalculating = true;
            StatusMessage = "计算中...";

            try
            {
                var input = new TeeCalculationInput
                {
                    MainPipeDiameter = MainPipeDiameter,
                    MainPipeWallThickness = MainPipeWallThickness,
                    BranchPipeDiameter = BranchPipeDiameter,
                    BranchPipeWallThickness = BranchPipeWallThickness,
                    Standard = Standard
                };

                TeeResult = _calculationService.CalculateTee(input);

                // 添加到历史记录
                var historyItem = new CalculationResult
                {
                    CalculationType = "三通计算",
                    InputParameters = $"主管DN{MainPipeDiameter}×{MainPipeWallThickness}mm, 支管DN{BranchPipeDiameter}, 标准:{Standard}",
                    ResultDescription = TeeResult.ResultDescription,
                    CalculationSteps = TeeResult.CalculationSteps,
                    CalculationDate = DateTime.Now,
                    IsSuccess = true
                };
                CalculationHistory.Insert(0, historyItem);

                StatusMessage = "计算完成";
            }
            catch (Exception ex)
            {
                StatusMessage = $"计算失败: {ex.Message}";
                var errorItem = new CalculationResult
                {
                    CalculationType = "三通计算",
                    InputParameters = $"DN{MainPipeDiameter}",
                    ErrorMessage = ex.Message,
                    IsSuccess = false,
                    CalculationDate = DateTime.Now
                };
                CalculationHistory.Insert(0, errorItem);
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
            TeeResult = null;
            StatusMessage = "请输入计算参数";
        }

        /// <summary>
        /// 清除历史命令
        /// </summary>
        [RelayCommand]
        private void ClearHistory()
        {
            CalculationHistory.Clear();
        }

        private bool ValidateTeeInput()
        {
            if (MainPipeDiameter <= 0)
            {
                StatusMessage = "主管直径必须大于0";
                return false;
            }

            if (MainPipeWallThickness <= 0)
            {
                StatusMessage = "主管壁厚必须大于0";
                return false;
            }

            if (BranchPipeDiameter <= 0)
            {
                StatusMessage = "支管直径必须大于0";
                return false;
            }

            if (BranchPipeDiameter > MainPipeDiameter)
            {
                StatusMessage = "支管直径不能大于主管直径";
                return false;
            }

            if (BranchPipeWallThickness <= 0)
            {
                StatusMessage = "支管壁厚必须大于0";
                return false;
            }

            return true;
        }
    }
}
