namespace AssociationRegistry.Test.E2E.Scenarios.Givens.Koepels;

using AssociationRegistry.Framework;
using AutoFixture;
using Common.AutoFixture;
using DecentraalBeheer.Vereniging;
using Events;
using Framework.TestClasses;

/// <summary>
///     A koepel with an accepted privacyverklaring, with an actief lid, a subvereniging, a gepland lid, a gestopt and a
///     dubbel lid, a lid whose lidmaatschap ended but the nightly job did not run yet, and a vereniging without
///     a relatie with the koepel.
/// </summary>
public class KoepelMetLedenScenario : IScenario
{
    public VerenigingMetRechtspersoonlijkheidWerdGeregistreerd Koepel { get; private set; } = null!;
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd Lid { get; private set; } = null!;
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd Subvereniging { get; private set; } = null!;
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd GeplandLid { get; private set; } = null!;
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd GestoptLid { get; private set; } = null!;
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd DubbelLid { get; private set; } = null!;

    /// <summary>Still Actief: the lidmaatschap ended, but the nightly job did not run yet.</summary>
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd VerlopenLidZonderJob { get; private set; } =
        null!;

    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd Buitenstaander { get; private set; } = null!;

    private CommandMetadata _metadata = null!;

    public async Task<KeyValuePair<string, IEvent[]>[]> GivenEvents(IVCodeService service)
    {
        var fixture = new Fixture().CustomizeAdminApi();

        Koepel = fixture.Create<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd>() with
        {
            VCode = await service.GetNext(),
            Rechtsvorm = Verenigingstype.VZW.Code,
        };

        Lid = await Vzer(fixture, service);
        Subvereniging = await Vzer(fixture, service);
        GeplandLid = await Vzer(fixture, service);
        GestoptLid = await Vzer(fixture, service);
        DubbelLid = await Vzer(fixture, service);
        VerlopenLidZonderJob = await Vzer(fixture, service);
        Buitenstaander = await Vzer(fixture, service);

        _metadata = fixture.Create<CommandMetadata>() with { ExpectedVersion = null };

        return
        [
            new(
                Koepel.VCode,
                [
                    Koepel,
                    new VerenigingWerdGeidentificeerdAlsKoepel(Koepel.VCode),
                    new KoepelPrivacyverklaringWerdGeaccepteerd(Koepel.VCode),
                ]
            ),
            new(
                Lid.VCode,
                [Lid, new LidmaatschapWerdToegevoegd(Lid.VCode, Lidmaatschap(fixture, LidmaatschapStatus.Actief))]
            ),
            new(
                Subvereniging.VCode,
                [
                    Subvereniging,
                    new VerenigingssubtypeWerdVerfijndNaarSubvereniging(
                        Subvereniging.VCode,
                        fixture.Create<Registratiedata.SubverenigingVan>() with
                        {
                            AndereVereniging = Koepel.VCode,
                            AndereVerenigingNaam = Koepel.Naam,
                        }
                    ),
                ]
            ),
            new(
                GeplandLid.VCode,
                [
                    GeplandLid,
                    new LidmaatschapWerdToegevoegd(
                        GeplandLid.VCode,
                        Lidmaatschap(fixture, LidmaatschapStatus.Gepland, van: Vandaag.AddDays(7))
                    ),
                ]
            ),
            new(
                GestoptLid.VCode,
                [
                    GestoptLid,
                    new LidmaatschapWerdToegevoegd(GestoptLid.VCode, Lidmaatschap(fixture, LidmaatschapStatus.Actief)),
                    new VerenigingWerdGestopt(Vandaag.AddDays(-7)),
                ]
            ),
            new(
                DubbelLid.VCode,
                [
                    DubbelLid,
                    new LidmaatschapWerdToegevoegd(DubbelLid.VCode, Lidmaatschap(fixture, LidmaatschapStatus.Actief)),
                    new VerenigingWerdGemarkeerdAlsDubbelVan(DubbelLid.VCode, Lid.VCode),
                ]
            ),
            new(
                VerlopenLidZonderJob.VCode,
                [
                    VerlopenLidZonderJob,
                    new LidmaatschapWerdToegevoegd(
                        VerlopenLidZonderJob.VCode,
                        Lidmaatschap(fixture, LidmaatschapStatus.Actief, tot: Vandaag.AddDays(-7))
                    ),
                ]
            ),
            new(Buitenstaander.VCode, [Buitenstaander]),
        ];
    }

    public CommandMetadata GetCommandMetadata() => _metadata;

    private static async Task<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd> Vzer(
        IFixture fixture,
        IVCodeService service
    ) =>
        fixture.Create<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>() with
        {
            VCode = await service.GetNext(),
        };

    // A week of margin around today: the API has its own clock.
    private static DateOnly Vandaag => DateOnly.FromDateTime(DateTime.Today);

    private Registratiedata.Lidmaatschap Lidmaatschap(
        IFixture fixture,
        LidmaatschapStatus status,
        DateOnly? van = null,
        DateOnly? tot = null
    ) =>
        fixture.Create<Registratiedata.Lidmaatschap>() with
        {
            LidmaatschapId = 1,
            AndereVereniging = Koepel.VCode,
            AndereVerenigingNaam = Koepel.Naam,
            DatumVan = van,
            DatumTot = tot,
            Status = status.Value,
        };
}
