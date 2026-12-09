namespace AssociationRegistry.Test.Projections.Scenario.Koepelrelaties;

using AutoFixture;
using Events;
using LidmaatschapStatus = DecentraalBeheer.Vereniging.LidmaatschapStatus;

/// <summary>
///     A koepel with one lid and one subvereniging. The other koepelrelatie scenarios add their events to these.
/// </summary>
public class KoepelMetLidEnSubverenigingScenario : ScenarioBase
{
    public VerenigingMetRechtspersoonlijkheidWerdGeregistreerd Koepel { get; }
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd Lid { get; }
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd Subvereniging { get; }
    public LidmaatschapWerdToegevoegd LidmaatschapWerdToegevoegd { get; }
    public VerenigingssubtypeWerdVerfijndNaarSubvereniging SubverenigingWerdVerfijnd { get; }

    public KoepelMetLidEnSubverenigingScenario()
    {
        Koepel = AutoFixture.Create<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd>() with
        {
            Naam = "Raad van Gondor",
        };

        Lid = AutoFixture.Create<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>() with
        {
            Naam = "De Pony van Bree",
        };

        Subvereniging = AutoFixture.Create<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>() with
        {
            Naam = "Wachters van Rivendel",
        };

        LidmaatschapWerdToegevoegd = new LidmaatschapWerdToegevoegd(
            Lid.VCode,
            Lidmaatschap(lidmaatschapId: 1, LidmaatschapStatus.Actief)
        );

        SubverenigingWerdVerfijnd = new VerenigingssubtypeWerdVerfijndNaarSubvereniging(
            Subvereniging.VCode,
            AutoFixture.Create<Registratiedata.SubverenigingVan>() with
            {
                AndereVereniging = Koepel.VCode,
                AndereVerenigingNaam = Koepel.Naam,
            }
        );
    }

    public override string AggregateId => Koepel.VCode;

    public override EventsPerVCode[] Events =>
        [
            new(
                Koepel.VCode,
                Koepel,
                new VerenigingWerdGeidentificeerdAlsKoepel(Koepel.VCode),
                new KoepelPrivacyverklaringWerdGeaccepteerd(Koepel.VCode)
            ),
            new(Lid.VCode, Lid, LidmaatschapWerdToegevoegd),
            new(Subvereniging.VCode, Subvereniging, SubverenigingWerdVerfijnd),
        ];

    public Registratiedata.Lidmaatschap Lidmaatschap(
        int lidmaatschapId,
        LidmaatschapStatus status,
        DateOnly? van = null,
        DateOnly? tot = null
    ) =>
        AutoFixture.Create<Registratiedata.Lidmaatschap>() with
        {
            LidmaatschapId = lidmaatschapId,
            AndereVereniging = Koepel.VCode,
            AndereVerenigingNaam = Koepel.Naam,
            DatumVan = van,
            DatumTot = tot,
            Status = status.Value,
        };
}
