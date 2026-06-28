using FixedAssetTaxSimulator.Application.Interfaces;
using FixedAssetTaxSimulator.Domain.Entities;
using Microsoft.Data.Sqlite;

namespace FixedAssetTaxSimulator.Infrastructure.Repository;

/// <summary>
/// SQLiteのtax_settingsテーブルを読み書きするRepository。
/// </summary>
public sealed class TaxSettingRepository : ITaxSettingRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Repositoryを生成する。
    /// </summary>
    public TaxSettingRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// SQLite接続を生成する。
    /// </summary>
    private SqliteConnection CreateConnection()
    {
        return new SqliteConnection(_connectionString);
    }

    /// <summary>
    /// tax_settingsテーブルから税設定を1件取得する。
    /// </summary>
    public TaxSetting? GetTaxSetting()
    {
        using var connection = CreateConnection();
        connection.Open();

        const string sql = @"
SELECT
    tax_setting_id,
    municipality_name,
    fiscal_year,
    fixed_asset_tax_rate,
    city_planning_tax_rate,
    land_exemption_point,
    house_exemption_point,
    depreciable_exemption_point,
    tax_base_rounding_unit,
    tax_amount_rounding_unit,
    small_residential_fixed_rate,
    small_residential_city_rate,
    general_residential_fixed_rate,
    general_residential_city_rate,
    depreciable_minimum_rate,
    note
FROM tax_settings
ORDER BY tax_setting_id
LIMIT 1;
";

        using var command = connection.CreateCommand();
        command.CommandText = sql;

        using var reader = command.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

        return new TaxSetting(
            taxSettingId: Convert.ToInt32(reader["tax_setting_id"]),
            municipalityName: Convert.ToString(reader["municipality_name"]) ?? string.Empty,
            fiscalYear: Convert.ToInt32(reader["fiscal_year"]),
            fixedAssetTaxRate: Convert.ToDecimal(reader["fixed_asset_tax_rate"]),
            cityPlanningTaxRate: Convert.ToDecimal(reader["city_planning_tax_rate"]),
            landExemptionPoint: Convert.ToInt64(reader["land_exemption_point"]),
            houseExemptionPoint: Convert.ToInt64(reader["house_exemption_point"]),
            depreciableExemptionPoint: Convert.ToInt64(reader["depreciable_exemption_point"]),
            taxBaseRoundingUnit: Convert.ToInt32(reader["tax_base_rounding_unit"]),
            taxAmountRoundingUnit: Convert.ToInt32(reader["tax_amount_rounding_unit"]),
            smallResidentialFixedRate: Convert.ToDecimal(reader["small_residential_fixed_rate"]),
            smallResidentialCityRate: Convert.ToDecimal(reader["small_residential_city_rate"]),
            generalResidentialFixedRate: Convert.ToDecimal(reader["general_residential_fixed_rate"]),
            generalResidentialCityRate: Convert.ToDecimal(reader["general_residential_city_rate"]),
            depreciableMinimumRate: Convert.ToDecimal(reader["depreciable_minimum_rate"]),
            note: reader["note"] == DBNull.Value ? null : Convert.ToString(reader["note"])
        );
    }

    /// <summary>
    /// tax_settingsテーブルへ税設定を保存する。
    /// </summary>
    public void SaveTaxSetting(TaxSetting taxSetting)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            if (taxSetting.TaxSettingId > 0)
            {
                var updatedCount = UpdateTaxSetting(connection, transaction, taxSetting);

                if (updatedCount > 0)
                {
                    transaction.Commit();
                    return;
                }
            }

            InsertTaxSetting(connection, transaction, taxSetting);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    /// <summary>
    /// 税設定を更新する。
    /// </summary>
    private static int UpdateTaxSetting(
        SqliteConnection connection,
        SqliteTransaction transaction,
        TaxSetting taxSetting)
    {
        const string sql = @"
UPDATE tax_settings
SET
    municipality_name = $municipality_name,
    fiscal_year = $fiscal_year,
    fixed_asset_tax_rate = $fixed_asset_tax_rate,
    city_planning_tax_rate = $city_planning_tax_rate,
    land_exemption_point = $land_exemption_point,
    house_exemption_point = $house_exemption_point,
    depreciable_exemption_point = $depreciable_exemption_point,
    tax_base_rounding_unit = $tax_base_rounding_unit,
    tax_amount_rounding_unit = $tax_amount_rounding_unit,
    small_residential_fixed_rate = $small_residential_fixed_rate,
    small_residential_city_rate = $small_residential_city_rate,
    general_residential_fixed_rate = $general_residential_fixed_rate,
    general_residential_city_rate = $general_residential_city_rate,
    depreciable_minimum_rate = $depreciable_minimum_rate,
    note = $note
WHERE tax_setting_id = $tax_setting_id;
";

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;

        AddParameters(command, taxSetting);

        return command.ExecuteNonQuery();
    }

    /// <summary>
    /// 税設定を追加する。
    /// </summary>
    private static void InsertTaxSetting(
        SqliteConnection connection,
        SqliteTransaction transaction,
        TaxSetting taxSetting)
    {
        const string sql = @"
INSERT INTO tax_settings (
    municipality_name,
    fiscal_year,
    fixed_asset_tax_rate,
    city_planning_tax_rate,
    land_exemption_point,
    house_exemption_point,
    depreciable_exemption_point,
    tax_base_rounding_unit,
    tax_amount_rounding_unit,
    small_residential_fixed_rate,
    small_residential_city_rate,
    general_residential_fixed_rate,
    general_residential_city_rate,
    depreciable_minimum_rate,
    note
) VALUES (
    $municipality_name,
    $fiscal_year,
    $fixed_asset_tax_rate,
    $city_planning_tax_rate,
    $land_exemption_point,
    $house_exemption_point,
    $depreciable_exemption_point,
    $tax_base_rounding_unit,
    $tax_amount_rounding_unit,
    $small_residential_fixed_rate,
    $small_residential_city_rate,
    $general_residential_fixed_rate,
    $general_residential_city_rate,
    $depreciable_minimum_rate,
    $note
);
";

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;

        AddParameters(command, taxSetting);

        command.ExecuteNonQuery();
    }

    /// <summary>
    /// SQLパラメータを設定する。
    /// </summary>
    private static void AddParameters(SqliteCommand command, TaxSetting taxSetting)
    {
        command.Parameters.AddWithValue("$tax_setting_id", taxSetting.TaxSettingId);
        command.Parameters.AddWithValue("$municipality_name", taxSetting.MunicipalityName);
        command.Parameters.AddWithValue("$fiscal_year", taxSetting.FiscalYear);
        command.Parameters.AddWithValue("$fixed_asset_tax_rate", Convert.ToDouble(taxSetting.FixedAssetTaxRate));
        command.Parameters.AddWithValue("$city_planning_tax_rate", Convert.ToDouble(taxSetting.CityPlanningTaxRate));
        command.Parameters.AddWithValue("$land_exemption_point", taxSetting.LandExemptionPoint);
        command.Parameters.AddWithValue("$house_exemption_point", taxSetting.HouseExemptionPoint);
        command.Parameters.AddWithValue("$depreciable_exemption_point", taxSetting.DepreciableExemptionPoint);
        command.Parameters.AddWithValue("$tax_base_rounding_unit", taxSetting.TaxBaseRoundingUnit);
        command.Parameters.AddWithValue("$tax_amount_rounding_unit", taxSetting.TaxAmountRoundingUnit);
        command.Parameters.AddWithValue("$small_residential_fixed_rate", Convert.ToDouble(taxSetting.SmallResidentialFixedRate));
        command.Parameters.AddWithValue("$small_residential_city_rate", Convert.ToDouble(taxSetting.SmallResidentialCityRate));
        command.Parameters.AddWithValue("$general_residential_fixed_rate", Convert.ToDouble(taxSetting.GeneralResidentialFixedRate));
        command.Parameters.AddWithValue("$general_residential_city_rate", Convert.ToDouble(taxSetting.GeneralResidentialCityRate));
        command.Parameters.AddWithValue("$depreciable_minimum_rate", Convert.ToDouble(taxSetting.DepreciableMinimumRate));
        command.Parameters.AddWithValue("$note", string.IsNullOrWhiteSpace(taxSetting.Note) ? DBNull.Value : taxSetting.Note);
    }
}