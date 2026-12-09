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

- **De relatie:** `Actief` staat als `bool` op de rij. De projectie rekent het uit: een sub is altijd actief, een lidmaatschap is actief als zijn status `Actief` is. De lidmaatschapsstatus zelf bewaren we niet. Voor de rechten van puntje 2 volstaat `Any(x => … && x.Actief)`.
- **De lijst leden/subverenigingen:** bovenop `Actief` is het lid of de sub zelf actief:

```csharp
public static Expression<Func<KoepelrelatieDocument, bool>> VerenigingIsActief =>
    x => x.Verenigingsstatus == VerenigingStatus.Actief;
```

De lijst gebruikt `.Where(x => x.Actief).Where(VerenigingIsActief)`.

- De verenigingsstatus filtert enkel de lijst, niet de rechten (beslist 2026-12-09, zie sectie 5).
- De status van een lidmaatschap komt van het domein en de nachtelijke job (beslist 2026-12-09), niet uit de datums bij de query. Zo is er geen `IClock` nodig in de query.
- Aandachtspunt voor puntje 2: `NamensMachtiging` rekent met de datums. Op de dag dat een lidmaatschap start of eindigt, tot de job gedraaid heeft, kunnen schrijven en lezen dus verschillen. Toevoegen en wijzigen zetten de status meteen goed; enkel de overgang door het verstrijken van de tijd wacht op de job.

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
           .Where(x => x.Actief)
           .Where(KoepelrelatieDocument.VerenigingIsActief)
           .OrderBy(x => x.VCode)
leden           = rijen lidmaatschap
subverenigingen = rijen subvereniging
```

`vCode` gaat door `VCode.Create` (400 bij een ongeldige vCode), zoals in `RelatieaanvragenVanVerenigingController`.

## 5. Hoe puntje 2 hierop past (later)

**Detail en historiek met `vr-namens`.** Een query-service in de API, bv. `ILeesmachtigingQuery.IsToegelaten(namens, vCode)`:

1. `namens == vCode` → ok.
2. Anders `Load<KoepelgegevensDocument>(namens)`: koepel en privacyverklaring geaccepteerd?
3. Anders `Query<KoepelrelatieDocument>().Any(x => x.KoepelVCode == namens && x.VCode == vCode && x.Actief)`.

Dat zijn twee lookups op een index, zonder aggregates te laden. Het antwoord is `403` via de bestaande `ForbiddenExceptionHandler`.

**Zoeken met `vr-namens`.** Haal de vCodes op met `Query<KoepelrelatieDocument>().Where(koepel == namens && x.Actief).Select(x => x.VCode)`. Gebruik enkel `Actief`, zonder `VerenigingIsActief`: gestopte leden blijven vindbaar, met hun status, net als zonder `vr-namens`. Voeg dan `namens` toe, voeg `namens` toe, en geef ze als `terms`-filter op `vCode` mee aan Elasticsearch. 2000 termen is ruim onder de limiet van ES (65 536). Paginering en sortering blijven in ES. De ES-index hoeft dus niet te weten wie welke koepel heeft: geen extra fan-out daar.

**Schrijven en lezen volgen dezelfde regels** (beslist 2026-12-09). De regel is de huidige `NamensMachtiging`, ongewijzigd. Het lezen krijgt er een kopie van op de projectie:

| | Schrijven: `NamensMachtiging` (aggregates) | Lezen: leesmachtiging (projectie) |
|---|---|---|
| namens = de vereniging zelf | ok | ok |
| namens is koepel + privacyverklaring | `Koepelgegevens` van namens | `KoepelgegevensDocument` van namens |
| relatie: sub, of actief lidmaatschap | `Verenigingssubtype` / `Lidmaatschappen` (datums) | `Actief` (status uit de job) |

**De verenigingsstatus speelt niet mee in de rechten**, niet die van het lid en niet die van de koepel. Met `vr-namens` gaat het zoals zonder:
- *Gestopt.* Ook zonder `vr-namens` kun je een gestopte vereniging wijzigen, en een GET geeft ze terug met status `Gestopt`. Een koepel kan dat dus ook voor haar gestopt lid. Een gestopte koepel behoudt haar rechten.
- *Dubbel.* Schrijven wordt voor iedereen al geweigerd bij het laden (`VerenigingIsDubbel`), en een GET geeft de vereniging terug met status `Dubbel`. Een dubbele koepel behoudt haar rechten, net zoals ze zonder `vr-namens` zou handelen.
- Enkel de *lijst* leden/subverenigingen filtert op verenigingsstatus (`VerenigingIsActief`). Dat is een keuze over wat er getoond wordt, geen recht.

Gevolgen:
- `NamensMachtiging` verandert niet.
- **Eén set testgevallen** (theory data) draait tegen beide vormen, zodat ze niet uit elkaar groeien. Daarin zitten ook een gestopt lid (toegelaten) en een gestopte koepel (toegelaten).
- **Eventual consistency.** Net na een bevestiging kan een GET van de koepel nog `403` geven, tot de projectie bij is, terwijl schrijven al mag. Ofwel aanvaarden, ofwel bij `vr-namens` ook op deze shard wachten als `expectedSequence` meegegeven is.

## 6. Overwogen en afgewezen

| Alternatief | Waarom niet |
|---|---|
| Leden in `koepelgegevens` van de detail | Te groot (de reden van dit endpoint), en elke naamswijziging van een lid herschrijft de detail van de koepel |
| Eén document per koepel met arrays | Zie 3.1: zware herschrijvingen, en de check moet het hele document laden |
| `MultiStreamProjection<TDoc,TId>` | Zie 3.2: custom groupers per fan-out-event, maar één documenttype |
| Koepels in de ES-zoekindex | Fan-out in ES bij elke relatie- en datumwijziging, en "loopt vandaag" is in ES lastig zonder nachtelijke herindexering |
| Datums bij de query vergelijken met vandaag | De nachtelijke job houdt de status al bij; de status volgen is eenvoudiger en loopt gelijk met de detail (beslist 2026-12-09) |

## 7. Beslissingen en open vragen

Beslist 2026-12-09:
1. Enkel actieve leden: het lidmaatschap heeft status `Actief` (domein en nachtelijke job). Geplande en verlopen lidmaatschappen tellen niet.
2. Een vereniging die geen koepel is: `400`.
3. Gestopte en als dubbel gemarkeerde verenigingen gaan uit de lijsten. *Nog na te vragen*, maar zo gebouwd. Met de status op de rij is terugdraaien goedkoop: het filter aanpassen volstaat, zonder rebuild.
4. Het veld heet `koepelstatus`. `isKoepelvereniging` kwam uit oude docs.
5. Een gestopte of dubbele koepel: `200`, met haar verenigingsstatus in het antwoord, zoals in de detail.
6. Schrijven en lezen volgen dezelfde regels, en dat is de huidige `NamensMachtiging`. De verenigingsstatus speelt niet mee in de rechten, niet die van het lid en niet die van de koepel: met `vr-namens` gaat het zoals zonder. Enkel de lijst filtert op status (sectie 5).

## 8. Stappen

1. Documenten + registratie (schema, API, ProjectionHost).
2. `KoepelrelatieProjection` + projectietests per event uit 3.3 (fictieve namen uit Lord of the Rings).
3. `GET /verenigingen/{vCode}/koepelgegevens`: controller, response models, examples, `SequenceGuarder`, 412-bericht in resx.
4. E2E (`When_Bevestig_Relatieaanvraag`): na een bevestiging staat de vereniging bij de leden; een niet-koepel geeft `400`, een onbekende vCode `404`. De gevallen per event (naam, datums, sub, gestopt, dubbel en correctie, verwijderd, samenvoeging, `Actief`/`VerenigingIsActief` in Postgres) zitten in de projectietests.
5. Postman: de koepels-collectie wordt in de Postman workspace onderhouden (`postman/features/koepels/scenarios.js` wordt niet meer bijgewerkt). Het nieuwe `GET` daar toevoegen.
