namespace FixedAssetTaxSimulator.Application.Models;

/// <summary>
/// アプリケーション起動時の初期化処理を管理するModel。
/// </summary>
public interface IStartupModel
{
    /// <summary>
    /// 起動処理を実行し、画面側で使用するSessionModelを生成する。
    /// </summary>
    ISessionModel Startup();
}