# Koepels en relatieaanvragen — stand van zaken op 2026-12-14

> Basis: `koepels-stand-2026-12-08.md`, `relatieaanvragen-onduidelijkheden.md`, `koepel-relaties-regels-check.md`,
> `koepel-leden-endpoint-design.md` en de code op `koepels` (`633610fc8`) plus de werkkopie.
> Nagekeken in de code: projectie, scheduled host, tests, stashes en wat nog niet gecommit is.

## 1. Sinds 2026-12-08 gebouwd

| Story | Wat | Commit |
|---|---|---|
| 12 | De regels van de aanvragen ook op `POST /lidmaatschappen` en `PATCH /subtype` (V4, V5, K7) | or-3868 `bfbda2bba` |
| 17 | `GET /verenigingen/{vCode}/koepelgegevens`: actieve leden en subverenigingen (`KoepelrelatieProjection`) | or-3307 `7ad92b7ab` |
| 10/18 | Lezen met `vr-namens`: detail, historiek en zoeken beperkt tot de eigen vereniging of de leden/subs | or-3808 `867a71d98` |
| 9 | Verkeerde partij → `403` overal (bevestigen, weigeren, intrekken, indienen, en `vr-namens` zonder recht) | or-3868 `c6c0bdb3c`, or-3307 `633610fc8` |

Daarmee is uit de lijst "nog niet gebouwd" van 12-08 story 17 weg.

## 2. Nog niet gebouwd (ongewijzigd sinds 12-08)

| Story | Wat ontbreekt | Blokkeert op |
|---|---|---|
| N1 | Relaties en open aanvragen opruimen als een koepel `GeenKoepel`/`Onbekend` wordt. Nu blijven ze staan; enkel de rechten vallen weg (projectie en machtiging) | FA: verwijderen of stopzetten, open aanvragen afsluiten? |
| 11 | Expliciete actie "lidmaatschap stopzetten". Nu via `PATCH` met `tot` | FA |
| 6 (rest) | KBO-vereniging registreren namens een koepel (`vr-namens` op `POST /kbo`) | Vraag 6: KBO al gekend |
| 24 (rest) | Sub verhangen naar een andere koepel | Betekenis "beheren" |
| 14 | Notificaties naar VLO | VLO-contract |
| 22 | Gezamenlijk wijzigingenoverzicht | Vorm, periode, scope |
| 16 | Clusters | VR of mediatorplatform |
| 21 | Interne correctie van een aanvraag | Nodig? |
| 8 | Initiële Excel-upload | Migratietool |

## 3. Open vragen voor de FA (nog niet beantwoord)

1. **Aanvragen die niet meer kunnen slagen** (vereniging verwijderd, dubbel, gestopt; koepel niet meer koepel; relatie intussen rechtstreeks gelegd) blijven open tot het verval na 90 dagen; er is geen handler die ze afsluit. **Geen probleem**: de partij die nog actief is, kan ze altijd zelf afsluiten. Is zij de indiener, dan trekt ze in; is zij de ontvanger, dan weigert ze. Intrekken en weigeren laden enkel de aanvraag, niet de verenigingen, dus dat lukt ook als de andere partij verwijderd, dubbel of geen koepel meer is. De blokkeerfout noemt het `RA`-id. Anders vervalt de aanvraag. Enkel nog bevestigen bij de FA dat automatisch afsluiten niet nodig is. Bij dubbel verhuizen de aanvragen niet: de koepel dient een nieuwe in voor de authentieke vereniging (een ander paar, dus niet geblokkeerd).
2. **Bevestigen schrijft naar twee streams**: `ETag` en `Location` zijn nu die van de aanvraag. Een klant die daarna het nieuwe lidmaatschap met `If-Match` wil wijzigen, heeft de versie van de vereniging nodig.
3. **`identificatie`/`beschrijving`** van het nieuwe lidmaatschap bij bevestiging: leeg of overnemen?
4. **FV blokkeert een subverenigingsaanvraag** na een beëindigd lidmaatschap (randgeval, ligt bij de FA).
5. **Verval in UTC of Brusselse tijd**, en is de aanvraag op de vervaldatum zelf nog te bevestigen?
6. **Gestopte vereniging**: mag ze een relatie aanvragen of krijgen? Wordt nergens gecontroleerd.
7. **VZER wordt later KBO**: geen regel die bestaande SUB-relaties herbekijkt.

## 4. Wat nog kan misgaan

### Hoog: eerst nakijken

- **Nachtelijke lidmaatschapsjob is een harde afhankelijkheid voor de rechten.** Lezen en schrijven met `vr-namens` eisen status `Actief` **én** datums. Draait de job een nacht niet, dan krijgt een koepel `403` op een lid waarvan het lidmaatschap vandaag start, en ontbreekt dat lid in `/koepelgegevens`. Andersom kan een verlopen lidmaatschap niet meer onterecht rechten geven (de datums vangen dat op). De job zelf is durable (`ActualiseerLidmaatschappenQueue`, durable inbox). **Is er alerting als de job faalt of niet draait?**
- **Opbouw van `KoepelrelatieProjection` bij de deploy naar productie.** `BatchSize = 1` (nodig voor de correctheid) maakt een rebuild over de hele event store traag. Zolang de shard niet bij is, krijgt een koepel `403` op lezen met `vr-namens`, of `412` als ze `expectedSequence` meegeeft, en is `/koepelgegevens` onvolledig. Kijk na hoe lang de opbouw op Test duurde, en plan de deploy daarnaar (of bouw de projectie op voor de endpoints gebruikt worden).
- **Eventual consistency lezen ↔ schrijven.** Net na een bevestiging of een nieuw lidmaatschap mag de koepel al schrijven (aggregates), maar lezen geeft nog `403` tot de projectie bij is. Klanten die meteen na een bevestiging de detail lezen, moeten `expectedSequence` meegeven. Staat dat in de documentatie voor de afnemers?

### Middel

- ~~**Open aanvragen blokkeren tot 90 dagen**~~ Laag: de actieve partij kan intrekken of weigeren (FA-vraag 1).
- **Gelijktijdige aanvragen van een ander type** (lid bij K1 en sub bij K2 op exact hetzelfde moment) hebben andere sleutels en kunnen allebei open raken. Bevestigen controleert opnieuw, dus er ontstaat geen tegenstrijdige relatie, maar **er is geen test voor de sleutelbewaking** (`OpenRelatieaanvraagDocument` komt enkel voor in de verval-test).
- **Correctie van een dubbel na de merge** (beslist: geen undo). De authentieke vereniging houdt de overgenomen lidmaatschappen en de dubbele krijgt haar eigen weer: de koepel ziet dan beide verenigingen als lid. Zo beslist, maar het valt op in `/koepelgegevens`.
- **Koepel wordt `GeenKoepel`** (N1): de relaties blijven in de events en in de detail van de leden staan, maar de koepel verdwijnt uit de rechten. Wordt ze later weer `Koepel`, dan heeft ze meteen weer alle rechten op die leden. Is dat de bedoeling?

### Laag

- **Ontbrekende tests**
  - Een sub beëindigt zelf haar SUB-relatie met `vr-namens` = zichzelf (beslist 2026-12-08, "er is nog geen test"): nog steeds geen test gevonden.
  - Routingtest voor de verval-queue zit nog in stash `or-3815: verval` (`VervalRelatieaanvraagQueueTests.cs`). Voor de lidmaatschappenjob is er ook geen. Enkel `PostgresqlQueueNamesTests` bestaat.
- **Erkenningen- en bewaartermijnjobs** in de scheduled host zijn niet durable (aparte fix, beslist 2026-11-26). Geen koepelprobleem, maar dezelfde host.
- **Naamgeving**: de Nederlandse technische namen in relatieaanvragen (`vandaag`, `ControleerGeen…`, `OpenRelatieaanvragen.Geen`, …) staan nog op de lijst voor een aparte commit. `OpenRelatieaanvraagDocument.Sleutel` is persistent: voorzichtig.

## 5. Niet gecommit / losse eindjes

- **Werkkopie**: Postman-wijzigingen (builders, root-prerequest, generate.js, namens-machtiging, de koepels- en relatieaanvragencollecties), de nieuwe `kbo-opruimen`-feature met `.github/workflows/postman-opruimen.yml`, en drie nieuwe collecties (`Dubbel merge`, `Lidmaatschappen`, `Subverenigingen`). Ook `.github/workflows/postman-feature.yml` en de postman-regressie-skill.
- **Stash `stash@{0}`** (op `or-or-3868`): grote Postman-wijziging plus `AanvragerIsGeenPartijBijRelatieaanvraag`, `Program.cs` en `DienRelatieaanvraagInController.cs`. Die code-wijzigingen lijken via `633610fc8` binnen te zijn; kijk na of de stash weg mag.
- **Analysedocumenten lopen achter**:
  - `koepels-ontbrekende-punten.md`: 0.6 noemt drie koepelstatussen (er zijn er vier, `Onbekend`), 0.9 zegt dat een sub haar SUB-relatie niet zelf mag beëindigen (beslist: wel), en story 2 noemt nog `200` bij een dubbele aanvraag. De lijst staat in sectie 11 van `relatieaanvragen-onduidelijkheden.md`.
  - `koepels-stand-2026-12-08.md`: noemt story 17 nog als niet gebouwd.
  - `relatieaanvragen-onduidelijkheden.md` punt 10: "GET zonder `vr-namens` ziet alles" is beslist (2026-12-09: de relatieaanvragen-GETs blijven open voor iedereen).
