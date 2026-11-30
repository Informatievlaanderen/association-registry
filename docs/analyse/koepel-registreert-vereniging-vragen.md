# OR-3806: koepel registreert een nieuwe vereniging — open vragen

> Status: werkdocument · 2026-11-27
> Basis: de storytekst van OR-3806, story 6 in `koepels-ontbrekende-punten.md`, punt 7 in `relatieaanvragen-onduidelijkheden.md` en de code op `main` (8.350.0).
> `isKoepelvereniging: true` uit de story lezen we als `koepelstatus = Koepel` (0.6).

## Wat de story al beslist

| Onderwerp | Story |
|---|---|
| SUB rechtstreeks, lidmaatschap via een aanvraag | Lidmaatschap: aanvraag `Aangevraagd`, geen relatie en geen subtypewijziging. SUB: subtype `SUB` + `SubverenigingVan` samen, zonder aanvraag. Dat beantwoordt punt 7 in `relatieaanvragen-onduidelijkheden.md`. |
| Relatietype | Altijd expliciet, geen standaardwaarde. |
| `SubverenigingVan` | Geen `van`/`tot`. Er komt niets bij. |
| Dubbelpreventie | De bestaande controle geldt, ongeacht het kanaal. |
| Beheer | Registratie geeft geen beheerrecht. Daarvoor zijn een actuele relatie en de GI-voorwaarden nodig (story 9/18). |
| Ontvanger zonder vertegenwoordiger | De aanvraag mag bestaan. Later een vertegenwoordiger toevoegen verschuift de vervaldatum niet. Dat doet de code al: de `vervalDatum` ligt vast in `RelatieaanvraagWerdIngediend`. |

## Wat er vandaag is

| | `POST /v1/verenigingen/vzer` | `POST /v1/verenigingen/kbo` |
|---|---|---|
| Dubbels | `409` met de mogelijke dubbels en een `VR-BevestigingsToken`. Met het token: registratie. Zonder locaties: geen controle. | KBO-nummer al gekend: `200` met `Location` naar de bestaande vereniging, zonder events. |
| Opslag | Eén nieuwe stream (`SaveNew`). Daarna nog `ProbeerAdresTeMatchen` via de outbox. | MAGDA `RegistreerInschrijving` **vóór** het bewaren. Dat draait niet terug als het bewaren daarna faalt. |
| Subtype | Leeg (`Default`) na registratie | Geen subtype |
| `vr-namens` | Niet gelezen | Niet gelezen |

- `POST /v1/verenigingen/feitelijkeverenigingen` is een oudere ingang op hetzelfde VZER-command.
- Indienen en bevestigen tonen al hoe twee streams en de lock-documenten in één transactie bewaard worden (`RelatieaanvraagRepository.SaveBevestiging`).
- Er bestaat nog niets voor VLO.

---

## Vragen

### 1. Bestaande endpoints uitbreiden, of een nieuw endpoint?

**Voorstel:** de twee bestaande endpoints krijgen een optioneel object `koepel`. Zonder dat object verandert er niets.

- De dubbelpreventie, de validaties, MAGDA/KSZ en de adresmatch werken dan vanzelf, voor elk kanaal.
- De oude ingang `feitelijkeverenigingen` krijgt het object niet.

```http
POST /v1/verenigingen/vzer
VR-Initiator: OVO000000
vr-namens: V0000001

{
  "naam": "Schuttersgilde Hobbitstee",
  "...": "bestaande registratievelden",
  "koepel": {
    "koepelVCode": "V0000001",
    "relatieType": "Subvereniging"
  }
}
```

- [ ] Akkoord met uitbreiden?

### 2. Waar komt de koepel vandaan: `vr-namens` of de body?

**Voorstel:** `koepelVCode` staat in de body, zoals bij `POST /relatieaanvragen`.

- Met een `koepel`-object is `vr-namens` verplicht. Ontbreekt het: `400` "vr-namens is verplicht."
- `vr-namens` moet gelijk zijn aan `koepelVCode`, want de nieuwe vereniging bestaat nog niet. Anders `400`. Hergebruiken we hier "De aanvrager moet een partij van de relatieaanvraag zijn.", of komt er een eigen boodschap?
- Zonder `koepel`-object blijft `vr-namens` optioneel en verandert er niets.

**Alternatief:** geen `koepelVCode` in de body, en de koepel is altijd `vr-namens`.

- [ ] Body + gelijk aan `vr-namens`, of enkel `vr-namens`?
- [ ] Boodschap bij een verschil?

### 3. Gegevens van de relatie in het request?

| Relatietype | Wat kan er mee | Voorstel |
|---|---|---|
| `Subvereniging` | `identificatie` en `beschrijving` van `SubverenigingVan`. Die bestaan al bij `PATCH /subtype` en bij bevestigen. | Allebei optioneel |
| `Lidmaatschap` | De `beschrijving` van de aanvraag, zoals bij `POST /relatieaanvragen` | Optioneel |

- [ ] Akkoord? Of geen enkel extra veld, zodat de relatie of de aanvraag zonder gegevens start?

### 4. KBO-vereniging met `Subvereniging`

Een vereniging met rechtspersoonlijkheid kan geen sub zijn. Op het KBO-endpoint kan dus enkel `Lidmaatschap`.

**Voorstel:** `400` zonder iets te laden en vóór de MAGDA-calls, met de boodschap van `SubverenigingsaanvraagIsNietToegestaan`.

- [ ] Akkoord, of een eigen boodschap?

### 5. Een VZER met mogelijke dubbels (`409`)

**Voorstel:** VR doet niets automatisch. De koepel kiest zelf:

- opnieuw met het `VR-BevestigingsToken`: een nieuwe vereniging en de koppeling;
- of de bestaande vereniging gebruiken, via `POST /relatieaanvragen` (story 2).

Het token wordt over het hele request berekend, het `koepel`-object inbegrepen. Wie na de `409` het relatietype wijzigt, krijgt dus een ongeldig token.

- [ ] Akkoord?

### 6. Een KBO-vereniging die al in VR staat

Vandaag geeft dat `200` met de `Location` van de bestaande vereniging. Wat gebeurt er met de gewenste koppeling?

| Optie | Gevolg |
|---|---|
| a. `200` zoals vandaag, zonder koppeling | De koepel moet zelf nog `POST /relatieaanvragen` doen. Bij de Excel-upload gaat de koppeling stil verloren. |
| b. VR dient voor de bestaande vereniging een lidmaatschapsaanvraag in, met de regels van story 2 | Voor een KBO is het resultaat dan altijd een aanvraag, nieuw of bestaand. Maar faalt een regel van story 2, dan krijg je een `400` terwijl de vereniging wel bestaat. |
| c. `400` "De vereniging bestaat al" met de vCode | Duidelijk, maar het wijkt af van het huidige `200`. |

- [ ] Welke optie? Mijn voorkeur gaat naar **b**: zo wordt de koppeling uit de story ook verwerkt als de KBO-vereniging al gekend is.

### 7. Welke controles op de koepel?

**Voorstel:** `BeoogdeKoepel.Create` hergebruiken, met dezelfde boodschappen als bij indienen:

- de koepel moet een KBO-vereniging zijn;
- haar status moet `Koepel` zijn.

Verder:

- De privacyverklaring is niet nodig, zoals bij indienen. Ze geldt enkel voor het latere beheer.
- De koepel wordt gecontroleerd **vóór** de vCode, de dubbelcontrole en MAGDA `RegistreerInschrijving`. Een fout op de koepel verbruikt dan geen vCode en schrijft niets in bij MAGDA.
- Een verwijderde of dubbele koepel faalt al bij het laden. Een gestopte koepel wordt nergens gecontroleerd, ook niet bij indienen.

- [ ] Akkoord? Moet een **gestopte** koepel hier geweigerd worden?

### 8. Lidmaatschap: registratie en aanvraag in één transactie?

De story vraagt "beide of geen van beide" enkel voor SUB. Bij SUB is dat eenvoudig: het subtype-event zit in dezelfde nieuwe stream als de registratie.

Bij een lidmaatschap zijn er twee streams: de nieuwe vereniging en de aanvraag `RA…`, met de lock-documenten.

**Voorstel:** één transactie, zoals bij bevestigen. Lukt de aanvraag niet, dan wordt de vereniging ook niet geregistreerd.

- In de praktijk faalt de aanvraag enkel op de koepel (vraag 7), en die controleren we vooraf. Een nieuwe vereniging heeft nog geen relaties of open aanvragen.
- MAGDA `RegistreerInschrijving` (KBO) blijft buiten die transactie, zoals vandaag.

- [ ] Akkoord met één transactie?

### 9. Response

**Voorstel:**

- `202`, met `Location` en `ETag` van de vereniging, zoals vandaag.
- `VR-Sequence`: de hoogste van de twee streams, zodat de klant op beide projecties kan wachten.
- Bij een lidmaatschap is er nog een verwijzing naar de aanvraag nodig:

| Optie | Hoe |
|---|---|
| a. Extra header | `VR-Relatieaanvraag: /v1/relatieaanvragen/RA0000002` |
| b. Niets extra | De klant vraagt `GET /v1/verenigingen/{vCode}/relatieaanvragen` op |

- [ ] a of b? Voor de upload en de BFF is a handiger.

### 10. Notificaties en de uitnodiging via VLO: in deze story?

Het VLO-contract bestaat nog niet (0.7, story 14). Stories 2, 3, 5 en 23 hebben het ook uitgesteld.

**Voorstel:**

- Niet in deze story.
- Later komt het uit de events, via de outbox:
  - de registratie;
  - `RelatieaanvraagWerdIngediend` of het SUB-subtype-event.
- VR houdt niet bij of er een uitnodiging verstuurd werd.

Wel nu te beslissen:

- [ ] In scope of niet?
- [ ] Welke vertegenwoordigers krijgen de uitnodiging?
  - Bij een VZER: die uit het request.
  - Bij een KBO: die uit de KBO (MAGDA)?
- [ ] Zonder vertegenwoordigers: geen uitnodiging, de rest gaat gewoon door. Akkoord?

### 11. Kleinere punten (aangenomen, tenzij je iets anders wil)

- **Excel-upload:** buiten beschouwing, zoals eerder beslist. Let wel: een upload per rij botst op `409`-dubbels. Daar moet de tool zelf met het token kunnen omgaan.
- **Bevoegde VR-acties:** sturen `vr-namens` = de koepel mee, zoals bij story 2.
- **Audit:** `vr-namens` in de `CommandMetadata` hoort bij story 15. Hier niet.
- **Lidmaatschap:** het subtype van de nieuwe VZER blijft leeg tot de bevestiging. Dan wordt het `FV`, zoals nu al.
- **SUB:** de historiek van de nieuwe vereniging toont twee regels: de registratie en het subtype. `subverenigingVan` staat meteen in de detail, ook in Publiek, zoals bij `PATCH /subtype`.
- **Beheerrecht en de GI-voorwaarden** (story 9/18): geen werk in deze story.

---

## Samenvatting

| # | Vraag | Voorstel |
|---|---|---|
| 1 | Bestaande endpoints of nieuw? | Bestaande, met een optioneel `koepel`-object |
| 2 | Koepel uit body of `vr-namens`? | Body, en gelijk aan `vr-namens` (verplicht) |
| 3 | Relatiegegevens in het request? | SUB: `identificatie`/`beschrijving`. Lid: `beschrijving` van de aanvraag. Alles optioneel. |
| 4 | KBO + `Subvereniging` | `400` vóór MAGDA |
| 5 | VZER met dubbels | `409` zoals nu, de koepel kiest |
| 6 | KBO al gekend | **Open:** a, b of c (voorkeur b) |
| 7 | Controles op de koepel | `BeoogdeKoepel.Create` vooraf, geen privacyverklaring. Gestopt? |
| 8 | Lid: één transactie? | Ja |
| 9 | Verwijzing naar de aanvraag | **Open:** header of niets |
| 10 | VLO in scope? | Nee, later uit de events |
