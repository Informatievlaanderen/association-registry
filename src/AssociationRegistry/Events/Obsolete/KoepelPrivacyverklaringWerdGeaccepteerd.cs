namespace AssociationRegistry.Events;

/// <summary>The privacyverklaring was dropped (2026-12-16). No longer saved; kept so the streams that have it still load.</summary>
[Obsolete]
public record KoepelPrivacyverklaringWerdGeaccepteerd(string VCode) : IEvent;
