namespace PipeCalcul.Models
{
    /// <summary>
    /// 弯头计算结果
    /// </summary>
    public class ElbowCalculationResult
    {
        /// <summary>
        /// 弯曲半径 (mm)
        /// </summary>
        public double BendRadius { get; set; }

        /// <summary>
        /// 展开长度 (mm)
        /// </summary>
        public double UnfoldingLength { get; set; }

        /// <summary>
        /// 中性层展开长度 (mm)
        /// </summary>
        public double NeutralLayerLength { get; set; }

        /// <summary>
        /// 外弧长度 (mm)
        /// </summary>
        public double OuterArcLength { get; set; }

        /// <summary>
        /// 内弧长度 (mm)
        /// </summary>
        public double InnerArcLength { get; set; }

        /// <summary>
        /// 直边长度 (mm)
        /// </summary>
        public double StraightLength { get; set; }

        /// <summary>
        /// 总长度 (mm)
        /// </summary>
        public double TotalLength { get; set; }

        /// <summary>
        /// 重量 (kg)
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// 下料尺寸 (mm)
        /// </summary>
        public double CuttingSize { get; set; }

        /// <summary>
        /// 计算公式说明
        /// </summary>
        public string Formula { get; set; } = string.Empty;
    }
}
