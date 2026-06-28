using System.Windows.Input;

namespace FixedAssetTaxSimulator.Wpf.Commands;

/// <summary>
/// WPFのCommand処理をViewModelから実行するためのCommand。
/// </summary>
public sealed class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Predicate<object?>? _canExecute;

    /// <summary>
    /// RelayCommandを生成する。
    /// </summary>
    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    /// <summary>
    /// Commandを実行できるかどうかを返す。
    /// </summary>
    public bool CanExecute(object? parameter)
    {
        return _canExecute?.Invoke(parameter) ?? true;
    }

    /// <summary>
    /// Commandを実行する。
    /// </summary>
    public void Execute(object? parameter)
    {
        _execute(parameter);
    }

    /// <summary>
    /// 実行可否の変更通知イベント。
    /// </summary>
    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// 実行可否の再評価を通知する。
    /// </summary>
    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}