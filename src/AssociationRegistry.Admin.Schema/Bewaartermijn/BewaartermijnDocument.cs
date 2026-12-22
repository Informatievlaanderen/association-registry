namespace AssociationRegistry.Admin.Schema.Bewaartermijn;

using JasperFx;
using Marten.Schema;
using NodaTime;

public record BewaartermijnDocument(
    [property: Identity] string BewaartermijnId,
    string VCode,
    string PersoonsgegevensType,
    int EntityId,
    string Reden,
    string Status,
    Instant Vervaldag,
    BewaartermijnGebeurtenis[] Gebeurtenissen
);

public record BewaartermijnGebeurtenis(string Status, Instant Tijdstip);

public record BewaartermijnStatus(string StatusNaam)
{
    public record StatusGepland() : BewaartermijnStatus(Naam)
    {
        public const string Naam = "Gepland";
    }

    public record StatusVerlopen() : BewaartermijnStatus(Naam)
    {
        public const string Naam = "Verlopen";
    }

    /// <summary>The vertegenwoordiger was again a vertegenwoordiger of an active vereniging: nothing was deleted.</summary>
    public record StatusGeannuleerd() : BewaartermijnStatus(Naam)
    {
        public const string Naam = "Geannuleerd";
    }

    public static BewaartermijnStatus Gepland => new StatusGepland();
    public static BewaartermijnStatus Verlopen => new StatusVerlopen();
    public static BewaartermijnStatus Geannuleerd => new StatusGeannuleerd();
}
