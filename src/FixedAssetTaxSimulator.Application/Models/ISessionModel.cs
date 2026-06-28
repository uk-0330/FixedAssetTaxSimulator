using FixedAssetTaxSimulator.Application.Interfaces;
using FixedAssetTaxSimulator.Domain.Entities;

namespace FixedAssetTaxSimulator.Application.Models;

/// <summary>
/// 画面側から使用するアプリケーション操作の窓口。
/// </summary>
public interface ISessionModel
{
    /// <summary>
    /// 税設定Repository。
    /// </summary>
    ITaxSettingRepository TaxSettingRepository { get; }

    /// <summary>
    /// 税設定を取得する。
    /// </summary>
    TaxSetting? GetTaxSetting();

    /// <summary>
    /// 税設定を保存する。
    /// </summary>
    void SaveTaxSetting(TaxSetting taxSetting);
}