namespace PipeCalcul.Models
{
    /// <summary>
    /// 计算结果模型
    /// </summary>
    public class CalculationResult
    {
        /// <summary>
        /// 计算类型 (如: 弯头展开, 三通计算, 大小头计算)
        /// </summary>
        public string CalculationType { get; set; } = string.Empty;

        /// <summary>
        /// 输入参数描述
        /// </summary>
        public string InputParameters { get; set; } = string.Empty;

        /// <summary>
        /// 计算结果描述
        /// </summary>
        public string ResultDescription { get; set; } = string.Empty;

        /// <summary>
        /// 计算日期
        /// </summary>
        public DateTime CalculationDate { get; set; } = DateTime.Now;

        /// <summary>
        /// 详细计算步骤
        /// </summary>
        public string CalculationSteps { get; set; } = string.Empty;

        /// <summary>
        /// 是否计算成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 错误信息 (如果失败)
        /// </summary>
        public string? ErrorMessage { get; set; }
    }
}
