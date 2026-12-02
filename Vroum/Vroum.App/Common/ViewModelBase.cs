using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Vroum.App.Common;

/// <summary>Base commune des ViewModels : notification de changement et chargement asynchrone.</summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    private bool _estOccupe;
    private string _messageErreur = string.Empty;
    private string _messageInformation = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool EstOccupe
    {
        get => _estOccupe;
        protected set => SetProperty(ref _estOccupe, value);
    }

    public string MessageErreur
    {
        get => _messageErreur;
        protected set
        {
            if (SetProperty(ref _messageErreur, value))
            {
                OnPropertyChanged(nameof(AAfficherErreur));
            }
        }
    }

    public string MessageInformation
    {
        get => _messageInformation;
        protected set
        {
            if (SetProperty(ref _messageInformation, value))
            {
                OnPropertyChanged(nameof(AAfficherInformation));
            }
        }
    }

    public bool AAfficherErreur => !string.IsNullOrWhiteSpace(MessageErreur);

    public bool AAfficherInformation => !string.IsNullOrWhiteSpace(MessageInformation);

    /// <summary>Appelé par le service de navigation lorsqu'on arrive sur la vue.</summary>
    public virtual Task ChargerAsync(object? parametre = null) => Task.CompletedTask;

    protected void OnPropertyChanged([CallerMemberName] string? nomPropriete = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));

    protected bool SetProperty<T>(ref T champ, T valeur, [CallerMemberName] string? nomPropriete = null)
    {
        if (EqualityComparer<T>.Default.Equals(champ, valeur))
        {
            return false;
        }

        champ = valeur;
        OnPropertyChanged(nomPropriete);
        return true;
    }

    protected void ReinitialiserMessages()
    {
        MessageErreur = string.Empty;
        MessageInformation = string.Empty;
    }

    /// <summary>Exécute une action asynchrone en gérant les indicateurs et les erreurs.</summary>
    protected async Task ExecuterAsync(Func<Task> action, string? messageSucces = null)
    {
        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await action();
            if (messageSucces is not null)
            {
                MessageInformation = messageSucces;
            }
        }
        catch (InvalidOperationException ex)
        {
            MessageErreur = ex.Message;
        }
        catch (Exception ex)
        {
            MessageErreur = $"Une erreur inattendue est survenue : {ex.Message}";
        }
        finally
        {
            EstOccupe = false;
        }
    }
}
