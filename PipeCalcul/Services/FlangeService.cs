using Microsoft.Data.Sqlite;
using PipeCalcul.Models;
using PipeCalcul.Data;
using System.Data;

namespace PipeCalcul.Services
{
    /// <summary>
    /// 法兰服务实现
    /// </summary>
    public class FlangeService : IFlangeService
    {
        private readonly DatabaseContext _db;

        public FlangeService(DatabaseContext db)
        {
            _db = db;
        }

        public async Task<List<Flange>> GetAllFlangesAsync()
        {
            var flanges = new List<Flange>();

            using var connection = _db.GetConnection();
            await connection.OpenAsync();

            var command = new SqliteCommand("SELECT * FROM Flanges ORDER BY NominalDiameter, PressureRating", connection);
            
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                flanges.Add(MapFlange(reader));
            }

            return flanges;
        }

        public async Task<List<Flange>> GetFlangesByStandardAsync(string standard)
        {
            var flanges = new List<Flange>();

            using var connection = _db.GetConnection();
            await connection.OpenAsync();

            var command = new SqliteCommand(
                "SELECT * FROM Flanges WHERE Standard = @Standard ORDER BY NominalDiameter", connection);
            command.Parameters.AddWithValue("@Standard", standard);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                flanges.Add(MapFlange(reader));
            }

            return flanges;
        }

        public async Task<List<Flange>> GetFlangesByPressureAsync(string pressureRating)
        {
            var flanges = new List<Flange>();

            using var connection = _db.GetConnection();
            await connection.OpenAsync();

            var command = new SqliteCommand(
                "SELECT * FROM Flanges WHERE PressureRating = @PressureRating ORDER BY NominalDiameter", connection);
            command.Parameters.AddWithValue("@PressureRating", pressureRating);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                flanges.Add(MapFlange(reader));
            }

            return flanges;
        }

        public async Task<List<Flange>> GetFlangesByDiameterAsync(int nominalDiameter)
        {
            var flanges = new List<Flange>();

            using var connection = _db.GetConnection();
            await connection.OpenAsync();

            var command = new SqliteCommand(
                "SELECT * FROM Flanges WHERE NominalDiameter = @NominalDiameter ORDER BY PressureRating", connection);
            command.Parameters.AddWithValue("@NominalDiameter", nominalDiameter);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                flanges.Add(MapFlange(reader));
            }

            return flanges;
        }

        public async Task<List<Flange>> SearchFlangesAsync(string? standard, string? pressureRating, int? diameter, string? flangeType, string? sealingFaceType)
        {
            var flanges = new List<Flange>();
            
            using var connection = _db.GetConnection();
            await connection.OpenAsync();

            var sql = "SELECT * FROM Flanges WHERE 1=1";
            var parameters = new List<SqliteParameter>();

            if (!string.IsNullOrWhiteSpace(standard))
            {
                sql += " AND Standard = @Standard";
                parameters.Add(new SqliteParameter("@Standard", standard));
            }

            if (!string.IsNullOrWhiteSpace(pressureRating))
            {
                sql += " AND PressureRating = @PressureRating";
                parameters.Add(new SqliteParameter("@PressureRating", pressureRating));
            }

            if (diameter.HasValue)
            {
                sql += " AND NominalDiameter = @NominalDiameter";
                parameters.Add(new SqliteParameter("@NominalDiameter", diameter.Value));
            }

            if (!string.IsNullOrWhiteSpace(flangeType))
            {
                sql += " AND FlangeType = @FlangeType";
                parameters.Add(new SqliteParameter("@FlangeType", flangeType));
            }

            if (!string.IsNullOrWhiteSpace(sealingFaceType))
            {
                sql += " AND SealingFaceType = @SealingFaceType";
                parameters.Add(new SqliteParameter("@SealingFaceType", sealingFaceType));
            }

            sql += " ORDER BY NominalDiameter, PressureRating";

            var command = new SqliteCommand(sql, connection);
            command.Parameters.AddRange(parameters.ToArray());

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                flanges.Add(MapFlange(reader));
            }

            return flanges;
        }

        public async Task<bool> AddFlangeAsync(Flange flange)
        {
            using var connection = _db.GetConnection();
            await connection.OpenAsync();

            var sql = @"
                INSERT INTO Flanges (Standard, PressureRating, NominalDiameter, FlangeType, SealingFaceType,
                                     OutsideDiameter, BoltCircleDiameter, BoltHoleDiameter, 
                                     BoltCount, FlangeThickness, InsideDiameterSeriesA, InsideDiameterSeriesB, 
                                     FlangeHeight, SealingFaceDiameter, SealingFaceHeight,
                                     NeckOutsideDiameter, NeckHeight, Remark)
                VALUES (@Standard, @PressureRating, @NominalDiameter, @FlangeType, @SealingFaceType,
                        @OutsideDiameter, @BoltCircleDiameter, @BoltHoleDiameter, 
                        @BoltCount, @FlangeThickness, @InsideDiameterSeriesA, @InsideDiameterSeriesB, 
                        @FlangeHeight, @SealingFaceDiameter, @SealingFaceHeight,
                        @NeckOutsideDiameter, @NeckHeight, @Remark)";

            var command = new SqliteCommand(sql, connection);
            AddFlangeParameters(command, flange);

            var result = await command.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<int> ImportFlangesAsync(List<Flange> flanges)
        {
            using var connection = _db.GetConnection();
            await connection.OpenAsync();

            var sql = @"
                INSERT INTO Flanges (Standard, PressureRating, NominalDiameter, FlangeType, SealingFaceType,
                                     OutsideDiameter, BoltCircleDiameter, BoltHoleDiameter, 
                                     BoltCount, FlangeThickness, InsideDiameterSeriesA, InsideDiameterSeriesB, 
                                     FlangeHeight, SealingFaceDiameter, SealingFaceHeight,
                                     NeckOutsideDiameter, NeckHeight, Remark)
                VALUES (@Standard, @PressureRating, @NominalDiameter, @FlangeType, @SealingFaceType,
                        @OutsideDiameter, @BoltCircleDiameter, @BoltHoleDiameter, 
                        @BoltCount, @FlangeThickness, @InsideDiameterSeriesA, @InsideDiameterSeriesB, 
                        @FlangeHeight, @SealingFaceDiameter, @SealingFaceHeight,
                        @NeckOutsideDiameter, @NeckHeight, @Remark)";

            int count = 0;
            foreach (var flange in flanges)
            {
                var command = new SqliteCommand(sql, connection);
                AddFlangeParameters(command, flange);
                count += await command.ExecuteNonQueryAsync();
            }

            return count;
        }

        public async Task<List<string>> GetStandardsAsync()
        {
            var standards = new List<string>();

            using var connection = _db.GetConnection();
            await connection.OpenAsync();

            var command = new SqliteCommand("SELECT DISTINCT Standard FROM Flanges ORDER BY Standard", connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                standards.Add(reader.GetString(0));
            }

            return standards;
        }

        public async Task<List<string>> GetPressureRatingsAsync()
        {
            var ratings = new List<string>();

            using var connection = _db.GetConnection();
            await connection.OpenAsync();

            var command = new SqliteCommand("SELECT DISTINCT PressureRating FROM Flanges ORDER BY PressureRating", connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                ratings.Add(reader.GetString(0));
            }

            return ratings;
        }

        public async Task<List<string>> GetSealingFaceTypesAsync()
        {
            var types = new List<string>();

            using var connection = _db.GetConnection();
            await connection.OpenAsync();

            var command = new SqliteCommand("SELECT DISTINCT SealingFaceType FROM Flanges WHERE SealingFaceType IS NOT NULL AND SealingFaceType != '' ORDER BY SealingFaceType", connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                types.Add(reader.GetString(0));
            }

            return types;
        }

        private Flange MapFlange(SqliteDataReader reader)
        {
            return new Flange
            {
                Id = reader.GetInt32(0),
                Standard = reader.GetString(1),
                PressureRating = reader.GetString(2),
                NominalDiameter = reader.GetInt32(3),
                FlangeType = reader.GetString(4),
                SealingFaceType = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                OutsideDiameter = reader.GetDouble(6),
                BoltCircleDiameter = reader.GetDouble(7),
                BoltHoleDiameter = reader.GetDouble(8),
                BoltCount = reader.GetInt32(9),
                FlangeThickness = reader.GetDouble(10),
                InsideDiameterSeriesA = reader.GetDouble(11),
                InsideDiameterSeriesB = reader.GetDouble(12),
                FlangeHeight = reader.IsDBNull(13) ? 0 : reader.GetDouble(13),
                SealingFaceDiameter = reader.IsDBNull(14) ? 0 : reader.GetDouble(14),
                SealingFaceHeight = reader.IsDBNull(15) ? 0 : reader.GetDouble(15),
                NeckOutsideDiameter = reader.IsDBNull(16) ? (double?)null : reader.GetDouble(16),
                NeckHeight = reader.IsDBNull(17) ? (double?)null : reader.GetDouble(17),
                Remark = reader.IsDBNull(18) ? null : reader.GetString(18)
            };
        }

        private void AddFlangeParameters(SqliteCommand command, Flange flange)
        {
            command.Parameters.AddWithValue("@Standard", flange.Standard);
            command.Parameters.AddWithValue("@PressureRating", flange.PressureRating);
            command.Parameters.AddWithValue("@NominalDiameter", flange.NominalDiameter);
            command.Parameters.AddWithValue("@FlangeType", flange.FlangeType);
            command.Parameters.AddWithValue("@SealingFaceType", flange.SealingFaceType ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@OutsideDiameter", flange.OutsideDiameter);
            command.Parameters.AddWithValue("@BoltCircleDiameter", flange.BoltCircleDiameter);
            command.Parameters.AddWithValue("@BoltHoleDiameter", flange.BoltHoleDiameter);
            command.Parameters.AddWithValue("@BoltCount", flange.BoltCount);
            command.Parameters.AddWithValue("@FlangeThickness", flange.FlangeThickness);
            command.Parameters.AddWithValue("@InsideDiameterSeriesA", flange.InsideDiameterSeriesA);
            command.Parameters.AddWithValue("@InsideDiameterSeriesB", flange.InsideDiameterSeriesB);
            command.Parameters.AddWithValue("@FlangeHeight", flange.FlangeHeight);
            command.Parameters.AddWithValue("@SealingFaceDiameter", flange.SealingFaceDiameter);
            command.Parameters.AddWithValue("@SealingFaceHeight", flange.SealingFaceHeight);
            command.Parameters.AddWithValue("@NeckOutsideDiameter", flange.NeckOutsideDiameter ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@NeckHeight", flange.NeckHeight ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Remark", flange.Remark ?? (object)DBNull.Value);
        }
    }
}
