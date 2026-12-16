# Leden en subverenigingen van een koepel — design

> Datum: 2026-12-09. Story 17 uit `koepels-stand-2026-12-08.md`.
> Puntje 1 (dit document): een apart endpoint met de leden en subverenigingen van een koepel, op een eigen projectie.
> Puntje 2 (later): de GET-endpoints van admin afbakenen met `vr-namens`. Het design van puntje 1 is daarop afgestemd (sectie 5).

## 1. Waarom apart

Een koepel kan ~2000 leden hebben. Dat hoort niet in de detail: die wordt te groot, en elke naamswijziging van een lid zou het detaildocument van de koepel herschrijven. Daarom een eigen endpoint naast `PATCH /koepelgegevens`, op een eigen projectie.

Die projectie is meteen ook de bron voor puntje 2: "mag `vr-namens` deze vereniging zien?" wordt dan één query op een index, zonder aggregates te laden.

## 2. Endpoint

`GET /verenigingen/{vCode}/koepelgegevens?expectedSequence=…`

Hetzelfde pad als `PATCH /verenigingen/{vCode}/koepelgegevens`.

```json
{
  "vCode": "V0001001",
  "status": "Actief",
  "koepelgegevens": {
    "koepelstatus": "Koepel",
    "privacyVerklaringGeaccepteerd": true,
    "leden": [{ "vCode": "V0001002", "naam": "Sportclub Vooruit" }],
    "subverenigingen": [{ "vCode": "V0001003", "naam": "Afdeling Noord" }]
  }
}
```

- **`koepelstatus`, niet `isKoepelvereniging`.** Dezelfde naam en waarden als in de detail en in de PATCH. De waarden komen uit `Koepelstatus.Labels`.
- **Leden** zijn enkel de actieve leden (beslist 2026-12-09): verenigingen met een lidmaatschap bij deze koepel met status `Actief`. Die status zet het domein bij toevoegen en wijzigen, en daarna de nachtelijke job (`LidmaatschapWerdGeactiveerd` / `…Verlopen`). Geplande en verlopen lidmaatschappen tellen niet. Een vereniging staat één keer in de lijst: lidmaatschappen bij dezelfde koepel mogen niet overlappen (`LidmaatschapIsOverlappend`), dus er is hoogstens één actief.
- **Subverenigingen** zijn de verenigingen met subtype `SUB` en deze koepel als `subverenigingVan`. Die relatie heeft geen periode.
- **Gestopte en als dubbel gemarkeerde verenigingen** staan niet in de lijsten (voorlopig beslist 2026-12-09, wordt nog nagevraagd).
- **`status`** is de verenigingsstatus van de koepel zelf (`Actief`, `Gestopt`, `Dubbel`), zoals in de detail. Een gestopte of dubbele koepel geeft dus gewoon `200` met haar status erbij (beslist 2026-12-09). Haar lijsten volgen dezelfde regels.
- Beide lijsten zijn gesorteerd op vCode.
- **Geen paginering in v1.** 2000 × `{vCode, naam}` is ongeveer 150 KB. Dat is één query, en gzip maakt het veel kleiner. `offset`/`limit` kan later zonder breaking change.
- `404` als de vereniging niet bestaat of verwijderd is.
- `400` als de vereniging geen koepel is (koepelstatus verschilt van `Koepel`; beslist 2026-12-09). Het bericht staat in `ValidationMessages.resx`. In de data bestaan wel lidmaatschappen bij niet-koepels: ze dateren van vóór de koepels, of de koepel werd nadien `GeenKoepel` (N1 ruimt niets op). Die komen zo niet naar buiten, en dat sluit aan bij de machtiging, die ook `IsKoepel` eist.
- `expectedSequence` met een `SequenceGuarder` op de shard van de nieuwe projectie, zoals bij `/relatieaanvragen`. Er komt geen `ETag`: het antwoord komt uit vele documenten, er is geen enkele versie.

## 3. Projectie

### 3.1 Vorm: een document per relatie, niet per koepel

Er zijn twee documenttypes, allebei geschreven door één projectie (één shard, dus één sequence):

**`KoepelrelatieDocument`**: één per relatie.

| Veld | Type | |
|---|---|---|
| `Id` | `string` | lid: `{vCode}-L{lidmaatschapId}`; sub: `{vCode}-SUB` (een vereniging is hoogstens van één koepel de sub) |
| `KoepelVCode` | `string` | index |
| `VCode` | `string` | het lid of de sub, index |
| `Relatietype` | `string` | `RelatieType.Labels` (Lidmaatschap/Subvereniging) |
| `Naam` | `string` | naam van het lid of de sub |
| `Actief` | `bool` | lid met een lidmaatschap met status `Actief`, of sub (altijd `true`). Bepaalt de rechten; de verenigingsstatus speelt niet mee |
| `Verenigingsstatus` | `string` | verenigingsstatus van het lid of de sub (`VerenigingStatus` uit `Admin.Schema`), kopie uit `KoepelgegevensDocument` |

**`KoepelgegevensDocument`**: één per vereniging (`Id` = vCode), met `Naam`, `Status`, `Koepelstatus` en `PrivacyVerklaringGeaccepteerd`.

Gestopt en dubbel zijn een status, en de rijen blijven bestaan. Beide kunnen teruggedraaid worden: `KBOStatusWerdGecorrigeerdNaarActief`, en bij een dubbelmarkering een correctie met `VorigeStatus`. Verwijderde rijen kan de projectie dan niet herstellen, want het lidmaatschap staat niet in het correctie-event. Het veld `Verenigingsstatus` volgt de detail één op één. Een nieuwe rij krijgt de verenigingsstatus mee uit het `KoepelgegevensDocument`, zodat ook een lidmaatschap dat na de stopzetting werd toegevoegd verborgen blijft.

Waarom een `KoepelgegevensDocument` voor élke vereniging:
- Een lidmaatschapsevent staat op de stream van het lid en bevat enkel de naam van de *andere* vereniging (de koepel). De naam van het lid zelf moet de projectie dus zelf bijhouden. Laden uit `BeheerVerenigingDetailDocument` kan niet: dat is een andere shard, en bij een rebuild loopt die niet gelijk.
- Het levert de kop van het antwoord (status, koepelstatus en privacy).
- Het levert wat puntje 2 over `vr-namens` moet weten (is het een koepel, met privacyverklaring?).

Waarom geen document per koepel met twee arrays:
- Een naamswijziging van één lid zou een document van 2000 elementen herschrijven. Met rijen raakt ze enkel de paar rijen van dat lid (een vereniging is lid van weinig koepels).
- De check uit puntje 2 zou het hele document moeten laden en doorzoeken. Met rijen is het een `exists` op `(KoepelVCode, VCode)`.
- Het endpoint blijft één query, en paginering kan later in SQL.

### 3.2 Soort projectie: `EventProjection`, gevoed door vele streams

"Multistream" klopt inhoudelijk: een rij wordt bijgewerkt door events van het lid (lidmaatschap, subtype, naam) en de koepel heeft haar eigen `KoepelgegevensDocument`. Toch kies ik voor een `EventProjection` en niet voor Marten's `MultiStreamProjection<TDoc, TId>`:
- Elk fan-out-event (naam gewijzigd, verwijderd) heeft bij `MultiStreamProjection` een custom grouper nodig die de ids opzoekt (zoals `LocatieLookupGrouper`). Bij een `EventProjection` is dat gewoon een query in `Project`.
- `MultiStreamProjection` beheert één documenttype, en hier zijn er twee.
- Dit is het bestaande patroon voor fan-out: de naamswijziging in `BeheerVerenigingDetailProjection`, `VerenigingenPerInszProjection` (Acm) en `LidmaatschapProjection`.

Instellingen zoals `LidmaatschapProjection`: `BatchSize = 1` (een `Project` laadt wat een vorig event schreef), `EnableDocumentTrackingByIdentity`, `DeleteViewTypeOnTeardown` voor beide types. Shard: `beheer.postgres.koepelrelatie`, `Async`.

### 3.3 Events

| Event (stream = vereniging X) | Effect |
|---|---|
| Registratie-events (FV, VZER, KBO; dezelfde set als `BeheerVerenigingDetailProjection.Create`) | `KoepelgegevensDocument` X met naam |
| `NaamWerdGewijzigd`, `NaamWerdGewijzigdInKbo` | naam in de koepelgegevens van X + `Naam` van alle rijen waar `VCode == X` |
| `VerenigingWerdGeidentificeerdAlsKoepel` / `…AlsGeenKoepel`, `KoepelstatusWerdTerugGezetNaarNietBepaald` / `…Onbekend` | `Koepelstatus` in de koepelgegevens van X |
| `KoepelPrivacyverklaringWerdGeaccepteerd` / `…Ingetrokken` | `PrivacyVerklaringGeaccepteerd` in de koepelgegevens van X |
| `LidmaatschapWerdToegevoegd`, `LidmaatschapWerdGewijzigd` | rij `X-L{id}` opslaan (koepel = `AndereVereniging`, `Actief` = lidmaatschapsstatus is `Actief`, naam en verenigingsstatus uit de koepelgegevens van X) |
| `LidmaatschapWerdVerwijderd` | rij `X-L{id}` verwijderen |
| `LidmaatschapWerdGeactiveerd` / `…Verlopen` | `Actief` van rij `X-L{id}` op `true` / `false` (nachtelijke job) |
| `VerenigingssubtypeWerdVerfijndNaarSubvereniging` | rij `X-SUB` opslaan |
| `SubverenigingRelatieWerdGewijzigd` | `KoepelVCode` van rij `X-SUB` aanpassen |
| `VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging`, `VerenigingssubtypeWerdTerugGezetNaarNietBepaald` | rij `X-SUB` verwijderen |
| `DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging` | overgenomen lidmaatschappen (`NieuweWaarde`) en `SubverenigingVan` als rijen van X (de authentieke) |
| `VerenigingWerdGestopt`, `VerenigingWerdGestoptInKBO` | `Status = Gestopt` op de koepelgegevens van X en `Verenigingsstatus` op de rijen waar `VCode == X` |
| `KBOStatusWerdGecorrigeerdNaarActief` | `Status = Actief` (idem) |
| `VerenigingWerdGemarkeerdAlsDubbelVan` | `Status = Dubbel` (idem) |
| `MarkeringDubbeleVerengingWerdGecorrigeerd`, `WeigeringDubbelDoorAuthentiekeVerenigingWerdVerwerkt` | `Status = VorigeStatus` uit het event (idem) |

Dit zijn dezelfde statusovergangen als in `BeheerVerenigingDetailProjector`. Een projectietest vergelijkt de status met de detail voor dezelfde events, zodat ze niet uit elkaar groeien.
| `VerenigingWerdVerwijderd`, `Archived` | koepelgegevens van X en rijen waar `VCode == X` verwijderen |

Niet nodig: `SubverenigingDetailsWerdenGewijzigd` (identificatie en beschrijving staan niet in het antwoord) en de relatieaanvraag-events. Een bevestiging schrijft zelf `LidmaatschapWerdToegevoegd` of `…VerfijndNaarSubvereniging` op de stream van de vereniging, dus die komt via die weg binnen.

Rijen waar X de koepel is, blijven staan als X verwijderd wordt. Ze zijn dan onbereikbaar: het endpoint geeft `404` en de check uit puntje 2 faalt, omdat het `KoepelgegevensDocument` weg is. Dat volgt het domein: het lid houdt zijn lidmaatschap.

### 3.4 Twee filters: relatie en lijst

- **De relatie:** `IsActiefOp(vandaag)`. Een sub is altijd actief. Een lidmaatschap moet status `Actief` hebben (bool `Actief` op de rij) én vandaag binnen `Van`/`Tot` vallen. Beide, zoals `NamensMachtiging` (beslist 2026-12-09): de nachtelijke job zet de status, dus zonder de datums kon een koepel nog lezen en schrijven op de dag dat een lidmaatschap eindigt, voor de job gedraaid had.
- **De lijst leden/subverenigingen:** bovenop `IsActiefOp` is het lid of de sub zelf actief (`VerenigingIsActief`).

```csharp
public static Expression<Func<KoepelrelatieDocument, bool>> IsActiefOp(DateOnly vandaag) =>
    x => x.Actief
      && (x.Van == null || x.Van <= vandaag)
      && (x.Tot == null || x.Tot >= vandaag);

public static Expression<Func<KoepelrelatieDocument, bool>> VerenigingIsActief =>
    x => x.Verenigingsstatus == VerenigingStatus.Actief;
```

- De verenigingsstatus filtert enkel de lijst, niet de rechten (beslist 2026-12-09, zie sectie 5): een koepel leest het detail en de historiek van haar gestopt of dubbel lid wel.
- De `null`-gevallen zijn expliciet, zoals AGENTS.md vraagt: een vergelijking met `NULL` is in Postgres nooit waar. `vandaag` komt van `IClock.Today`.

### 3.5 Registratie

- Schema: beide types in `Admin.Schema` + `RegisterKoepelrelatieDocumenten()` in `ProjectionDocumentTypeRegistrations`, met indexen op `KoepelVCode` en `VCode`. Ook aanroepen in `AdminDocumentTypeRegistrations` (API).
- Migratie: `migrations/production/admin.projections/scripts/up/00015_add_koepelrelatie_documenten.sql` (idempotent). De API controleert het schema bij het opstarten.
- ProjectionHost: `opts.Projections.Add(new KoepelrelatieProjection(), ProjectionLifecycle.Async)` in `ConfigureMartenExtensions`, plus `POST v1/projections/koepelrelaties/rebuild`. De projectie zit ook in `all/rebuild`.
- API: `KoepelrelatieSequenceGuarder` + registratie in `Program.cs`, en een 412-bericht in `ValidationMessages.resx`. De `400` voor een niet-koepel is de `DomainException` `VerenigingIsGeenKoepel` (bericht in `ExceptionMessages.resx`).
- Bij de eerste deploy bouwt de shard op vanaf event 0. Met `BatchSize = 1` duurt dat even, net als bij `LidmaatschapProjection`. Plan het in.

## 4. Endpoint: de query

```text
koepel = Load<KoepelgegevensDocument>(vCode)              → null: 404
koepel.Koepelstatus != Koepel                              → 400
rijen  = Query<KoepelrelatieDocument>()
           .Where(x => x.KoepelVCode == vCode)
           .Where(KoepelrelatieDocument.IsActiefOp(vandaag))
           .Where(KoepelrelatieDocument.VerenigingIsActief)
           .OrderBy(x => x.VCode)
leden           = rijen lidmaatschap
subverenigingen = rijen subvereniging
```

`vCode` gaat door `VCode.Create` (400 bij een ongeldige vCode), zoals in `RelatieaanvragenVanVerenigingController`.

## 5. Puntje 2: lezen met `vr-namens` (gebouwd 2026-12-09)

`INamensLeesmachtiging` (`Admin.Api/Queries/NamensLeesmachtiging.cs`) controleert wat `vr-namens` mag lezen. Zonder `vr-namens` controleert ze niets: dan leest een beheerder. Een ongeldige `vr-namens` geeft `400`, zoals op elk endpoint.

**Detail en historiek** (op de event store sinds 2026-12-16). Eerst `404` als de vereniging niet bestaat, zoals aan de schrijfkant, die eerst de vereniging laadt. Daarna `ThrowIfNietGemachtigd(namens, vCode)`:

1. `namens == vCode` → ok.
2. Anders de `VerenigingState` van namens uit de event store. `KanHandelen` eist: ze bestaat, is niet verwijderd en niet `Dubbel`, zoals `NamensMachtigingMiddleware.LoadNamens`.
3. Dan de `VerenigingState` van de vereniging, en `NamensMachtiging.Create(namens, vereniging, vandaag)`: koepelstatus `Koepel`, privacyverklaring aanvaard, niet gestopt (2026-12-16), en de vereniging is subvereniging of actief lid van namens. Het lidmaatschap en de subvereniging staan in de stream van de vereniging, niet in die van de koepel.

Lukt het niet, dan volgt `NamensIsNietGemachtigdVoorVereniging`, een `403` via de bestaande `ForbiddenExceptionHandler`. Lezen en schrijven gebruiken zo letterlijk dezelfde regel. Vroeger las de check de koepelrelatie-projectie; die kan achterlopen, en dan las een koepel nog een vereniging waarvan de relatie net beëindigd was. Een `412` voor de relaties is er niet meer: de event store loopt niet achter. Kost: twee streams laden per lezing met `vr-namens` van een andere vereniging, net als bij elk command.

**Niet beperkt** (beslist 2026-12-09): `GET /koepelgegevens` en de GET-endpoints van relatieaanvragen. Ze bevatten geen persoonsgegevens, dus iedereen mag ze lezen, ook met `vr-namens`. Enkel detail, historiek en zoeken zijn beperkt.

**Zoeken** (herzien 2026-12-16). `Zoekfilter(namens)` laadt namens uit de event store: kan ze handelen (niet onbekend, verwijderd of dubbel) en als koepel (`NamensMachtiging.KanHandelenAlsKoepel`: koepelstatus `Koepel`, privacyverklaring aanvaard, niet gestopt)? Het filter zelf zit op het zoekdocument, in de ES-query (`BeheerVerenigingenZoekQuery.ZichtbaarVoor`), niet meer als lijst vCodes uit de koepelrelatie-projectie:

- `vCode == namens` (zichzelf);
- als koepel ook: een `nested` lidmaatschap met `andereVereniging == namens` en status `Actief`, of `subverenigingVan.andereVereniging == namens`; en dan niet `Gestopt`.

Dubbele en verwijderde verenigingen worden nooit gevonden (bestaand filter). Beslist 2026-12-16: op de status van het lidmaatschap, niet op de datums (`datumVan`/`datumTot` zijn tekst in de index, een range-query kan er niet op); gestopte leden en subverenigingen worden niet meer gevonden. De relatie en de gegevens komen zo uit hetzelfde document: een koepel vindt nooit gegevens van na het einde van de relatie, ook als de index achterloopt. Paginering en sortering blijven correct, want het filter zit in de query. `subverenigingVan` kreeg een expliciete mapping; oudere indexen hebben dezelfde velden via dynamic mapping, dus een reindex is niet nodig.

**Schrijven en lezen volgen dezelfde regels** (beslist 2026-12-09). De regel is de huidige `NamensMachtiging`, ongewijzigd. Het lezen krijgt er een kopie van op de projectie:

| | Schrijven: `NamensMachtiging` (aggregates) | Lezen: leesmachtiging (projectie) |
|---|---|---|
| namens = de vereniging zelf | ok | ok |
| namens is koepel + privacyverklaring | `Koepelgegevens` van namens | `KoepelgegevensDocument` van namens |
| relatie: sub, of actief lidmaatschap | `Verenigingssubtype` / `Lidmaatschappen`: status `Actief` én datums | `IsActiefOp(vandaag)`: status `Actief` én datums |

**De verenigingsstatus speelt niet mee in de rechten**, niet die van het lid en niet die van de koepel. Met `vr-namens` gaat het zoals zonder:
- *Gestopt.* Ook zonder `vr-namens` kun je een gestopte vereniging wijzigen, en een GET geeft ze terug met status `Gestopt`. Een koepel kan dat dus ook voor haar gestopt lid. Een gestopte koepel behoudt haar rechten.
- *Dubbel.* Schrijven op een dubbele vereniging wordt voor iedereen al geweigerd bij het laden (`VerenigingIsDubbel`), en een GET geeft de vereniging terug met status `Dubbel`. Een dubbel lid blijft dus leesbaar voor zijn koepel. Een dubbele koepel kan niet handelen: `LoadNamens` laadt haar niet, dus aan de schrijfkant `403`. Het lezen volgt dat.
- Enkel de *lijst* leden/subverenigingen filtert op verenigingsstatus (`VerenigingIsActief`). Dat is een keuze over wat er getoond wordt, geen recht.

Gevolgen:
- `NamensMachtiging` verandert niet.
- Tests: `Given_A_Koepel_That_Reads_With_Namens` (unit, de koepelregel, naast `Given_A_Command_With_Namens` voor het schrijven) en `When_Reading_With_Vr_Namens` (E2E: lid, sub, gepland lid, buitenstaander, zichzelf, onbekend, zoeken). Het zijn twee sets: de schrijfkant werkt op aggregates, de leeskant op documenten.
- **Eventual consistency.** Net na een bevestiging kan een GET van de koepel nog `403` geven, tot de projectie bij is, terwijl schrijven al mag. Met `expectedSequence` wacht de check daarom ook op deze shard (`412` als die nog niet zo ver is). Zoeken heeft geen `expectedSequence`.

## 6. Overwogen en afgewezen

| Alternatief | Waarom niet |
|---|---|
| Leden in `koepelgegevens` van de detail | Te groot (de reden van dit endpoint), en elke naamswijziging van een lid herschrijft de detail van de koepel |
| Eén document per koepel met arrays | Zie 3.1: zware herschrijvingen, en de check moet het hele document laden |
| `MultiStreamProjection<TDoc,TId>` | Zie 3.2: custom groupers per fan-out-event, maar één documenttype |
| Koepels in de ES-zoekindex | Fan-out in ES bij elke relatie- en datumwijziging, en "loopt vandaag" is in ES lastig zonder nachtelijke herindexering |
| Enkel de status uit de nachtelijke job | Tot de job gedraaid heeft, kan een koepel nog lezen en schrijven op een lid waarvan het lidmaatschap voorbij is (beslist 2026-12-09: status én datums, lezen en schrijven) |

## 7. Beslissingen en open vragen

Beslist 2026-12-09:
1. Enkel actieve leden: het lidmaatschap heeft status `Actief` (domein en nachtelijke job) én vandaag valt binnen de datums. Dat geldt ook voor schrijven (`NamensMachtiging`).
2. Een vereniging die geen koepel is: `400`.
3. Gestopte en als dubbel gemarkeerde verenigingen gaan uit de lijsten, maar de koepel leest hun detail en historiek wel. Met de status op de rij is terugdraaien goedkoop: het filter aanpassen volstaat, zonder rebuild.
4. Het veld heet `koepelstatus`. `isKoepelvereniging` kwam uit oude docs.
5. Een gestopte of dubbele koepel: `200` op `/koepelgegevens`, met haar verenigingsstatus in het antwoord, zoals in de detail. Met `vr-namens` kan een dubbele koepel niet handelen (`403`), zoals aan de schrijfkant; een gestopte wel.
7. `expectedSequence` is de sequentie van de event store, dezelfde voor elke projectie. Sinds 2026-12-16 leest de check van detail en historiek de event store, dus wacht ze niet meer op de koepelrelatie-projectie (de `412` `Status412NamensLeesmachtiging` is weg). Zoeken filtert op het zoekdocument zelf (sectie 5).
6. Schrijven en lezen volgen dezelfde regels, en dat is de huidige `NamensMachtiging`. De verenigingsstatus speelt niet mee in de rechten, niet die van het lid en niet die van de koepel: met `vr-namens` gaat het zoals zonder. Enkel de lijst filtert op status (sectie 5).

## 8. Stappen

1. Documenten + registratie (schema, API, ProjectionHost).
2. `KoepelrelatieProjection` + projectietests per event uit 3.3 (fictieve namen uit Lord of the Rings).
3. `GET /verenigingen/{vCode}/koepelgegevens`: controller, response models, examples, `SequenceGuarder`, 412-bericht in resx.
4. E2E (`When_Bevestig_Relatieaanvraag`): na een bevestiging staat de vereniging bij de leden; een niet-koepel geeft `400`, een onbekende vCode `404`. De gevallen per event (naam, datums, sub, gestopt, dubbel en correctie, verwijderd, samenvoeging, `Actief`/`VerenigingIsActief` in Postgres) zitten in de projectietests.
5. Postman: de koepels-collectie wordt in de Postman workspace onderhouden (`postman/features/koepels/scenarios.js` wordt niet meer bijgewerkt). Het nieuwe `GET` daar toevoegen.
