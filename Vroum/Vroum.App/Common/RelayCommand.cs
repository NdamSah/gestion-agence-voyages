using System.Windows.Input;

namespace Vroum.App.Common;

/// <summary>Commande synchrone simple.</summary>
public class RelayCommand : ICommand
{
    private readonly Action<object?> _executer;
    private readonly Func<object?, bool>? _peutExecuter;

    public RelayCommand(Action<object?> executer, Func<object?, bool>? peutExecuter = null)
    {
        _executer = executer ?? throw new ArgumentNullException(nameof(executer));
        _peutExecuter = peutExecuter;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parametre) => _peutExecuter?.Invoke(parametre) ?? true;

    public void Execute(object? parametre) => _executer(parametre);
}

/// <summary>Commande asynchrone : empêche les doubles exécutions pendant le traitement.</summary>
public class AsyncRelayCommand : ICommand
{
    private readonly Func<object?, Task> _executer;
    private readonly Func<object?, bool>? _peutExecuter;
    private bool _enExecution;

    public AsyncRelayCommand(Func<object?, Task> executer, Func<object?, bool>? peutExecuter = null)
    {
        _executer = executer ?? throw new ArgumentNullException(nameof(executer));
        _peutExecuter = peutExecuter;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parametre)
        => !_enExecution && (_peutExecuter?.Invoke(parametre) ?? true);

    public async void Execute(object? parametre)
    {
        if (!CanExecute(parametre))
        {
            return;
        }

        _enExecution = true;
        CommandManager.InvalidateRequerySuggested();

        try
        {
            await _executer(parametre);
        }
        finally
        {
            _enExecution = false;
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
