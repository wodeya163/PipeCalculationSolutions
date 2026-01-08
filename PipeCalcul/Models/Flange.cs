namespace PipeCalcul.Models
{
    /// <summary>
    /// 法兰数据模型
    /// </summary>
    public class Flange
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 标准号 (如: GB/T 9115)
        /// </summary>
        public string Standard { get; set; } = string.Empty;

        /// <summary>
        /// 公称压力 (如: PN1.6, PN2.5)
        /// </summary>
        public string PressureRating { get; set; } = string.Empty;

        /// <summary>
        /// 公称直径 (mm)
        /// </summary>
        public int NominalDiameter { get; set; }

        /// <summary>
        /// 法兰类型 (如: 板式平焊, 带颈平焊, 对焊)
        /// </summary>
        public string FlangeType { get; set; } = string.Empty;

        /// <summary>
        /// 密封面型式 (如: RF, FF, FM, M, TG, RJ, LF)
        /// RF-全平面, FF-平面, FM-凸面, M-凹面, TG-榫槽, RJ-环连接, LF-凸凹
        /// </summary>
        public string SealingFaceType { get; set; } = string.Empty;

        /// <summary>
        /// 法兰外径 (mm)
        /// </summary>
        public double OutsideDiameter { get; set; }

        /// <summary>
        /// 螺栓孔中心圆直径 (mm)
        /// </summary>
        public double BoltCircleDiameter { get; set; }

        /// <summary>
        /// 螺栓孔直径 (mm)
        /// </summary>
        public double BoltHoleDiameter { get; set; }

        /// <summary>
        /// 螺栓数量
        /// </summary>
        public int BoltCount { get; set; }

        /// <summary>
        /// 法兰厚度 (mm)
        /// </summary>
        public double FlangeThickness { get; set; }

        /// <summary>
        /// 法兰内径 - 系列A (mm)
        /// </summary>
        public double InsideDiameterSeriesA { get; set; }

        /// <summary>
        /// 法兰内径 - 系列B (mm)
        /// </summary>
        public double InsideDiameterSeriesB { get; set; }

        /// <summary>
        /// 法兰高度 (mm)
        /// </summary>
        public double FlangeHeight { get; set; }

        /// <summary>
        /// 密封面直径 (mm)
        /// </summary>
        public double SealingFaceDiameter { get; set; }

        /// <summary>
        /// 密封面高度/凸台高度 (mm)
        /// </summary>
        public double SealingFaceHeight { get; set; }

        /// <summary>
        /// 颈部外径 (mm) - 仅适用于带颈法兰
        /// </summary>
        public double? NeckOutsideDiameter { get; set; }

        /// <summary>
        /// 颈部高度 (mm) - 仅适用于带颈法兰
        /// </summary>
        public double? NeckHeight { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? Remark { get; set; }
    }
}
