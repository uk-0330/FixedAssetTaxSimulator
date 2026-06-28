using System.Windows;
using FixedAssetTaxSimulator.Application.Interfaces;
using FixedAssetTaxSimulator.Application.Models;
using FixedAssetTaxSimulator.Infrastructure.Persistence;
using FixedAssetTaxSimulator.Infrastructure.Repository;
using FixedAssetTaxSimulator.Wpf.ViewModels;
using FixedAssetTaxSimulator.Wpf.Views;
using Microsoft.Extensions.DependencyInjection;

namespace FixedAssetTaxSimulator.Wpf;

/// <summary>
/// WPFアプリケーションの起動処理とWindow表示を管理する。
/// </summary>
public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;

    /// <summary>
    /// アプリケーション起動時にDIコンテナを構築し、MainWindowを表示する。
    /// </summary>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        ConfigureServices(services);

        _serviceProvider = services.BuildServiceProvider();

        GetService<IStartupModel>().Startup();

        ShowMainWindow();
    }

    /// <summary>
    /// DIコンテナへ依存関係を登録する。
    /// </summary>
    private static void ConfigureServices(IServiceCollection services)
    {
        const string connectionString = "Data Source=file.db";

        services.AddSingleton<IDatabaseInitializer>(serviceProvider =>
            new DatabaseInitializer(connectionString));

        services.AddSingleton<ITaxSettingRepository>(serviceProvider =>
            new TaxSettingRepository(connectionString));

        services.AddSingleton<IStartupModel, StartupModel>();

        services.AddSingleton<ISessionModel>(serviceProvider =>
        {
            var startupModel = serviceProvider.GetRequiredService<IStartupModel>();
            return startupModel.Startup();
        });

        services.AddTransient<MainWindow>();
        services.AddTransient<MainWindowVM>();

        services.AddTransient<TaxSettingDisplayWindow>();
        services.AddTransient<TaxSettingDisplayWindowVM>();

        services.AddTransient<TaxSettingEditWindow>();
        services.AddTransient<TaxSettingEditWindowVM>();
    }

    /// <summary>
    /// MainWindowを生成し、ViewModelをDataContextに設定して表示する。
    /// </summary>
    private void ShowMainWindow()
    {
        var window = GetService<MainWindow>();
        var viewModel = GetService<MainWindowVM>();

        viewModel.OpenTaxSettingRequested += OnOpenTaxSettingRequested;

        window.DataContext = viewModel;

        window.Closed += (_, _) =>
        {
            viewModel.OpenTaxSettingRequested -= OnOpenTaxSettingRequested;
        };

        MainWindow = window;
        window.Show();
    }

    /// <summary>
    /// 税設定表示Windowを表示する。
    /// </summary>
    private void OnOpenTaxSettingRequested()
    {
        var owner = MainWindow;
        ShowTaxSettingDisplayWindow(owner);
    }

    /// <summary>
    /// 税設定表示Windowを生成し、ViewModelをDataContextに設定して表示する。
    /// </summary>
    private bool? ShowTaxSettingDisplayWindow(Window? owner)
    {
        var window = GetService<TaxSettingDisplayWindow>();
        var viewModel = GetService<TaxSettingDisplayWindowVM>();

        viewModel.LoadTaxSetting();

        viewModel.EditRequested += OnEditRequested;
        viewModel.CloseRequested += OnCloseRequested;

        window.DataContext = viewModel;
        window.Owner = owner;

        window.Closed += (_, _) =>
        {
            viewModel.EditRequested -= OnEditRequested;
            viewModel.CloseRequested -= OnCloseRequested;
        };

        return window.ShowDialog();

        void OnEditRequested()
        {
            var result = ShowTaxSettingEditWindow(window);

            if (result == true)
            {
                viewModel.LoadTaxSetting();
            }
        }

        void OnCloseRequested()
        {
            window.Close();
        }
    }

    /// <summary>
    /// 税設定編集Windowを生成し、ViewModelをDataContextに設定して表示する。
    /// </summary>
    private bool? ShowTaxSettingEditWindow(Window? owner)
    {
        var window = GetService<TaxSettingEditWindow>();
        var viewModel = GetService<TaxSettingEditWindowVM>();

        viewModel.LoadTaxSetting();

        viewModel.CloseRequested += OnCloseRequested;

        window.DataContext = viewModel;
        window.Owner = owner;

        window.Closed += (_, _) =>
        {
            viewModel.CloseRequested -= OnCloseRequested;
        };

        return window.ShowDialog();

        void OnCloseRequested(bool? dialogResult)
        {
            window.DialogResult = dialogResult;
        }
    }

    /// <summary>
    /// DIコンテナからサービスを取得する。
    /// </summary>
    private T GetService<T>() where T : notnull
    {
        if (_serviceProvider is null)
        {
            throw new InvalidOperationException("DIコンテナが初期化されていません。");
        }

        return _serviceProvider.GetRequiredService<T>();
    }

    /// <summary>
    /// アプリケーション終了時にDIコンテナを破棄する。
    /// </summary>
    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}