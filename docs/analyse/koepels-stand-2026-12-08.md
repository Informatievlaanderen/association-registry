# Koepels — stand van zaken op 2026-12-08

> Basis: `koepels-ontbrekende-punten.md` (laatst bijgewerkt 2026-11-27), `relatieaanvragen-onduidelijkheden.md`, `koepel-registreert-vereniging-vragen.md` en de code op `or-3868` (`13273e5c6`).
> De analyse zelf is sinds 27 november niet meer bijgewerkt. Dit document legt ze naast de code: wat is gebouwd, waar wijkt de code af, en wat staat nog open.

## 1. Gebouwd

| Story | Wat | Commit(s) |
|---|---|---|
| 1 + 25 | `PATCH /koepelgegevens`, `Koepelstatus` als value object met `Labels` (ook het "later"-punt uit de analyse) | or-3800, or-3868 |
| 2, 4 | Relatieaanvraag indienen, in beide richtingen (`IngediendeRelatieaanvraag`/`OntvangenRelatieaanvraag`), prefix `RA` | or-3802 |
| 3, 5 | Bevestigen en weigeren | or-3805 |
| 23 | Intrekken | or-3805 |
| 13 | Verval na 90 dagen (scheduled host, durable queue) | or-3815 |
| 10 (+ 7) | `GET /relatieaanvragen/{aanvraagId}` en `GET /verenigingen/{vCode}/relatieaanvragen` | — |
| 9 + 18 | `vr-namens` op elk command met `ITargetsVereniging`: dezelfde vereniging, of een koepel met privacyverklaring en een rechtstreekse relatie die vandaag loopt → anders `403` | or-3809 |
| 15 | `vr-namens` in de historiek | or-3809 |
| 6 (deels) | VZER registreren met `vr-namens`; de koepel maakt er daarna met `PATCH /subtype` haar sub van | or-3806 |
| 24 (deels) | Koepel wijzigt of beëindigt de SUB-relatie via `PATCH /subtype` met `vr-namens` | or-3806 |
| — | Lidmaatschappen krijgen een status (gepland/actief/verlopen) via een nachtelijke job | or-3307 |

## 2. Code wijkt af van de analyse (bevestigen of analyse aanpassen)

1. **Koepelstatus terug naar `NietBepaald`.** De analyse zegt "alle overgangen toegelaten". De code laat dat niet meer toe (`KoepelstatusKanNietNaarNietBepaaldGewijzigdWorden`) en heeft een vierde waarde `Onbekend`. 0.6 noemt nog drie waarden.
2. **Sub beëindigt zelf haar SUB-relatie.** 0.9 beslist: met `vr-namens` = de sub zelf → `403`. In de code mag een vereniging altijd op zichzelf handelen (`NamensMachtiging`), en `PATCH /subtype` naar `FV` of `NB` heeft geen extra check. **Beslist 2026-12-08: de code klopt**, een correctie moet altijd kunnen (bv. een per ongeluk bevestigde relatie). De analyse (0.9) moet aangepast worden. Er is nog geen test voor dit geval.
3. **Story 6 anders opgelost dan in `koepel-registreert-vereniging-vragen.md`.** Daar was het voorstel: een optioneel `koepel`-object in het registratierequest, en registratie + aanvraag in één transactie. Gebouwd is: registreren met `vr-namens`, daarna aparte calls (subtype of relatieaanvraag). Vragen 1, 2, 3, 8 en 9 uit dat document zijn daardoor achterhaald. Enkel de VZER-registratie kent `vr-namens`, de KBO-registratie niet (vraag 6 blijft open).

## 3. Nog niet gebouwd

| Story | Wat ontbreekt | Blokkeert op |
|---|---|---|
| 17 | Overzicht van leden/subverenigingen van een koepel (`koepelgegevens.leden`/`subverenigingen` of eigen endpoint) | Vorm (detail of endpoint, paginering), definitie "actueel" |
| N1 | Relaties opruimen als een koepel `GeenKoepel`/`Onbekend` wordt. Nu blijven ze staan; enkel de beheerrechten vallen weg | Verwijderen of stopzetten, sync/async, open aanvragen |
| 11 | Expliciete actie "lidmaatschap stopzetten". Nu kan de koepel `tot` zetten met de gewone `PATCH` | Nieuwe actie of bestaande `PATCH`? |
| 6 (rest) | KBO-vereniging registreren namens een koepel | Vraag 6: KBO al gekend |
| 24 (rest) | Een sub naar een andere koepel verhangen | Betekenis "beheren" |
| 14 | Notificaties naar VLO | VLO-contract |
| 22 | Gezamenlijk wijzigingenoverzicht | Vorm, periode, scope |
| 16 | Clusters | In VR of mediatorplatform? |
| 21 | Interne correctie van een aanvraag | Nodig? |
| 8 | Initiële Excel-upload | Migratietool, rapportering, atomiciteit |

## 4. Open vragen voor de FA

**Relatieaanvragen**
- Aanvragen die niet meer kunnen slagen (vereniging verwijderd, dubbel, gestopt, koepel niet meer koepel) blijven open tot het verval. Automatisch afsluiten, of laten vervallen? En bij dubbel: verhuizen naar de authentieke vereniging? (onduidelijkheden punt 4)
- Bevestigen schrijft naar twee streams: welke `ETag`, `VR-Sequence` en `Location`? Voorlopig die van de aanvraag. (punt 8)
- ~~`400` of `403` als de verkeerde partij bevestigt, weigert of intrekt? (punt 9)~~ Beslist 2026-12-08: `403`. Gebouwd in een aparte wijziging.
- Vullen we `identificatie`/`beschrijving` van het nieuwe lidmaatschap bij bevestiging? (story 3)
- Bij een koepel die `GeenKoepel` wordt: is weigeren of verval de enige uitweg voor haar open aanvragen? (story 4)

**Lidmaatschappen**
- "Actueel lidmaatschap": telt een lidmaatschap met `van` in de toekomst? De machtiging gebruikt nu "loopt vandaag". (stories 12, 17)
- ~~Gelden K3, K5 en K6 ook op het bestaande `POST /lidmaatschappen` en `PATCH /subtype`? (story 12)~~ Beslist 2026-12-08: ja, gebouwd (zie de regelcheck, sectie 6). Een open relatieaanvraag blokkeert ook, en een toekomstig lidmaatschap telt als niet beëindigd.
- Randgeval, na te vragen bij de FA: wie lid wordt, krijgt subtype `FV`. Na het beëindigen van het lidmaatschap blijft dat `FV`, en `FV` blokkeert een subverenigingsaanvraag. De vereniging moet dan eerst zelf haar subtype naar `NB` zetten (of rechtstreeks `SUB` via `PATCH /subtype`).

**Overige**
- Verval in UTC-dagen of Brusselse tijd? (story 13)
- Stories 14, 16, 21, 22 en 8: de blokkerende vragen uit `koepels-ontbrekende-punten.md` zijn nog niet beantwoord.

**Al beantwoord door de code, enkel nog afvinken in de analyse:** prefix `RA` (0.5); calls zonder `vr-namens` houden hun rechten (0.9); de beheerrechten vervallen meteen bij de statuswissel (N1); `vr-namens` in de metadata (15); de beheerscope wordt per request uit de aggregates berekend, zonder projectie (18).
