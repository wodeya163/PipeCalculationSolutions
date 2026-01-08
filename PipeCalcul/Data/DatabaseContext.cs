using Microsoft.Data.Sqlite;
using System.IO;

namespace PipeCalcul.Data
{
    /// <summary>
    /// 数据库上下文
    /// </summary>
    public class DatabaseContext
    {
        private readonly string _databasePath;

        public DatabaseContext()
        {
            // 数据库文件放在应用程序目录
            var appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            _databasePath = Path.Combine(appDirectory, "pipecalc.db");
        }

        /// <summary>
        /// 获取数据库连接
        /// </summary>
        public SqliteConnection GetConnection()
        {
            var connectionString = $"Data Source={_databasePath}";
            return new SqliteConnection(connectionString);
        }

        /// <summary>
        /// 初始化数据库
        /// </summary>
        public async Task InitializeDatabaseAsync()
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            // 首先检查并迁移现有表结构
            await MigrateDatabaseAsync(connection);

            // 创建法兰表（如果不存在）
            var createFlangesTable = @"
                CREATE TABLE IF NOT EXISTS Flanges (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Standard TEXT NOT NULL,
                    PressureRating TEXT NOT NULL,
                    NominalDiameter INTEGER NOT NULL,
                    FlangeType TEXT NOT NULL,
                    SealingFaceType TEXT,
                    OutsideDiameter REAL NOT NULL,
                    BoltCircleDiameter REAL NOT NULL,
                    BoltHoleDiameter REAL NOT NULL,
                    BoltCount INTEGER NOT NULL,
                    FlangeThickness REAL NOT NULL,
                    InsideDiameterSeriesA REAL NOT NULL,
                    InsideDiameterSeriesB REAL NOT NULL,
                    FlangeHeight REAL,
                    SealingFaceDiameter REAL,
                    SealingFaceHeight REAL,
                    NeckOutsideDiameter REAL,
                    NeckHeight REAL,
                    Remark TEXT
                )";

            using var command1 = new SqliteCommand(createFlangesTable, connection);
            await command1.ExecuteNonQueryAsync();

            // 创建索引以提高查询性能
            var createIndexes = @"
                CREATE INDEX IF NOT EXISTS idx_flanges_standard ON Flanges(Standard);
                CREATE INDEX IF NOT EXISTS idx_flanges_pressure ON Flanges(PressureRating);
                CREATE INDEX IF NOT EXISTS idx_flanges_diameter ON Flanges(NominalDiameter);
                CREATE INDEX IF NOT EXISTS idx_flanges_type ON Flanges(FlangeType);
                CREATE INDEX IF NOT EXISTS idx_flanges_sealingface ON Flanges(SealingFaceType);
            ";

            using var command2 = new SqliteCommand(createIndexes, connection);
            await command2.ExecuteNonQueryAsync();
        }

        /// <summary>
        /// 迁移数据库表结构
        /// </summary>
        private async Task MigrateDatabaseAsync(SqliteConnection connection)
        {
            try
            {
                // 检查表是否存在
                var checkTableCmd = new SqliteCommand(
                    "SELECT name FROM sqlite_master WHERE type='table' AND name='Flanges'", connection);
                var tableResult = await checkTableCmd.ExecuteScalarAsync();

                if (tableResult == null) return;

                // 获取现有表的列信息
                var checkColumnsCmd = new SqliteCommand("PRAGMA table_info(Flanges)", connection);
                using var reader = await checkColumnsCmd.ExecuteReaderAsync();
                var existingColumns = new List<string>();

                while (await reader.ReadAsync())
                {
                    existingColumns.Add(reader.GetString(1)); // 列名
                }

                // 需要添加的新列
                var columnsToAdd = new List<string>
                {
                    "SealingFaceType",
                    "InsideDiameterSeriesA",
                    "InsideDiameterSeriesB",
                    "SealingFaceHeight",
                    "NeckOutsideDiameter",
                    "NeckHeight"
                };

                // 检查旧表是否有 InsideDiameter 列
                bool hasInsideDiameter = existingColumns.Contains("InsideDiameter");

                // 为每个缺失的列添加列
                foreach (var column in columnsToAdd)
                {
                    if (!existingColumns.Contains(column))
                    {
                        string columnType = column.Contains("Diameter") || column.Contains("Height") ? "REAL" : "TEXT";
                        string alterSql = $"ALTER TABLE Flanges ADD COLUMN {column} {columnType}";

                        try
                        {
                            using var alterCmd = new SqliteCommand(alterSql, connection);
                            await alterCmd.ExecuteNonQueryAsync();
                        }
                        catch (SqliteException ex)
                        {
                            // 忽略"重复列"错误
                            if (!ex.Message.Contains("duplicate column"))
                            {
                                throw;
                            }
                        }
                    }
                }

                // 如果存在旧的 InsideDiameter 列，需要迁移数据到新的 SeriesA 列
                if (hasInsideDiameter && existingColumns.Contains("InsideDiameterSeriesA"))
                {
                    var migrateDataCmd = new SqliteCommand(
                        "UPDATE Flanges SET InsideDiameterSeriesA = InsideDiameter WHERE InsideDiameterSeriesA IS NULL",
                        connection);
                    await migrateDataCmd.ExecuteNonQueryAsync();

                    var migrateDataCmd2 = new SqliteCommand(
                        "UPDATE Flanges SET InsideDiameterSeriesB = InsideDiameter WHERE InsideDiameterSeriesB IS NULL",
                        connection);
                    await migrateDataCmd2.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                // 迁移失败时记录但不中断程序
                System.Diagnostics.Debug.WriteLine($"数据库迁移警告: {ex.Message}");
            }
        }

        /// <summary>
        /// 检查是否已有数据
        /// </summary>
        public async Task<bool> HasFlangesDataAsync()
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            var command = new SqliteCommand("SELECT COUNT(*) FROM Flanges", connection);
            var result = await command.ExecuteScalarAsync();

            return result != null && Convert.ToInt32(result) > 0;
        }

        /// <summary>
        /// 检查数据库是否存在
        /// </summary>
        public bool DatabaseExists()
        {
            return File.Exists(_databasePath);
        }

        /// <summary>
        /// 获取数据库路径
        /// </summary>
        public string GetDatabasePath()
        {
            return _databasePath;
        }
    }
}
