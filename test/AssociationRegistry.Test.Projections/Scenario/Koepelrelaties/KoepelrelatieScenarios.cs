namespace AssociationRegistry.Test.Projections.Scenario.Koepelrelaties;

using AutoFixture;
using Events;
using LidmaatschapStatus = DecentraalBeheer.Vereniging.LidmaatschapStatus;

/// <summary>Adds events to <see cref="KoepelMetLidEnSubverenigingScenario" />.</summary>
public abstract class KoepelrelatieScenarioBase : ScenarioBase
{
    public KoepelMetLidEnSubverenigingScenario Basis { get; } = new();

    public override string AggregateId => Basis.AggregateId;

    public override EventsPerVCode[] Events => Basis.Events.Concat(ExtraEvents).ToArray();

    protected abstract EventsPerVCode[] ExtraEvents { get; }
}

public class NaamVanLidWerdGewijzigdScenario : KoepelrelatieScenarioBase
{
    public NaamWerdGewijzigd NaamWerdGewijzigd => new(Basis.Lid.VCode, "Het Steigerende Paard");

    protected override EventsPerVCode[] ExtraEvents => [new(Basis.Lid.VCode, NaamWerdGewijzigd)];
}

/// <summary>A vereniging met rechtspersoonlijkheid is lid of the koepel and gets a new naam in the KBO.</summary>
public class NaamVanLidWerdGewijzigdInKboScenario : KoepelrelatieScenarioBase
{
    public VerenigingMetRechtspersoonlijkheidWerdGeregistreerd LidUitKbo { get; }
    public NaamWerdGewijzigdInKbo NaamWerdGewijzigdInKbo => new("De Groene Draak");

    public NaamVanLidWerdGewijzigdInKboScenario()
    {
        LidUitKbo = AutoFixture.Create<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd>();
    }

    protected override EventsPerVCode[] ExtraEvents =>
        [
            new(
                LidUitKbo.VCode,
                LidUitKbo,
                new LidmaatschapWerdToegevoegd(LidUitKbo.VCode, Basis.LidmaatschapWerdToegevoegd.Lidmaatschap),
                NaamWerdGewijzigdInKbo
            ),
        ];
}

/// <summary>The koepel gets a new naam in the KBO.</summary>
public class NaamVanKoepelWerdGewijzigdInKboScenario : KoepelrelatieScenarioBase
{
    public NaamWerdGewijzigdInKbo NaamWerdGewijzigdInKbo => new("Raad van Gondor");

    protected override EventsPerVCode[] ExtraEvents => [new(Basis.Koepel.VCode, NaamWerdGewijzigdInKbo)];
}

/// <summary>The tot-datum is put in the past: the lidmaatschap is verlopen.</summary>
public class LidmaatschapWerdGewijzigdScenario : KoepelrelatieScenarioBase
{
    public LidmaatschapWerdGewijzigd LidmaatschapWerdGewijzigd { get; }

    public LidmaatschapWerdGewijzigdScenario()
    {
        LidmaatschapWerdGewijzigd = new LidmaatschapWerdGewijzigd(
            Basis.Lid.VCode,
            Basis.LidmaatschapWerdToegevoegd.Lidmaatschap with
            {
                DatumTot = new DateOnly(2026, 1, 31),
                Status = LidmaatschapStatus.Verlopen.Value,
            }
        );
    }

    protected override EventsPerVCode[] ExtraEvents => [new(Basis.Lid.VCode, LidmaatschapWerdGewijzigd)];
}

public class LidmaatschapWerdVerwijderdScenario : KoepelrelatieScenarioBase
{
    protected override EventsPerVCode[] ExtraEvents =>
        [
            new(
                Basis.Lid.VCode,
                new LidmaatschapWerdVerwijderd(Basis.Lid.VCode, Basis.LidmaatschapWerdToegevoegd.Lidmaatschap)
            ),
        ];
}

public class SubverenigingRelatieWerdGewijzigdScenario : KoepelrelatieScenarioBase
{
    public VerenigingMetRechtspersoonlijkheidWerdGeregistreerd AndereKoepel { get; }

    public SubverenigingRelatieWerdGewijzigdScenario()
    {
        AndereKoepel = AutoFixture.Create<VerenigingMetRechtspersoonlijkheidWerdGeregistreerd>() with
        {
            Naam = "Raad van Rohan",
        };
    }

    protected override EventsPerVCode[] ExtraEvents =>
        [
            new(AndereKoepel.VCode, AndereKoepel),
            new(
                Basis.Subvereniging.VCode,
                new SubverenigingRelatieWerdGewijzigd(Basis.Subvereniging.VCode, AndereKoepel.VCode, AndereKoepel.Naam)
            ),
        ];
}

public class SubtypeWerdTerugGezetNaarNietBepaaldScenario : KoepelrelatieScenarioBase
{
    protected override EventsPerVCode[] ExtraEvents =>
        [
            new(
                Basis.Subvereniging.VCode,
                new VerenigingssubtypeWerdTerugGezetNaarNietBepaald(Basis.Subvereniging.VCode)
            ),
        ];
}

public class SubtypeWerdVerfijndNaarFeitelijkeVerenigingScenario : KoepelrelatieScenarioBase
{
    protected override EventsPerVCode[] ExtraEvents =>
        [
            new(
                Basis.Subvereniging.VCode,
                new VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging(Basis.Subvereniging.VCode)
            ),
        ];
}

/// <summary>The lid stops, and gets a second lidmaatschap afterwards: both relaties have the status Gestopt.</summary>
public class LidWerdGestoptScenario : KoepelrelatieScenarioBase
{
    public LidmaatschapWerdToegevoegd LidmaatschapNaStopzetting { get; }

    public LidWerdGestoptScenario()
    {
        LidmaatschapNaStopzetting = new LidmaatschapWerdToegevoegd(
            Basis.Lid.VCode,
            Basis.Lidmaatschap(lidmaatschapId: 2, LidmaatschapStatus.Gepland)
        );
    }

    protected override EventsPerVCode[] ExtraEvents =>
        [new(Basis.Lid.VCode, new VerenigingWerdGestopt(new DateOnly(2026, 6, 30)), LidmaatschapNaStopzetting)];
}

public class LidWerdGemarkeerdAlsDubbelScenario : KoepelrelatieScenarioBase
{
    protected override EventsPerVCode[] ExtraEvents =>
        [new(Basis.Lid.VCode, new VerenigingWerdGemarkeerdAlsDubbelVan(Basis.Lid.VCode, Basis.Subvereniging.VCode))];
}

public class MarkeringDubbelVanLidWerdGecorrigeerdScenario : KoepelrelatieScenarioBase
{
    protected override EventsPerVCode[] ExtraEvents =>
        [
            new(
                Basis.Lid.VCode,
                new VerenigingWerdGemarkeerdAlsDubbelVan(Basis.Lid.VCode, Basis.Subvereniging.VCode),
                new MarkeringDubbeleVerengingWerdGecorrigeerd(Basis.Lid.VCode, Basis.Subvereniging.VCode, "Actief")
            ),
        ];
}

public class WeigeringDubbelVanLidWerdVerwerktScenario : KoepelrelatieScenarioBase
{
    protected override EventsPerVCode[] ExtraEvents =>
        [
            new(
                Basis.Lid.VCode,
                new VerenigingWerdGemarkeerdAlsDubbelVan(Basis.Lid.VCode, Basis.Subvereniging.VCode),
                new WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt(
                    Basis.Lid.VCode,
                    Basis.Subvereniging.VCode,
                    "Actief"
                )
            ),
        ];
}

public class LidWerdVerwijderdScenario : KoepelrelatieScenarioBase
{
    protected override EventsPerVCode[] ExtraEvents =>
        [new(Basis.Lid.VCode, new VerenigingWerdVerwijderd(Basis.Lid.VCode, "Geregistreerd bij vergissing"))];
}

public class KoepelWerdOnbekendScenario : KoepelrelatieScenarioBase
{
    protected override EventsPerVCode[] ExtraEvents =>
        [
            new(
                Basis.Koepel.VCode,
                new KoepelPrivacyverklaringWerdIngetrokken(Basis.Koepel.VCode),
                new KoepelstatusWerdTerugGezetNaarOnbekend(Basis.Koepel.VCode)
            ),
        ];
}

/// <summary>
///     The lid is marked as dubbel of the authentieke vereniging, which takes over its lidmaatschap and a
///     subvereniging-relatie with the koepel.
/// </summary>
public class LidWerdSamengevoegdMetAuthentiekeVerenigingScenario : KoepelrelatieScenarioBase
{
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd Authentieke { get; }
    public Registratiedata.Lidmaatschap OvergenomenLidmaatschap { get; }

    public LidWerdSamengevoegdMetAuthentiekeVerenigingScenario()
    {
        Authentieke = AutoFixture.Create<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>() with
        {
            Naam = "Het Groene Draakje",
        };

        OvergenomenLidmaatschap = Basis.LidmaatschapWerdToegevoegd.Lidmaatschap with { LidmaatschapId = 1 };
    }

    protected override EventsPerVCode[] ExtraEvents =>
        [
            new(Authentieke.VCode, Authentieke),
            new(Basis.Lid.VCode, new VerenigingWerdGemarkeerdAlsDubbelVan(Basis.Lid.VCode, Authentieke.VCode)),
            new(
                Authentieke.VCode,
                new DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVerenigingZonderPersoonsgegevens(
                    Authentieke.VCode,
                    Basis.Lid.VCode,
                    new SamenvoegingDubbeleVereniging.OvergenomenGegevensPerGroep<
                        Registratiedata.VertegenwoordigerZonderPersoonsgegevens,
                        SamenvoegingDubbeleVereniging.BankrekeningnummerZonderPersoonsgegevens
                    >(
                        SamenvoegingDubbeleVereniging.OvergenomenBasisgegevens.Geen,
                        [],
                        [],
                        [],
                        [],
                        [],
                        [],
                        [],
                        SamenvoegingDubbeleVereniging.Toegevoegd(
                            "Subvereniging van",
                            Basis.SubverenigingWerdVerfijnd.SubverenigingVan
                        ),
                        [SamenvoegingDubbeleVereniging.Toegevoegd("Lidmaatschap", OvergenomenLidmaatschap)]
                    ),
                    SamenvoegingDubbeleVereniging.NietOvergenomenGegevensPerGroep.WithOnly(
                        SamenvoegingDubbeleVereniging.NietOvergenomenBasisgegevens.Geen
                    )
                )
            ),
        ];
}

/// <summary>
///     Leden with every lidmaatschap status, set by the domain or later by the nightly job, and with datums around
///     <see cref="Vandaag" />, to check the filters in Postgres.
/// </summary>
public class LidmaatschapStatussenScenario : KoepelrelatieScenarioBase
{
    public static readonly DateOnly Vandaag = new(2026, 12, 9);

    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd Actief { get; }
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd ActiefTotVandaag { get; }
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd Gepland { get; }
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd Verlopen { get; }
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd GeactiveerdDoorJob { get; }
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd VerlopenDoorJob { get; }
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd ActiefMaarGestopt { get; }

    /// <summary>The job did not run yet: still Actief, but the tot-datum was yesterday.</summary>
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd ActiefMaarTotGisteren { get; }

    /// <summary>The job did not run yet: still Gepland, but the van-datum is today.</summary>
    public VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd GeplandMaarVanVandaag { get; }

    private readonly List<EventsPerVCode> _events = [];

    public LidmaatschapStatussenScenario()
    {
        Actief = Lid("Fellowship van Bree", LidmaatschapStatus.Actief);
        ActiefTotVandaag = Lid("Ruiters van de Mark", LidmaatschapStatus.Actief, tot: Vandaag);
        Gepland = Lid("Herberg De Groene Draak", LidmaatschapStatus.Gepland, van: Vandaag.AddDays(1));
        Verlopen = Lid("Zwervers van het Noorden", LidmaatschapStatus.Verlopen, tot: Vandaag.AddDays(-1));
        GeactiveerdDoorJob = Lid(
            "Ruiters van Rohan",
            LidmaatschapStatus.Gepland,
            van: Vandaag,
            erna: vCode => new LidmaatschapWerdGeactiveerd(vCode, 1)
        );
        VerlopenDoorJob = Lid(
            "Entwachters",
            LidmaatschapStatus.Actief,
            tot: Vandaag.AddDays(-1),
            erna: vCode => new LidmaatschapWerdVerlopen(vCode, 1)
        );
        ActiefMaarGestopt = Lid(
            "Dwergen van Erebor",
            LidmaatschapStatus.Actief,
            erna: _ => new VerenigingWerdGestopt(new DateOnly(2026, 11, 30))
        );
        ActiefMaarTotGisteren = Lid("Wachters van Amon Sûl", LidmaatschapStatus.Actief, tot: Vandaag.AddDays(-1));
        GeplandMaarVanVandaag = Lid("Elfen van Lórien", LidmaatschapStatus.Gepland, van: Vandaag);
    }

    protected override EventsPerVCode[] ExtraEvents => _events.ToArray();

    private VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd Lid(
        string naam,
        LidmaatschapStatus status,
        DateOnly? van = null,
        DateOnly? tot = null,
        Func<string, IEvent>? erna = null
    )
    {
        var lid = AutoFixture.Create<VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd>() with
        {
            Naam = naam,
        };

        IEvent[] events =
        [
            lid,
            new LidmaatschapWerdToegevoegd(lid.VCode, Basis.Lidmaatschap(lidmaatschapId: 1, status, van, tot)),
        ];

        _events.Add(new EventsPerVCode(lid.VCode, erna is null ? events : [.. events, erna(lid.VCode)]));

        return lid;
    }
}
