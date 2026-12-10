// Relatieaanvragen
//
// Startversie: de collectie wordt verder onderhouden in de Postman workspace (de bron van waarheid).
// Opnieuw genereren overschrijft wat er sindsdien in Postman is aangepast. Herzien op 2026-12-10 (403 voor de verkeerde
// partij, koepelstatus Onbekend, de regels van de relatieaanvragen op de rechtstreekse endpoints).
//
// Rules:
// - DienRelatieaanvraagInRequestValidator: verplichte velden (koepelVCode, verenigingVCode, relatieType), geen HTML in
//   de beschrijving.
// - DienRelatieaanvraagInRequest.ToCommand: vr-namens verplicht, geldige vCodes, Partijen (de aanvrager is de koepel of
//   de vereniging, anders 403; koepel en vereniging verschillen), RelatieType (hoofdletterongevoelig).
// - BeoogdeKoepel: een KBO-vereniging. Dient de koepel de aanvraag in, of bevestigt ze, dan moet ze als koepel
//   geïdentificeerd zijn. Dient de vereniging de aanvraag in, dan mag de koepel enkel niet als GeenKoepel
//   geïdentificeerd zijn (Onbekend of NietBepaald kan): ze moet pas koepel zijn wanneer ze bevestigt.
// - Lidmaatschapsaanvraag: geen actieve relatie, geen actueel of toekomstig lidmaatschap bij dezelfde koepel, max. 1
//   open aanvraag per paar, een subvereniging kan geen lid worden, ook niet met een open subverenigingsaanvraag (K6).
// - Subverenigingsaanvraag: geen actieve relatie, max. 1 open aanvraag per paar, enkel een VZER met subtype leeg of
//   NB, geen lopend lidmaatschap en geen open lidmaatschapsaanvraag (K6), max. 1 open subverenigingsaanvraag (K7).
// - Opvragen: GET /v1/relatieaanvragen/{aanvraagId} en GET /v1/verenigingen/{vCode}/relatieaanvragen[?status=].
// - Bevestigen: POST /v1/relatieaanvragen/{aanvraagId}/bevestiging met vr-namens = de ontvanger (de andere partij dan
//   de aanvrager). BevestigRelatieaanvraagRequestValidator: geen HTML in identificatie en beschrijving.
//   OntvangenRelatieaanvraag: enkel de ontvanger (anders 403), niet al bevestigd, geweigerd of ingetrokken, niet vervallen (90
//   dagen: niet te testen). Daarna de koepel en de regels van indienen opnieuw, zonder de aanvraag zelf. Lidmaatschap:
//   vanaf vandaag zonder einddatum, subtype leeg of NB wordt FV. Subvereniging: subtype SUB van de koepel.
// - Weigeren: POST /v1/relatieaanvragen/{aanvraagId}/weigering met vr-namens = de ontvanger, zonder body. Dezelfde
//   OntvangenRelatieaanvraag, maar verder geen controles: ook een koepel die niet meer als koepel geïdentificeerd is,
//   kan weigeren. Er ontstaat geen relatie, en het paar is weer vrij voor een nieuwe aanvraag.
// - Intrekken: POST /v1/relatieaanvragen/{aanvraagId}/intrekking met vr-namens = de aanvrager, zonder body.
//   IngediendeRelatieaanvraag: enkel de aanvrager (anders 403), en dezelfde controles op de status en de vervaldatum als hierboven.
//   Verder geen controles. Er ontstaat geen relatie, en het paar is weer vrij voor een nieuwe aanvraag.
// - Een afgesloten aanvraag heeft een afhandelDatum: de dag van de bevestiging, weigering, intrekking of verval (de dag
//   dat de job de aanvraag liet vervallen). Leeg zolang de aanvraag open is.
// - Verval: een job in de scheduled host, elke nacht om 01:00 UTC, of manueel via
//   POST /v1/admin/scheduledhost/trigger/verval-relatieaanvragen (superadmin, 202: de job draait na het antwoord). Een
//   aanvraag vervalt pas de dag na de vervaldatum (vandaag + de vervaltermijn: 90 dagen, per environment instelbaar),
//   en de API zet de aanvraagdatum altijd op vandaag: ook met een korte termijn vervalt een aanvraag ten vroegste de dag
//   na het indienen, dus niet binnen één run. Het verval zelf testen de tests van de scheduled host, en manueel op een
//   environment met een korte termijn. Hier enkel de trigger, en dat een aanvraag binnen de termijn open blijft.
// - Rechtstreekse relaties (een beheerder, zonder aanvraag): dezelfde regels via BeoogdLid en BeoogdeSubvereniging.
//   POST lidmaatschappen (en een beëindigd lidmaatschap dat via PATCH weer loopt): geen subvereniging, geen open
//   subverenigingsaanvraag (V4). PATCH subtype SUB: geen lidmaatschap dat niet beëindigd is (ook een toekomstig), geen
//   open lidmaatschaps- of subverenigingsaanvraag (V5, K7). Daardoor kan een subverenigingsaanvraag niet meer
//   bevestigd worden terwijl de vereniging intussen lid werd: dat lidmaatschap wordt al geweigerd (RA150).
// Een relatieaanvraag heeft een eigen stream: ze verschijnt niet in de historiek of de detail van de verenigingen. Enkel
// de relatie die bij de bevestiging ontstaat, komt op de vereniging.
//
// Rollen: A is altijd een nieuwe VZER (de vereniging), K en L zijn koepels (KBO; op Test hergebruikt), X is een
// tweede VZER. Op Test zijn K en L bestaande verenigingen: ze worden eerst als koepel geïdentificeerd (200 of 202), en
// hun lijst van relatieaanvragen wordt enkel met bevat gecontroleerd. Een paar met A is altijd nieuw, dus de open
// aanvragen van een vorige run blokkeren niets.

// ================================================================ test data

const LIDMAATSCHAP = 'Lidmaatschap';
const SUBVERENIGING = 'Subvereniging';
const RELATIETYPES = [LIDMAATSCHAP, SUBVERENIGING];
const STATUSSEN = ['Aangevraagd', 'Bevestigd', 'Geweigerd', 'Ingetrokken', 'Vervallen'];
const AANGEVRAAGD = 'Aangevraagd';
const ONBEKENDE_VCODE = 'V9999999';
const ONBEKENDE_AANVRAAG = 'RA9999999';
const AANVRAAG_ID_FORMAAT = 'RA0000000';
const BEVESTIGD = 'Bevestigd';
const GEWEIGERD = 'Geweigerd';
const INGETROKKEN = 'Ingetrokken';

// "A, B of C", zoals AllowedValues.Describe
const opsomming = (waarden) => (waarden.length === 1 ? waarden[0] : `${waarden.slice(0, -1).join(', ')} of ${waarden[waarden.length - 1]}`);

const BERICHT = {
  verplichteVelden: 'Geef een geldig JSON-object met verenigingVCode, koepelVCode en relatieType op.',
  html: 'Deze waarde bevat niet toegestane tekens.',
  vrNamensVerplicht: 'vr-namens is verplicht.',
  vCodeFormaat: "Formaat van de VCode moet 'V0000000' zijn",
  ongeldigRelatieType: `RelatieType moet ${opsomming(RELATIETYPES)} zijn.`,
  ongeldigeStatus: `De status moet ${opsomming(STATUSSEN)} zijn.`,
  geenPartij: 'De aanvrager moet een partij van de relatieaanvraag zijn.',
  zichzelf: 'Een vereniging kan geen relatie met zichzelf aanvragen.',
  koepelGeenKbo: 'De beoogde koepel moet een KBO-vereniging zijn.',
  geenKoepel: 'De beoogde koepel moet als koepel geïdentificeerd zijn.',
  alsGeenKoepel: 'De beoogde koepel is als geen koepel geïdentificeerd.',
  nietGevonden: `De resource met id '${ONBEKENDE_VCODE}' werd niet gevonden.`,
  aanvraagNietGevonden: 'De gevraagde relatieaanvraag werd niet gevonden.',
  actieveRelatie: 'Er bestaat al een actieve feitelijke relatie tussen deze verenigingen.',
  toekomstigLidmaatschap: 'Een actueel of toekomstig lidmaatschap bij dezelfde koepel blokkeert de lidmaatschapsaanvraag.',
  subNietToegestaan: 'Een subverenigingsaanvraag is alleen toegestaan voor VZER met subtype null of NB.',
  subKanGeenLid: 'Een subvereniging kan geen lid worden van een koepel.',
  lidKanGeenSub: 'Een vereniging met een lidmaatschap kan geen subvereniging worden.',
  openSubKanGeenLid: (id) => `Een vereniging met een open subverenigingsaanvraag kan geen lid worden van een koepel (relatieaanvraag: '${id}').`,
  openLidKanGeenSub: (id) => `Een vereniging met een open lidmaatschapsaanvraag kan geen subvereniging worden (relatieaanvraag: '${id}').`,
  zelfdeTypeOpen: (id) => `Er staat al een relatieaanvraag van hetzelfde type open voor deze verenigingen: '${id}'.`,
  anderTypeOpen: 'Er bestaat al een open aanvraag van een ander relatietype voor dit paar.',
  subAlOpen: (id) => `Er staat al een aanvraag open om subvereniging te worden: '${id}'.`,
  nietDeOntvanger: 'Enkel de ontvanger van de relatieaanvraag kan ze bevestigen of weigeren.',
  alBevestigd: 'De relatieaanvraag werd al bevestigd.',
  alGeweigerd: 'De relatieaanvraag werd al geweigerd.',
  nietDeAanvrager: 'Enkel de aanvrager van de relatieaanvraag kan ze intrekken.',
  alIngetrokken: 'De relatieaanvraag werd al ingetrokken.',
  aanvraagIdFormaat: `Formaat van de aanvraagId moet '${AANVRAAG_ID_FORMAAT}' zijn.`,
  aanvraagOnbekend: `De resource met id '${ONBEKENDE_AANVRAAG}' werd niet gevonden.`,
};

// Datums (yyyy-MM-dd, UTC zoals de API-containers): aanvraag- en vervaldatum, begin en einde van een lidmaatschap.
// De vervaltermijn is 90 dagen, tenzij de environment vervaltermijnInDagen zet: enkel nodig waar de Admin API een andere
// termijn heeft (RelatieaanvraagOptions:VervaltermijnInDagen, bv. 1 op Test).
const SETUP_DATUMS = `const dag = (n) => { const d = new Date(); d.setUTCDate(d.getUTCDate() + n); return d.toISOString().slice(0, 10); };
const vervaltermijn = String(pm.variables.get('vervaltermijnInDagen') === undefined ? '' : pm.variables.get('vervaltermijnInDagen')).trim();
pm.collectionVariables.set('vandaag', dag(0));
pm.collectionVariables.set('vervaldatum', dag(vervaltermijn === '' ? 90 : Number(vervaltermijn)));
pm.collectionVariables.set('gisteren', dag(-1));
pm.collectionVariables.set('morgen', dag(1));`;

// ================================================================ building blocks

const ok = (status = 202) => ({ status });
const fout = (detail) => ({ status: 400, detail });
const verboden = (detail) => ({ status: 403, detail });
const validatie = (veld, reden) => ({ status: 400, validatie: { veld, reden } });

// a rol (A, K, L, X) or a literal value (an unknown or invalid vCode)
const vCode = (x) => (/^[A-Z]$/.test(x) ? `{{vCode${x}}}` : x);
const aanvraagVar = (id, n = 1) => `aanvraagId_${id}_${n}`;
const aanvraag = (id, n = 1) => `{{${aanvraagVar(id, n)}}}`;

// POST /v1/relatieaanvragen. namens: rol of literal, null = zonder vr-namens.
// bewaar: het aanvraagId komt in aanvraagId_<id>_<n> (uit de Location header).
function dienIn(naam, { koepel = 'K', vereniging = 'A', type = LIDMAATSCHAP, namens = 'A', beschrijving, body } = {}, verwacht = ok(), extra = {}) {
  return {
    naam,
    actie: 'POST',
    beheerPad: 'v1/relatieaanvragen',
    headers: namens === null ? {} : { 'vr-namens': vCode(namens) },
    body: body !== undefined ? body : { koepelVCode: vCode(koepel), verenigingVCode: vCode(vereniging), relatieType: type, ...(beschrijving === undefined ? {} : { beschrijving }) },
    verwacht,
    ...extra,
  };
}
const ingediend = (id, n, naam, opties) => dienIn(naam, opties, ok(), { bewaarId: aanvraagVar(id, n) });

// POST /v1/relatieaanvragen/{aanvraagId}/bevestiging, /weigering of /intrekking. Default: K handelt aanvraag 1 van het
// scenario af; bevestigen met een lege body (geen relatiegegevens), weigeren en intrekken zonder body. aanvraagId: een
// literal (onbekend of ongeldig). namens: rol of literal, null = zonder vr-namens.
const handelAf =
  (afhandeling, standaardBody) =>
  (naam, { id, n = 1, aanvraagId, namens = 'K', body = standaardBody } = {}, verwacht = ok(), extra = {}) => ({
    naam,
    actie: 'POST',
    beheerPad: `v1/relatieaanvragen/${aanvraagId || aanvraag(id, n)}/${afhandeling}`,
    headers: namens === null ? {} : { 'vr-namens': vCode(namens) },
    body,
    verwacht,
    ...extra,
  });
const bevestig = handelAf('bevestiging', {});
const weiger = handelAf('weigering');
const trekIn = handelAf('intrekking');

// POST /v1/admin/scheduledhost/trigger/verval-relatieaanvragen: start de verval-job van de scheduled host (superadmin).
const startVerval = (naam = 'Start verval manueel', verwacht = ok(), extra = {}) => ({
  naam,
  actie: 'POST',
  beheerPad: 'v1/admin/scheduledhost/trigger/verval-relatieaanvragen',
  verwacht,
  ...extra,
});

const alsKoepel = (rol = 'K') => ({
  naam: `Identificeer ${rol} als koepel`,
  actie: 'PATCH',
  op: rol,
  pad: 'koepelgegevens',
  body: { koepelstatus: 'Koepel' },
  verwacht: { status: [200, 202] },
});
// NietBepaald kan niet gekozen worden: een koepel die niet (meer) als koepel geïdentificeerd is, krijgt Onbekend.
const koepelstatus = (status) => (rol = 'K') => ({
  naam: `Zet koepelstatus van ${rol} op ${status}`,
  actie: 'PATCH',
  op: rol,
  pad: 'koepelgegevens',
  body: { koepelstatus: status },
  verwacht: { status: [200, 202] },
});
const nietAlsKoepel = koepelstatus('Onbekend');
const alsGeenKoepel = koepelstatus('GeenKoepel');
const wachtOp = (rol) => ({ wachtOp: rol });
const lidmaatschap = (rol, { van, tot, verwacht, bewaarId } = {}) => ({
  naam: `Voeg lidmaatschap van A bij ${rol} toe${van ? ' vanaf ' + van : ''}${tot ? ' tot ' + tot : ''}`,
  actie: 'POST',
  pad: 'lidmaatschappen',
  body: { andereVereniging: vCode(rol), ...(van ? { van } : {}), ...(tot ? { tot } : {}) },
  ...(verwacht ? { verwacht } : {}),
  ...(bewaarId ? { bewaarId } : {}),
});
const subverenigingVan = (rol, verwacht) => ({
  naam: `Maak A subvereniging van ${rol}`,
  actie: 'PATCH',
  pad: 'subtype',
  body: { subtype: 'SUB', andereVereniging: vCode(rol) },
  ...(verwacht ? { verwacht } : {}),
});
const subtype = (code) => ({ naam: `Zet subtype van A op ${code}`, actie: 'PATCH', pad: 'subtype', body: { subtype: code } });

// controles op de opvraag-endpoints (retried until the projection holds)
const detail = (id, props, n = 1) => ({
  naam: `Detail relatieaanvraag ${n}`,
  pad: `v1/relatieaanvragen/${aanvraag(id, n)}?expectedSequence={{sequence}}`,
  spec: { props },
});
const lijstVan = (rol, items, { status, bevat = false } = {}) => ({
  naam: `Relatieaanvragen van ${rol}${status ? ' met status ' + status : ''}`,
  pad: `v1/verenigingen/${vCode(rol)}/relatieaanvragen?expectedSequence={{sequence}}${status ? '&status=' + status : ''}`,
  spec: bevat ? { bevat: { veld: 'relatieaanvragen', items } } : { lijst: { veld: 'relatieaanvragen', items } },
});
const item = (id, n = 1, extra = {}) => ({ aanvraagId: aanvraag(id, n), status: AANGEVRAAGD, ...extra });

const KOEPEL = { K: { kbo: true } };
const TWEE_KOEPELS = { K: { kbo: true }, L: { kbo: true } };
// A relatieaanvraag changes nothing on the verenigingen.
const GEEN_RELATIEAANVRAAG_IN_HISTORIEK = { geen: ['Relatieaanvraag'] };

// beheer detail van A na een bevestiging
const lidmaatschapVan = (rol, { identificatie = '', beschrijving = '' } = {}) => ({
  andereVereniging: vCode(rol),
  van: '{{vandaag}}',
  tot: '',
  status: 'Actief',
  identificatie,
  beschrijving,
});
const lidmaatschappen = (items) => ({ lijst: { veld: 'lidmaatschappen', items } });
const GEEN_LIDMAATSCHAP = { beheerDetail: lidmaatschappen([]) };
const gebeurtenis = (naam) => ({ gebeurtenis: naam, aantal: 1 });
const nogOpen = (id) => detail(id, { status: AANGEVRAAGD });

// ================================================================ scenarios

const indienen = [
  {
    id: 'RA1',
    name: 'Vereniging vraagt lidmaatschap aan bij koepel -> Aangevraagd, vervalt na de vervaltermijn (standaard 90 dagen)',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), ingediend('RA1', 1, 'Dien lidmaatschapsaanvraag in namens A', { beschrijving: 'Lid van de Raad van Elrond' })],
    historiek: GEEN_RELATIEAANVRAAG_IN_HISTORIEK,
    controles: [
      detail('RA1', {
        aanvraagId: aanvraag('RA1'),
        koepelVCode: '{{vCodeK}}',
        verenigingVCode: '{{vCodeA}}',
        aangevraagdDoor: '{{vCodeA}}',
        relatieType: LIDMAATSCHAP,
        status: AANGEVRAAGD,
        aanvraagDatum: '{{vandaag}}',
        vervalDatum: '{{vervaldatum}}',
        beschrijving: 'Lid van de Raad van Elrond',
        afhandelDatum: '',
      }),
      lijstVan('A', [item('RA1', 1, { koepelVCode: '{{vCodeK}}', relatieType: LIDMAATSCHAP })]),
      lijstVan('K', [item('RA1', 1, { verenigingVCode: '{{vCodeA}}' })], { bevat: true }),
    ],
  },
  {
    id: 'RA2',
    name: 'Koepel vraagt vereniging om subvereniging te worden, zonder beschrijving -> Aangevraagd door de koepel',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), ingediend('RA2', 1, 'Dien subverenigingsaanvraag in namens K', { type: SUBVERENIGING, namens: 'K' })],
    historiek: GEEN_RELATIEAANVRAAG_IN_HISTORIEK,
    controles: [
      detail('RA2', {
        koepelVCode: '{{vCodeK}}',
        verenigingVCode: '{{vCodeA}}',
        aangevraagdDoor: '{{vCodeK}}',
        relatieType: SUBVERENIGING,
        status: AANGEVRAAGD,
        beschrijving: '',
      }),
      lijstVan('A', [item('RA2', 1, { relatieType: SUBVERENIGING })]),
    ],
  },
  {
    id: 'RA3',
    name: 'RelatieType in een andere schrijfwijze (lidmaatschap) -> aanvaard, bewaard als Lidmaatschap',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), ingediend('RA3', 1, 'Dien aanvraag in met relatieType in kleine letters', { type: 'lidmaatschap' })],
    controles: [detail('RA3', { relatieType: LIDMAATSCHAP })],
  },
  {
    id: 'RA4',
    name: 'Lidmaatschapsaanvragen bij twee koepels -> beide open',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      ingediend('RA4', 1, 'Dien lidmaatschapsaanvraag bij K in', { koepel: 'K' }),
      ingediend('RA4', 2, 'Dien lidmaatschapsaanvraag bij L in', { koepel: 'L' }),
    ],
    controles: [
      lijstVan('A', [
        item('RA4', 1, { koepelVCode: '{{vCodeK}}' }),
        item('RA4', 2, { koepelVCode: '{{vCodeL}}' }),
      ]),
    ],
  },
  {
    id: 'RA5',
    name: 'Beëindigd lidmaatschap bij dezelfde koepel -> nieuwe lidmaatschapsaanvraag toegestaan',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      wachtOp('K'),
      lidmaatschap('K', { tot: '{{gisteren}}' }),
      ingediend('RA5', 1, 'Dien lidmaatschapsaanvraag bij K in'),
    ],
    controles: [detail('RA5', { relatieType: LIDMAATSCHAP, status: AANGEVRAAGD })],
  },
  {
    id: 'RA6',
    name: 'Vereniging met rechtspersoonlijkheid vraagt lidmaatschap aan -> Aangevraagd',
    // On Test both KBO verenigingen are reused: the pair is still open from a previous run.
    vereist: { kboModus: 'random' },
    kbo: true,
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), ingediend('RA6', 1, 'Dien lidmaatschapsaanvraag in namens A')],
    controles: [detail('RA6', { verenigingVCode: '{{vCodeA}}', relatieType: LIDMAATSCHAP, status: AANGEVRAAGD })],
  },
];

const partijen = [
  {
    id: 'RA10',
    name: 'Aanvrager is geen partij -> 403',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), dienIn('Dien in namens een andere vereniging', { namens: ONBEKENDE_VCODE }, verboden(BERICHT.geenPartij))],
    controles: [lijstVan('A', [])],
  },
  {
    id: 'RA11',
    name: 'Relatie met zichzelf -> 400',
    stappen: [dienIn('Dien aanvraag in met A als koepel en vereniging', { koepel: 'A' }, fout(BERICHT.zichzelf))],
  },
  {
    id: 'RA12',
    name: 'Zonder of met ongeldige vr-namens -> 400',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      dienIn('Dien in zonder vr-namens', { namens: null }, fout(BERICHT.vrNamensVerplicht)),
      dienIn('Dien in met ongeldige vr-namens', { namens: 'ongeldig' }, fout(BERICHT.vCodeFormaat)),
    ],
    controles: [lijstVan('A', [])],
  },
];

const koepel = [
  {
    id: 'RA20',
    name: 'Beoogde koepel zonder rechtspersoonlijkheid -> 400',
    verenigingen: { X: {} },
    stappen: [
      dienIn('Vraag lidmaatschap aan bij X', { koepel: 'X' }, fout(BERICHT.koepelGeenKbo)),
      dienIn('Vraag subvereniging aan bij X', { koepel: 'X', type: SUBVERENIGING }, fout(BERICHT.koepelGeenKbo)),
    ],
    controles: [lijstVan('A', [])],
  },
  {
    id: 'RA21',
    name: 'Beoogde koepel als GeenKoepel geïdentificeerd -> 400, voor de vereniging en voor de koepel',
    verenigingen: KOEPEL,
    stappen: [
      alsGeenKoepel(),
      dienIn('Vraag lidmaatschap aan bij K', {}, fout(BERICHT.alsGeenKoepel)),
      dienIn('Vraag subvereniging aan bij K', { type: SUBVERENIGING }, fout(BERICHT.alsGeenKoepel)),
      dienIn('Vraag subvereniging aan bij K namens K', { type: SUBVERENIGING, namens: 'K' }, fout(BERICHT.geenKoepel)),
    ],
    controles: [lijstVan('A', [])],
  },
  {
    id: 'RA23',
    name: 'Beoogde koepel met koepelstatus Onbekend -> de vereniging kan aanvragen, de koepel zelf niet (400)',
    verenigingen: KOEPEL,
    stappen: [
      nietAlsKoepel(),
      ingediend('RA23', 1, 'Vraag lidmaatschap aan bij K namens A'),
      dienIn('Vraag lidmaatschap aan namens K', { namens: 'K' }, fout(BERICHT.geenKoepel)),
    ],
    controles: [lijstVan('A', [item('RA23', 1, { koepelVCode: '{{vCodeK}}', aangevraagdDoor: '{{vCodeA}}' })])],
  },
  {
    id: 'RA22',
    name: 'Onbekende koepel of vereniging -> 400',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      dienIn('Vraag lidmaatschap aan bij een onbekende koepel', { koepel: ONBEKENDE_VCODE }, fout(BERICHT.nietGevonden)),
      dienIn('K vraagt een onbekende vereniging', { vereniging: ONBEKENDE_VCODE, namens: 'K' }, fout(BERICHT.nietGevonden)),
    ],
  },
];

const openAanvragen = [
  {
    id: 'RA30',
    name: 'Zelfde type opnieuw, ook door de andere partij -> 400 met de open aanvraag',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA30', 1, 'Dien lidmaatschapsaanvraag in namens A'),
      dienIn('Dien dezelfde aanvraag opnieuw in namens A', {}, fout(BERICHT.zelfdeTypeOpen(aanvraag('RA30')))),
      dienIn('Dien dezelfde aanvraag in namens K', { namens: 'K' }, fout(BERICHT.zelfdeTypeOpen(aanvraag('RA30')))),
    ],
    controles: [lijstVan('A', [item('RA30')])],
  },
  {
    id: 'RA31',
    name: 'Ander type voor hetzelfde paar -> 400',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA31', 1, 'Dien lidmaatschapsaanvraag in'),
      dienIn('Dien subverenigingsaanvraag bij dezelfde koepel in', { type: SUBVERENIGING }, fout(BERICHT.anderTypeOpen)),
    ],
    controles: [lijstVan('A', [item('RA31', 1, { relatieType: LIDMAATSCHAP })])],
  },
  {
    id: 'RA32',
    name: 'Open subverenigingsaanvraag -> lidmaatschapsaanvraag bij een andere koepel 400 (K6)',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      ingediend('RA32', 1, 'Dien subverenigingsaanvraag bij K in', { type: SUBVERENIGING }),
      dienIn('Dien lidmaatschapsaanvraag bij L in', { koepel: 'L' }, fout(BERICHT.openSubKanGeenLid(aanvraag('RA32')))),
    ],
    controles: [lijstVan('A', [item('RA32', 1, { koepelVCode: '{{vCodeK}}', relatieType: SUBVERENIGING })])],
  },
  {
    id: 'RA33',
    name: 'Open lidmaatschapsaanvraag -> subverenigingsaanvraag bij een andere koepel 400 (K6)',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      ingediend('RA33', 1, 'Dien lidmaatschapsaanvraag bij K in'),
      dienIn('Dien subverenigingsaanvraag bij L in', { koepel: 'L', type: SUBVERENIGING }, fout(BERICHT.openLidKanGeenSub(aanvraag('RA33')))),
    ],
    controles: [lijstVan('A', [item('RA33', 1, { koepelVCode: '{{vCodeK}}', relatieType: LIDMAATSCHAP })])],
  },
  {
    id: 'RA34',
    name: 'Open subverenigingsaanvraag -> tweede subverenigingsaanvraag bij een andere koepel 400 (K7)',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      ingediend('RA34', 1, 'Dien subverenigingsaanvraag bij K in', { type: SUBVERENIGING }),
      dienIn('Dien subverenigingsaanvraag bij L in namens L', { koepel: 'L', type: SUBVERENIGING, namens: 'L' }, fout(BERICHT.subAlOpen(aanvraag('RA34')))),
    ],
    controles: [lijstVan('A', [item('RA34', 1, { koepelVCode: '{{vCodeK}}' })])],
  },
];

const bestaandeRelaties = [
  {
    id: 'RA40',
    name: 'Actief lidmaatschap bij de koepel -> lidmaatschaps- en subverenigingsaanvraag 400',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      wachtOp('K'),
      lidmaatschap('K'),
      dienIn('Vraag lidmaatschap aan bij K', {}, fout(BERICHT.actieveRelatie)),
      dienIn('Vraag subvereniging aan bij K', { type: SUBVERENIGING }, fout(BERICHT.actieveRelatie)),
    ],
    controles: [lijstVan('A', [])],
  },
  {
    id: 'RA41',
    name: 'Toekomstig lidmaatschap bij de koepel -> lidmaatschapsaanvraag 400',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      wachtOp('K'),
      lidmaatschap('K', { van: '{{morgen}}' }),
      dienIn('Vraag lidmaatschap aan bij K', {}, fout(BERICHT.toekomstigLidmaatschap)),
    ],
    controles: [lijstVan('A', [])],
  },
  {
    id: 'RA42',
    name: 'Lidmaatschap bij een andere koepel -> subverenigingsaanvraag 400',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      wachtOp('L'),
      lidmaatschap('L'),
      dienIn('Vraag subvereniging aan bij K', { type: SUBVERENIGING }, fout(BERICHT.lidKanGeenSub)),
    ],
    controles: [lijstVan('A', [])],
  },
  {
    id: 'RA43',
    name: 'Subvereniging van de koepel -> lidmaatschaps- en subverenigingsaanvraag 400',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      wachtOp('K'),
      subverenigingVan('K'),
      dienIn('Vraag lidmaatschap aan bij K', {}, fout(BERICHT.actieveRelatie)),
      dienIn('Vraag subvereniging aan bij K', { type: SUBVERENIGING }, fout(BERICHT.actieveRelatie)),
    ],
    controles: [lijstVan('A', [])],
  },
  {
    id: 'RA44',
    name: 'Subvereniging van een andere koepel -> lidmaatschaps- en subverenigingsaanvraag 400',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      wachtOp('L'),
      subverenigingVan('L'),
      dienIn('Vraag lidmaatschap aan bij K', {}, fout(BERICHT.subKanGeenLid)),
      dienIn('Vraag subvereniging aan bij K', { type: SUBVERENIGING }, fout(BERICHT.subNietToegestaan)),
    ],
    controles: [lijstVan('A', [])],
  },
  {
    id: 'RA45',
    name: 'Feitelijke vereniging (subtype FV) -> subverenigingsaanvraag 400, lidmaatschapsaanvraag toegestaan',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      subtype('FV'),
      dienIn('Vraag subvereniging aan bij K', { type: SUBVERENIGING }, fout(BERICHT.subNietToegestaan)),
      ingediend('RA45', 1, 'Vraag lidmaatschap aan bij K'),
    ],
    controles: [lijstVan('A', [item('RA45', 1, { relatieType: LIDMAATSCHAP })])],
  },
  {
    id: 'RA46',
    name: 'Vereniging met rechtspersoonlijkheid -> subverenigingsaanvraag 400',
    kbo: true,
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), dienIn('Vraag subvereniging aan bij K', { type: SUBVERENIGING }, fout(BERICHT.subNietToegestaan))],
  },
];

const validatieFouten = [
  {
    id: 'RA50',
    name: 'Verplichte velden ontbreken -> 400',
    geenRegistratie: true,
    stappen: [
      dienIn('Dien lege request in', { namens: ONBEKENDE_VCODE, body: {} }, validatie('request', BERICHT.verplichteVelden)),
      dienIn(
        'Dien in zonder relatieType',
        { namens: ONBEKENDE_VCODE, body: { koepelVCode: ONBEKENDE_VCODE, verenigingVCode: 'V9999998' } },
        validatie('request', BERICHT.verplichteVelden)
      ),
    ],
  },
  {
    id: 'RA51',
    name: 'Ongeldig relatieType -> 400',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), dienIn('Dien in met relatieType Erelid', { type: 'Erelid' }, fout(BERICHT.ongeldigRelatieType))],
    controles: [lijstVan('A', [])],
  },
  {
    id: 'RA52',
    name: 'Ongeldige vCode van koepel of vereniging -> 400',
    stappen: [
      dienIn('Dien in met ongeldige koepelVCode', { koepel: 'K123' }, fout(BERICHT.vCodeFormaat)),
      dienIn('Dien in met ongeldige verenigingVCode', { koepel: 'A', vereniging: 'X123' }, fout(BERICHT.vCodeFormaat)),
    ],
  },
  {
    id: 'RA53',
    name: 'HTML in de beschrijving -> 400',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), dienIn('Dien in met HTML in de beschrijving', { beschrijving: '<b>Fellowship</b>' }, validatie('beschrijving', BERICHT.html))],
    controles: [lijstVan('A', [])],
  },
];

const opvragen = [
  {
    id: 'RA60',
    name: 'Onbekende relatieaanvraag -> 404',
    geenRegistratie: true,
    stappen: [
      {
        naam: 'Vraag onbekende relatieaanvraag op',
        actie: 'GET',
        beheerPad: `v1/relatieaanvragen/${ONBEKENDE_AANVRAAG}`,
        verwacht: { status: 404, detail: BERICHT.aanvraagNietGevonden },
      },
    ],
  },
  {
    id: 'RA61',
    name: 'Filter op status -> enkel aanvragen met die status, ongeldige status 400',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA61', 1, 'Dien lidmaatschapsaanvraag in'),
      {
        naam: 'Vraag relatieaanvragen op met ongeldige status',
        actie: 'GET',
        beheerPad: 'v1/verenigingen/{{vCodeA}}/relatieaanvragen?status=Onbekend',
        verwacht: fout(BERICHT.ongeldigeStatus),
      },
    ],
    controles: [
      lijstVan('A', [item('RA61')], { status: AANGEVRAAGD }),
      lijstVan('A', [item('RA61')], { status: 'aangevraagd' }),
      lijstVan('A', [], { status: 'Bevestigd' }),
    ],
  },
  {
    id: 'RA62',
    name: 'Vereniging zonder relatieaanvragen -> lege lijst',
    controles: [lijstVan('A', [])],
  },
];

const autorisatie = [
  {
    id: 'RA70',
    name: 'Zonder token -> 401, geen aanvraag',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), dienIn('Dien in zonder token', {}, { status: 401, title: 'Unauthorized' }, { zonderToken: true })],
    controles: [lijstVan('A', [])],
  },
];

const bevestigen = [
  {
    id: 'RA80',
    name: 'Koepel bevestigt lidmaatschapsaanvraag -> lidmaatschap vanaf vandaag zonder einddatum, subtype FV, Bevestigd',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA80', 1, 'Dien lidmaatschapsaanvraag in namens A'),
      bevestig(
        'Bevestig namens K',
        { id: 'RA80', body: { identificatie: 'LID-0001', beschrijving: 'Lid van de Witte Raad' } },
        { status: 202, locatie: aanvraag('RA80') }
      ),
    ],
    final: {
      beheerDetail: {
        ...lidmaatschappen([lidmaatschapVan('K', { identificatie: 'LID-0001', beschrijving: 'Lid van de Witte Raad' })]),
        props: { verenigingssubtype: { code: 'FV' } },
      },
    },
    historiek: {
      bevat: [gebeurtenis('LidmaatschapWerdToegevoegd'), gebeurtenis('VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging')],
      geen: ['Relatieaanvraag'],
    },
    controles: [
      detail('RA80', { status: BEVESTIGD, afhandelDatum: '{{vandaag}}' }),
      lijstVan('A', [item('RA80', 1, { status: BEVESTIGD })], { status: BEVESTIGD }),
      lijstVan('A', [], { status: AANGEVRAAGD }),
    ],
  },
  {
    id: 'RA81',
    name: 'Vereniging bevestigt subverenigingsaanvraag van de koepel -> subtype SUB van de koepel, Bevestigd',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA81', 1, 'Dien subverenigingsaanvraag in namens K', { type: SUBVERENIGING, namens: 'K' }),
      bevestig('Bevestig namens A', {
        id: 'RA81',
        namens: 'A',
        body: { identificatie: 'SUB-0001', beschrijving: 'Afdeling Rivendel' },
      }),
    ],
    final: {
      beheerDetail: {
        ...lidmaatschappen([]),
        props: {
          verenigingssubtype: { code: 'SUB' },
          subverenigingVan: { andereVereniging: '{{vCodeK}}', identificatie: 'SUB-0001', beschrijving: 'Afdeling Rivendel' },
        },
      },
    },
    historiek: { bevat: [gebeurtenis('VerenigingssubtypeWerdVerfijndNaarSubvereniging')], geen: ['Lidmaatschap'] },
    controles: [detail('RA81', { status: BEVESTIGD, afhandelDatum: '{{vandaag}}' })],
  },
  {
    id: 'RA82',
    name: 'Feitelijke vereniging, zonder relatiegegevens -> lidmaatschap met lege identificatie en beschrijving, subtype blijft FV',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      subtype('FV'),
      ingediend('RA82', 1, 'Dien lidmaatschapsaanvraag in'),
      bevestig('Bevestig zonder relatiegegevens', { id: 'RA82' }),
    ],
    final: { beheerDetail: { ...lidmaatschappen([lidmaatschapVan('K')]), props: { verenigingssubtype: { code: 'FV' } } } },
    // FV komt van de subtype-stap, niet nog eens van de bevestiging
    historiek: { bevat: [gebeurtenis('LidmaatschapWerdToegevoegd'), gebeurtenis('VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging')] },
  },
  {
    id: 'RA83',
    name: 'Bevestigen door de aanvrager of door een andere vereniging -> 403, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA83', 1, 'Dien lidmaatschapsaanvraag in namens A'),
      bevestig('Bevestig namens A (de aanvrager)', { id: 'RA83', namens: 'A' }, verboden(BERICHT.nietDeOntvanger)),
      bevestig('Bevestig namens een andere vereniging', { id: 'RA83', namens: ONBEKENDE_VCODE }, verboden(BERICHT.nietDeOntvanger)),
    ],
    final: GEEN_LIDMAATSCHAP,
    controles: [nogOpen('RA83')],
  },
  {
    id: 'RA84',
    name: 'Al bevestigd -> opnieuw bevestigen 400, één lidmaatschap',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA84', 1, 'Dien lidmaatschapsaanvraag in'),
      bevestig('Bevestig namens K', { id: 'RA84' }),
      bevestig('Bevestig opnieuw namens K', { id: 'RA84' }, fout(BERICHT.alBevestigd)),
    ],
    final: { beheerDetail: lidmaatschappen([lidmaatschapVan('K')]) },
    historiek: { bevat: [gebeurtenis('LidmaatschapWerdToegevoegd')] },
  },
  {
    id: 'RA85',
    name: 'Na bevestiging -> nieuwe aanvraag voor hetzelfde paar 400 door de relatie, niet omdat ze nog open staat',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA85', 1, 'Dien lidmaatschapsaanvraag in'),
      bevestig('Bevestig namens K', { id: 'RA85' }),
      dienIn('Dien opnieuw een lidmaatschapsaanvraag in namens K', { namens: 'K' }, fout(BERICHT.actieveRelatie)),
    ],
    controles: [lijstVan('A', [item('RA85', 1, { status: BEVESTIGD })])],
  },
  {
    id: 'RA86',
    name: 'Koepel intussen terug op Onbekend -> bevestigen 400, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA86', 1, 'Dien lidmaatschapsaanvraag in'),
      nietAlsKoepel(),
      bevestig('Bevestig namens K', { id: 'RA86' }, fout(BERICHT.geenKoepel)),
    ],
    final: GEEN_LIDMAATSCHAP,
    controles: [nogOpen('RA86')],
  },
  {
    id: 'RA87',
    name: 'Lidmaatschap intussen rechtstreeks toegevoegd -> bevestigen 400, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      wachtOp('K'),
      ingediend('RA87', 1, 'Dien lidmaatschapsaanvraag in'),
      lidmaatschap('K'),
      bevestig('Bevestig namens K', { id: 'RA87' }, fout(BERICHT.actieveRelatie)),
    ],
    historiek: { bevat: [gebeurtenis('LidmaatschapWerdToegevoegd')] },
    controles: [nogOpen('RA87')],
  },
  {
    id: 'RA89',
    name: 'Verouderde If-Match -> 412, actuele If-Match -> bevestigd',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      dienIn('Dien lidmaatschapsaanvraag in', {}, ok(), { bewaarId: aanvraagVar('RA89'), bewaarHeader: { ETag: 'etagRA89' } }),
      bevestig('Bevestig met een te hoge If-Match', { id: 'RA89' }, { status: 412 }, { headers: { 'vr-namens': '{{vCodeK}}', 'If-Match': 'W/"9"' } }),
      bevestig('Bevestig met de actuele If-Match', { id: 'RA89' }, ok(), { headers: { 'vr-namens': '{{vCodeK}}', 'If-Match': '{{etagRA89}}' } }),
    ],
    final: { beheerDetail: lidmaatschappen([lidmaatschapVan('K')]) },
    controles: [detail('RA89', { status: BEVESTIGD })],
  },
];

const bevestigenValidatie = [
  {
    id: 'RA90',
    name: 'Ongeldige aanvraagId -> 400',
    geenRegistratie: true,
    stappen: [bevestig('Bevestig met een vCode als aanvraagId', { aanvraagId: 'V0001001', namens: ONBEKENDE_VCODE }, fout(BERICHT.aanvraagIdFormaat))],
  },
  {
    id: 'RA91',
    name: 'Onbekende relatieaanvraag -> 400',
    geenRegistratie: true,
    stappen: [bevestig('Bevestig een onbekende aanvraag', { aanvraagId: ONBEKENDE_AANVRAAG, namens: ONBEKENDE_VCODE }, fout(BERICHT.aanvraagOnbekend))],
  },
  {
    id: 'RA92',
    name: 'Zonder of met ongeldige vr-namens -> 400',
    geenRegistratie: true,
    stappen: [
      bevestig('Bevestig zonder vr-namens', { aanvraagId: ONBEKENDE_AANVRAAG, namens: null }, fout(BERICHT.vrNamensVerplicht)),
      bevestig('Bevestig met ongeldige vr-namens', { aanvraagId: ONBEKENDE_AANVRAAG, namens: 'ongeldig' }, fout(BERICHT.vCodeFormaat)),
    ],
  },
  {
    id: 'RA93',
    name: 'HTML in identificatie of beschrijving -> 400',
    geenRegistratie: true,
    stappen: [
      bevestig(
        'Bevestig met HTML in de identificatie',
        { aanvraagId: ONBEKENDE_AANVRAAG, namens: ONBEKENDE_VCODE, body: { identificatie: '<b>LID</b>' } },
        validatie('identificatie', BERICHT.html)
      ),
      bevestig(
        'Bevestig met HTML in de beschrijving',
        { aanvraagId: ONBEKENDE_AANVRAAG, namens: ONBEKENDE_VCODE, body: { beschrijving: '<b>Fellowship</b>' } },
        validatie('beschrijving', BERICHT.html)
      ),
    ],
  },
  {
    id: 'RA94',
    name: 'Zonder token -> 401, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA94', 1, 'Dien lidmaatschapsaanvraag in'),
      bevestig('Bevestig zonder token', { id: 'RA94' }, { status: 401, title: 'Unauthorized' }, { zonderToken: true }),
    ],
    final: GEEN_LIDMAATSCHAP,
    controles: [nogOpen('RA94')],
  },
];

const weigeren = [
  {
    id: 'RA100',
    name: 'Vereniging weigert lidmaatschapsaanvraag van de koepel -> Geweigerd, geen relatie',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA100', 1, 'Dien lidmaatschapsaanvraag in namens K', { namens: 'K' }),
      weiger('Weiger namens A', { id: 'RA100', namens: 'A' }, { status: 202, locatie: aanvraag('RA100') }),
    ],
    final: { beheerDetail: { ...lidmaatschappen([]), propsNiet: { verenigingssubtype: { code: 'FV' } } } },
    historiek: { geen: ['Relatieaanvraag', 'Lidmaatschap'] },
    controles: [
      detail('RA100', { status: GEWEIGERD, afhandelDatum: '{{vandaag}}' }),
      lijstVan('A', [item('RA100', 1, { status: GEWEIGERD })], { status: GEWEIGERD }),
      lijstVan('A', [], { status: AANGEVRAAGD }),
    ],
  },
  {
    id: 'RA101',
    name: 'Koepel weigert subverenigingsaanvraag -> Geweigerd, geen subvereniging',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA101', 1, 'Dien subverenigingsaanvraag in namens A', { type: SUBVERENIGING }),
      weiger('Weiger namens K', { id: 'RA101' }),
    ],
    final: { beheerDetail: { propsNiet: { verenigingssubtype: { code: 'SUB' } } } },
    controles: [detail('RA101', { status: GEWEIGERD, afhandelDatum: '{{vandaag}}' })],
  },
  {
    id: 'RA102',
    name: 'Na weigering -> nieuwe aanvraag voor hetzelfde paar kan opnieuw',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA102', 1, 'Dien lidmaatschapsaanvraag in'),
      weiger('Weiger namens K', { id: 'RA102' }),
      ingediend('RA102', 2, 'Dien opnieuw een lidmaatschapsaanvraag in'),
    ],
    controles: [lijstVan('A', [item('RA102', 1, { status: GEWEIGERD }), item('RA102', 2)])],
  },
  {
    id: 'RA103',
    name: 'Na weigering van een subverenigingsaanvraag -> subverenigingsaanvraag bij een andere koepel kan (K7)',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      ingediend('RA103', 1, 'Dien subverenigingsaanvraag bij K in', { type: SUBVERENIGING }),
      weiger('Weiger namens K', { id: 'RA103' }),
      ingediend('RA103', 2, 'Dien subverenigingsaanvraag bij L in', { koepel: 'L', type: SUBVERENIGING }),
    ],
    controles: [
      lijstVan('A', [item('RA103', 1, { koepelVCode: '{{vCodeK}}', status: GEWEIGERD }), item('RA103', 2, { koepelVCode: '{{vCodeL}}' })]),
    ],
  },
  {
    id: 'RA104',
    name: 'Weigeren door de aanvrager of door een andere vereniging -> 403, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA104', 1, 'Dien lidmaatschapsaanvraag in namens A'),
      weiger('Weiger namens A (de aanvrager)', { id: 'RA104', namens: 'A' }, verboden(BERICHT.nietDeOntvanger)),
      weiger('Weiger namens een andere vereniging', { id: 'RA104', namens: ONBEKENDE_VCODE }, verboden(BERICHT.nietDeOntvanger)),
    ],
    controles: [nogOpen('RA104')],
  },
  {
    id: 'RA105',
    name: 'Al geweigerd -> opnieuw weigeren of bevestigen 400, geen relatie',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA105', 1, 'Dien lidmaatschapsaanvraag in'),
      weiger('Weiger namens K', { id: 'RA105' }),
      weiger('Weiger opnieuw namens K', { id: 'RA105' }, fout(BERICHT.alGeweigerd)),
      bevestig('Bevestig na de weigering', { id: 'RA105' }, fout(BERICHT.alGeweigerd)),
    ],
    final: GEEN_LIDMAATSCHAP,
    controles: [detail('RA105', { status: GEWEIGERD })],
  },
  {
    id: 'RA106',
    name: 'Al bevestigd -> weigeren 400, lidmaatschap blijft',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA106', 1, 'Dien lidmaatschapsaanvraag in'),
      bevestig('Bevestig namens K', { id: 'RA106' }),
      weiger('Weiger na de bevestiging', { id: 'RA106' }, fout(BERICHT.alBevestigd)),
    ],
    final: { beheerDetail: lidmaatschappen([lidmaatschapVan('K')]) },
    controles: [detail('RA106', { status: BEVESTIGD })],
  },
  {
    id: 'RA107',
    name: 'Koepel intussen terug op Onbekend -> weigeren kan nog',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA107', 1, 'Dien lidmaatschapsaanvraag in'),
      nietAlsKoepel(),
      weiger('Weiger namens K', { id: 'RA107' }),
    ],
    controles: [detail('RA107', { status: GEWEIGERD })],
  },
  {
    id: 'RA108',
    name: 'Verouderde If-Match -> 412, actuele If-Match -> geweigerd',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      dienIn('Dien lidmaatschapsaanvraag in', {}, ok(), { bewaarId: aanvraagVar('RA108'), bewaarHeader: { ETag: 'etagRA108' } }),
      weiger('Weiger met een te hoge If-Match', { id: 'RA108' }, { status: 412 }, { headers: { 'vr-namens': '{{vCodeK}}', 'If-Match': 'W/"9"' } }),
      weiger('Weiger met de actuele If-Match', { id: 'RA108' }, ok(), { headers: { 'vr-namens': '{{vCodeK}}', 'If-Match': '{{etagRA108}}' } }),
    ],
    controles: [detail('RA108', { status: GEWEIGERD })],
  },
];

const weigerenValidatie = [
  {
    id: 'RA110',
    name: 'Ongeldige aanvraagId -> 400',
    geenRegistratie: true,
    stappen: [weiger('Weiger met een vCode als aanvraagId', { aanvraagId: 'V0001001', namens: ONBEKENDE_VCODE }, fout(BERICHT.aanvraagIdFormaat))],
  },
  {
    id: 'RA111',
    name: 'Onbekende relatieaanvraag -> 400',
    geenRegistratie: true,
    stappen: [weiger('Weiger een onbekende aanvraag', { aanvraagId: ONBEKENDE_AANVRAAG, namens: ONBEKENDE_VCODE }, fout(BERICHT.aanvraagOnbekend))],
  },
  {
    id: 'RA112',
    name: 'Zonder of met ongeldige vr-namens -> 400',
    geenRegistratie: true,
    stappen: [
      weiger('Weiger zonder vr-namens', { aanvraagId: ONBEKENDE_AANVRAAG, namens: null }, fout(BERICHT.vrNamensVerplicht)),
      weiger('Weiger met ongeldige vr-namens', { aanvraagId: ONBEKENDE_AANVRAAG, namens: 'ongeldig' }, fout(BERICHT.vCodeFormaat)),
    ],
  },
  {
    id: 'RA114',
    name: 'Zonder token -> 401, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA114', 1, 'Dien lidmaatschapsaanvraag in'),
      weiger('Weiger zonder token', { id: 'RA114' }, { status: 401, title: 'Unauthorized' }, { zonderToken: true }),
    ],
    controles: [nogOpen('RA114')],
  },
];

const intrekken = [
  {
    id: 'RA120',
    name: 'Koepel trekt lidmaatschapsaanvraag in -> Ingetrokken, geen relatie',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA120', 1, 'Dien lidmaatschapsaanvraag in namens K', { namens: 'K' }),
      trekIn('Trek in namens K', { id: 'RA120' }, { status: 202, locatie: aanvraag('RA120') }),
    ],
    final: { beheerDetail: { ...lidmaatschappen([]), propsNiet: { verenigingssubtype: { code: 'FV' } } } },
    historiek: { geen: ['Relatieaanvraag', 'Lidmaatschap'] },
    controles: [
      detail('RA120', { status: INGETROKKEN, afhandelDatum: '{{vandaag}}' }),
      lijstVan('A', [item('RA120', 1, { status: INGETROKKEN })], { status: INGETROKKEN }),
      lijstVan('A', [], { status: AANGEVRAAGD }),
    ],
  },
  {
    id: 'RA121',
    name: 'Vereniging trekt subverenigingsaanvraag in -> Ingetrokken, geen subvereniging',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA121', 1, 'Dien subverenigingsaanvraag in namens A', { type: SUBVERENIGING }),
      trekIn('Trek in namens A', { id: 'RA121', namens: 'A' }),
    ],
    final: { beheerDetail: { propsNiet: { verenigingssubtype: { code: 'SUB' } } } },
    controles: [detail('RA121', { status: INGETROKKEN, afhandelDatum: '{{vandaag}}' })],
  },
  {
    id: 'RA122',
    name: 'Na intrekking -> nieuwe aanvraag voor hetzelfde paar kan opnieuw',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA122', 1, 'Dien lidmaatschapsaanvraag in'),
      trekIn('Trek in namens A', { id: 'RA122', namens: 'A' }),
      ingediend('RA122', 2, 'Dien opnieuw een lidmaatschapsaanvraag in'),
    ],
    controles: [lijstVan('A', [item('RA122', 1, { status: INGETROKKEN }), item('RA122', 2)])],
  },
  {
    id: 'RA123',
    name: 'Na intrekking van een subverenigingsaanvraag -> subverenigingsaanvraag bij een andere koepel kan (K7)',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      ingediend('RA123', 1, 'Dien subverenigingsaanvraag bij K in', { type: SUBVERENIGING }),
      trekIn('Trek in namens A', { id: 'RA123', namens: 'A' }),
      ingediend('RA123', 2, 'Dien subverenigingsaanvraag bij L in', { koepel: 'L', type: SUBVERENIGING }),
    ],
    controles: [
      lijstVan('A', [item('RA123', 1, { koepelVCode: '{{vCodeK}}', status: INGETROKKEN }), item('RA123', 2, { koepelVCode: '{{vCodeL}}' })]),
    ],
  },
  {
    id: 'RA124',
    name: 'Intrekken door de ontvanger of door een andere vereniging -> 403, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA124', 1, 'Dien lidmaatschapsaanvraag in namens A'),
      trekIn('Trek in namens K (de ontvanger)', { id: 'RA124' }, verboden(BERICHT.nietDeAanvrager)),
      trekIn('Trek in namens een andere vereniging', { id: 'RA124', namens: ONBEKENDE_VCODE }, verboden(BERICHT.nietDeAanvrager)),
    ],
    controles: [nogOpen('RA124')],
  },
  {
    id: 'RA125',
    name: 'Al ingetrokken -> opnieuw intrekken, bevestigen of weigeren 400, geen relatie',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA125', 1, 'Dien lidmaatschapsaanvraag in'),
      trekIn('Trek in namens A', { id: 'RA125', namens: 'A' }),
      trekIn('Trek opnieuw in namens A', { id: 'RA125', namens: 'A' }, fout(BERICHT.alIngetrokken)),
      bevestig('Bevestig na de intrekking', { id: 'RA125' }, fout(BERICHT.alIngetrokken)),
      weiger('Weiger na de intrekking', { id: 'RA125' }, fout(BERICHT.alIngetrokken)),
    ],
    final: GEEN_LIDMAATSCHAP,
    controles: [detail('RA125', { status: INGETROKKEN })],
  },
  {
    id: 'RA126',
    name: 'Al bevestigd -> intrekken 400, lidmaatschap blijft',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA126', 1, 'Dien lidmaatschapsaanvraag in'),
      bevestig('Bevestig namens K', { id: 'RA126' }),
      trekIn('Trek in na de bevestiging', { id: 'RA126', namens: 'A' }, fout(BERICHT.alBevestigd)),
    ],
    final: { beheerDetail: lidmaatschappen([lidmaatschapVan('K')]) },
    controles: [detail('RA126', { status: BEVESTIGD })],
  },
  {
    id: 'RA127',
    name: 'Al geweigerd -> intrekken 400',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA127', 1, 'Dien lidmaatschapsaanvraag in'),
      weiger('Weiger namens K', { id: 'RA127' }),
      trekIn('Trek in na de weigering', { id: 'RA127', namens: 'A' }, fout(BERICHT.alGeweigerd)),
    ],
    controles: [detail('RA127', { status: GEWEIGERD })],
  },
  {
    id: 'RA128',
    name: 'Verouderde If-Match -> 412, actuele If-Match -> ingetrokken',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      dienIn('Dien lidmaatschapsaanvraag in', {}, ok(), { bewaarId: aanvraagVar('RA128'), bewaarHeader: { ETag: 'etagRA128' } }),
      trekIn('Trek in met een te hoge If-Match', { id: 'RA128' }, { status: 412 }, { headers: { 'vr-namens': '{{vCodeA}}', 'If-Match': 'W/"9"' } }),
      trekIn('Trek in met de actuele If-Match', { id: 'RA128' }, ok(), { headers: { 'vr-namens': '{{vCodeA}}', 'If-Match': '{{etagRA128}}' } }),
    ],
    controles: [detail('RA128', { status: INGETROKKEN })],
  },
];

const intrekkenValidatie = [
  {
    id: 'RA130',
    name: 'Ongeldige aanvraagId -> 400',
    geenRegistratie: true,
    stappen: [trekIn('Trek in met een vCode als aanvraagId', { aanvraagId: 'V0001001', namens: ONBEKENDE_VCODE }, fout(BERICHT.aanvraagIdFormaat))],
  },
  {
    id: 'RA131',
    name: 'Onbekende relatieaanvraag -> 400',
    geenRegistratie: true,
    stappen: [trekIn('Trek een onbekende aanvraag in', { aanvraagId: ONBEKENDE_AANVRAAG, namens: ONBEKENDE_VCODE }, fout(BERICHT.aanvraagOnbekend))],
  },
  {
    id: 'RA132',
    name: 'Zonder of met ongeldige vr-namens -> 400',
    geenRegistratie: true,
    stappen: [
      trekIn('Trek in zonder vr-namens', { aanvraagId: ONBEKENDE_AANVRAAG, namens: null }, fout(BERICHT.vrNamensVerplicht)),
      trekIn('Trek in met ongeldige vr-namens', { aanvraagId: ONBEKENDE_AANVRAAG, namens: 'ongeldig' }, fout(BERICHT.vCodeFormaat)),
    ],
  },
  {
    id: 'RA134',
    name: 'Zonder token -> 401, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [
      alsKoepel(),
      ingediend('RA134', 1, 'Dien lidmaatschapsaanvraag in'),
      trekIn('Trek in zonder token', { id: 'RA134', namens: 'A' }, { status: 401, title: 'Unauthorized' }, { zonderToken: true }),
    ],
    controles: [nogOpen('RA134')],
  },
];

// Een vervallen aanvraag kan je via de API niet maken (zie Verval bovenaan): geen scenario voor het verval zelf.
const verval = [
  {
    id: 'RA140',
    name: 'Verval manueel starten -> 202, een aanvraag binnen de termijn blijft open',
    description:
      'De trigger start de verval-job van de scheduled host, zoals elke nacht om 01:00 UTC. Een 202 betekent dat de ' +
      'scheduled host de job aanvaard heeft. Een vervallen aanvraag kan je binnen één run niet maken (ze vervalt ten ' +
      'vroegste de dag na het indienen): dit scenario controleert de keten Admin API -> scheduled host, en dat de ' +
      'aanvraag daarna nog open is.',
    vereist: { superAdmin: true },
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), ingediend('RA140', 1, 'Dien lidmaatschapsaanvraag in'), startVerval()],
    controles: [detail('RA140', { status: AANGEVRAAGD, vervalDatum: '{{vervaldatum}}' })],
  },
  {
    id: 'RA141',
    name: 'Verval manueel starten zonder token -> 401',
    geenRegistratie: true,
    stappen: [startVerval('Start verval zonder token', { status: 401, title: 'Unauthorized' }, { zonderToken: true })],
  },
];

// Rechtstreekse relaties door een beheerder (POST lidmaatschappen, PATCH lidmaatschappen, PATCH subtype SUB): dezelfde
// regels als de relatieaanvragen (V4, V5, K7), met de open aanvragen van de vereniging. A is de vereniging, K en L
// koepels.
const geenSubvereniging = { propsNiet: { verenigingssubtype: { code: 'SUB' } } };
const rechtstreekseRelaties = [
  {
    id: 'RA150',
    name: 'Open subverenigingsaanvraag -> rechtstreeks lidmaatschap bij een andere koepel 400 (V4), aanvraag blijft open',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      ingediend('RA150', 1, 'Dien subverenigingsaanvraag bij K in', { type: SUBVERENIGING }),
      wachtOp('L'),
      lidmaatschap('L', { verwacht: fout(BERICHT.openSubKanGeenLid(aanvraag('RA150'))) }),
    ],
    final: GEEN_LIDMAATSCHAP,
    historiek: { geen: ['Lidmaatschap'] },
    controles: [nogOpen('RA150')],
  },
  {
    id: 'RA151',
    name: 'Open lidmaatschapsaanvraag -> rechtstreeks subvereniging van een andere koepel 400 (V5), aanvraag blijft open',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      ingediend('RA151', 1, 'Dien lidmaatschapsaanvraag bij K in'),
      wachtOp('L'),
      subverenigingVan('L', fout(BERICHT.openLidKanGeenSub(aanvraag('RA151')))),
    ],
    final: { beheerDetail: geenSubvereniging },
    historiek: { geen: ['VerenigingssubtypeWerdVerfijndNaarSubvereniging'] },
    controles: [nogOpen('RA151')],
  },
  {
    id: 'RA152',
    name: 'Actief lidmaatschap bij een koepel -> rechtstreeks subvereniging van een andere koepel 400 (V5)',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      wachtOp('K'),
      wachtOp('L'),
      lidmaatschap('K'),
      subverenigingVan('L', fout(BERICHT.lidKanGeenSub)),
    ],
    final: { beheerDetail: geenSubvereniging },
    historiek: { geen: ['VerenigingssubtypeWerdVerfijndNaarSubvereniging'] },
  },
  {
    id: 'RA153',
    name: 'Lidmaatschap dat pas morgen begint -> rechtstreeks subvereniging van een andere koepel 400 (V5)',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      wachtOp('K'),
      wachtOp('L'),
      lidmaatschap('K', { van: '{{morgen}}' }),
      subverenigingVan('L', fout(BERICHT.lidKanGeenSub)),
    ],
    final: { beheerDetail: geenSubvereniging },
    historiek: { geen: ['VerenigingssubtypeWerdVerfijndNaarSubvereniging'] },
  },
  {
    id: 'RA154',
    name: 'Beëindigd lidmaatschap bij een koepel -> rechtstreeks subvereniging van een andere koepel toegestaan',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      wachtOp('K'),
      wachtOp('L'),
      lidmaatschap('K', { tot: '{{gisteren}}' }),
      subverenigingVan('L'),
    ],
    final: { beheerDetail: { props: { verenigingssubtype: { code: 'SUB' }, subverenigingVan: { andereVereniging: '{{vCodeL}}' } } } },
    historiek: { bevat: [gebeurtenis('VerenigingssubtypeWerdVerfijndNaarSubvereniging')] },
  },
  {
    id: 'RA155',
    name: 'Subvereniging van een koepel -> rechtstreeks lidmaatschap bij een andere koepel 400 (V4)',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      wachtOp('K'),
      wachtOp('L'),
      subverenigingVan('K'),
      lidmaatschap('L', { verwacht: fout(BERICHT.subKanGeenLid) }),
    ],
    final: GEEN_LIDMAATSCHAP,
    historiek: { geen: ['Lidmaatschap'] },
  },
  {
    id: 'RA156',
    name: 'Beëindigd lidmaatschap weer laten lopen met een open subverenigingsaanvraag -> 400 (V4), blijft beëindigd',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
      wachtOp('K'),
      lidmaatschap('K', { tot: '{{gisteren}}', bewaarId: 'lidmaatschapId' }),
      ingediend('RA156', 1, 'Dien subverenigingsaanvraag bij L in', { koepel: 'L', type: SUBVERENIGING }),
      {
        naam: 'Verwijder de einddatum van het lidmaatschap bij K',
        actie: 'PATCH',
        pad: 'lidmaatschappen/{{lidmaatschapId}}',
        body: { tot: '' },
        verwacht: fout(BERICHT.openSubKanGeenLid(aanvraag('RA156'))),
      },
    ],
    final: { beheerDetail: lidmaatschappen([{ andereVereniging: '{{vCodeK}}', tot: '{{gisteren}}' }]) },
    historiek: { geen: ['LidmaatschapWerdGewijzigd'] },
    controles: [nogOpen('RA156')],
  },
];

module.exports = {
  name: 'Relatieaanvragen',
  description:
    'Relatieaanvragen tussen een koepel en een vereniging (POST /v1/relatieaanvragen met vr-namens): een lidmaatschap ' +
    'of een subvereniging, ingediend door de koepel of de vereniging. Opvragen via GET /v1/relatieaanvragen/{aanvraagId} ' +
    'en GET /v1/verenigingen/{vCode}/relatieaanvragen. Een aanvraag wijzigt niets aan de verenigingen. Bevestigen via ' +
    'POST /v1/relatieaanvragen/{aanvraagId}/bevestiging door de ontvanger: dan ontstaat het lidmaatschap of de ' +
    'subvereniging op de vereniging. Weigeren via POST /v1/relatieaanvragen/{aanvraagId}/weigering door de ontvanger, ' +
    'zonder body: er ontstaat geen relatie. Intrekken via POST /v1/relatieaanvragen/{aanvraagId}/intrekking door de ' +
    'aanvrager, zonder body: er ontstaat geen relatie. Verval: een job in de scheduled host sluit elke nacht de ' +
    'aanvragen af waarvan de vervaldatum voorbij is; manueel via ' +
    'POST /v1/admin/scheduledhost/trigger/verval-relatieaanvragen (superadmin). Een afgesloten aanvraag heeft een ' +
    'afhandelDatum.',
  setup: SETUP_DATUMS,
  groepen: [
    { name: 'Indienen', scenarios: indienen },
    { name: 'Partijen', scenarios: partijen },
    { name: 'Beoogde koepel', scenarios: koepel },
    { name: 'Open aanvragen', scenarios: openAanvragen },
    { name: 'Bestaande relaties', scenarios: bestaandeRelaties },
    { name: 'Validatie', scenarios: validatieFouten },
    { name: 'Opvragen', scenarios: opvragen },
    { name: 'Autorisatie', scenarios: autorisatie },
    { name: 'Bevestigen', scenarios: bevestigen },
    { name: 'Bevestigen - validatie', scenarios: bevestigenValidatie },
    { name: 'Weigeren', scenarios: weigeren },
    { name: 'Weigeren - validatie', scenarios: weigerenValidatie },
    { name: 'Intrekken', scenarios: intrekken },
    { name: 'Intrekken - validatie', scenarios: intrekkenValidatie },
    { name: 'Verval', scenarios: verval },
    { name: 'Rechtstreekse relaties', scenarios: rechtstreekseRelaties },
  ],
};
