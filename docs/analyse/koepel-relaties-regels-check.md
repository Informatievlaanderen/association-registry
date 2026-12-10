# Koepelrelaties: businessregels naast de code

> Status: werkdocument · 2026-12-08
> Basis: de regels "Koepel relations: business rules to verify" (R-ROLE, S1–S8, V1–V5, P1–P3) en de code op `or-3868` (`13273e5c6`).
> Paden zonder prefix: `src/AssociationRegistry/DecentraalBeheer/Relatieaanvragen/`. Unittests: `test/AssociationRegistry.Test.Admin.Api/DecentraalBeheer/Relatieaanvragen/When_Dien_Relatieaanvraag_In/` (hieronder "DienIn-tests").

## Het belangrijkste verschil vooraf

De regels leiden de rollen af uit de aanvrager: wie koepel is, wordt koepel (R-ROLE-1/2). De code doet dat niet: het request bevat zelf `koepelVCode` en `verenigingVCode`. `vr-namens` is de aanvrager en moet één van beide zijn (`Partijen.Create`).

**Beslist 2026-12-08: de code klopt, dit is de flow.** `koepelVCode` is de koepel, of wordt het. Vraagt de koepel aan (`vr-namens` = `koepelVCode`), dan moet ze als koepel geïdentificeerd zijn. Vraagt de vereniging aan, dan kan de koepel zich nog als koepel identificeren voor ze bevestigt. Een koepel kan zo ook zelf lid worden van een andere koepel.

## 1. Rollen

| Regel | Status | Waar | Tests | Afwijking |
|---|---|---|---|---|
| R-ROLE-1 | Geïmplementeerd (beslist) | `Partijen.Create`; `Relatieaanvraag.DienIn` kiest `BeoogdeKoepel.Create` als de aanvrager de koepel is | `When_Creating_Partijen/*`, DienIn-tests `Given_A_Koepel_And_A_Vereniging` | De rol komt uit het request (`koepelVCode`), niet uit de koepelstatus van de aanvrager. Zo beslist. |
| R-ROLE-2 | Geïmplementeerd (beslist) | idem, `BeoogdeKoepel.CreateAlsOntvanger` als de vereniging aanvraagt | `When_The_Vereniging_Asks_*` | idem |

## 2. Scenario's

| # | Status | Tests | Afwijking |
|---|---|---|---|
| S1 Koepel K → Lid → Ver A | Geïmplementeerd | `When_The_Koepel_Asks_A_Lidmaatschap_*` | — |
| S2 Koepel K → Lid → Koepel L | Geïmplementeerd | `When_Two_Koepels_Become_Lid_Of_Each_Other_*` | L kan ook de koepel worden als het request dat zegt (zie boven). |
| S3 Koepel K → Sub → Ver A | Geïmplementeerd | `Given_A_Subverenigingsaanvraag`, regeltests | Extra: A moet subtype leeg of `NB` hebben; `FV` geeft `400`. |
| S4 Koepel K → Sub → Koepel L | Geïmplementeerd (`400`) | `With_A_Subvereniging_Met_Rechtspersoonlijkheid_*` | Boodschap is de algemene `SubverenigingsaanvraagIsNietToegestaan`. |
| S5 Ver A → Lid → Ver B | Gedeeltelijk | `With_A_Koepel_Zonder_Rechtspersoonlijkheid_*`, `When_The_Vereniging_Asks_A_Relatie_With_A_Koepel_That_Is_NietBepaald_Or_Onbekend_*` | Indienen kan als B KBO is en niet `GeenKoepel`. **Bevestigen kan pas als B als `Koepel` geïdentificeerd is** (`OntvangenRelatieaanvraag.Bevestig` → `BeoogdeKoepel.Create`). Volgens de regels volstaat KBO. |
| S6 Ver A → Lid → Koepel L | Geïmplementeerd | idem | V1 wordt bij indienen enkel als "niet `GeenKoepel`" gecontroleerd, volledig pas bij bevestigen. |
| S7 Ver A → Sub → Ver B | Gedeeltelijk | idem | Zoals S5. |
| S8 Ver A → Sub → Koepel L | Geïmplementeerd | idem | Zoals S6. |

## 3. Validaties

| Regel | Status | Waar | Tests | Afwijking |
|---|---|---|---|---|
| V1 identificatie | Geïmplementeerd, strenger getimed | `BeoogdeKoepel.Create` (aanvrager = koepel, en bij elke bevestiging); `CreateAlsOntvanger` (enkel `GeenKoepel` geweigerd) | `With_A_Koepel_That_Is_Not_Identified_As_Koepel_As_Aanvrager_*`, `With_A_Koepel_That_Is_GeenKoepel_*`, `Given_A_Relatieaanvraag_That_Cannot_Be_Bevestigd` | Als ontvanger mag de koepel bij indienen `NietBepaald`/`Onbekend` zijn. De privacyverklaring is **niet** vereist (`When_The_Privacyverklaring_Is_Not_Accepted_Then_It_Is_Saved`). |
| V2 koepel is KBO | Geïmplementeerd | `BeoogdeKoepel.Create` en `CreateAlsOntvanger` (`BeoogdeKoepelMoetKboVerenigingZijn`) | `With_A_Koepel_Zonder_Rechtspersoonlijkheid_*` (beide richtingen) | Geldt voor alle scenario's, niet enkel S5/S7. |
| V3 sub is geen KBO | Geïmplementeerd | `Subverenigingsaanvraag.MagSubverenigingWorden` | `With_A_Subvereniging_Met_Rechtspersoonlijkheid_*` | Extra: subtype `FV` blokkeert ook (`With_A_Subvereniging_With_Subtype_FeitelijkeVereniging_*`). |
| V4 geen actieve/open SUB | Geïmplementeerd | Lid: `Lidmaatschapsaanvraag.CheckRules` (`SubverenigingKanGeenLidWorden`, `VerenigingMetOpenSubverenigingsaanvraagKanGeenLidWorden`). Sub: `MagSubverenigingWorden` + `SubverenigingsaanvraagStaatAlOpen` | `With_A_Subvereniging_Of_Another_Koepel_*` (beide types), `To_Become_Subvereniging_Of_Another_Koepel_*` | Een actieve SUB bij een Sub-aanvraag geeft de algemene `SubverenigingsaanvraagIsNietToegestaan`, geen eigen boodschap. |
| V5 geen actief/open Lid (Sub) | Geïmplementeerd, strenger | `Subverenigingsaanvraag.CheckRules` (`VerenigingMetLidmaatschapKanGeenSubverenigingWorden`, `VerenigingMetOpenLidmaatschapsaanvraagKanGeenSubverenigingWorden`) | `With_A_Lidmaatschap_Of_Another_Koepel_*`, `With_A_Future_Lidmaatschap_*`, `To_Become_Lid_Of_Another_Koepel_Then_A_Subvereniging_*` | Ook een **toekomstig** lidmaatschap blokkeert ("niet beëindigd"), niet enkel een actief. |

Alle regels worden **bij bevestiging opnieuw** gecontroleerd (`Lidmaatschapsaanvraag.Bevestig`, `Subverenigingsaanvraag.Bevestig`). Alle fouten zijn `DomainException` → `400` `ProblemDetails`, met boodschappen uit `ExceptionMessages.resx`.

## 4. Machtiging namens een koepel

| Regel | Status | Waar | Tests | Afwijking |
|---|---|---|---|---|
| P1 zonder header: gewone detail | Geïmplementeerd | `DetailVerenigingController` (geen `vr-namens`) | bestaande E2E-detailtests | — |
| P2 met header: enkel als A lid is van L, anders `403` | **Ontbreekt voor lezen** | Enkel schrijfacties: `NamensMachtigingMiddleware` → `NamensMachtiging.Create` (`src/AssociationRegistry/DecentraalBeheer/Vereniging/Koepels/`) | Postman `namens-machtiging`, `Given_Vr_Namens` | `GET /verenigingen/{vCode}` en `GET .../relatieaanvragen` negeren `vr-namens`. Bij schrijven geeft machtiging ook: subvereniging, `Koepel` + privacyverklaring vereist. |
| P3 header niet te vervalsen | **Ontbreekt in VR** (bewust, 0.1) | — | — | VR vertrouwt de BFF. Elke client met een geldig ACM-token kan eender welke `vr-namens` sturen. |

## 5. Open vragen uit sectie 6

1. **Geeft Sub ook toegang?** Bij schrijven ja: `NamensMachtiging.IsLidOfSubverenigingVan`. Bij lezen is er geen check.
2. **Telt een open aanvraag mee?** Nee. Enkel een lidmaatschap dat vandaag loopt (`Geldigheidsperiode.OverlapsWith(vandaag)`) of een SUB. Toekomstige en beëindigde lidmaatschappen tellen niet.
3. **Relatie met jezelf:** geweigerd, `400` `VerenigingKanGeenRelatieMetZichzelfAanvragen` (`Partijen.Create`, getest).
4. **Dubbele Lid-aanvraag:** geweigerd. Open voor hetzelfde paar → `RelatieaanvraagVanHetzelfdeTypeStaatAlOpen` (ook van een ander type: `...VanEenAnderTypeStaatAlOpen`). Actief → `ErBestaatAlEenActieveFeitelijkeRelatie`. Toekomstig → `ActueelOfToekomstigLidmaatschapBijDezelfdeKoepel`. Alle drie getest.
5. **Omgekeerde relatie of cyclus:** toegestaan, geen cyclusdetectie (K9). Getest met `When_Two_Koepels_Become_Lid_Of_Each_Other_*`.
6. **Nesting:** geen limiet.
7. **Koepel-aanvrager faalt V1:** meteen `400` `BeoogdeKoepelIsNietAlsKoepelGeidentificeerd`, geen terugval op R-ROLE-2.
8. **Status verandert later:**
   - Koepel verliest status: bestaande relaties blijven staan (story N1 niet gebouwd). Open aanvragen blijven open tot verval; bevestigen faalt. De machtiging valt meteen weg.
   - VZER wordt later KBO: geen regel gevonden die bestaande SUB-relaties herbekijkt. Niet verder uitgezocht.
9. **Beëindigen geeft V4/V5 vrij?** Ja. Bevestigen, weigeren, intrekken en verval verwijderen de open-aanvraagsleutels (`RelatieaanvraagRepository.ReleaseGuards`). Een lidmaatschap met `tot` voorbij en een SUB die naar `FV`/`NB` gaat, blokkeren niet meer. Kanttekening: tussen de vervaldatum en de nachtelijke verval-job blijft een vervallen aanvraag het paar blokkeren.
10. **Overzicht leden/subs:** niet gebouwd (story 17), niet beslist.
11. **Race conditions:** unieke sleutels in `OpenRelatieaanvraagDocument` (per koepel–verenigingpaar, en één open SUB per vereniging), in dezelfde transactie als de events → `RelatieaanvraagStaatAlOpen`. **Gat:** een Lid-aanvraag bij K1 en een Sub-aanvraag bij K2 voor dezelfde vereniging hebben andere sleutels en kunnen tegelijk open raken (V4/V5). De bevestiging controleert de regels opnieuw en schrijft met optimistic concurrency op de stream van de vereniging, dus een tegenstrijdige **relatie** ontstaat niet. **Geen test** voor de sleutelbewaking.
12. **Consistente 400's en tests:**
    - Alle domeinregels: `400` `ProblemDetails` met een resx-boodschap. Unittest per validatie aanwezig.
    - De verkeerde partij bij bevestigen/weigeren/intrekken gaf `400` (`NamensIsNietDeOntvanger`/`NamensIsNietDeAanvrager`), een verkeerde `vr-namens` op andere endpoints `403`. **Beslist 2026-12-08: wordt `403`.** Gebouwd: beide zijn geen `DomainException` meer en krijgen een `403` via `ForbiddenExceptionHandler`.
    - E2E dekt enkel de happy flow, `vr-namens` en één K6-geval. S5 en S7 (ontvanger KBO, niet geïdentificeerd) worden bij bevestigen niet apart getest.

## 6. Gedrag in de code dat niet in de regels staat

- `vr-namens` is verplicht voor relatieacties (`400` zonder) en moet een partij zijn (`403` bij indienen, bevestigen, weigeren en intrekken; indienen sinds 2026-12-10).
- De privacyverklaring is niet vereist om een aanvraag in te dienen of te bevestigen.
- Een koepel met status `GeenKoepel` kan niet aangevraagd worden.
- Een vereniging met subtype `FV` kan geen subvereniging worden via een aanvraag.
- Een toekomstig lidmaatschap blokkeert zowel een Lid-aanvraag bij dezelfde koepel als elke Sub-aanvraag.
- Eén open aanvraag per paar, ongeacht het type.
- Verval na 90 dagen (instelbaar). Intrekken enkel door de aanvrager, bevestigen en weigeren enkel door de ontvanger.
- Bij bevestiging: het lidmaatschap start vandaag zonder einddatum, subtype leeg/`NB` → `FV`; bij Sub wordt de vereniging `SUB` van de koepel. In één transactie met de aanvraag.
- **De rechtstreekse endpoints volgen dezelfde regels** (story 12, beslist en gebouwd 2026-12-08). De regels staan één keer in `BeoogdLid.Create` (V4) en `BeoogdeSubvereniging.Create` (V5, K7), naast `BeoogdeKoepel.Create`, en gelden voor de aanvragen en voor de rechtstreekse endpoints. Een open relatieaanvraag telt als de relatie die ze vraagt (K6):
  - `POST /lidmaatschappen`: de andere vereniging is een KBO-vereniging met status `Koepel` (`BeoogdeKoepel.Create`, V1/V2). De vereniging is van geen enkele koepel `SUB` en heeft geen open subverenigingsaanvraag (V4). Een lidmaatschap met de vereniging zelf geeft al `400` in `ToCommand`.
  - `PATCH /subtype` naar `SUB` van een koepel waarvan de vereniging nog geen sub is: geen niet-beëindigd lidmaatschap (ook toekomstig) bij welke koepel ook, geen open lidmaatschapsaanvraag, geen open subverenigingsaanvraag (V5, K7). Een bestaande sub van dezelfde koepel wijzigen blijft altijd kunnen.
  - `PATCH /lidmaatschappen/{id}`: een beëindigd lidmaatschap dat weer loopt, is een nieuw lidmaatschap en volgt V4. Andere wijzigingen blijven altijd kunnen.
  - Tests: `When_Adding_Lidmaatschap/CommandHandling` (`Given_AndereVereniging_Is_Geen_Koepel`, `Given_Vereniging_Is_Subvereniging_Of_Another_Koepel`, `Given_An_Open_Subverenigingsaanvraag`), `When_Wijzig_Lidmaatschap/CommandHandling/Given_An_Ended_Lidmaatschap`, `VerfijnNaarSubvereniging/Given_Lidmaatschappen_Or_Open_Relatieaanvragen`.
- Een sub mag met `vr-namens` = zichzelf haar SUB-relatie beëindigen (`PATCH /subtype` naar `FV`/`NB`): een correctie moet altijd kunnen (beslist 2026-12-08).
- Randgeval (na te vragen bij de FA): na een beëindigd lidmaatschap blijft het subtype `FV`, en `FV` blokkeert een subverenigingsaanvraag. De vereniging zet eerst zelf haar subtype naar `NB`.
