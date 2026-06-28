using FixedAssetTaxSimulator.Application.Interfaces;
using FixedAssetTaxSimulator.Domain.Entities;

namespace FixedAssetTaxSimulator.Application.Models;

/// <summary>
/// 画面側からRepositoryを利用するための操作窓口。
/// </summary>
public sealed class SessionModel : ISessionModel
{
    /// <summary>
    /// 税設定Repository。
    /// </summary>
    public ITaxSettingRepository TaxSettingRepository { get; }

    /// <summary>
    /// SessionModelを生成する。
    /// </summary>
    public SessionModel(ITaxSettingRepository taxSettingRepository)
    {
        TaxSettingRepository = taxSettingRepository;
    }

    /// <summary>
    /// 税設定を取得する。
    /// </summary>
    public TaxSetting? GetTaxSetting()
    {
        return TaxSettingRepository.GetTaxSetting();
    }

    /// <summary>
    /// 税設定を保存する。
    /// </summary>
    public void SaveTaxSetting(TaxSetting taxSetting)
    {
        TaxSettingRepository.SaveTaxSetting(taxSetting);
    }
}