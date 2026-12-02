using System.Collections.ObjectModel;
using System.Windows.Input;
using Vroum.App.Common;
using Vroum.App.Navigation;
using Vroum.Models.Entities;
using Vroum.Models.Enums;
using Vroum.Services.Paiements;

namespace Vroum.App.ViewModels.Agence;

/// <summary>Suivi des encaissements et des factures pour les agents et administrateurs.</summary>
[ExigeRole(RoleUtilisateur.AgentAgence, RoleUtilisateur.Administrateur)]
public class PaiementsFacturesViewModel : ViewModelBase
{
    private readonly PaiementService _paiementService;

    private Paiement? _paiementSelectionne;
    private string _filtreStatut = "Tous";
    private DateTime _dateDebut = DateTime.Today.AddMonths(-1);
    private DateTime _dateFin = DateTime.Today;
    private string _motifAnnulation = string.Empty;

    public PaiementsFacturesViewModel(PaiementService paiementService)
    {
        _paiementService = paiementService;

        Paiements = new ObservableCollection<Paiement>();
        Factures = new ObservableCollection<Facture>();
        FiltresStatut = new[] { "Tous" }.Concat(Enum.GetNames<StatutPaiement>()).ToList();

        CommandeActualiser = new AsyncRelayCommand(_ => ChargerAsync());
        CommandeValider = new AsyncRelayCommand(
            _ => ValiderAsync(),
            _ => PaiementSelectionne is { Statut: StatutPaiement.EnAttente });
        CommandeAnnuler = new AsyncRelayCommand(
            _ => AnnulerAsync(),
            _ => PaiementSelectionne is not null);
    }

    public ICommand CommandeActualiser { get; }

    public ICommand CommandeValider { get; }

    public ICommand CommandeAnnuler { get; }

    public ObservableCollection<Paiement> Paiements { get; }

    public ObservableCollection<Facture> Factures { get; }

    public IReadOnlyList<string> FiltresStatut { get; }

    public Paiement? PaiementSelectionne
    {
        get => _paiementSelectionne;
        set => SetProperty(ref _paiementSelectionne, value);
    }

    public string FiltreStatut
    {
        get => _filtreStatut;
        set => SetProperty(ref _filtreStatut, value);
    }

    public DateTime DateDebut
    {
        get => _dateDebut;
        set => SetProperty(ref _dateDebut, value);
    }

    public DateTime DateFin
    {
        get => _dateFin;
        set => SetProperty(ref _dateFin, value);
    }

    public string MotifAnnulation
    {
        get => _motifAnnulation;
        set => SetProperty(ref _motifAnnulation, value);
    }

    public decimal TotalEncaisse => Paiements
        .Where(p => p.Statut == StatutPaiement.Valide)
        .Sum(p => p.Montant);

    public override async Task ChargerAsync(object? parametre = null)
    {
        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await RechargerAsync();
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

    private async Task RechargerAsync()
    {
        var statut = Enum.TryParse<StatutPaiement>(FiltreStatut, out var statutFiltre)
            ? statutFiltre
            : (StatutPaiement?)null;

        var paiements = await _paiementService.ObtenirPaiementsAsync(DateDebut, DateFin, statut);
        var factures = await _paiementService.ObtenirFacturesAsync();

        Paiements.Clear();
        foreach (var paiement in paiements)
        {
            Paiements.Add(paiement);
        }

        Factures.Clear();
        foreach (var facture in factures)
        {
            Factures.Add(facture);
        }

        OnPropertyChanged(nameof(TotalEncaisse));
    }

    private async Task ValiderAsync()
    {
        if (PaiementSelectionne is null)
        {
            return;
        }

        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await _paiementService.ValiderPaiementAsync(PaiementSelectionne.Id);
            await RechargerAsync();
            MessageInformation = "Le paiement a été validé.";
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

    private async Task AnnulerAsync()
    {
        if (PaiementSelectionne is null)
        {
            return;
        }

        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await _paiementService.AnnulerPaiementAsync(PaiementSelectionne.Id, MotifAnnulation);
            MotifAnnulation = string.Empty;
            await RechargerAsync();
            MessageInformation = "Le paiement a été annulé.";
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
}
