using PipeCalcul.Models;
using PipeCalcul.Services;

namespace PipeCalcul.Data
{
    /// <summary>
    /// HG/T 20592-20635 和 SH/T 3406 法兰数据初始化
    /// </summary>
    public static class FlangeDataInitializerHG_SH
    {
        /// <summary>
        /// 初始化 HG/T 20592 法兰数据
        /// </summary>
        public static async Task InitializeHG_T_20592_DataAsync(IFlangeService flangeService)
        {
            var flanges = new List<Flange>();

            // 板式平焊法兰 (PL) - PN10
            flanges.AddRange(GetHG_PL_PN10());

            // 板式平焊法兰 (PL) - PN16
            flanges.AddRange(GetHG_PL_PN16());

            // 带颈平焊法兰 (SO) - PN25
            flanges.AddRange(GetHG_SO_PN25());

            // 带颈对焊法兰 (WN) - PN40
            flanges.AddRange(GetHG_WN_PN40());

            if (flanges.Count > 0)
            {
                await flangeService.ImportFlangesAsync(flanges);
            }
        }

        /// <summary>
        /// 初始化 SH/T 3406 法兰数据
        /// </summary>
        public static async Task InitializeSH_T_3406_DataAsync(IFlangeService flangeService)
        {
            var flanges = new List<Flange>();

            // 对焊法兰 (WN) - CL150
            flanges.AddRange(GetSH_WN_CL150());

            // 对焊法兰 (WN) - CL300
            flanges.AddRange(GetSH_WN_CL300());

            // 对焊法兰 (WN) - CL600
            flanges.AddRange(GetSH_WN_CL600());

            if (flanges.Count > 0)
            {
                await flangeService.ImportFlangesAsync(flanges);
            }
        }

        #region HG/T 20592 板式平焊 PN10

        private static List<Flange> GetHG_PL_PN10()
        {
            return new List<Flange>
            {
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 10, FlangeType = "板式平焊", OutsideDiameter = 90, BoltCircleDiameter = 60, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 18, InsideDiameterSeriesB = 18, SealingFaceDiameter = 40, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 15, FlangeType = "板式平焊", OutsideDiameter = 95, BoltCircleDiameter = 65, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 22, InsideDiameterSeriesB = 22, SealingFaceDiameter = 45, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 20, FlangeType = "板式平焊", OutsideDiameter = 105, BoltCircleDiameter = 75, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 27, InsideDiameterSeriesB = 27, SealingFaceDiameter = 58, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 25, FlangeType = "板式平焊", OutsideDiameter = 115, BoltCircleDiameter = 85, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 34, InsideDiameterSeriesB = 34, SealingFaceDiameter = 68, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 32, FlangeType = "板式平焊", OutsideDiameter = 140, BoltCircleDiameter = 100, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 43, InsideDiameterSeriesB = 43, SealingFaceDiameter = 78, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 40, FlangeType = "板式平焊", OutsideDiameter = 150, BoltCircleDiameter = 110, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 49, InsideDiameterSeriesB = 49, SealingFaceDiameter = 88, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 50, FlangeType = "板式平焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, SealingFaceDiameter = 102, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 65, FlangeType = "板式平焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, SealingFaceDiameter = 122, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 80, FlangeType = "板式平焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 20, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, SealingFaceDiameter = 138, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 100, FlangeType = "板式平焊", OutsideDiameter = 220, BoltCircleDiameter = 180, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, SealingFaceDiameter = 158, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 125, FlangeType = "板式平焊", OutsideDiameter = 250, BoltCircleDiameter = 210, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, SealingFaceDiameter = 188, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN10", NominalDiameter = 150, FlangeType = "板式平焊", OutsideDiameter = 285, BoltCircleDiameter = 240, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, SealingFaceDiameter = 212, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
            };
        }

        #endregion

        #region HG/T 20592 板式平焊 PN16

        private static List<Flange> GetHG_PL_PN16()
        {
            return new List<Flange>
            {
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 10, FlangeType = "板式平焊", OutsideDiameter = 90, BoltCircleDiameter = 60, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 18, InsideDiameterSeriesB = 18, SealingFaceDiameter = 40, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 15, FlangeType = "板式平焊", OutsideDiameter = 95, BoltCircleDiameter = 65, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 14, InsideDiameterSeriesA = 22, InsideDiameterSeriesB = 22, SealingFaceDiameter = 45, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 20, FlangeType = "板式平焊", OutsideDiameter = 105, BoltCircleDiameter = 75, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 27, InsideDiameterSeriesB = 27, SealingFaceDiameter = 58, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 25, FlangeType = "板式平焊", OutsideDiameter = 115, BoltCircleDiameter = 85, BoltHoleDiameter = 14, BoltCount = 4, FlangeThickness = 16, InsideDiameterSeriesA = 34, InsideDiameterSeriesB = 34, SealingFaceDiameter = 68, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 32, FlangeType = "板式平焊", OutsideDiameter = 140, BoltCircleDiameter = 100, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 43, InsideDiameterSeriesB = 43, SealingFaceDiameter = 78, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 40, FlangeType = "板式平焊", OutsideDiameter = 150, BoltCircleDiameter = 110, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 18, InsideDiameterSeriesA = 49, InsideDiameterSeriesB = 49, SealingFaceDiameter = 88, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 50, FlangeType = "板式平焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, SealingFaceDiameter = 102, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 65, FlangeType = "板式平焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 20, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, SealingFaceDiameter = 122, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 80, FlangeType = "板式平焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 20, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, SealingFaceDiameter = 138, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 100, FlangeType = "板式平焊", OutsideDiameter = 220, BoltCircleDiameter = 180, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, SealingFaceDiameter = 158, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 125, FlangeType = "板式平焊", OutsideDiameter = 250, BoltCircleDiameter = 210, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, SealingFaceDiameter = 188, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN16", NominalDiameter = 150, FlangeType = "板式平焊", OutsideDiameter = 285, BoltCircleDiameter = 240, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, SealingFaceDiameter = 212, SealingFaceHeight = 2, Remark = "HG/T 20592 板式平焊法兰" },
            };
        }

        #endregion

        #region HG/T 20592 带颈平焊 PN25

        private static List<Flange> GetHG_SO_PN25()
        {
            return new List<Flange>
            {
                new Flange { Standard = "HG/T 20592", PressureRating = "PN25", NominalDiameter = 50, FlangeType = "带颈平焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 35, SealingFaceDiameter = 102, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN25", NominalDiameter = 65, FlangeType = "带颈平焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 38, SealingFaceDiameter = 122, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN25", NominalDiameter = 80, FlangeType = "带颈平焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 40, SealingFaceDiameter = 138, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN25", NominalDiameter = 100, FlangeType = "带颈平焊", OutsideDiameter = 235, BoltCircleDiameter = 190, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 45, SealingFaceDiameter = 162, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN25", NominalDiameter = 125, FlangeType = "带颈平焊", OutsideDiameter = 270, BoltCircleDiameter = 220, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 26, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 48, SealingFaceDiameter = 188, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN25", NominalDiameter = 150, FlangeType = "带颈平焊", OutsideDiameter = 300, BoltCircleDiameter = 250, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 28, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 52, SealingFaceDiameter = 218, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN25", NominalDiameter = 200, FlangeType = "带颈平焊", OutsideDiameter = 360, BoltCircleDiameter = 310, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 30, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 58, SealingFaceDiameter = 278, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈平焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN25", NominalDiameter = 250, FlangeType = "带颈平焊", OutsideDiameter = 425, BoltCircleDiameter = 370, BoltHoleDiameter = 30, BoltCount = 12, FlangeThickness = 32, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, FlangeHeight = 65, SealingFaceDiameter = 335, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈平焊法兰" },
            };
        }

        #endregion

        #region HG/T 20592 带颈对焊 PN40

        private static List<Flange> GetHG_WN_PN40()
        {
            return new List<Flange>
            {
                new Flange { Standard = "HG/T 20592", PressureRating = "PN40", NominalDiameter = 50, FlangeType = "带颈对焊", OutsideDiameter = 165, BoltCircleDiameter = 125, BoltHoleDiameter = 18, BoltCount = 4, FlangeThickness = 20, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 50, SealingFaceDiameter = 102, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈对焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN40", NominalDiameter = 65, FlangeType = "带颈对焊", OutsideDiameter = 185, BoltCircleDiameter = 145, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 22, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 52, SealingFaceDiameter = 122, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈对焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN40", NominalDiameter = 80, FlangeType = "带颈对焊", OutsideDiameter = 200, BoltCircleDiameter = 160, BoltHoleDiameter = 18, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 55, SealingFaceDiameter = 138, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈对焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN40", NominalDiameter = 100, FlangeType = "带颈对焊", OutsideDiameter = 235, BoltCircleDiameter = 190, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 24, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 60, SealingFaceDiameter = 162, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈对焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN40", NominalDiameter = 125, FlangeType = "带颈对焊", OutsideDiameter = 270, BoltCircleDiameter = 220, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 28, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 64, SealingFaceDiameter = 188, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈对焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN40", NominalDiameter = 150, FlangeType = "带颈对焊", OutsideDiameter = 300, BoltCircleDiameter = 250, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 30, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 68, SealingFaceDiameter = 218, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈对焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN40", NominalDiameter = 200, FlangeType = "带颈对焊", OutsideDiameter = 375, BoltCircleDiameter = 320, BoltHoleDiameter = 30, BoltCount = 12, FlangeThickness = 36, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 76, SealingFaceDiameter = 285, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈对焊法兰" },
                new Flange { Standard = "HG/T 20592", PressureRating = "PN40", NominalDiameter = 250, FlangeType = "带颈对焊", OutsideDiameter = 450, BoltCircleDiameter = 385, BoltHoleDiameter = 33, BoltCount = 12, FlangeThickness = 42, InsideDiameterSeriesA = 278, InsideDiameterSeriesB = 278, FlangeHeight = 84, SealingFaceDiameter = 345, SealingFaceHeight = 2, Remark = "HG/T 20592 带颈对焊法兰" },
            };
        }

        #endregion

        #region SH/T 3406 对焊法兰 CL150

        private static List<Flange> GetSH_WN_CL150()
        {
            return new List<Flange>
            {
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 15, FlangeType = "对焊法兰", OutsideDiameter = 89, BoltCircleDiameter = 60.3, BoltHoleDiameter = 16, BoltCount = 4, FlangeThickness = 11.2, InsideDiameterSeriesA = 22, InsideDiameterSeriesB = 22, FlangeHeight = 52, SealingFaceDiameter = 47.6, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 20, FlangeType = "对焊法兰", OutsideDiameter = 98, BoltCircleDiameter = 69.9, BoltHoleDiameter = 16, BoltCount = 4, FlangeThickness = 12.7, InsideDiameterSeriesA = 27, InsideDiameterSeriesB = 27, FlangeHeight = 54, SealingFaceDiameter = 54, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 25, FlangeType = "对焊法兰", OutsideDiameter = 108, BoltCircleDiameter = 79.4, BoltHoleDiameter = 16, BoltCount = 4, FlangeThickness = 14.2, InsideDiameterSeriesA = 34, InsideDiameterSeriesB = 34, FlangeHeight = 57, SealingFaceDiameter = 63.5, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 32, FlangeType = "对焊法兰", OutsideDiameter = 117, BoltCircleDiameter = 88.9, BoltHoleDiameter = 16, BoltCount = 4, FlangeThickness = 15.7, InsideDiameterSeriesA = 43, InsideDiameterSeriesB = 43, FlangeHeight = 60, SealingFaceDiameter = 73, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 40, FlangeType = "对焊法兰", OutsideDiameter = 127, BoltCircleDiameter = 98.4, BoltHoleDiameter = 16, BoltCount = 4, FlangeThickness = 17.5, InsideDiameterSeriesA = 49, InsideDiameterSeriesB = 49, FlangeHeight = 64, SealingFaceDiameter = 82.5, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 50, FlangeType = "对焊法兰", OutsideDiameter = 152, BoltCircleDiameter = 120.7, BoltHoleDiameter = 20, BoltCount = 4, FlangeThickness = 19.1, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 67, SealingFaceDiameter = 101.6, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 65, FlangeType = "对焊法兰", OutsideDiameter = 178, BoltCircleDiameter = 139.7, BoltHoleDiameter = 20, BoltCount = 4, FlangeThickness = 22.2, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 76, SealingFaceDiameter = 120.6, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 80, FlangeType = "对焊法兰", OutsideDiameter = 190, BoltCircleDiameter = 152.4, BoltHoleDiameter = 20, BoltCount = 8, FlangeThickness = 23.8, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 79, SealingFaceDiameter = 133.4, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 100, FlangeType = "对焊法兰", OutsideDiameter = 229, BoltCircleDiameter = 190.5, BoltHoleDiameter = 20, BoltCount = 8, FlangeThickness = 25.4, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 86, SealingFaceDiameter = 158.8, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 125, FlangeType = "对焊法兰", OutsideDiameter = 254, BoltCircleDiameter = 215.9, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 28.6, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 95, SealingFaceDiameter = 187.3, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 150, FlangeType = "对焊法兰", OutsideDiameter = 279, BoltCircleDiameter = 241.3, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 31.8, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 103, SealingFaceDiameter = 215.9, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL150", NominalDiameter = 200, FlangeType = "对焊法兰", OutsideDiameter = 343, BoltCircleDiameter = 298.5, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 36.5, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 118, SealingFaceDiameter = 269.9, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
            };
        }

        #endregion

        #region SH/T 3406 对焊法兰 CL300

        private static List<Flange> GetSH_WN_CL300()
        {
            return new List<Flange>
            {
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 15, FlangeType = "对焊法兰", OutsideDiameter = 95, BoltCircleDiameter = 66.7, BoltHoleDiameter = 16, BoltCount = 4, FlangeThickness = 12.7, InsideDiameterSeriesA = 22, InsideDiameterSeriesB = 22, FlangeHeight = 52, SealingFaceDiameter = 54, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 20, FlangeType = "对焊法兰", OutsideDiameter = 117, BoltCircleDiameter = 82.6, BoltHoleDiameter = 20, BoltCount = 4, FlangeThickness = 14.2, InsideDiameterSeriesA = 27, InsideDiameterSeriesB = 27, FlangeHeight = 57, SealingFaceDiameter = 66.7, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 25, FlangeType = "对焊法兰", OutsideDiameter = 124, BoltCircleDiameter = 88.9, BoltHoleDiameter = 20, BoltCount = 4, FlangeThickness = 15.9, InsideDiameterSeriesA = 34, InsideDiameterSeriesB = 34, FlangeHeight = 64, SealingFaceDiameter = 73, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 32, FlangeType = "对焊法兰", OutsideDiameter = 133, BoltCircleDiameter = 98.4, BoltHoleDiameter = 20, BoltCount = 4, FlangeThickness = 17.5, InsideDiameterSeriesA = 43, InsideDiameterSeriesB = 43, FlangeHeight = 67, SealingFaceDiameter = 82.5, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 40, FlangeType = "对焊法兰", OutsideDiameter = 156, BoltCircleDiameter = 114.3, BoltHoleDiameter = 22, BoltCount = 4, FlangeThickness = 19.1, InsideDiameterSeriesA = 49, InsideDiameterSeriesB = 49, FlangeHeight = 70, SealingFaceDiameter = 95.3, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 50, FlangeType = "对焊法兰", OutsideDiameter = 165, BoltCircleDiameter = 127, BoltHoleDiameter = 20, BoltCount = 8, FlangeThickness = 20.6, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 73, SealingFaceDiameter = 107, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 65, FlangeType = "对焊法兰", OutsideDiameter = 190, BoltCircleDiameter = 149.2, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 23.8, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 79, SealingFaceDiameter = 130.2, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 80, FlangeType = "对焊法兰", OutsideDiameter = 210, BoltCircleDiameter = 168.3, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 27, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 83, SealingFaceDiameter = 146.1, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 100, FlangeType = "对焊法兰", OutsideDiameter = 254, BoltCircleDiameter = 200, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 31.8, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 92, SealingFaceDiameter = 175.3, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 125, FlangeType = "对焊法兰", OutsideDiameter = 279, BoltCircleDiameter = 235, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 35, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 102, SealingFaceDiameter = 200, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 150, FlangeType = "对焊法兰", OutsideDiameter = 318, BoltCircleDiameter = 269.9, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 39.7, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 114, SealingFaceDiameter = 231.8, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL300", NominalDiameter = 200, FlangeType = "对焊法兰", OutsideDiameter = 381, BoltCircleDiameter = 330.2, BoltHoleDiameter = 26, BoltCount = 12, FlangeThickness = 46, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 127, SealingFaceDiameter = 285.8, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
            };
        }

        #endregion

        #region SH/T 3406 对焊法兰 CL600

        private static List<Flange> GetSH_WN_CL600()
        {
            return new List<Flange>
            {
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 15, FlangeType = "对焊法兰", OutsideDiameter = 95, BoltCircleDiameter = 66.7, BoltHoleDiameter = 16, BoltCount = 4, FlangeThickness = 14.2, InsideDiameterSeriesA = 22, InsideDiameterSeriesB = 22, FlangeHeight = 52, SealingFaceDiameter = 54, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 20, FlangeType = "对焊法兰", OutsideDiameter = 117, BoltCircleDiameter = 82.6, BoltHoleDiameter = 20, BoltCount = 4, FlangeThickness = 15.9, InsideDiameterSeriesA = 27, InsideDiameterSeriesB = 27, FlangeHeight = 57, SealingFaceDiameter = 66.7, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 25, FlangeType = "对焊法兰", OutsideDiameter = 124, BoltCircleDiameter = 88.9, BoltHoleDiameter = 20, BoltCount = 4, FlangeThickness = 17.5, InsideDiameterSeriesA = 34, InsideDiameterSeriesB = 34, FlangeHeight = 64, SealingFaceDiameter = 73, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 32, FlangeType = "对焊法兰", OutsideDiameter = 133, BoltCircleDiameter = 98.4, BoltHoleDiameter = 20, BoltCount = 4, FlangeThickness = 20.6, InsideDiameterSeriesA = 43, InsideDiameterSeriesB = 43, FlangeHeight = 67, SealingFaceDiameter = 82.5, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 40, FlangeType = "对焊法兰", OutsideDiameter = 156, BoltCircleDiameter = 114.3, BoltHoleDiameter = 22, BoltCount = 4, FlangeThickness = 22.2, InsideDiameterSeriesA = 49, InsideDiameterSeriesB = 49, FlangeHeight = 70, SealingFaceDiameter = 95.3, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 50, FlangeType = "对焊法兰", OutsideDiameter = 165, BoltCircleDiameter = 127, BoltHoleDiameter = 20, BoltCount = 8, FlangeThickness = 25.4, InsideDiameterSeriesA = 61, InsideDiameterSeriesB = 61, FlangeHeight = 73, SealingFaceDiameter = 107, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 65, FlangeType = "对焊法兰", OutsideDiameter = 190, BoltCircleDiameter = 149.2, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 28.6, InsideDiameterSeriesA = 77, InsideDiameterSeriesB = 77, FlangeHeight = 79, SealingFaceDiameter = 130.2, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 80, FlangeType = "对焊法兰", OutsideDiameter = 210, BoltCircleDiameter = 168.3, BoltHoleDiameter = 22, BoltCount = 8, FlangeThickness = 31.8, InsideDiameterSeriesA = 89, InsideDiameterSeriesB = 89, FlangeHeight = 83, SealingFaceDiameter = 146.1, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 100, FlangeType = "对焊法兰", OutsideDiameter = 273, BoltCircleDiameter = 215.9, BoltHoleDiameter = 26, BoltCount = 8, FlangeThickness = 38.1, InsideDiameterSeriesA = 115, InsideDiameterSeriesB = 115, FlangeHeight = 102, SealingFaceDiameter = 181, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 125, FlangeType = "对焊法兰", OutsideDiameter = 330, BoltCircleDiameter = 266.7, BoltHoleDiameter = 30, BoltCount = 8, FlangeThickness = 44.5, InsideDiameterSeriesA = 141, InsideDiameterSeriesB = 141, FlangeHeight = 114, SealingFaceDiameter = 216, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 150, FlangeType = "对焊法兰", OutsideDiameter = 356, BoltCircleDiameter = 292.1, BoltHoleDiameter = 33, BoltCount = 12, FlangeThickness = 48, InsideDiameterSeriesA = 170, InsideDiameterSeriesB = 170, FlangeHeight = 121, SealingFaceDiameter = 247.7, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
                new Flange { Standard = "SH/T 3406", PressureRating = "CL600", NominalDiameter = 200, FlangeType = "对焊法兰", OutsideDiameter = 419, BoltCircleDiameter = 349.3, BoltHoleDiameter = 36, BoltCount = 12, FlangeThickness = 55.6, InsideDiameterSeriesA = 222, InsideDiameterSeriesB = 222, FlangeHeight = 140, SealingFaceDiameter = 309.6, SealingFaceHeight = 2, Remark = "SH/T 3406 石化标准法兰" },
            };
        }

        #endregion
    }
}
