namespace PipeCalcul.Models
{
    /// <summary>
    /// 三通计算结果
    /// </summary>
    public class TeeCalculationResult
    {
        /// <summary>
        /// 主管截面面积 (mm²)
        /// </summary>
        public double MainPipeCrossSectionArea { get; set; }

        /// <summary>
        /// 支管截面面积 (mm²)
        /// </summary>
        public double BranchPipeCrossSectionArea { get; set; }

        /// <summary>
        /// 补强面积 (mm²)
        /// </summary>
        public double ReinforcementArea { get; set; }

        /// <summary>
        /// 开孔直径 (mm)
        /// </summary>
        public double HoleDiameter { get; set; }

        /// <summary>
        /// 补强环外径 (mm)
        /// </summary>
        public double ReinforcementRingOuterDiameter { get; set; }

        /// <summary>
        /// 三通重量 (kg)
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// 计算公式说明
        /// </summary>
        public string Formula { get; set; } = string.Empty;

        /// <summary>
        /// 详细计算步骤
        /// </summary>
        public string CalculationSteps { get; set; } = string.Empty;

        /// <summary>
        /// 结果描述
        /// </summary>
        public string ResultDescription => $"主管截面: {MainPipeCrossSectionArea:F2}mm², " +
                                          $"支管截面: {BranchPipeCrossSectionArea:F2}mm², " +
                                          $"补强面积: {ReinforcementArea:F2}mm², " +
                                          $"重量: {Weight:F3}kg";
    }
}
