namespace FixedAssetTaxSimulator.Domain.Entities;

/// <summary>
/// 固定資産税・都市計画税の計算に使用する税設定を表す。
/// </summary>
public sealed class TaxSetting
{
    /// <summary>
    /// 税設定ID。
    /// </summary>
    public int TaxSettingId { get; }

    /// <summary>
    /// 自治体名。
    /// </summary>
    public string MunicipalityName { get; }

    /// <summary>
    /// 課税年度。
    /// </summary>
    public int FiscalYear { get; }

    /// <summary>
    /// 固定資産税率。
    /// </summary>
    public decimal FixedAssetTaxRate { get; }

    /// <summary>
    /// 都市計画税率。
    /// </summary>
    public decimal CityPlanningTaxRate { get; }

    /// <summary>
    /// 土地の免税点。
    /// </summary>
    public long LandExemptionPoint { get; }

    /// <summary>
    /// 家屋の免税点。
    /// </summary>
    public long HouseExemptionPoint { get; }

    /// <summary>
    /// 償却資産の免税点。
    /// </summary>
    public long DepreciableExemptionPoint { get; }

    /// <summary>
    /// 課税標準額の端数処理単位。
    /// </summary>
    public int TaxBaseRoundingUnit { get; }

    /// <summary>
    /// 税額の端数処理単位。
    /// </summary>
    public int TaxAmountRoundingUnit { get; }

    /// <summary>
    /// 小規模住宅用地に適用する固定資産税の特例率。
    /// </summary>
    public decimal SmallResidentialFixedRate { get; }

    /// <summary>
    /// 小規模住宅用地に適用する都市計画税の特例率。
    /// </summary>
    public decimal SmallResidentialCityRate { get; }

    /// <summary>
    /// 一般住宅用地に適用する固定資産税の特例率。
    /// </summary>
    public decimal GeneralResidentialFixedRate { get; }

    /// <summary>
    /// 一般住宅用地に適用する都市計画税の特例率。
    /// </summary>
    public decimal GeneralResidentialCityRate { get; }

    /// <summary>
    /// 償却資産評価額の下限率。
    /// </summary>
    public decimal DepreciableMinimumRate { get; }

    /// <summary>
    /// 税設定に関する補足情報。
    /// </summary>
    public string? Note { get; }

    /// <summary>
    /// 税設定を生成する。
    /// </summary>
    public TaxSetting(
        int taxSettingId,
        string municipalityName,
        int fiscalYear,
        decimal fixedAssetTaxRate,
        decimal cityPlanningTaxRate,
        long landExemptionPoint,
        long houseExemptionPoint,
        long depreciableExemptionPoint,
        int taxBaseRoundingUnit,
        int taxAmountRoundingUnit,
        decimal smallResidentialFixedRate,
        decimal smallResidentialCityRate,
        decimal generalResidentialFixedRate,
        decimal generalResidentialCityRate,
        decimal depreciableMinimumRate,
        string? note)
    {
        TaxSettingId = taxSettingId;
        MunicipalityName = municipalityName;
        FiscalYear = fiscalYear;
        FixedAssetTaxRate = fixedAssetTaxRate;
        CityPlanningTaxRate = cityPlanningTaxRate;
        LandExemptionPoint = landExemptionPoint;
        HouseExemptionPoint = houseExemptionPoint;
        DepreciableExemptionPoint = depreciableExemptionPoint;
        TaxBaseRoundingUnit = taxBaseRoundingUnit;
        TaxAmountRoundingUnit = taxAmountRoundingUnit;
        SmallResidentialFixedRate = smallResidentialFixedRate;
        SmallResidentialCityRate = smallResidentialCityRate;
        GeneralResidentialFixedRate = generalResidentialFixedRate;
        GeneralResidentialCityRate = generalResidentialCityRate;
        DepreciableMinimumRate = depreciableMinimumRate;
        Note = note;
    }
}