using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using Vroum.App.Common;
using Vroum.Models.Enums;
using Vroum.Services.Paiements;

namespace Vroum.App.ViewModels.Client;

/// <summary>Saisie d'un paiement sur l'une de ses réservations.</summary>
public class PaiementViewModel : ViewModelBase
{
    private readonly PaiementService _paiementService;

    private ReservationPayable? _reservationSelectionnee;
    private string _montantSaisi = string.Empty;
    private ModePaiement _modeSelectionne = ModePaiement.MobileMoney;
    private string _referenceTransaction = string.Empty;
    private string _commentaire = string.Empty;

    public PaiementViewModel(PaiementService paiementService)
    {
        _paiementService = paiementService;

        Reservations = new ObservableCollection<ReservationPayable>();
        ModesPaiement = Enum.GetValues<ModePaiement>();

        CommandePayer = new AsyncRelayCommand(_ => PayerAsync(), _ => ReservationSelectionnee is not null);
        CommandeActualiser = new AsyncRelayCommand(_ => ChargerAsync());
        CommandeSaisirSolde = new RelayCommand(_ => RemplirSoldeRestant());
    }

    public ICommand CommandePayer { get; }

    public ICommand CommandeActualiser { get; }

    public ICommand CommandeSaisirSolde { get; }

    public ObservableCollection<ReservationPayable> Reservations { get; }

    public IReadOnlyList<ModePaiement> ModesPaiement { get; }

    public ReservationPayable? ReservationSelectionnee
    {
        get => _reservationSelectionnee;
        set
        {
            if (SetProperty(ref _reservationSelectionnee, value))
            {
                OnPropertyChanged(nameof(ResteAPayer));
                RemplirSoldeRestant();
            }
        }
    }

    public string MontantSaisi
    {
        get => _montantSaisi;
        set => SetProperty(ref _montantSaisi, value);
    }

    public ModePaiement ModeSelectionne
    {
        get => _modeSelectionne;
        set => SetProperty(ref _modeSelectionne, value);
    }

    public string ReferenceTransaction
    {
        get => _referenceTransaction;
        set => SetProperty(ref _referenceTransaction, value);
    }

    public string Commentaire
    {
        get => _commentaire;
        set => SetProperty(ref _commentaire, value);
    }

    public decimal ResteAPayer => ReservationSelectionnee?.ResteAPayer ?? 0m;

    public override async Task ChargerAsync(object? parametre = null)
    {
        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await ChargerReservationsAsync();
        }
        catch (Exception ex)
        {
            MessageErreur = ex.Message;
        }
        finally
        {
            EstOccupe = false;
        }
    }

    private async Task ChargerReservationsAsync()
    {
        var reservations = await _paiementService.ObtenirReservationsPayablesAsync();

        Reservations.Clear();
        foreach (var reservation in reservations)
        {
            Reservations.Add(reservation);
        }
    }

    private void RemplirSoldeRestant()
        => MontantSaisi = ResteAPayer.ToString("0.##", CultureInfo.CurrentCulture);

    private async Task PayerAsync()
    {
        if (ReservationSelectionnee is null)
        {
            MessageErreur = "Sélectionnez une réservation.";
            return;
        }

        var montant = LireMontant(MontantSaisi);
        if (montant is null)
        {
            MessageErreur = "Le montant saisi n'est pas valide.";
            return;
        }

        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await _paiementService.EnregistrerPaiementAsync(
                ReservationSelectionnee.Id,
                montant.Value,
                ModeSelectionne,
                ReferenceTransaction,
                Commentaire);

            ReferenceTransaction = string.Empty;
            Commentaire = string.Empty;

            await ChargerReservationsAsync();

            MessageInformation = ModeSelectionne == ModePaiement.Virement
                ? "Paiement enregistré en attente de validation par l'agence."
                : "Paiement enregistré. La facture a été mise à jour.";
        }
        catch (Exception ex)
        {
            MessageErreur = ex.Message;
        }
        finally
        {
            EstOccupe = false;
        }
    }

    private static decimal? LireMontant(string saisie)
    {
        if (decimal.TryParse(saisie, NumberStyles.Number, CultureInfo.CurrentCulture, out var montant)
            || decimal.TryParse(saisie, NumberStyles.Number, CultureInfo.InvariantCulture, out montant))
        {
            return montant;
        }

        return null;
    }
}
