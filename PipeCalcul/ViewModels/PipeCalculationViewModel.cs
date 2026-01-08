using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PipeCalcul.Models;
using PipeCalcul.Services;
using System.Collections.ObjectModel;

namespace PipeCalcul.ViewModels
{
    /// <summary>
    /// 管件计算ViewModel
    /// </summary>
    public partial class PipeCalculationViewModel : ObservableObject
    {
        private readonly IPipeCalculationService _calculationService;

        // 弯头计算参数
        [ObservableProperty]
        private ElbowCalculationInput _elbowInput = new();

        [ObservableProperty]
        private ElbowCalculationResult? _elbowResult;

        [ObservableProperty]
        private bool _isCalculating;

        [ObservableProperty]
        private string _statusMessage = "请输入计算参数";

        [ObservableProperty]
        private ObservableCollection<CalculationResult> _calculationHistory = new();

        public PipeCalculationViewModel(IPipeCalculationService calculationService)
        {
            _calculationService = calculationService;
            InitializeDefaults();
        }

        private void InitializeDefaults()
        {
            ElbowInput = new ElbowCalculationInput
            {
                NominalDiameter = 100,
                WallThickness = 6.0,
                BendAngle = 90,
                BendRadiusMultiple = 1.5
            };
        }

        /// <summary>
        /// 计算弯头命令
        /// </summary>
        [RelayCommand]
        private void CalculateElbow()
        {
            if (!ValidateElbowInput())
            {
                return;
            }

            IsCalculating = true;
            StatusMessage = "计算中...";

            try
            {
                ElbowResult = _calculationService.CalculateElbow(ElbowInput);

                // 添加到历史记录
                var historyItem = new CalculationResult
                {
                    CalculationType = "弯头计算",
                    InputParameters = $"DN{ElbowInput.NominalDiameter} × {ElbowInput.WallThickness}mm, {ElbowInput.BendAngle}°, R={ElbowInput.BendRadiusMultiple}D",
                    ResultDescription = $"展开长度: {ElbowResult.UnfoldingLength:F2}mm, 重量: {ElbowResult.Weight:F3}kg",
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
                    CalculationType = "弯头计算",
                    InputParameters = $"DN{ElbowInput.NominalDiameter}",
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
            ElbowResult = null;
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

        private bool ValidateElbowInput()
        {
            if (ElbowInput.NominalDiameter <= 0)
            {
                StatusMessage = "公称直径必须大于0";
                return false;
            }

            if (ElbowInput.WallThickness <= 0)
            {
                StatusMessage = "壁厚必须大于0";
                return false;
            }

            if (ElbowInput.BendAngle <= 0 || ElbowInput.BendAngle > 360)
            {
                StatusMessage = "弯曲角度必须在0-360度之间";
                return false;
            }

            if (ElbowInput.BendRadiusMultiple <= 0)
            {
                StatusMessage = "弯曲半径倍数必须大于0";
                return false;
            }

            return true;
        }
    }
}
