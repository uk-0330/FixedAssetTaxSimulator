using FixedAssetTaxSimulator.Domain.Entities;

namespace FixedAssetTaxSimulator.Application.Interfaces;

/// <summary>
/// 税設定の取得と保存を行うRepository。
/// </summary>
public interface ITaxSettingRepository
{
    /// <summary>
    /// 税設定を取得する。
    /// </summary>
    /// <returns>
    /// 税設定が存在する場合は税設定を返す。
    /// 存在しない場合は null を返す。
    /// </returns>
    TaxSetting? GetTaxSetting();

    /// <summary>
    /// 税設定を保存する。
    /// </summary>
    void SaveTaxSetting(TaxSetting taxSetting);
}