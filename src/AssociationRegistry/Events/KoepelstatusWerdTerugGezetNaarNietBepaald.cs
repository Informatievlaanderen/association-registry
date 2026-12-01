namespace AssociationRegistry.Events;

[Obsolete(
    "A koepelstatus is set back to Onbekend: use KoepelstatusWerdTerugGezetNaarOnbekend. Only use this in projections and State."
)]
public record KoepelstatusWerdTerugGezetNaarNietBepaald(string VCode) : IEvent;
