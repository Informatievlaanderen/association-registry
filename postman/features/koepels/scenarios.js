// Koepels
//
// Startversie: de collectie wordt verder onderhouden in de Postman workspace (de bron van waarheid).
// Opnieuw genereren overschrijft wat er sindsdien in Postman is aangepast. Herzien op 2026-12-10 (koepelstatus
// Onbekend, GET koepelgegevens met leden en subverenigingen, de koepelregels op de rechtstreekse endpoints).
//
// Rules:
// - WijzigKoepelgegevensRequestValidator: request niet leeg, geldige koepelstatus (Koepelstatus.All,
//   hoofdletterongevoelig).
// - VerenigingOfAnyKind.WijzigKoepelgegevens: NietBepaald is de beginwaarde en kan niet gekozen worden (400, terugzetten
//   kan enkel naar Onbekend). Enkel een vereniging met rechtspersoonlijkheid kan koepel zijn, enkel een koepel kan de
//   privacyverklaring accepteren, GeenKoepel of Onbekend trekt een geaccepteerde privacyverklaring in, zelfde waarden ->
//   200 zonder gebeurtenis. Onbekend op een nieuwe vereniging (NietBepaald) is een wijziging.
// - GET /v1/verenigingen/{vCode}/koepelgegevens (KoepelgegevensController): enkel voor een koepel (anders 400), met de
//   leden (actieve verenigingen met een lidmaatschap dat vandaag loopt) en de subverenigingen (actieve verenigingen
//   met subtype SUB van de koepel). Gestopte en dubbele verenigingen staan er niet in. Onbekende vCode 404. Niet beperkt
//   door vr-namens (zie Namens-machtiging).
// - BeoogdeKoepel.Create op de rechtstreekse endpoints: een lidmaatschap (POST lidmaatschappen) en een subvereniging
//   (PATCH subtype SUB) kan enkel bij een KBO-vereniging die als koepel geïdentificeerd is.
// Koepelgegevens zijn zichtbaar in beheer detail, historiek en GET koepelgegevens.
//
// Op Test wordt een bestaande vereniging met rechtspersoonlijkheid hergebruikt (kboModus 'bestaand'): die scenario's
// zetten de koepelstatus eerst op Onbekend (200 of 202) en controleren de historiek en de leden enkel met bevat /
// zonder (een gebeurtenis of een lid kan ook van een vorige run zijn). Een vereniging zonder rechtspersoonlijkheid is
// altijd nieuw: daar worden de gebeurtenissen exact geteld.

const { bevatOp, zonderOp } = require('../../shared/builders');

// ================================================================ test data

const KOEPEL = 'Koepel';
const GEEN_KOEPEL = 'GeenKoepel';
const ONBEKEND = 'Onbekend';
const NIET_BEPAALD = 'NietBepaald';
const ONBEKENDE_VCODE = 'V9999999';

const BERICHT = {
  enkelRechtspersoonlijkheid: 'Enkel een vereniging met rechtspersoonlijkheid kan als koepel geïdentificeerd worden.',
  privacyEnkelKoepel: 'De privacyverklaring kan enkel door een koepelvereniging geaccepteerd worden.',
  nietNaarNietBepaald: `De koepelstatus kan niet naar '${NIET_BEPAALD}' gewijzigd worden. Gebruik '${ONBEKEND}' om de koepelstatus terug te zetten.`,
  leegRequest: 'Een request mag niet leeg zijn.',
  ongeldigeKoepelstatus: 'De koepelstatus moet een geldige waarde hebben.',
  verenigingNietGevonden: `De resource met id '${ONBEKENDE_VCODE}' werd niet gevonden.`,
  geenKoepelGeenLeden: 'De vereniging is niet als koepel geïdentificeerd en heeft dus geen leden of subverenigingen.',
  nietGevonden: 'De gevraagde vereniging werd niet gevonden.',
  vCodeFormaat: "Formaat van de VCode moet 'V0000000' zijn",
  koepelGeenKbo: 'De beoogde koepel moet een KBO-vereniging zijn.',
  geenKoepel: 'De beoogde koepel moet als koepel geïdentificeerd zijn.',
};

// Datums (yyyy-MM-dd, UTC zoals de API-containers): begin en einde van een lidmaatschap, de einddatum van een stopzetting.
const SETUP_DATUMS = `const dag = (n) => { const d = new Date(); d.setUTCDate(d.getUTCDate() + n); return d.toISOString().slice(0, 10); };
pm.collectionVariables.set('gisteren', dag(-1));
pm.collectionVariables.set('vandaag', dag(0));
pm.collectionVariables.set('morgen', dag(1));`;

// ================================================================ building blocks

const ok = (status = 202) => ({ status });
const fout = (detail) => ({ status: 400, detail });
const validatie = (veld, reden) => ({ status: 400, validatie: { veld, reden } });

// actie op /v1/verenigingen/{vCode}/koepelgegevens (op: een andere rol dan A)
const wijzig = (naam, body, verwacht = ok(), extra = {}) => ({ naam, actie: 'PATCH', pad: 'koepelgegevens', body, verwacht, ...extra });

const ALS_KOEPEL = { koepelstatus: KOEPEL };
const ALS_GEEN_KOEPEL = { koepelstatus: GEEN_KOEPEL };
const ALS_ONBEKEND = { koepelstatus: ONBEKEND };
const ALS_NIET_BEPAALD = { koepelstatus: NIET_BEPAALD };
const KOEPEL_MET_PRIVACY = { koepelstatus: KOEPEL, privacyVerklaringGeaccepteerd: true };
const PRIVACY_ACCEPTEREN = { privacyVerklaringGeaccepteerd: true };
const PRIVACY_INTREKKEN = { privacyVerklaringGeaccepteerd: false };

// Op Test is de vereniging met rechtspersoonlijkheid hergebruikt: eerst naar een gekende begintoestand. Onbekend, want
// NietBepaald kan niet gekozen worden.
const beginToestand = () => wijzig('Begintoestand: koepelstatus Onbekend (hergebruikte vereniging op Test)', ALS_ONBEKEND, { status: [200, 202] });
const koepelMetPrivacy = () => wijzig('Identificeer als koepel en accepteer privacyverklaring', KOEPEL_MET_PRIVACY);
// K als koepel (op Test hergebruikt: 200 of 202)
const alsKoepel = (rol = 'K', status = KOEPEL) =>
  wijzig(`Zet koepelstatus van ${rol} op ${status}`, { koepelstatus: status }, { status: [200, 202] }, { op: rol });

// beheer detail
const detail = (koepelstatus, privacyVerklaringGeaccepteerd) => ({
  beheerDetail: { props: { koepelgegevens: { koepelstatus, privacyVerklaringGeaccepteerd } } },
});
const NIET_GEWIJZIGD = detail(NIET_BEPAALD, false);

// historiek (aantal: exact aantal; zonder aantal: minstens één)
const gebeurtenis = (naam, beschrijving) => (aantal) => ({ gebeurtenis: naam, beschrijving, ...(aantal === undefined ? {} : { aantal }) });
const alsKoepelGebeurtenis = gebeurtenis('VerenigingWerdGeidentificeerdAlsKoepel', 'Vereniging werd geïdentificeerd als koepel.');
const alsGeenKoepel = gebeurtenis('VerenigingWerdGeidentificeerdAlsGeenKoepel', 'Vereniging werd geïdentificeerd als niet-koepel.');
const teruggezet = gebeurtenis('KoepelstatusWerdTerugGezetNaarOnbekend', 'Koepelstatus werd teruggezet naar onbekend.');
const privacyGeaccepteerd = gebeurtenis('KoepelPrivacyverklaringWerdGeaccepteerd', 'Privacyverklaring voor koepels werd geaccepteerd.');
const privacyIngetrokken = gebeurtenis('KoepelPrivacyverklaringWerdIngetrokken', 'Privacyverklaring voor koepels werd ingetrokken.');
const GEEN_KOEPELGEBEURTENISSEN = { geen: ['VerenigingWerdGeidentificeerdAls', 'KoepelstatusWerd', 'KoepelPrivacyverklaring'] };

// relaties met de koepel, rechtstreeks (door een beheerder)
const wachtOp = (rol) => ({ wachtOp: rol });
const lidmaatschap = (rol, koepel, { van, tot, verwacht, bewaarId } = {}) => ({
  naam: `Voeg lidmaatschap van ${rol} bij ${koepel} toe${van ? ' vanaf ' + van : ''}${tot ? ' tot ' + tot : ''}`,
  actie: 'POST',
  op: rol,
  pad: 'lidmaatschappen',
  body: { andereVereniging: `{{vCode${koepel}}}`, ...(van ? { van } : {}), ...(tot ? { tot } : {}) },
  ...(verwacht ? { verwacht } : {}),
  ...(bewaarId ? { bewaarId } : {}),
});
const subverenigingVan = (rol, koepel, verwacht) => ({
  naam: `Maak ${rol} subvereniging van ${koepel}`,
  actie: 'PATCH',
  op: rol,
  pad: 'subtype',
  body: { subtype: 'SUB', andereVereniging: `{{vCode${koepel}}}` },
  ...(verwacht ? { verwacht } : {}),
});

// GET /v1/verenigingen/{vCode}/koepelgegevens: retried until 200 and the spec holds (412 while the koepelrelatie
// projection lags behind)
const koepelgegevensVan = (rol, naam, spec) => ({
  naam,
  pad: `v1/verenigingen/{{vCode${rol}}}/koepelgegevens?expectedSequence={{sequence}}`,
  spec,
});
const LEDEN = 'koepelgegevens.leden';
const SUBVERENIGINGEN = 'koepelgegevens.subverenigingen';
const lid = (rol) => ({ vCode: `{{vCode${rol}}}` });
const metLid = (rol) => bevatOp(LEDEN, [{ ...lid(rol), naam: `{{naam${rol}}}` }]);
const zonderLid = (rol) => zonderOp(LEDEN, [lid(rol)]);
// a GET that must be refused: repeated until the status holds (404 while the vereniging is not yet projected)
const leesKoepelgegevens = (naam, vCode, verwacht) => ({
  naam,
  actie: 'GET',
  beheerPad: `v1/verenigingen/${vCode}/koepelgegevens?expectedSequence={{sequence}}`,
  verwacht,
  herhaal: true,
});

// ================================================================ scenarios

const nieuweVereniging = [
  {
    id: 'KP1',
    name: 'Nieuwe vereniging -> koepelstatus NietBepaald, privacyverklaring niet geaccepteerd',
    final: NIET_GEWIJZIGD,
    historiek: GEEN_KOEPELGEBEURTENISSEN,
  },
];

const metRechtspersoonlijkheid = [
  {
    id: 'KP10',
    name: 'Koepel -> geïdentificeerd als koepel, privacyverklaring nog niet geaccepteerd',
    kbo: true,
    stappen: [beginToestand(), wijzig('Identificeer als koepel', ALS_KOEPEL)],
    final: detail(KOEPEL, false),
    historiek: { bevat: [alsKoepelGebeurtenis()] },
  },
  {
    id: 'KP11',
    name: 'Koepel en privacyverklaring in één request -> beide vastgelegd',
    kbo: true,
    stappen: [beginToestand(), koepelMetPrivacy()],
    final: detail(KOEPEL, true),
    historiek: { bevat: [alsKoepelGebeurtenis(), privacyGeaccepteerd()] },
  },
  {
    id: 'KP12',
    name: 'Koepel accepteert privacyverklaring later -> geaccepteerd, blijft koepel',
    kbo: true,
    stappen: [beginToestand(), wijzig('Identificeer als koepel', ALS_KOEPEL), wijzig('Accepteer privacyverklaring', PRIVACY_ACCEPTEREN)],
    final: detail(KOEPEL, true),
    historiek: { bevat: [alsKoepelGebeurtenis(), privacyGeaccepteerd()] },
  },
  {
    id: 'KP13',
    name: 'Koepel trekt privacyverklaring in -> ingetrokken, blijft koepel',
    kbo: true,
    stappen: [beginToestand(), koepelMetPrivacy(), wijzig('Trek privacyverklaring in', PRIVACY_INTREKKEN)],
    final: detail(KOEPEL, false),
    historiek: { bevat: [privacyGeaccepteerd(), privacyIngetrokken()] },
  },
  {
    id: 'KP14',
    name: 'Koepel met privacyverklaring wordt GeenKoepel -> privacyverklaring ingetrokken',
    kbo: true,
    stappen: [beginToestand(), koepelMetPrivacy(), wijzig('Identificeer als geen koepel', ALS_GEEN_KOEPEL)],
    final: detail(GEEN_KOEPEL, false),
    historiek: { bevat: [alsGeenKoepel(), privacyIngetrokken()] },
  },
  {
    id: 'KP15',
    name: 'Koepel met privacyverklaring terug naar Onbekend -> teruggezet, privacyverklaring ingetrokken',
    kbo: true,
    stappen: [beginToestand(), koepelMetPrivacy(), wijzig('Zet koepelstatus terug op Onbekend', ALS_ONBEKEND)],
    final: detail(ONBEKEND, false),
    historiek: { bevat: [teruggezet(), privacyIngetrokken()] },
  },
  {
    id: 'KP16',
    name: 'GeenKoepel -> geïdentificeerd als niet-koepel',
    kbo: true,
    stappen: [beginToestand(), wijzig('Identificeer als geen koepel', ALS_GEEN_KOEPEL)],
    final: detail(GEEN_KOEPEL, false),
    historiek: { bevat: [alsGeenKoepel()] },
  },
  {
    id: 'KP17',
    name: 'Zelfde waarden opnieuw -> 200, geen wijziging',
    kbo: true,
    stappen: [
      beginToestand(),
      koepelMetPrivacy(),
      wijzig('Zelfde koepelstatus en privacyverklaring opnieuw', KOEPEL_MET_PRIVACY, ok(200)),
      wijzig('Zelfde koepelstatus opnieuw', ALS_KOEPEL, ok(200)),
      wijzig('Privacyverklaring opnieuw accepteren', PRIVACY_ACCEPTEREN, ok(200)),
    ],
    final: detail(KOEPEL, true),
  },
  {
    id: 'KP18',
    name: 'Koepelstatus in een andere schrijfwijze (koepel, KOEPEL) -> aanvaard, bewaard als Koepel',
    kbo: true,
    stappen: [
      beginToestand(),
      wijzig('Identificeer als koepel in kleine letters', { koepelstatus: 'koepel' }),
      wijzig('Identificeer opnieuw als KOEPEL in hoofdletters', { koepelstatus: 'KOEPEL' }, ok(200)),
    ],
    final: detail(KOEPEL, false),
    historiek: { bevat: [alsKoepelGebeurtenis()] },
  },
];

// Een vereniging zonder rechtspersoonlijkheid is altijd nieuw: gebeurtenissen exact geteld.
const zonderRechtspersoonlijkheid = [
  {
    id: 'KP30',
    name: 'Vereniging zonder rechtspersoonlijkheid als GeenKoepel -> toegestaan, opnieuw -> 200',
    stappen: [wijzig('Identificeer als geen koepel', ALS_GEEN_KOEPEL), wijzig('Identificeer opnieuw als geen koepel', ALS_GEEN_KOEPEL, ok(200))],
    final: detail(GEEN_KOEPEL, false),
    historiek: { bevat: [alsGeenKoepel(1)], geen: ['VerenigingWerdGeidentificeerdAlsKoepel', 'KoepelstatusWerd', 'KoepelPrivacyverklaring'] },
  },
  {
    id: 'KP31',
    name: 'GeenKoepel terug naar Onbekend -> teruggezet, geen privacyverklaring in te trekken',
    stappen: [wijzig('Identificeer als geen koepel', ALS_GEEN_KOEPEL), wijzig('Zet koepelstatus terug op Onbekend', ALS_ONBEKEND)],
    final: detail(ONBEKEND, false),
    historiek: { bevat: [alsGeenKoepel(1), teruggezet(1)], geen: ['KoepelPrivacyverklaring'] },
  },
  {
    id: 'KP32',
    name: 'Niets te wijzigen (privacyverklaring intrekken zonder ze te hebben) -> 200, geen gebeurtenis',
    stappen: [wijzig('Trek privacyverklaring in', PRIVACY_INTREKKEN, ok(200))],
    final: NIET_GEWIJZIGD,
    historiek: GEEN_KOEPELGEBEURTENISSEN,
  },
  {
    id: 'KP33',
    name: 'Nieuwe vereniging (NietBepaald) naar Onbekend -> teruggezet naar onbekend, opnieuw -> 200',
    stappen: [wijzig('Zet koepelstatus op Onbekend', ALS_ONBEKEND), wijzig('Zet koepelstatus opnieuw op Onbekend', ALS_ONBEKEND, ok(200))],
    final: detail(ONBEKEND, false),
    historiek: { bevat: [teruggezet(1)], geen: ['VerenigingWerdGeidentificeerdAls', 'KoepelPrivacyverklaring'] },
  },
];

const weigeringen = [
  {
    id: 'KP20',
    name: 'Vereniging zonder rechtspersoonlijkheid als koepel -> 400, niets gewijzigd',
    stappen: [
      wijzig('Identificeer als koepel', ALS_KOEPEL, fout(BERICHT.enkelRechtspersoonlijkheid)),
      wijzig('Identificeer als koepel en accepteer privacyverklaring', KOEPEL_MET_PRIVACY, fout(BERICHT.enkelRechtspersoonlijkheid)),
    ],
    final: NIET_GEWIJZIGD,
    historiek: GEEN_KOEPELGEBEURTENISSEN,
  },
  {
    id: 'KP21',
    name: 'Vereniging zonder rechtspersoonlijkheid accepteert privacyverklaring -> 400, niets gewijzigd',
    stappen: [wijzig('Accepteer privacyverklaring', PRIVACY_ACCEPTEREN, fout(BERICHT.privacyEnkelKoepel))],
    final: NIET_GEWIJZIGD,
    historiek: GEEN_KOEPELGEBEURTENISSEN,
  },
  {
    id: 'KP22',
    name: 'Privacyverklaring accepteren als Onbekend of GeenKoepel -> 400',
    kbo: true,
    stappen: [
      beginToestand(),
      wijzig('Accepteer privacyverklaring als Onbekend', PRIVACY_ACCEPTEREN, fout(BERICHT.privacyEnkelKoepel)),
      wijzig('Identificeer als geen koepel', ALS_GEEN_KOEPEL),
      wijzig('Accepteer privacyverklaring als GeenKoepel', PRIVACY_ACCEPTEREN, fout(BERICHT.privacyEnkelKoepel)),
    ],
    final: detail(GEEN_KOEPEL, false),
  },
  {
    id: 'KP23',
    name: 'Koepel naar GeenKoepel of Onbekend met privacyverklaring in één request -> 400, blijft koepel',
    kbo: true,
    stappen: [
      beginToestand(),
      wijzig('Identificeer als koepel', ALS_KOEPEL),
      wijzig(
        'Identificeer als geen koepel en accepteer privacyverklaring',
        { koepelstatus: GEEN_KOEPEL, privacyVerklaringGeaccepteerd: true },
        fout(BERICHT.privacyEnkelKoepel)
      ),
      wijzig(
        'Zet terug op Onbekend en accepteer privacyverklaring',
        { koepelstatus: ONBEKEND, privacyVerklaringGeaccepteerd: true },
        fout(BERICHT.privacyEnkelKoepel)
      ),
    ],
    final: detail(KOEPEL, false),
  },
  {
    id: 'KP24',
    name: 'Onbekende vereniging -> 400',
    geenRegistratie: true,
    stappen: [wijzig('Identificeer onbekende vereniging als koepel', ALS_KOEPEL, fout(BERICHT.verenigingNietGevonden), { vCode: ONBEKENDE_VCODE })],
  },
  {
    id: 'KP25',
    name: 'Vereniging zonder rechtspersoonlijkheid naar NietBepaald -> 400, NietBepaald kan niet gekozen worden',
    stappen: [
      wijzig('Zet koepelstatus op NietBepaald', ALS_NIET_BEPAALD, fout(BERICHT.nietNaarNietBepaald)),
      wijzig('Zet koepelstatus op niet bepaald in kleine letters', { koepelstatus: 'nietbepaald' }, fout(BERICHT.nietNaarNietBepaald)),
      wijzig('Zet koepelstatus op NietBepaald en trek privacyverklaring in', { koepelstatus: NIET_BEPAALD, privacyVerklaringGeaccepteerd: false }, fout(BERICHT.nietNaarNietBepaald)),
    ],
    final: NIET_GEWIJZIGD,
    historiek: GEEN_KOEPELGEBEURTENISSEN,
  },
  {
    id: 'KP26',
    name: 'Koepel terug naar NietBepaald -> 400, blijft koepel met privacyverklaring',
    kbo: true,
    stappen: [beginToestand(), koepelMetPrivacy(), wijzig('Zet koepelstatus terug op NietBepaald', ALS_NIET_BEPAALD, fout(BERICHT.nietNaarNietBepaald))],
    final: detail(KOEPEL, true),
  },
];

const validatieFouten = [
  {
    id: 'KP40',
    name: 'Request zonder waarden -> 400',
    stappen: [
      wijzig('Wijzig met lege request', {}, validatie('request', BERICHT.leegRequest)),
      wijzig('Wijzig met enkel null-waarden', { koepelstatus: null, privacyVerklaringGeaccepteerd: null }, validatie('request', BERICHT.leegRequest)),
    ],
    final: NIET_GEWIJZIGD,
    historiek: GEEN_KOEPELGEBEURTENISSEN,
  },
  {
    id: 'KP41',
    name: 'Ongeldige koepelstatus -> 400',
    stappen: [
      wijzig('Koepelstatus Misschien', { koepelstatus: 'Misschien' }, validatie('koepelstatus', BERICHT.ongeldigeKoepelstatus)),
      wijzig('Koepelstatus Niet bepaald met spatie', { koepelstatus: 'Niet bepaald' }, validatie('koepelstatus', BERICHT.ongeldigeKoepelstatus)),
      wijzig('Lege koepelstatus', { koepelstatus: '' }, validatie('koepelstatus', BERICHT.ongeldigeKoepelstatus)),
    ],
    final: NIET_GEWIJZIGD,
    historiek: GEEN_KOEPELGEBEURTENISSEN,
  },
];

const ifMatch = [
  {
    id: 'KP50',
    name: 'Verouderde If-Match -> 412, niets gewijzigd',
    stappen: [
      wijzig('Identificeer als geen koepel', ALS_GEEN_KOEPEL, ok(), { bewaarHeader: { ETag: 'etagKP50' } }),
      wijzig('Zet terug op Onbekend met actuele If-Match', ALS_ONBEKEND, ok(), { headers: { 'If-Match': '{{etagKP50}}' } }),
      wijzig('Identificeer als geen koepel met verouderde If-Match', ALS_GEEN_KOEPEL, { status: 412 }, { headers: { 'If-Match': '{{etagKP50}}' } }),
    ],
    final: detail(ONBEKEND, false),
    historiek: { bevat: [alsGeenKoepel(1), teruggezet(1)] },
  },
];

const autorisatie = [
  {
    id: 'KP60',
    name: 'Zonder token -> 401, niets gewijzigd',
    stappen: [wijzig('Identificeer als geen koepel zonder token', ALS_GEEN_KOEPEL, { status: 401, title: 'Unauthorized' }, { zonderToken: true })],
    final: NIET_GEWIJZIGD,
    historiek: GEEN_KOEPELGEBEURTENISSEN,
  },
];

// GET koepelgegevens. A is een nieuwe VZER (het lid), K de koepel (KBO, op Test hergebruikt: leden met bevat / zonder),
// B een tweede VZER (de subvereniging).
const ledenEnSubverenigingen = [
  {
    id: 'KP70',
    name: 'Koepel met een lid en een subvereniging -> beide in de koepelgegevens, met hun naam',
    verenigingen: { K: { kbo: true }, B: {} },
    stappen: [alsKoepel(), wachtOp('K'), lidmaatschap('A', 'K'), subverenigingVan('B', 'K')],
    controles: [
      koepelgegevensVan('K', 'Koepelgegevens van K', {
        props: { vCode: '{{vCodeK}}', status: 'Actief', koepelgegevens: { koepelstatus: KOEPEL } },
        bevat: [metLid('A').bevat, bevatOp(SUBVERENIGINGEN, [{ vCode: '{{vCodeB}}', naam: '{{naamB}}' }]).bevat],
        zonder: [zonderOp(SUBVERENIGINGEN, [lid('A')]).zonder, zonderOp(LEDEN, [lid('B')]).zonder],
      }),
    ],
  },
  {
    id: 'KP71',
    name: 'Beëindigd lidmaatschap -> geen lid',
    verenigingen: { K: { kbo: true } },
    stappen: [alsKoepel(), wachtOp('K'), lidmaatschap('A', 'K', { tot: '{{gisteren}}' })],
    controles: [koepelgegevensVan('K', 'Koepelgegevens van K', zonderLid('A'))],
  },
  {
    id: 'KP72',
    name: 'Lidmaatschap dat pas morgen begint -> nog geen lid',
    verenigingen: { K: { kbo: true } },
    stappen: [alsKoepel(), wachtOp('K'), lidmaatschap('A', 'K', { van: '{{morgen}}' })],
    controles: [koepelgegevensVan('K', 'Koepelgegevens van K', zonderLid('A'))],
  },
  {
    id: 'KP73',
    name: 'Lid wordt gestopt -> niet meer bij de leden',
    verenigingen: { K: { kbo: true } },
    stappen: [
      alsKoepel(),
      wachtOp('K'),
      lidmaatschap('A', 'K'),
      { controle: koepelgegevensVan('K', 'Koepelgegevens van K: A is lid', metLid('A')) },
      { naam: 'Stop A', actie: 'POST', pad: 'stop', body: { einddatum: '{{vandaag}}' } },
    ],
    controles: [koepelgegevensVan('K', 'Koepelgegevens van K: A niet meer', zonderLid('A'))],
  },
  {
    id: 'KP74',
    name: 'Lidmaatschap verwijderd -> niet meer bij de leden',
    verenigingen: { K: { kbo: true } },
    stappen: [
      alsKoepel(),
      wachtOp('K'),
      lidmaatschap('A', 'K', { bewaarId: 'lidmaatschapId' }),
      { controle: koepelgegevensVan('K', 'Koepelgegevens van K: A is lid', metLid('A')) },
      { naam: 'Verwijder lidmaatschap van A', actie: 'DELETE', pad: 'lidmaatschappen/{{lidmaatschapId}}' },
    ],
    controles: [koepelgegevensVan('K', 'Koepelgegevens van K: A niet meer', zonderLid('A'))],
  },
  {
    id: 'KP75',
    name: 'Vereniging die niet als koepel geïdentificeerd is -> 400',
    verenigingen: { K: { kbo: true } },
    stappen: [
      leesKoepelgegevens('Vraag koepelgegevens van A op (zonder rechtspersoonlijkheid)', '{{vCodeA}}', fout(BERICHT.geenKoepelGeenLeden)),
      alsKoepel('K', ONBEKEND),
      leesKoepelgegevens('Vraag koepelgegevens van K op (koepelstatus Onbekend)', '{{vCodeK}}', fout(BERICHT.geenKoepelGeenLeden)),
      alsKoepel('K', GEEN_KOEPEL),
      leesKoepelgegevens('Vraag koepelgegevens van K op (GeenKoepel)', '{{vCodeK}}', fout(BERICHT.geenKoepelGeenLeden)),
    ],
  },
  {
    id: 'KP76',
    name: 'Onbekende vereniging -> 404, ongeldige vCode -> 400',
    geenRegistratie: true,
    stappen: [
      { naam: 'Vraag koepelgegevens van een onbekende vereniging op', actie: 'GET', beheerPad: `v1/verenigingen/${ONBEKENDE_VCODE}/koepelgegevens`, verwacht: { status: 404, detail: BERICHT.nietGevonden } },
      { naam: 'Vraag koepelgegevens op met een ongeldige vCode', actie: 'GET', beheerPad: 'v1/verenigingen/V12/koepelgegevens', verwacht: fout(BERICHT.vCodeFormaat) },
    ],
  },
];

// De koepel op de rechtstreekse endpoints (door een beheerder, zonder relatieaanvraag): BeoogdeKoepel.Create.
const relaties = [
  {
    id: 'KP80',
    name: 'Lidmaatschap of subvereniging bij een vereniging die niet als koepel geïdentificeerd is -> 400',
    verenigingen: { K: { kbo: true } },
    stappen: [
      alsKoepel('K', ONBEKEND),
      wachtOp('K'),
      lidmaatschap('A', 'K', { verwacht: fout(BERICHT.geenKoepel) }),
      subverenigingVan('A', 'K', fout(BERICHT.geenKoepel)),
      alsKoepel('K', GEEN_KOEPEL),
      lidmaatschap('A', 'K', { verwacht: fout(BERICHT.geenKoepel) }),
      subverenigingVan('A', 'K', fout(BERICHT.geenKoepel)),
    ],
    final: { beheerDetail: { lijst: { veld: 'lidmaatschappen', items: [] }, propsNiet: { verenigingssubtype: { code: 'SUB' } } } },
    historiek: { geen: ['Lidmaatschap', 'VerenigingssubtypeWerdVerfijndNaarSubvereniging'] },
  },
  {
    id: 'KP81',
    name: 'Lidmaatschap bij een vereniging zonder rechtspersoonlijkheid -> 400',
    verenigingen: { X: {} },
    stappen: [wachtOp('X'), lidmaatschap('A', 'X', { verwacht: fout(BERICHT.koepelGeenKbo) })],
    final: { beheerDetail: { lijst: { veld: 'lidmaatschappen', items: [] } } },
    historiek: { geen: ['Lidmaatschap'] },
  },
  {
    id: 'KP82',
    name: 'Lidmaatschap bij een koepel -> 202, lidmaatschap Actief',
    verenigingen: { K: { kbo: true } },
    stappen: [alsKoepel(), wachtOp('K'), lidmaatschap('A', 'K')],
    final: { beheerDetail: { lijst: { veld: 'lidmaatschappen', items: [{ andereVereniging: '{{vCodeK}}', status: 'Actief' }] } } },
    historiek: { bevat: [{ gebeurtenis: 'LidmaatschapWerdToegevoegd', aantal: 1 }] },
  },
];

module.exports = {
  name: 'Koepels',
  description:
    'Koepelgegevens van een vereniging: wijzigen via PATCH /v1/verenigingen/{vCode}/koepelgegevens (koepelstatus Koepel, ' +
    'GeenKoepel of Onbekend; NietBepaald is enkel de beginwaarde) en de acceptatie van de privacyverklaring. ' +
    'Opvragen met de leden en subverenigingen via GET /v1/verenigingen/{vCode}/koepelgegevens. Een lidmaatschap of ' +
    'subvereniging kan enkel bij een vereniging die als koepel geïdentificeerd is.',
  setup: SETUP_DATUMS,
  groepen: [
    { name: 'Nieuwe vereniging', scenarios: nieuweVereniging },
    { name: 'Vereniging met rechtspersoonlijkheid', scenarios: metRechtspersoonlijkheid },
    { name: 'Weigeringen', scenarios: weigeringen },
    { name: 'Vereniging zonder rechtspersoonlijkheid', scenarios: zonderRechtspersoonlijkheid },
    { name: 'Validatie', scenarios: validatieFouten },
    { name: 'If-Match', scenarios: ifMatch },
    { name: 'Autorisatie', scenarios: autorisatie },
    { name: 'Leden en subverenigingen', scenarios: ledenEnSubverenigingen },
    { name: 'Relaties met een koepel', scenarios: relaties },
  ],
};
