namespace PipeCalcul.Models
{
    /// <summary>
    /// 弯头计算输入参数
    /// </summary>
    public class ElbowCalculationInput
    {
        /// <summary>
        /// 公称直径 (mm)
        /// </summary>
        public int NominalDiameter { get; set; }

        /// <summary>
        /// 壁厚 (mm)
        /// </summary>
        public double WallThickness { get; set; }

        /// <summary>
        /// 弯曲角度 (度)
        /// </summary>
        public double BendAngle { get; set; }

        /// <summary>
        /// 弯曲半径倍数 (如: 1.5D, 3D)
        /// </summary>
        public double BendRadiusMultiple { get; set; } 

        /// <summary>
        /// 计算选项
        /// </summary>
        public bool CalculateUnfoldingLength { get; set; } = true;

        /// <summary>
        /// 计算选项
        /// </summary>
        public bool CalculateCuttingSize { get; set; } = true;
    }
}
