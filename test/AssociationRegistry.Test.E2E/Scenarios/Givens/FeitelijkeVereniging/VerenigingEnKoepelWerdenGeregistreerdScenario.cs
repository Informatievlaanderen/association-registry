namespace AssociationRegistry.Test.E2E.Scenarios.Givens.FeitelijkeVereniging;

using AssociationRegistry.Framework;
using AssociationRegistry.Test.Common.AutoFixture;
using AutoFixture;
using DecentraalBeheer.Vereniging;
using Events;
using EventStore;
using Framework.TestClasses;

/// <summary>
///     A feitelijke vereniging and a koepel (vereniging met rechtspersoonlijkheid, identified as koepel): a lidmaatschap
///     is only possible with a koepel.
/// </summary>
public class VerenigingEnKoepelWerdenGeregistreerdScenario : IScenario
{
    public FeitelijkeVerenigingWerdGeregistreerd FeitelijkeVerenigingWerdGeregistreerd { get; private set; } = null!;
    public VerenigingMetRechtspersoonlijkheidWerdGeregistreerd KoepelWerdGeregistreerd { get; private set; } = null!;

    private CommandMetadata Metadata = null!;

    public async Task<KeyValuePair<string, IEvent[]>[]> GivenEvents(IVCodeService service)
    {
        var fixture = new Fixture().CustomizeAdminApi();

        FeitelijkeVerenigingWerdGeregistreerd = fixture.Create<FeitelijkeVerenigingWerdGeregistreerd>() with
        {
            VCode = await service.GetNext(),
        };

        KoepelWerdGeregistreerd = fixture.Create<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd>() with
        {
            VCode = await service.GetNext(),
            Rechtsvorm = Verenigingstype.VZW.Code,
        };

        Metadata = fixture.Create<CommandMetadata>() with { ExpectedVersion = null };

        return
        [
            new(
                FeitelijkeVerenigingWerdGeregistreerd.VCode,
                [
                    FeitelijkeVerenigingWerdGeregistreerd,
                    new FeitelijkeVerenigingWerdGemigreerdNaarVerenigingZonderEigenRechtspersoonlijkheid(
                        FeitelijkeVerenigingWerdGeregistreerd.VCode
                    ),
                ]
            ),
            new(
                KoepelWerdGeregistreerd.VCode,
                [KoepelWerdGeregistreerd, new VerenigingWerdGeidentificeerdAlsKoepel(KoepelWerdGeregistreerd.VCode)]
            ),
        ];
    }

    public StreamActionResult Result { get; set; } = null!;

    public CommandMetadata GetCommandMetadata() => Metadata;
}
