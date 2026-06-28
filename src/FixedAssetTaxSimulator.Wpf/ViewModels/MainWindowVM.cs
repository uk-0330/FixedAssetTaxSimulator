using FixedAssetTaxSimulator.Wpf.Commands;
using System.Windows.Input;

namespace FixedAssetTaxSimulator.Wpf.ViewModels;

/// <summary>
/// MainWindowの操作を管理するViewModel。
/// </summary>
public sealed class MainWindowVM : ViewModelBase
{
    /// <summary>
    /// 税設定表示Windowの表示を要求する。
    /// </summary>
    public event Action? OpenTaxSettingRequested;

    /// <summary>
    /// 税設定表示Windowを開くCommand。
    /// </summary>
    public ICommand OpenTaxSettingCommand { get; }

    /// <summary>
    /// MainWindowVMを生成する。
    /// </summary>
    public MainWindowVM()
    {
        OpenTaxSettingCommand = new RelayCommand(_ =>
        {
            OpenTaxSettingRequested?.Invoke();
        });
    }
}