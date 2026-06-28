using FixedAssetTaxSimulator.Application.Interfaces;

namespace FixedAssetTaxSimulator.Application.Models;

/// <summary>
/// アプリケーション起動時の初期化処理を管理するModel。
/// </summary>
public sealed class StartupModel : IStartupModel
{
    private readonly IDatabaseInitializer _databaseInitializer;
    private readonly ITaxSettingRepository _taxSettingRepository;
    private readonly object _lockObject = new();

    private ISessionModel? _sessionModel;

    /// <summary>
    /// StartupModelを生成する。
    /// </summary>
    public StartupModel(IDatabaseInitializer databaseInitializer, ITaxSettingRepository taxSettingRepository)
    {
        _databaseInitializer = databaseInitializer;
        _taxSettingRepository = taxSettingRepository;
    }

    /// <summary>
    /// 起動処理を実行し、画面側で使用するSessionModelを生成する。
    /// </summary>
    public ISessionModel Startup()
    {
        _databaseInitializer.Initialize();

        _sessionModel = new SessionModel(_taxSettingRepository);
        return _sessionModel;
    }
}