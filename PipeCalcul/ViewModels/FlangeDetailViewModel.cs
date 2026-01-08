using CommunityToolkit.Mvvm.ComponentModel;
using PipeCalcul.Models;

namespace PipeCalcul.ViewModels
{
    /// <summary>
    /// 法兰详情ViewModel
    /// </summary>
    public partial class FlangeDetailViewModel : ObservableObject
    {
        [ObservableProperty]
        private Flange? _flange;

        [ObservableProperty]
        private string _weight = string.Empty;

        [ObservableProperty]
        private string _surfaceArea = string.Empty;

        public FlangeDetailViewModel()
        {
        }

        partial void OnFlangeChanged(Flange? value)
        {
            if (value == null)
            {
                Weight = string.Empty;
                SurfaceArea = string.Empty;
                return;
            }

            // 计算法兰重量 (简化公式)
            CalculateWeight(value);

            // 计算表面积 (简化公式)
            CalculateSurfaceArea(value);
        }

        private void CalculateWeight(Flange flange)
        {
            // 简化的重量计算公式
            // 实际应根据具体法兰类型和标准使用精确公式
            try
            {
                // 数据单位是mm，需要转换为cm进行计算
                double outerDiameterCm = flange.OutsideDiameter / 10.0;
                double innerDiameterCm = flange.InsideDiameterSeriesA / 10.0; // 使用系列A内径
                double thicknessCm = flange.FlangeThickness / 10.0;

                double outerArea = Math.PI * Math.Pow(outerDiameterCm / 2, 2);
                double innerArea = Math.PI * Math.Pow(innerDiameterCm / 2, 2);
                double volume = (outerArea - innerArea) * thicknessCm;

                // 钢材密度约 7.85 g/cm³
                double weightGram = volume * 7.85;
                Weight = $"{weightGram / 1000:F3} kg";
            }
            catch
            {
                Weight = "计算失败";
            }
        }

        private void CalculateSurfaceArea(Flange flange)
        {
            try
            {
                // 数据单位是mm，需要转换为cm和m进行计算
                double outerDiameterCm = flange.OutsideDiameter / 10.0;
                double innerDiameterCm = flange.InsideDiameterSeriesA / 10.0; // 使用系列A内径
                double thicknessCm = flange.FlangeThickness / 10.0;

                // 外圆柱面积 (cm²)
                double outerCylArea = 2 * Math.PI * (outerDiameterCm / 2) * thicknessCm;
                // 内圆柱面积 (cm²)
                double innerCylArea = 2 * Math.PI * (innerDiameterCm / 2) * thicknessCm;
                // 端面环形面积 (cm²)
                double ringArea = Math.PI * (Math.Pow(outerDiameterCm / 2, 2) - Math.Pow(innerDiameterCm / 2, 2));

                double totalAreaCm2 = outerCylArea + innerCylArea + 2 * ringArea;
                // 转换为m² (1 m² = 10000 cm²)
                SurfaceArea = $"{totalAreaCm2 / 10000:F4} m²";
            }
            catch
            {
                SurfaceArea = "计算失败";
            }
        }
    }
}
