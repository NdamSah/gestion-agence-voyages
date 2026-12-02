using System.Security.Cryptography;

namespace Vroum.Data.Seed;

/// <summary>
/// Hachage des mots de passe (PBKDF2 / SHA-256).
/// Partagé par le jeu de données initial et par le service d'authentification :
/// aucun mot de passe n'est jamais stocké en clair.
/// </summary>
public static class HachageMotDePasse
{
    private const int Iterations = 100_000;
    private const int TailleCle = 32;

    /// <summary>Génère un sel aléatoire encodé en base 64.</summary>
    public static string GenererSel()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));

    /// <summary>Calcule l'empreinte d'un mot de passe pour un sel donné.</summary>
    public static string Hacher(string motDePasse, string sel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(motDePasse);

        var selOctets = Convert.FromBase64String(sel);
        var empreinte = Rfc2898DeriveBytes.Pbkdf2(
            motDePasse,
            selOctets,
            Iterations,
            HashAlgorithmName.SHA256,
            TailleCle);

        return Convert.ToBase64String(empreinte);
    }

    /// <summary>Vérifie un mot de passe en clair contre l'empreinte enregistrée.</summary>
    public static bool Verifier(string motDePasse, string sel, string empreinteAttendue)
    {
        if (string.IsNullOrEmpty(motDePasse) || string.IsNullOrEmpty(sel) || string.IsNullOrEmpty(empreinteAttendue))
        {
            return false;
        }

        try
        {
            var empreinteCalculee = Convert.FromBase64String(Hacher(motDePasse, sel));
            var empreinteStockee = Convert.FromBase64String(empreinteAttendue);

            return CryptographicOperations.FixedTimeEquals(empreinteCalculee, empreinteStockee);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
