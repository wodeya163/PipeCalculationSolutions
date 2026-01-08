namespace PipeCalcul.Models
{
    /// <summary>
    /// 管件数据模型
    /// </summary>
    public class PipeFitting
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 管件类型 (如: 弯头, 三通, 大小头, 异径管)
        /// </summary>
        public string FittingType { get; set; } = string.Empty;

        /// <summary>
        /// 标准号
        /// </summary>
        public string Standard { get; set; } = string.Empty;

        /// <summary>
        /// 公称直径 (mm)
        /// </summary>
        public int NominalDiameter { get; set; }

        /// <summary>
        /// 公称压力
        /// </summary>
        public string PressureRating { get; set; } = string.Empty;

        /// <summary>
        /// 壁厚 (mm)
        /// </summary>
        public double WallThickness { get; set; }

        /// <summary>
        /// 弯曲半径 (mm, 仅弯头)
        /// </summary>
        public double BendRadius { get; set; }

        /// <summary>
        /// 弯曲角度 (度, 仅弯头)
        /// </summary>
        public double BendAngle { get; set; }

        /// <summary>
        /// 端部类型 (如: 平焊, 对焊, 承插焊)
        /// </summary>
        public string EndType { get; set; } = string.Empty;

        /// <summary>
        /// 材质
        /// </summary>
        public string Material { get; set; } = string.Empty;

        /// <summary>
        /// 备注
        /// </summary>
        public string? Remark { get; set; }
    }
}
