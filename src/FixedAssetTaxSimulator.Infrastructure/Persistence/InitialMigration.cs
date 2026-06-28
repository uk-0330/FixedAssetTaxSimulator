using FixedAssetTaxSimulator.Application.Interfaces;
using Microsoft.Data.Sqlite;

namespace FixedAssetTaxSimulator.Infrastructure.Persistence;

/// <summary>
/// SQLiteデータベースの初期スキーマを作成する。
/// </summary>
public sealed class DatabaseInitializer : IDatabaseInitializer
{
    private readonly string _connectionString;

    /// <summary>
    /// DatabaseInitializerを生成する。
    /// </summary>
    public DatabaseInitializer(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// データベースファイルと初期テーブルを作成する。
    /// </summary>
    public void Initialize()
    {
        EnsureDatabaseDirectoryExists();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        CreateTaxSettingsTable(connection);
    }

    /// <summary>
    /// SQLiteファイルの配置先ディレクトリが存在しない場合は作成する。
    /// </summary>
    private void EnsureDatabaseDirectoryExists()
    {
        var builder = new SqliteConnectionStringBuilder(_connectionString);
        var dataSource = builder.DataSource;

        if (string.IsNullOrWhiteSpace(dataSource) || dataSource.Equals(":memory:", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fullPath = Path.GetFullPath(dataSource);
        var directoryPath = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrWhiteSpace(directoryPath) && !Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }
    }

    /// <summary>
    /// tax_settingsテーブルを作成する。
    /// </summary>
    private static void CreateTaxSettingsTable(SqliteConnection connection)
    {
        const string sql = """
                CREATE TABLE IF NOT EXISTS tax_settings (
                    tax_setting_id INTEGER PRIMARY KEY AUTOINCREMENT,
                    municipality_name TEXT NOT NULL,
                    fiscal_year INTEGER NOT NULL,
                    fixed_asset_tax_rate REAL NOT NULL,
                    city_planning_tax_rate REAL NOT NULL,
                    land_exemption_point INTEGER NOT NULL,
                    house_exemption_point INTEGER NOT NULL,
                    depreciable_exemption_point INTEGER NOT NULL,
                    tax_base_rounding_unit INTEGER NOT NULL,
                    tax_amount_rounding_unit INTEGER NOT NULL,
                    small_residential_fixed_rate REAL NOT NULL,
                    small_residential_city_rate REAL NOT NULL,
                    general_residential_fixed_rate REAL NOT NULL,
                    general_residential_city_rate REAL NOT NULL,
                    depreciable_minimum_rate REAL NOT NULL,
                    note TEXT
            );
            """;

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}