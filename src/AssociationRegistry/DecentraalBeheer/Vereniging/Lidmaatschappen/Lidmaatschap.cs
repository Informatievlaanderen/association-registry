namespace AssociationRegistry.DecentraalBeheer.Vereniging;

public record Lidmaatschap
{
    public LidmaatschapId LidmaatschapId { get; init; }
    public VCode AndereVereniging { get; init; }
    public string AndereVerenigingNaam { get; init; }
    public Geldigheidsperiode Geldigheidsperiode { get; init; }
    public LidmaatschapIdentificatie Identificatie { get; init; }
    public LidmaatschapBeschrijving Beschrijving { get; init; }

    /// <summary>Not part of <see cref="Equals(Lidmaatschap?)" />: it follows from the geldigheidsperiode and the day.</summary>
    public LidmaatschapStatus Status { get; init; }

    private Lidmaatschap(
        LidmaatschapId lidmaatschapId,
        VCode andereVereniging,
        string andereVerenigingNaam,
        Geldigheidsperiode geldigheidsperiode,
        LidmaatschapIdentificatie identificatie,
        LidmaatschapBeschrijving beschrijving,
        LidmaatschapStatus status
    )
    {
        LidmaatschapId = lidmaatschapId;
        AndereVereniging = andereVereniging;
        AndereVerenigingNaam = andereVerenigingNaam;
        Geldigheidsperiode = geldigheidsperiode;
        Identificatie = identificatie;
        Beschrijving = beschrijving;
        Status = status;
    }

    public static Lidmaatschap Hydrate(
        int lidmaatschapId,
        VCode andereVereniging,
        string andereVerenigingNaam,
        Geldigheidsperiode geldigheidsperiode,
        string identificatie,
        string beschrijving,
        string status
    ) =>
        new(
            new LidmaatschapId(lidmaatschapId),
            andereVereniging,
            andereVerenigingNaam,
            geldigheidsperiode,
            LidmaatschapIdentificatie.Hydrate(identificatie),
            LidmaatschapBeschrijving.Hydrate(beschrijving),
            LidmaatschapStatus.Hydrate(status)
        );

    public virtual bool Equals(Lidmaatschap? other)
    {
        if (ReferenceEquals(objA: null, other))
            return false;
        if (ReferenceEquals(this, other))
            return true;

        if (AndereVereniging != other.AndereVereniging)
            return false;

        if (AndereVerenigingNaam != other.AndereVerenigingNaam)
            return false;

        if (!Geldigheidsperiode.Van.Equals(other.Geldigheidsperiode.Van))
            return false;

        if (!Geldigheidsperiode.Tot.Equals(other.Geldigheidsperiode.Tot))
            return false;

        if (Identificatie != other.Identificatie)
            return false;

        if (Beschrijving != other.Beschrijving)
            return false;

        return true;
    }

    public override int GetHashCode() =>
        HashCode.Combine(LidmaatschapId, AndereVereniging, Geldigheidsperiode, Identificatie, Beschrijving);

    public static Lidmaatschap Create(
        LidmaatschapId lidmaatschapId,
        ToeTeVoegenLidmaatschap lidmaatschap,
        DateOnly today
    ) =>
        new(
            lidmaatschapId,
            lidmaatschap.AndereVereniging,
            lidmaatschap.AndereVerenigingNaam,
            lidmaatschap.Geldigheidsperiode,
            lidmaatschap.Identificatie,
            lidmaatschap.Beschrijving,
            LidmaatschapStatus.Bepaal(lidmaatschap.Geldigheidsperiode, today)
        );

    public Lidmaatschap Wijzig(TeWijzigenLidmaatschap teWijzigenLidmaatschap, DateOnly today)
    {
        var geldigheidsperiode = new Geldigheidsperiode(
            teWijzigenLidmaatschap.GeldigVan is null
                ? Geldigheidsperiode.Van
                : new GeldigVan(teWijzigenLidmaatschap.GeldigVan),
            teWijzigenLidmaatschap.GeldigTot is null
                ? Geldigheidsperiode.Tot
                : new GeldigTot(teWijzigenLidmaatschap.GeldigTot)
        );

        return this with
        {
            Geldigheidsperiode = geldigheidsperiode,
            Identificatie = teWijzigenLidmaatschap.Identificatie ?? Identificatie,
            Beschrijving = teWijzigenLidmaatschap.Beschrijving ?? Beschrijving,
            Status = LidmaatschapStatus.Bepaal(geldigheidsperiode, today),
        };
    }

    /// <summary>A new geldigheidsperiode, e.g. widened by the samenvoeging of a dubbele vereniging.</summary>
    public Lidmaatschap MetGeldigheidsperiode(Geldigheidsperiode geldigheidsperiode, DateOnly today) =>
        this with
        {
            Geldigheidsperiode = geldigheidsperiode,
            Status = LidmaatschapStatus.Bepaal(geldigheidsperiode, today),
        };

    /// <summary>Checked on the einddatum: a lidmaatschap that only starts in the future has not ended either.</summary>
    public bool IsNietBeeindigd(DateOnly vandaag) =>
        Geldigheidsperiode.Tot.DateOnly is not { } einddatum || einddatum >= vandaag;

    /// <summary>The status for today; the same lidmaatschap when it did not change.</summary>
    public Lidmaatschap Actualiseer(DateOnly today) =>
        this with
        {
            Status = LidmaatschapStatus.Bepaal(Geldigheidsperiode, today),
        };
}
