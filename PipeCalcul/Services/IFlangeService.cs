using PipeCalcul.Models;

namespace PipeCalcul.Services
{
    /// <summary>
    /// 法兰服务接口
    /// </summary>
    public interface IFlangeService
    {
        /// <summary>
        /// 获取所有法兰数据
        /// </summary>
        Task<List<Flange>> GetAllFlangesAsync();

        /// <summary>
        /// 根据标准查询法兰
        /// </summary>
        Task<List<Flange>> GetFlangesByStandardAsync(string standard);

        /// <summary>
        /// 根据压力等级查询法兰
        /// </summary>
        Task<List<Flange>> GetFlangesByPressureAsync(string pressureRating);

        /// <summary>
        /// 根据公称直径查询法兰
        /// </summary>
        Task<List<Flange>> GetFlangesByDiameterAsync(int nominalDiameter);

        /// <summary>
        /// 综合查询法兰
        /// </summary>
        Task<List<Flange>> SearchFlangesAsync(string? standard, string? pressureRating, int? diameter, string? flangeType, string? sealingFaceType);

        /// <summary>
        /// 获取所有密封面型式列表
        /// </summary>
        Task<List<string>> GetSealingFaceTypesAsync();

        /// <summary>
        /// 添加法兰数据
        /// </summary>
        Task<bool> AddFlangeAsync(Flange flange);

        /// <summary>
        /// 批量导入法兰数据
        /// </summary>
        Task<int> ImportFlangesAsync(List<Flange> flanges);

        /// <summary>
        /// 获取所有标准列表
        /// </summary>
        Task<List<string>> GetStandardsAsync();

        /// <summary>
        /// 获取所有压力等级列表
        /// </summary>
        Task<List<string>> GetPressureRatingsAsync();
    }
}
