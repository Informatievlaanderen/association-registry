namespace AssociationRegistry.DecentraalBeheer.Vereniging.Koepels;

public record Koepelgegevens(Koepelstatus Koepelstatus)
{
    public static readonly Koepelgegevens Default = new(Koepelstatus.NietBepaald);
}
