using PipeCalcul.Models;
using PipeCalcul.Services;

namespace PipeCalcul.Data
{
    /// <summary>
    /// 法兰数据初始化服务
    /// </summary>
    public static class FlangeDataInitializer
    {
        /// <summary>
        /// 初始化 GB/T 9124.1-2019 法兰数据
        /// </summary>
        public static async Task InitializeGB_T_9124_1_2019_DataAsync(IFlangeService flangeService)
        {
            var flanges = new List<Flange>();

            // 板式平焊法兰 (PL) - PN10
            flanges.AddRange(GetPlateFlangesPN10());

            // 板式平焊法兰 (PL) - PN16
            flanges.AddRange(GetPlateFlangesPN16());

            // 板式平焊法兰 (PL) - PN25
            flanges.AddRange(GetPlateFlangesPN25());

            // 板式平焊法兰 (PL) - PN40
            flanges.AddRange(GetPlateFlangesPN40());

            // 带颈平焊法兰 (SO) - PN10
            flanges.AddRange(GetSocketWeldFlangesPN10());

            // 带颈平焊法兰 (SO) - PN16
            flanges.AddRange(GetSocketWeldFlangesPN16());

            // 带颈平焊法兰 (SO) - PN25
            flanges.AddRange(GetSocketWeldFlangesPN25());

            // 带颈对焊法兰 (WN) - PN10
            flanges.AddRange(GetWeldNeckFlangesPN10());

            // 带颈对焊法兰 (WN) - PN16
            flanges.AddRange(GetWeldNeckFlangesPN16());

            // 带颈对焊法兰 (WN) - PN25
            flanges.AddRange(GetWeldNeckFlangesPN25());

            // 批量导入数据库
            if (flanges.Count > 0)
            {
                await flangeService.ImportFlangesAsync(flanges);
            }
        }

        #region 板式平焊法兰 PN10

        private static List<Flange> GetPlateFlangesPN10()
        {
            return new List<Flange>
            {
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 10, FlangeType = "板式平焊", OutsideDiameter = 90, BoltCircleDiameter = 60, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 18, InsideDiameterSeriesB = 18, SealingFaceDiameter = 40, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 15, FlangeType = "板式平焊", OutsideDiameter = 95, BoltCircleDiameter = 65, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 22, InsideDiameterSeriesB = 22, SealingFaceDiameter = 45, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 20, FlangeType = "板式平焊", OutsideDiameter = 105, BoltCircleDiameter = 75, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 27, InsideDiameterSeriesB = 27, SealingFaceDiameter = 58, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 25, FlangeType = "板式平焊", OutsideDiameter = 115, BoltCircleDiameter = 85, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 34, InsideDiameterSeriesB = 34, SealingFaceDiameter = 68, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 32, FlangeType = "板式平焊", OutsideDiameter = 140, BoltCircleDiameter = 100, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 43, InsideDiameterSeriesB = 43, SealingFaceDiameter = 78, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 40, FlangeType = "板式平焊", OutsideDiameter = 150, BoltCircleDiameter = 110, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 49, InsideDiameterSeriesB = 49, SealingFaceDiameter = 88, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 50, FlangeType = "板式平焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, SealingFaceDiameter = 102, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 65, FlangeType = "板式平焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, SealingFaceDiameter = 122, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 80, FlangeType = "板式平焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 20, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, SealingFaceDiameter = 138, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 100, FlangeType = "板式平焊", OutsideDiameter = 220, BoltCircleDiameter = 180, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, SealingFaceDiameter = 158, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 125, FlangeType = "板式平焊", OutsideDiameter = 250, BoltCircleDiameter = 210, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, SealingFaceDiameter = 188, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 150, FlangeType = "板式平焊", OutsideDiameter = 285, BoltCircleDiameter = 240, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, SealingFaceDiameter = 212, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 200, FlangeType = "板式平焊", OutsideDiameter = 340, BoltCircleDiameter = 295, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, SealingFaceDiameter = 268, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 250, FlangeType = "板式平焊", OutsideDiameter = 395, BoltCircleDiameter = 350, BoltHoleDiameter = 22, BoltCount = 12, FlangeThickness = 26, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, SealingFaceDiameter = 320, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 300, FlangeType = "板式平焊", OutsideDiameter = 445, BoltCircleDiameter = 400, BoltHoleDiameter = 22, BoltCount = 12, FlangeThickness = 26, InsideDiameterSeriesA = 330, InsideDiameterSeriesB = 330, SealingFaceDiameter = 370, SealingFaceHeight = 2 },
            };
        }

        #endregion

        #region 板式平焊法兰 PN16

        private static List<Flange> GetPlateFlangesPN16()
        {
            return new List<Flange>
            {
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 10, FlangeType = "板式平焊", OutsideDiameter = 90, BoltCircleDiameter = 60, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 18, InsideDiameterSeriesB = 18, SealingFaceDiameter = 40, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 15, FlangeType = "板式平焊", OutsideDiameter = 95, BoltCircleDiameter = 65, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 22, InsideDiameterSeriesB = 22, SealingFaceDiameter = 45, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 20, FlangeType = "板式平焊", OutsideDiameter = 105, BoltCircleDiameter = 75, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 27, InsideDiameterSeriesB = 27, SealingFaceDiameter = 58, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 25, FlangeType = "板式平焊", OutsideDiameter = 115, BoltCircleDiameter = 85, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 34, InsideDiameterSeriesB = 34, SealingFaceDiameter = 68, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 32, FlangeType = "板式平焊", OutsideDiameter = 140, BoltCircleDiameter = 100, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 43, InsideDiameterSeriesB = 43, SealingFaceDiameter = 78, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 40, FlangeType = "板式平焊", OutsideDiameter = 150, BoltCircleDiameter = 110, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 49, InsideDiameterSeriesB = 49, SealingFaceDiameter = 88, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 50, FlangeType = "板式平焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, SealingFaceDiameter = 102, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 65, FlangeType = "板式平焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 20, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, SealingFaceDiameter = 122, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 80, FlangeType = "板式平焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 20, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, SealingFaceDiameter = 138, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 100, FlangeType = "板式平焊", OutsideDiameter = 220, BoltCircleDiameter = 180, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, SealingFaceDiameter = 158, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 125, FlangeType = "板式平焊", OutsideDiameter = 250, BoltCircleDiameter = 210, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, SealingFaceDiameter = 188, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 150, FlangeType = "板式平焊", OutsideDiameter = 285, BoltCircleDiameter = 240, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, SealingFaceDiameter = 212, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 200, FlangeType = "板式平焊", OutsideDiameter = 340, BoltCircleDiameter = 295, BoltHoleDiameter = 22, BoltCount = 12, FlangeThickness = 30, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, SealingFaceDiameter = 268, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 250, FlangeType = "板式平焊", OutsideDiameter = 405, BoltCircleDiameter = 355, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 32, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, SealingFaceDiameter = 320, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 300, FlangeType = "板式平焊", OutsideDiameter = 460, BoltCircleDiameter = 410, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 32, InsideDiameterSeriesA = 330, InsideDiameterSeriesB = 330, SealingFaceDiameter = 378, SealingFaceHeight = 2 },
            };
        }

        #endregion

        #region 板式平焊法兰 PN25

        private static List<Flange> GetPlateFlangesPN25()
        {
            return new List<Flange>
            {
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 10, FlangeType = "板式平焊", OutsideDiameter = 90, BoltCircleDiameter = 60, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 18, InsideDiameterSeriesB = 18, SealingFaceDiameter = 40, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 15, FlangeType = "板式平焊", OutsideDiameter = 95, BoltCircleDiameter = 65, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 22, InsideDiameterSeriesB = 22, SealingFaceDiameter = 45, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 20, FlangeType = "板式平焊", OutsideDiameter = 105, BoltCircleDiameter = 75, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 27, InsideDiameterSeriesB = 27, SealingFaceDiameter = 58, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 25, FlangeType = "板式平焊", OutsideDiameter = 115, BoltCircleDiameter = 85, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 34, InsideDiameterSeriesB = 34, SealingFaceDiameter = 68, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 32, FlangeType = "板式平焊", OutsideDiameter = 140, BoltCircleDiameter = 100, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 43, InsideDiameterSeriesB = 43, SealingFaceDiameter = 78, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 40, FlangeType = "板式平焊", OutsideDiameter = 150, BoltCircleDiameter = 110, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 49, InsideDiameterSeriesB = 49, SealingFaceDiameter = 88, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 50, FlangeType = "板式平焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, SealingFaceDiameter = 102, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 65, FlangeType = "板式平焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, SealingFaceDiameter = 122, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 80, FlangeType = "板式平焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, SealingFaceDiameter = 138, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 100, FlangeType = "板式平焊", OutsideDiameter = 235, BoltCircleDiameter = 190, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, SealingFaceDiameter = 162, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 125, FlangeType = "板式平焊", OutsideDiameter = 270, BoltCircleDiameter = 220, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, SealingFaceDiameter = 188, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 150, FlangeType = "板式平焊", OutsideDiameter = 300, BoltCircleDiameter = 250, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 28, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, SealingFaceDiameter = 218, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 200, FlangeType = "板式平焊", OutsideDiameter = 360, BoltCircleDiameter = 310, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 30, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, SealingFaceDiameter = 278, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 250, FlangeType = "板式平焊", OutsideDiameter = 425, BoltCircleDiameter = 370, BoltHoleDiameter = 30, BoltCount = 12, FlangeThickness = 32, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, SealingFaceDiameter = 335, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 300, FlangeType = "板式平焊", OutsideDiameter = 485, BoltCircleDiameter = 430, BoltHoleDiameter = 30, BoltCount = 16, FlangeThickness = 34, InsideDiameterSeriesA = 330, InsideDiameterSeriesB = 330, SealingFaceDiameter = 390, SealingFaceHeight = 2 },
            };
        }

        #endregion

        #region 板式平焊法兰 PN40

        private static List<Flange> GetPlateFlangesPN40()
        {
            return new List<Flange>
            {
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 10, FlangeType = "板式平焊", OutsideDiameter = 90, BoltCircleDiameter = 60, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 18, InsideDiameterSeriesB = 18, SealingFaceDiameter = 40, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 15, FlangeType = "板式平焊", OutsideDiameter = 95, BoltCircleDiameter = 65, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 22, InsideDiameterSeriesB = 22, SealingFaceDiameter = 45, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 20, FlangeType = "板式平焊", OutsideDiameter = 105, BoltCircleDiameter = 75, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 27, InsideDiameterSeriesB = 27, SealingFaceDiameter = 58, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 25, FlangeType = "板式平焊", OutsideDiameter = 115, BoltCircleDiameter = 85, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 34, InsideDiameterSeriesB = 34, SealingFaceDiameter = 68, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 32, FlangeType = "板式平焊", OutsideDiameter = 140, BoltCircleDiameter = 100, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 43, InsideDiameterSeriesB = 43, SealingFaceDiameter = 78, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 40, FlangeType = "板式平焊", OutsideDiameter = 150, BoltCircleDiameter = 110, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 49, InsideDiameterSeriesB = 49, SealingFaceDiameter = 88, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 50, FlangeType = "板式平焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, SealingFaceDiameter = 102, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 65, FlangeType = "板式平焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, SealingFaceDiameter = 122, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 80, FlangeType = "板式平焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, SealingFaceDiameter = 138, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 100, FlangeType = "板式平焊", OutsideDiameter = 235, BoltCircleDiameter = 190, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, SealingFaceDiameter = 162, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 125, FlangeType = "板式平焊", OutsideDiameter = 270, BoltCircleDiameter = 220, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 28, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, SealingFaceDiameter = 188, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 150, FlangeType = "板式平焊", OutsideDiameter = 300, BoltCircleDiameter = 250, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 30, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, SealingFaceDiameter = 218, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 200, FlangeType = "板式平焊", OutsideDiameter = 375, BoltCircleDiameter = 320, BoltHoleDiameter = 30, BoltCount = 12, FlangeThickness = 36, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, SealingFaceDiameter = 285, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 250, FlangeType = "板式平焊", OutsideDiameter = 450, BoltCircleDiameter = 385, BoltHoleDiameter = 33, BoltCount = 12, FlangeThickness = 42, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, SealingFaceDiameter = 345, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN40", NominalDiameter = 300, FlangeType = "板式平焊", OutsideDiameter = 515, BoltCircleDiameter = 450, BoltHoleDiameter = 33, BoltCount = 16, FlangeThickness = 46, InsideDiameterSeriesA = 330, InsideDiameterSeriesB = 330, SealingFaceDiameter = 410, SealingFaceHeight = 2 },
            };
        }

        #endregion

        #region 带颈平焊法兰 PN10

        private static List<Flange> GetSocketWeldFlangesPN10()
        {
            return new List<Flange>
            {
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 50, FlangeType = "带颈平焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 35, SealingFaceDiameter = 102, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 65, FlangeType = "带颈平焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 38, SealingFaceDiameter = 122, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 80, FlangeType = "带颈平焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 20, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 40, SealingFaceDiameter = 138, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 100, FlangeType = "带颈平焊", OutsideDiameter = 220, BoltCircleDiameter = 180, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 45, SealingFaceDiameter = 158, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 125, FlangeType = "带颈平焊", OutsideDiameter = 250, BoltCircleDiameter = 210, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 48, SealingFaceDiameter = 188, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 150, FlangeType = "带颈平焊", OutsideDiameter = 285, BoltCircleDiameter = 240, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 52, SealingFaceDiameter = 212, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 200, FlangeType = "带颈平焊", OutsideDiameter = 340, BoltCircleDiameter = 295, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 58, SealingFaceDiameter = 268, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 250, FlangeType = "带颈平焊", OutsideDiameter = 395, BoltCircleDiameter = 350, BoltHoleDiameter = 22, BoltCount = 12, FlangeThickness = 26, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, FlangeHeight = 65, SealingFaceDiameter = 320, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 300, FlangeType = "带颈平焊", OutsideDiameter = 445, BoltCircleDiameter = 400, BoltHoleDiameter = 22, BoltCount = 12, FlangeThickness = 26, InsideDiameterSeriesA = 330, InsideDiameterSeriesB = 330, FlangeHeight = 70, SealingFaceDiameter = 370, SealingFaceHeight = 2 },
            };
        }

        #endregion

        #region 带颈平焊法兰 PN16

        private static List<Flange> GetSocketWeldFlangesPN16()
        {
            return new List<Flange>
            {
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 50, FlangeType = "带颈平焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 35, SealingFaceDiameter = 102, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 65, FlangeType = "带颈平焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 38, SealingFaceDiameter = 122, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 80, FlangeType = "带颈平焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 20, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 40, SealingFaceDiameter = 138, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 100, FlangeType = "带颈平焊", OutsideDiameter = 220, BoltCircleDiameter = 180, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 45, SealingFaceDiameter = 158, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 125, FlangeType = "带颈平焊", OutsideDiameter = 250, BoltCircleDiameter = 210, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 48, SealingFaceDiameter = 188, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 150, FlangeType = "带颈平焊", OutsideDiameter = 285, BoltCircleDiameter = 240, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 52, SealingFaceDiameter = 212, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 200, FlangeType = "带颈平焊", OutsideDiameter = 340, BoltCircleDiameter = 295, BoltHoleDiameter = 22, BoltCount = 12, FlangeThickness = 30, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 58, SealingFaceDiameter = 268, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 250, FlangeType = "带颈平焊", OutsideDiameter = 405, BoltCircleDiameter = 355, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 32, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, FlangeHeight = 65, SealingFaceDiameter = 320, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 300, FlangeType = "带颈平焊", OutsideDiameter = 460, BoltCircleDiameter = 410, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 32, InsideDiameterSeriesA = 330, InsideDiameterSeriesB = 330, FlangeHeight = 70, SealingFaceDiameter = 378, SealingFaceHeight = 2 },
            };
        }

        #endregion

        #region 带颈平焊法兰 PN25

        private static List<Flange> GetSocketWeldFlangesPN25()
        {
            return new List<Flange>
            {
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 50, FlangeType = "带颈平焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 35, SealingFaceDiameter = 102, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 65, FlangeType = "带颈平焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 38, SealingFaceDiameter = 122, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 80, FlangeType = "带颈平焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 40, SealingFaceDiameter = 138, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 100, FlangeType = "带颈平焊", OutsideDiameter = 235, BoltCircleDiameter = 190, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 45, SealingFaceDiameter = 162, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 125, FlangeType = "带颈平焊", OutsideDiameter = 270, BoltCircleDiameter = 220, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 48, SealingFaceDiameter = 188, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 150, FlangeType = "带颈平焊", OutsideDiameter = 300, BoltCircleDiameter = 250, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 28, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 52, SealingFaceDiameter = 218, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 200, FlangeType = "带颈平焊", OutsideDiameter = 360, BoltCircleDiameter = 310, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 30, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 58, SealingFaceDiameter = 278, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 250, FlangeType = "带颈平焊", OutsideDiameter = 425, BoltCircleDiameter = 370, BoltHoleDiameter = 30, BoltCount = 12, FlangeThickness = 32, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, FlangeHeight = 65, SealingFaceDiameter = 335, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 300, FlangeType = "带颈平焊", OutsideDiameter = 485, BoltCircleDiameter = 430, BoltHoleDiameter = 30, BoltCount = 16, FlangeThickness = 34, InsideDiameterSeriesA = 330, InsideDiameterSeriesB = 330, FlangeHeight = 70, SealingFaceDiameter = 390, SealingFaceHeight = 2 },
            };
        }

        #endregion

        #region 带颈对焊法兰 PN10

        private static List<Flange> GetWeldNeckFlangesPN10()
        {
            return new List<Flange>
            {
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 50, FlangeType = "带颈对焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 50, SealingFaceDiameter = 102, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 65, FlangeType = "带颈对焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 52, SealingFaceDiameter = 122, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 80, FlangeType = "带颈对焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 20, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 55, SealingFaceDiameter = 138, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 100, FlangeType = "带颈对焊", OutsideDiameter = 220, BoltCircleDiameter = 180, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 60, SealingFaceDiameter = 158, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 125, FlangeType = "带颈对焊", OutsideDiameter = 250, BoltCircleDiameter = 210, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 64, SealingFaceDiameter = 188, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 150, FlangeType = "带颈对焊", OutsideDiameter = 285, BoltCircleDiameter = 240, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 68, SealingFaceDiameter = 212, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 200, FlangeType = "带颈对焊", OutsideDiameter = 340, BoltCircleDiameter = 295, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 76, SealingFaceDiameter = 268, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 250, FlangeType = "带颈对焊", OutsideDiameter = 395, BoltCircleDiameter = 350, BoltHoleDiameter = 22, BoltCount = 12, FlangeThickness = 26, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, FlangeHeight = 84, SealingFaceDiameter = 320, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN10", NominalDiameter = 300, FlangeType = "带颈对焊", OutsideDiameter = 445, BoltCircleDiameter = 400, BoltHoleDiameter = 22, BoltCount = 12, FlangeThickness = 26, InsideDiameterSeriesA = 330, InsideDiameterSeriesB = 330, FlangeHeight = 92, SealingFaceDiameter = 370, SealingFaceHeight = 2 },
            };
        }

        #endregion

        #region 带颈对焊法兰 PN16

        private static List<Flange> GetWeldNeckFlangesPN16()
        {
            return new List<Flange>
            {
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 50, FlangeType = "带颈对焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 50, SealingFaceDiameter = 102, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 65, FlangeType = "带颈对焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 52, SealingFaceDiameter = 122, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 80, FlangeType = "带颈对焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 20, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 55, SealingFaceDiameter = 138, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 100, FlangeType = "带颈对焊", OutsideDiameter = 220, BoltCircleDiameter = 180, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 60, SealingFaceDiameter = 158, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 125, FlangeType = "带颈对焊", OutsideDiameter = 250, BoltCircleDiameter = 210, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 64, SealingFaceDiameter = 188, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 150, FlangeType = "带颈对焊", OutsideDiameter = 285, BoltCircleDiameter = 240, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 68, SealingFaceDiameter = 212, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 200, FlangeType = "带颈对焊", OutsideDiameter = 340, BoltCircleDiameter = 295, BoltHoleDiameter = 22, BoltCount = 12, FlangeThickness = 30, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 76, SealingFaceDiameter = 268, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 250, FlangeType = "带颈对焊", OutsideDiameter = 405, BoltCircleDiameter = 355, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 32, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, FlangeHeight = 84, SealingFaceDiameter = 320, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN16", NominalDiameter = 300, FlangeType = "带颈对焊", OutsideDiameter = 460, BoltCircleDiameter = 410, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 32, InsideDiameterSeriesA = 330, InsideDiameterSeriesB = 330, FlangeHeight = 92, SealingFaceDiameter = 378, SealingFaceHeight = 2 },
            };
        }

        #endregion

        #region 带颈对焊法兰 PN25

        private static List<Flange> GetWeldNeckFlangesPN25()
        {
            return new List<Flange>
            {
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 50, FlangeType = "带颈对焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 50, SealingFaceDiameter = 102, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 65, FlangeType = "带颈对焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 52, SealingFaceDiameter = 122, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 80, FlangeType = "带颈对焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 55, SealingFaceDiameter = 138, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 100, FlangeType = "带颈对焊", OutsideDiameter = 235, BoltCircleDiameter = 190, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 60, SealingFaceDiameter = 162, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 125, FlangeType = "带颈对焊", OutsideDiameter = 270, BoltCircleDiameter = 220, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 64, SealingFaceDiameter = 188, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 150, FlangeType = "带颈对焊", OutsideDiameter = 300, BoltCircleDiameter = 250, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 28, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 68, SealingFaceDiameter = 218, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 200, FlangeType = "带颈对焊", OutsideDiameter = 360, BoltCircleDiameter = 310, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 30, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 76, SealingFaceDiameter = 278, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 250, FlangeType = "带颈对焊", OutsideDiameter = 425, BoltCircleDiameter = 370, BoltHoleDiameter = 30, BoltCount = 12, FlangeThickness = 32, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, FlangeHeight = 84, SealingFaceDiameter = 335, SealingFaceHeight = 2 },
                new Flange { Standard = "GB/T 9124.1-2019", PressureRating = "PN25", NominalDiameter = 300, FlangeType = "带颈对焊", OutsideDiameter = 485, BoltCircleDiameter = 430, BoltHoleDiameter = 30, BoltCount = 16, FlangeThickness = 34, InsideDiameterSeriesA = 330, InsideDiameterSeriesB = 330, FlangeHeight = 92, SealingFaceDiameter = 390, SealingFaceHeight = 2 },
            };
        }

        #endregion
    }
}
