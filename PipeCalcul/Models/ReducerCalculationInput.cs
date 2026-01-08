namespace PipeCalcul.Models
{
    /// <summary>
    /// 大小头计算输入参数
    /// </summary>
    public class ReducerCalculationInput
    {
        /// <summary>
        /// 大端公称直径 (mm)
        /// </summary>
        public int LargeDiameter { get; set; }

        /// <summary>
        /// 小端公称直径 (mm)
        /// </summary>
        public int SmallDiameter { get; set; }

        /// <summary>
        /// 大端壁厚 (mm)
        /// </summary>
        public double LargeWallThickness { get; set; }

        /// <summary>
        /// 小端壁厚 (mm)
        /// </summary>
        public double SmallWallThickness { get; set; }

        /// <summary>
        /// 长度 (mm)
        /// </summary>
        public int Length { get; set; }

        /// <summary>
        /// 大小头类型 (同心/偏心)
        /// </summary>
        public string ReducerType { get; set; } = "同心大小头";

        /// <summary>
        /// 计算选项
        /// </summary>
        public bool CalculateConeAngle { get; set; } = true;

        /// <summary>
        /// 计算选项
        /// </summary>
        public bool CalculateDevelopment { get; set; } = true;
    }
}
