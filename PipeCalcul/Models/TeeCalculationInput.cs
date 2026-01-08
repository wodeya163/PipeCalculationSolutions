namespace PipeCalcul.Models
{
    /// <summary>
    /// 三通计算输入参数
    /// </summary>
    public class TeeCalculationInput
    {
        /// <summary>
        /// 主管公称直径 (mm)
        /// </summary>
        public int MainPipeDiameter { get; set; }

        /// <summary>
        /// 主管壁厚 (mm)
        /// </summary>
        public double MainPipeWallThickness { get; set; }

        /// <summary>
        /// 支管公称直径 (mm)
        /// </summary>
        public int BranchPipeDiameter { get; set; }

        /// <summary>
        /// 支管壁厚 (mm)
        /// </summary>
        public double BranchPipeWallThickness { get; set; }

        /// <summary>
        /// 标准号
        /// </summary>
        public string Standard { get; set; } = "GB/T 12459";

        /// <summary>
        /// 材质密度 (kg/cm³, 默认钢材)
        /// </summary>
        public double MaterialDensity { get; set; } = 7.85;
    }
}
