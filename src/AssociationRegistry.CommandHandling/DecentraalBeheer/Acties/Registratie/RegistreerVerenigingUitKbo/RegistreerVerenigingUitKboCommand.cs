namespace AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Registratie.RegistreerVerenigingUitKbo;

using AssociationRegistry.DecentraalBeheer.Vereniging;
using Middleware;

/// <remarks>
///     With vr-namens the historiek shows on whose behalf the vereniging was registered. Unlike a VZER, it is not kept
///     on the vereniging (<c>GeregistreerdNamens</c>): it gives the koepel no rights.
/// </remarks>
public record RegistreerVerenigingUitKboCommand(KboNummer KboNummer) : IRegistreertVereniging;
