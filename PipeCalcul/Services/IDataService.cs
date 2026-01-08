namespace PipeCalcul.Services
{
    /// <summary>
    /// 数据服务接口
    /// </summary>
    public interface IDataService
    {
        /// <summary>
        /// 初始化数据库
        /// </summary>
        Task InitializeDatabaseAsync();

        /// <summary>
        /// 备份数据库
        /// </summary>
        Task<bool> BackupDatabaseAsync(string backupPath);

        /// <summary>
        /// 恢复数据库
        /// </summary>
        Task<bool> RestoreDatabaseAsync(string backupPath);

        /// <summary>
        /// 导出数据到Excel
        /// </summary>
        Task<bool> ExportToExcelAsync(string filePath, string tableName);

        /// <summary>
        /// 从Excel导入数据
        /// </summary>
        Task<int> ImportFromExcelAsync(string filePath, string tableName);
    }
}
