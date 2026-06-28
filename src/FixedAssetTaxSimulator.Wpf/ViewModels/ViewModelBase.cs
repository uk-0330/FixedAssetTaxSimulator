using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FixedAssetTaxSimulator.Wpf.ViewModels;

/// <summary>
/// ViewModel共通の変更通知処理を提供する。
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    /// <summary>
    /// プロパティ変更通知イベント。
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// プロパティの変更を画面へ通知する。
    /// </summary>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}