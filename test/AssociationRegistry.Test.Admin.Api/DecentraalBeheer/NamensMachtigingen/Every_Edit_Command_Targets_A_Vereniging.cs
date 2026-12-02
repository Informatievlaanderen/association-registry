namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.NamensMachtigingen;

using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Dubbelbeheer.Reacties.AanvaardCorrectieDubbel;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Dubbelbeheer.Reacties.AanvaardDubbel;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Dubbelbeheer.Reacties.VerwerkWeigeringDubbelDoorAuthentiekeVereniging;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Geotags.InitialiseerGeotags;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Subtype;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Middleware;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using FluentAssertions;
using Xunit;

/// <summary>
///     Every command that changes one vereniging gets the vr-namens check, so a new edit action cannot forget it.
/// </summary>
public class Every_Edit_Command_Targets_A_Vereniging
{
    private static readonly Type[] Uitzonderingen =
    [
        // lays the relation itself, with its own rules for the handelende koepel
        typeof(VerfijnSubtypeNaarSubverenigingCommand),
        // processes, sent after another command: their VCode is not the vereniging that vr-namens asked to change
        typeof(AanvaardDubbeleVerenigingCommand),
        typeof(AanvaardCorrectieDubbeleVerenigingCommand),
        typeof(VerwerkWeigeringDubbelDoorAuthentiekeVerenigingCommand),
        typeof(InitialiseerGeotagsCommand),
    ];

    [Fact]
    public void Then_Every_Command_With_A_VCode_Implements_ITargetsVereniging()
    {
        var commandsZonderCheck = typeof(ITargetsVereniging)
            .Assembly.GetTypes()
            .Where(type => type.Name.EndsWith("Command") && type.IsClass && !type.IsAbstract)
            .Where(type => type.GetProperty(nameof(ITargetsVereniging.VCode))?.PropertyType == typeof(VCode))
            .Where(type => !typeof(ITargetsVereniging).IsAssignableFrom(type))
            .Except(Uitzonderingen)
            .Select(type => type.FullName);

        commandsZonderCheck.Should().BeEmpty();
    }
}
