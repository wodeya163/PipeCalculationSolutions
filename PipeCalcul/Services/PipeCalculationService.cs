using PipeCalcul.Models;

namespace PipeCalcul.Services
{
    /// <summary>
    /// 管件计算服务实现
    /// </summary>
    public class PipeCalculationService : IPipeCalculationService
    {
        public ElbowCalculationResult CalculateElbow(ElbowCalculationInput input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            // 计算弯曲半径
            double bendRadius = input.NominalDiameter * input.BendRadiusMultiple;

            // 将角度转换为弧度
            double angleRadians = input.BendAngle * Math.PI / 180;

            // 中性层半径 (简化为弯曲半径)
            double neutralLayerRadius = bendRadius;

            // 展开长度计算
            double unfoldingLength = neutralLayerRadius * angleRadians;

            // 外弧长度
            double outerRadius = bendRadius + input.NominalDiameter / 2;
            double outerArcLength = outerRadius * angleRadians;

            // 内弧长度
            double innerRadius = bendRadius - input.NominalDiameter / 2;
            double innerArcLength = Math.Max(0, innerRadius * angleRadians);

            // 直边长度 (根据需要添加)
            double straightLength = 0;

            // 总长度
            double totalLength = unfoldingLength + straightLength;

            // 重量计算
            double weight = CalculateElbowWeight(input, bendRadius, angleRadians);

            // 下料尺寸 (根据角度和弯曲半径计算)
            double cuttingSize = CalculateCuttingSize(input, bendRadius);

            // 公式说明
            string formula = $"弯曲半径 R = DN × {input.BendRadiusMultiple} = {bendRadius:F2} mm\n" +
                           $"展开长度 L = R × π × (角度/180°) = {unfoldingLength:F2} mm\n" +
                           $"重量 = {weight:F3} kg";

            return new ElbowCalculationResult
            {
                BendRadius = bendRadius,
                UnfoldingLength = unfoldingLength,
                NeutralLayerLength = unfoldingLength,
                OuterArcLength = outerArcLength,
                InnerArcLength = innerArcLength,
                StraightLength = straightLength,
                TotalLength = totalLength,
                Weight = weight,
                CuttingSize = cuttingSize,
                Formula = formula
            };
        }

        public TeeCalculationResult CalculateTee(TeeCalculationInput input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            // 计算主管截面面积
            double mainPipeInnerDiameter = input.MainPipeDiameter - 2 * input.MainPipeWallThickness;
            double mainPipeArea = Math.PI * Math.Pow(mainPipeInnerDiameter / 2, 2);

            // 计算支管截面面积
            double branchPipeInnerDiameter = input.BranchPipeDiameter - 2 * input.BranchPipeWallThickness;
            double branchPipeArea = Math.PI * Math.Pow(branchPipeInnerDiameter / 2, 2);

            // 计算开孔直径和面积
            double openingDiameter = branchPipeInnerDiameter;
            double openingArea = Math.PI * Math.Pow(openingDiameter / 2, 2);

            // 计算补强面积 (按GB 50316标准)
            double requiredReinforcementArea = openingArea;
            double reinforcementArea = branchPipeArea;

            // 判断是否需要补强
            bool needsReinforcement = reinforcementArea < requiredReinforcementArea;

            // 计算重量 (简化公式)
            double weight = CalculateTeeWeight(input);

            // 公式说明
            string formula = $"主管内径 = {input.MainPipeDiameter} - 2×{input.MainPipeWallThickness} = {mainPipeInnerDiameter:F2}mm\n" +
                           $"主管截面面积 = π × ({mainPipeInnerDiameter}/2)² = {mainPipeArea:F2}mm²\n" +
                           $"支管内径 = {input.BranchPipeDiameter} - 2×{input.BranchPipeWallThickness} = {branchPipeInnerDiameter:F2}mm\n" +
                           $"支管截面面积 = π × ({branchPipeInnerDiameter}/2)² = {branchPipeArea:F2}mm²\n" +
                           $"开孔面积 = π × ({openingDiameter}/2)² = {openingArea:F2}mm²\n" +
                           $"需要补强面积 = {requiredReinforcementArea:F2}mm²";

            return new TeeCalculationResult
            {
                MainPipeCrossSectionArea = mainPipeArea,
                BranchPipeCrossSectionArea = branchPipeArea,
                HoleDiameter = openingDiameter,
                ReinforcementArea = reinforcementArea,
                Weight = weight,
                CalculationSteps = formula,
                Formula = formula
            };
        }

        public ReducerCalculationResult CalculateReducer(ReducerCalculationInput input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            // 计算半径差
            double radiusDiff = Math.Abs(input.LargeDiameter - input.SmallDiameter) / 2.0;

            // 计算锥度角 (半角)
            double coneAngle = Math.Atan(radiusDiff / input.Length) * 180 / Math.PI;

            // 计算斜边长度
            double slantLength = Math.Sqrt(Math.Pow(radiusDiff, 2) + Math.Pow(input.Length, 2));

            // 计算展开参数 (简化公式)
            double largeRadius = input.LargeDiameter / 2.0;
            double smallRadius = input.SmallDiameter / 2.0;
            double developmentRadius = largeRadius * slantLength / radiusDiff;

            // 计算展开角
            double developmentAngle = (largeRadius - smallRadius) / developmentRadius * 180 / Math.PI;

            // 计算展开弧长
            double developmentArcLength = 2 * Math.PI * developmentRadius * developmentAngle / 360;

            // 计算体积 (圆台体积公式)
            double volume = Math.PI * input.Length * (Math.Pow(largeRadius, 2) + Math.Pow(smallRadius, 2) + largeRadius * smallRadius);

            // 计算重量 (简化公式，考虑平均壁厚)
            double avgWallThickness = (input.LargeWallThickness + input.SmallWallThickness) / 2.0;
            double largeInnerR = largeRadius - input.LargeWallThickness;
            double smallInnerR = smallRadius - input.SmallWallThickness;
            double wallVolume = Math.PI * input.Length * (
                Math.Pow(largeRadius, 2) - Math.Pow(largeInnerR, 2) +
                Math.Pow(smallRadius, 2) - Math.Pow(smallInnerR, 2) +
                largeRadius * smallRadius - largeInnerR * smallInnerR);
            double weight = wallVolume * 7.85 / 1000000; // kg

            // 公式说明
            string formula = $"半径差 = ({input.LargeDiameter} - {input.SmallDiameter})/2 = {radiusDiff:F2}mm\n" +
                           $"锥度角 = atan({radiusDiff:F2}/{input.Length}) × 180/π = {coneAngle:F2}°\n" +
                           $"斜边长度 = √({radiusDiff:F2}² + {input.Length}²) = {slantLength:F2}mm\n" +
                           $"体积 = π × {input.Length} × ({largeRadius:F2}² + {smallRadius:F2}² + {largeRadius:F2}×{smallRadius:F2}) = {volume:F2}mm³\n" +
                           $"重量 = {wallVolume:F2} × 7.85 / 1000000 = {weight:F3}kg";

            return new ReducerCalculationResult
            {
                ConeAngle = coneAngle,
                DevelopmentAngle = developmentAngle,
                SlantLength = slantLength,
                DevelopmentRadius = developmentRadius,
                DevelopmentArcLength = developmentArcLength,
                Volume = volume,
                Weight = weight,
                Formula = formula
            };
        }

        public CalculationResult CalculatePipeLength(int nominalDiameter, double wallThickness, int count)
        {
            var result = new CalculationResult
            {
                CalculationType = "管段长度计算",
                InputParameters = $"DN{nominalDiameter}×{wallThickness}mm, 数量:{count}",
                CalculationDate = DateTime.Now,
                IsSuccess = true
            };

            // 单管重量
            double innerDiameter = nominalDiameter - 2 * wallThickness;
            double volume = Math.PI * (Math.Pow(nominalDiameter / 2, 2) - Math.Pow(innerDiameter / 2, 2)) * 1000; // 每米体积
            double weightPerMeter = volume * 7.85 / 1000000; // kg/m

            result.ResultDescription = $"单管重量: {weightPerMeter:F3}kg/m, {count}根总重量: {weightPerMeter * count:F3}kg";
            result.CalculationSteps = $"1. 内径 = {nominalDiameter} - 2×{wallThickness} = {innerDiameter:F2}mm\n" +
                                     $"2. 每米体积 = π × ({nominalDiameter/2:F2}² - {innerDiameter/2:F2}²) × 1000 = {volume:F2}mm³\n" +
                                     $"3. 每米重量 = {volume:F2} × 7.85 / 1000000 = {weightPerMeter:F3}kg";

            return result;
        }

        public double ConvertLength(double value, string fromUnit, string toUnit)
        {
            // 统一转换为mm
            double valueInMm = fromUnit.ToLower() switch
            {
                "mm" => value,
                "cm" => value * 10,
                "m" => value * 1000,
                "inch" => value * 25.4,
                _ => value
            };

            // 从mm转换为目标单位
            return toUnit.ToLower() switch
            {
                "mm" => valueInMm,
                "cm" => valueInMm / 10,
                "m" => valueInMm / 1000,
                "inch" => valueInMm / 25.4,
                _ => valueInMm
            };
        }

        public double ConvertPressure(double value, string fromUnit, string toUnit)
        {
            // 统一转换为MPa
            double valueInMpa = fromUnit.ToUpper() switch
            {
                "MPA" => value,
                "PA" => value / 1000000,
                "KPA" => value / 1000,
                "BAR" => value * 0.1,
                "PSI" => value * 0.00689476,
                _ => value
            };

            // 从MPa转换为目标单位
            return toUnit.ToUpper() switch
            {
                "MPA" => valueInMpa,
                "PA" => valueInMpa * 1000000,
                "KPA" => valueInMpa * 1000,
                "BAR" => valueInMpa * 10,
                "PSI" => valueInMpa / 0.00689476,
                _ => valueInMpa
            };
        }

        private double CalculateElbowWeight(ElbowCalculationInput input, double bendRadius, double angleRadians)
        {
            // 简化的弯头重量计算
            double outerDiameter = input.NominalDiameter + 2 * input.WallThickness;
            double innerDiameter = input.NominalDiameter;

            // 简化为环形截面乘以弧长
            double crossSectionArea = Math.PI * (Math.Pow(outerDiameter / 2, 2) - Math.Pow(innerDiameter / 2, 2));
            double arcLength = bendRadius * angleRadians;
            double volume = crossSectionArea * arcLength;

            // 钢材密度 7.85 g/cm³
            double weightGram = volume * 7.85 / 1000;

            return weightGram / 1000; // kg
        }

        private double CalculateCuttingSize(ElbowCalculationInput input, double bendRadius)
        {
            // 简化的下料尺寸计算
            // 实际应根据具体弯头类型和标准计算
            double arcLength = bendRadius * (input.BendAngle * Math.PI / 180);

            // 添加加工余量
            double allowance = 50; // mm

            return arcLength + allowance * 2;
        }

        private double CalculateTeeWeight(TeeCalculationInput input)
        {
            // 简化的三通重量计算
            // 主管部分
            double mainOuterDiameter = input.MainPipeDiameter + 2 * input.MainPipeWallThickness;
            double mainInnerDiameter = input.MainPipeDiameter;
            double mainLength = input.MainPipeDiameter * 1.5; // 假设主管长度
            double mainVolume = Math.PI * (Math.Pow(mainOuterDiameter / 2, 2) - Math.Pow(mainInnerDiameter / 2, 2)) * mainLength;

            // 支管部分
            double branchOuterDiameter = input.BranchPipeDiameter + 2 * input.BranchPipeWallThickness;
            double branchInnerDiameter = input.BranchPipeDiameter;
            double branchLength = input.BranchPipeDiameter * 0.8; // 假设支管长度
            double branchVolume = Math.PI * (Math.Pow(branchOuterDiameter / 2, 2) - Math.Pow(branchInnerDiameter / 2, 2)) * branchLength;

            // 总体积
            double totalVolume = mainVolume + branchVolume;

            // 钢材密度 7.85 g/cm³
            double weightGram = totalVolume * 7.85 / 1000;

            return weightGram / 1000; // kg
        }
    }
}
