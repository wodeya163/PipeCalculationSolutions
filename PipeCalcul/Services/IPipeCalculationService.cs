using PipeCalcul.Models;

namespace PipeCalcul.Services
{
    /// <summary>
    /// 管件计算服务接口
    /// </summary>
    public interface IPipeCalculationService
    {
        /// <summary>
        /// 计算弯头展开长度
        /// </summary>
        ElbowCalculationResult CalculateElbow(ElbowCalculationInput input);

        /// <summary>
        /// 计算三通
        /// </summary>
        TeeCalculationResult CalculateTee(TeeCalculationInput input);

        /// <summary>
        /// 计算大小头
        /// </summary>
        ReducerCalculationResult CalculateReducer(ReducerCalculationInput input);

        /// <summary>
        /// 计算管段长度
        /// </summary>
        CalculationResult CalculatePipeLength(int nominalDiameter, double wallThickness, int count);

        /// <summary>
        /// 单位换算
        /// </summary>
        double ConvertLength(double value, string fromUnit, string toUnit);

        /// <summary>
        /// 单位换算
        /// </summary>
        double ConvertPressure(double value, string fromUnit, string toUnit);
    }
}
