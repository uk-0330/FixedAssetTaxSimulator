namespace FixedAssetTaxSimulator.Application.Interfaces;

/// <summary>
/// アプリケーションで使用するデータベースを初期化する処理。
/// </summary>
public interface IDatabaseInitializer
{
    /// <summary>
    /// データベースが使用可能な状態になるよう初期化する。
    /// </summary>
    void Initialize();
}