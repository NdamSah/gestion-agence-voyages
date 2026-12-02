using System.Collections.ObjectModel;
using System.Windows.Input;
using Vroum.App.Common;
using Vroum.App.Navigation;
using Vroum.Models.Enums;
using Vroum.Services.Statistiques;

namespace Vroum.App.ViewModels.Agence;

/// <summary>Indicateurs de gestion : chiffre d'affaires, occupation et classements.</summary>
[ExigeRole(RoleUtilisateur.AgentAgence, RoleUtilisateur.Administrateur)]
public class TableauDeBordViewModel : ViewModelBase
{
    private readonly StatistiqueService _statistiqueService;

    private DateTime _dateDebut = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
    private DateTime _dateFin = DateTime.Today;
    private decimal _chiffreAffaires;
    private int _nombrePaiements;
    private decimal _panierMoyen;
    private int _nombreReservations;
    private double _tauxOccupation;

    public TableauDeBordViewModel(StatistiqueService statistiqueService)
    {
        _statistiqueService = statistiqueService;

        RevenusParMois = new ObservableCollection<PointRevenu>();
        RepartitionParMode = new ObservableCollection<RepartitionPaiement>();
        ProgrammesRentables = new ObservableCollection<ProgrammeRentable>();

        CommandeActualiser = new AsyncRelayCommand(_ => ChargerAsync());
    }

    public ICommand CommandeActualiser { get; }

    public ObservableCollection<PointRevenu> RevenusParMois { get; }

    public ObservableCollection<RepartitionPaiement> RepartitionParMode { get; }

    public ObservableCollection<ProgrammeRentable> ProgrammesRentables { get; }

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

    public decimal ChiffreAffaires
    {
        get => _chiffreAffaires;
        private set => SetProperty(ref _chiffreAffaires, value);
    }

    public int NombrePaiements
    {
        get => _nombrePaiements;
        private set => SetProperty(ref _nombrePaiements, value);
    }

    public decimal PanierMoyen
    {
        get => _panierMoyen;
        private set => SetProperty(ref _panierMoyen, value);
    }

    public int NombreReservations
    {
        get => _nombreReservations;
        private set => SetProperty(ref _nombreReservations, value);
    }

    public double TauxOccupation
    {
        get => _tauxOccupation;
        private set => SetProperty(ref _tauxOccupation, value);
    }

    public override async Task ChargerAsync(object? parametre = null)
    {
        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await ActualiserAsync();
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

    private async Task ActualiserAsync()
    {
        var statistiques = await _statistiqueService.ObtenirTableauDeBordAsync(DateDebut, DateFin);

        ChiffreAffaires = statistiques.ChiffreAffaires;
        NombrePaiements = statistiques.NombrePaiements;
        PanierMoyen = statistiques.PanierMoyen;
        NombreReservations = statistiques.NombreReservations;
        TauxOccupation = statistiques.TauxOccupation;

        RevenusParMois.Clear();
        foreach (var point in statistiques.RevenusParMois)
        {
            RevenusParMois.Add(point);
        }

        RepartitionParMode.Clear();
        foreach (var repartition in statistiques.RepartitionParMode)
        {
            RepartitionParMode.Add(repartition);
        }

        ProgrammesRentables.Clear();
        foreach (var programme in statistiques.ProgrammesRentables)
        {
            ProgrammesRentables.Add(programme);
        }
    }
}
