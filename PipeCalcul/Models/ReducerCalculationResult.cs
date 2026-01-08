namespace PipeCalcul.Models
{
    /// <summary>
    /// 大小头计算结果
    /// </summary>
    public class ReducerCalculationResult
    {
        /// <summary>
        /// 锥度角 (度)
        /// </summary>
        public double ConeAngle { get; set; }

        /// <summary>
        /// 展开角 (度)
        /// </summary>
        public double DevelopmentAngle { get; set; }

        /// <summary>
        /// 斜边长度 (mm)
        /// </summary>
        public double SlantLength { get; set; }

        /// <summary>
        /// 展开扇形半径 (mm)
        /// </summary>
        public double DevelopmentRadius { get; set; }

        /// <summary>
        /// 展开扇形弧长 (mm)
        /// </summary>
        public double DevelopmentArcLength { get; set; }

        /// <summary>
        /// 重量 (kg)
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// 体积 (mm³)
        /// </summary>
        public double Volume { get; set; }

        /// <summary>
        /// 计算公式说明
        /// </summary>
        public string Formula { get; set; } = string.Empty;
    }
}
