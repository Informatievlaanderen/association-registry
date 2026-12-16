namespace AssociationRegistry.Admin.Schema.Search;

public class FieldTerms
{
    public const string IsDubbel = "isDubbel";
    public const string IsGestopt = "isGestopt";
    public const string IsVerwijderd = "isVerwijderd";
    public const string Postcode = "locaties.postcode";
    public const string Gemeente = "locaties.gemeente";
    public const string Naam = "naam.naam";
    public const string NaamExact = "naam.naamexact";
    public const string VCode = "vCode";
    public const string Status = "status";
    public const string Lidmaatschappen = "lidmaatschappen";
    public const string LidmaatschapAndereVereniging = "lidmaatschappen.andereVereniging.keyword";
    public const string LidmaatschapStatus = "lidmaatschappen.status";
    public const string SubverenigingVanAndereVereniging = "subverenigingVan.andereVereniging.keyword";
}
