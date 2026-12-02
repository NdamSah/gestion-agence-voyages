using Vroum.Models.Enums;

namespace Vroum.App.Navigation;

/// <summary>
/// Restreint l'accès à un ViewModel (donc à une vue) à certains rôles.
/// Vérifié par <see cref="NavigationService"/> avant chaque navigation.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class ExigeRoleAttribute : Attribute
{
    public ExigeRoleAttribute(params RoleUtilisateur[] roles)
    {
        Roles = roles;
    }

    public IReadOnlyList<RoleUtilisateur> Roles { get; }
}
