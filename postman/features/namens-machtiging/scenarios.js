// Namens-machtiging
//
// Rules: NamensMachtiging (domein) via NamensMachtigingMiddleware, voor elk command met ITargetsVereniging: elke
// bewerking van een vereniging (de guard-test Every_Edit_Command_Targets_A_Vereniging houdt dat bij).
// - Zonder vr-namens: geen controle (een beheerder of een proces handelt).
// - Met vr-namens: toegestaan als het dezelfde vereniging is, of haar koepel: als koepel geïdentificeerd, met een
//   geaccepteerde privacyverklaring, en de vereniging is haar subvereniging of heeft een lidmaatschap dat vandaag loopt.
// - De historiek toont bij elke gebeurtenis namens wie ze gebeurde (namens = vr-namens; zonder vr-namens geen namens):
//   elk 202-scenario controleert dat.
// - Anders 403, met één bericht voor elke reden. Een ongeldige vCode in vr-namens geeft 400, op elk endpoint.
// - Eigen regels, zonder deze controle: relatieaanvragen en verfijnen naar subvereniging. Met vr-namens kan een koepel
//   een vereniging enkel tot haar subvereniging maken als die namens haar geregistreerd werd; een subvereniging die al
//   de hare is, kan ze altijd wijzigen. andereVereniging moet dan vr-namens zijn (zonder andereVereniging: de huidige
//   koepel), anders 403. Zonder vr-namens (een beheerder) gelden enkel de gewone regels.
//
// Rollen: A is een nieuwe VZER (of een KBO-vereniging voor de acties die enkel daarop bestaan), K en L zijn
// KBO-verenigingen (op Test hergebruikt), B en X zijn nieuwe VZER's. Elk scenario zet de koepelgegevens van K eerst
// zelf in de toestand die het nodig heeft (200 of 202).
//
// Per feature heeft elke actie (voeg toe, wijzig, verwijder, ...) twee scenario's: namens de koepel van A -> 202 (de
// gebeurtenis 1x in de historiek) en namens een koepel zonder band met A -> 403 (de gebeurtenis niet).
// Ids per feature: locaties NM1-19, basisgegevens NM20-29, contactgegevens NM30-39, bankrekeningnummers NM40-49,
// vertegenwoordigers NM50-59, erkenningen NM60-79, lidmaatschappen NM80-89, koepels NM90-91, subverenigingen NM92-99
// en NM140-149, stopzetting NM100-109, dubbelmerge NM110-119, verwijderen NM120-129, vr-namens NM130-139.

// ================================================================ test data

const ONBEKENDE_VCODE = 'V9999999';

const BERICHT = {
  nietGemachtigd: 'De vereniging in vr-namens is niet gemachtigd om deze vereniging te beheren.',
  vCodeFormaat: "Formaat van de VCode moet 'V0000000' zijn",
};

const SETUP_DATUMS = `const dag = (n) => { const d = new Date(); d.setUTCDate(d.getUTCDate() + n); return d.toISOString().slice(0, 10); };
pm.collectionVariables.set('gisteren', dag(-1));
pm.collectionVariables.set('vandaag', dag(0));
// een geldige Belgische IBAN
const basis = String(Math.floor(Math.random() * 1e10)).padStart(10, '0');
let controle = Number(BigInt(basis) % 97n);
if (controle === 0) controle = 97;
const bban = basis + String(controle).padStart(2, '0');
pm.collectionVariables.set('ibanA', 'BE' + String(98n - (BigInt(bban + '111400') % 97n)).padStart(2, '0') + bban);
// geldige INSZ's (geboren in de jaren 90): de Magda-mock kent elk geldig INSZ
const twee = (n) => String(n).padStart(2, '0');
const insz = () => {
    const negen = '9' + Math.floor(Math.random() * 10) + twee(1 + Math.floor(Math.random() * 12)) + twee(1 + Math.floor(Math.random() * 28))
        + String(1 + Math.floor(Math.random() * 997)).padStart(3, '0');
    return negen + twee(97 - (Number(negen) % 97));
};
pm.collectionVariables.set('insz1', insz());
pm.collectionVariables.set('insz2', insz());`;

// ================================================================ building blocks

const ok = (status = 202) => ({ status });
const fout = (detail) => ({ status: 400, detail });
const VERBODEN = { status: 403, detail: BERICHT.nietGemachtigd };

// a rol (A, K, L) or a literal value (an unknown or invalid vCode); null = zonder vr-namens
const vCode = (x) => (/^[A-Z]$/.test(x) ? `{{vCode${x}}}` : x);
const namensHeader = (namens) => (namens === null ? {} : { 'vr-namens': vCode(namens) });
const namensTekst = (namens) => (namens === null ? 'zonder vr-namens' : `namens ${namens}`);

// de gemarkeerde acties, op A
const voegLocatieToe = (namens, verwacht = ok()) => ({
  naam: `Voeg locatie toe ${namensTekst(namens)}`,
  actie: 'POST',
  pad: 'locaties',
  headers: namensHeader(namens),
  body: {
    locatie: {
      locatietype: 'Activiteiten',
      isPrimair: false,
      naam: 'Bag End',
      adres: { straatnaam: 'Bagshot Row', huisnummer: '1', postcode: '9000', gemeente: 'Gent', land: 'België' },
    },
  },
  verwacht,
});
const wijzigKorteNaam = (namens, verwacht = ok()) => ({
  naam: `Wijzig korte naam ${namensTekst(namens)}`,
  actie: 'PATCH',
  headers: namensHeader(namens),
  body: { korteNaam: 'Fellowship' },
  verwacht,
});

// de toestand van de koepel en de band met A
const koepelgegevens = (rol, naam, body) => ({ naam, actie: 'PATCH', op: rol, pad: 'koepelgegevens', body, verwacht: { status: [200, 202] } });
const koepelMetPrivacy = (rol = 'K') =>
  koepelgegevens(rol, `Identificeer ${rol} als koepel met privacyverklaring`, { koepelstatus: 'Koepel', privacyVerklaringGeaccepteerd: true });
const koepelZonderPrivacy = (rol = 'K') =>
  koepelgegevens(rol, `Identificeer ${rol} als koepel zonder privacyverklaring`, { koepelstatus: 'Koepel', privacyVerklaringGeaccepteerd: false });
const geenKoepel = (rol = 'K') => koepelgegevens(rol, `Identificeer ${rol} als geen koepel`, { koepelstatus: 'GeenKoepel' });

const wachtOp = (rol) => ({ wachtOp: rol });
// De band met de koepel klaarzetten, door een beheerder (zonder vr-namens): met vr-namens moet A namens de koepel
// geregistreerd zijn (zie de groep Subverenigingen).
const subverenigingVan = (rol) => ({
  naam: `Maak A subvereniging van ${rol}`,
  actie: 'PATCH',
  pad: 'subtype',
  body: { subtype: 'SUB', andereVereniging: vCode(rol) },
});
// A registreren namens een koepel: na de koepel, dus als stap (geenRegistratie in het scenario).
const registreerANamens = (rol) => ({
  naam: `Registreer A namens ${rol}`,
  actie: 'POST',
  url: '{{registreerVereniging}}',
  headers: namensHeader(rol),
  body: { naam: 'Regressie A namens ' + rol + ' {{$randomUUID}}' },
  bewaarId: 'vCodeA',
});
const lidmaatschap = (rol, { tot } = {}) => ({
  naam: `Voeg lidmaatschap van A bij ${rol} toe${tot ? ' tot ' + tot : ''}`,
  actie: 'POST',
  pad: 'lidmaatschappen',
  body: { andereVereniging: vCode(rol), ...(tot ? { tot } : {}) },
});

const KOEPEL = { K: { kbo: true } };
const TWEE_KOEPELS = { K: { kbo: true }, L: { kbo: true } };

// historiek van A
// namens: de vereniging in vr-namens die de historiek bij de gebeurtenis toont (een rol); null = zonder vr-namens
const metNamens = (namens) => (namens === undefined ? {} : { namens: namens === null ? null : vCode(namens) });
const eenmaal = (gebeurtenis, namens) => ({ bevat: [{ gebeurtenis, aantal: 1, ...metNamens(namens) }] });
const geen = (gebeurtenis) => ({ geen: [gebeurtenis] });
const LOCATIE = 'LocatieWerdToegevoegd';
const KORTE_NAAM = 'KorteNaamWerdGewijzigd';


const OVO = 'OVO002949'; // een geldige OVO-code (Wegwijs), voor erkenningen en de validatie van bankrekeningnummers
const VLO = 'OVO000067'; // enkel VLO mag een vereniging in stopzetting plaatsen
const ADRES = { straatnaam: 'Hobbitsteeg', huisnummer: '1', postcode: '9999', gemeente: 'Hobbitstee', land: 'België' };
const SUPERADMIN = { superAdmin: true };
const ALLEEN_LOKAAL = { kboModus: 'random' }; // vertegenwoordigers: KSZ op Test kent enkel bekende INSZ's

// Een actie als functie van vr-namens: (namens, verwacht) -> stap. extra: initiator, ...
const bewerking = (naam, actie, pad, body, extra = {}) => (namens, verwacht = ok()) => ({
  naam: `${naam} ${namensTekst(namens)}`,
  actie,
  ...(pad ? { pad } : {}),
  headers: namensHeader(namens),
  ...(body === undefined ? {} : { body }),
  ...extra,
  verwacht,
});
// Een voorbereidende stap zonder vr-namens (een beheerder).
const voorbereiding = (naam, actie, pad, body, extra = {}) => ({ naam, actie, pad, ...(body === undefined ? {} : { body }), ...extra });

// Elke actie op een VZER twee keer, elk in een eigen scenario:
// - namens de koepel van een subvereniging (relatie 'sub') of van een actief lid ('lid') -> 202, de gebeurtenis 1x;
// - namens een koepel zonder band met de vereniging -> 403, de gebeurtenis niet.
// voor: stappen zonder vr-namens die de actie mogelijk maken (na de band met K).
const toegestaan = ({ id, actie, doe, gebeurtenis, voor = [], relatie = 'sub', verenigingen = {}, vereist }) => ({
  id,
  name: `${actie} namens de koepel van ${relatie === 'sub' ? 'een subvereniging' : 'een actief lid'} -> 202`,
  verenigingen: { ...KOEPEL, ...verenigingen },
  ...(vereist ? { vereist } : {}),
  stappen: [koepelMetPrivacy(), ...(relatie === 'sub' ? [subverenigingVan('K')] : [wachtOp('K'), lidmaatschap('K')]), ...voor, doe('K')],
  historiek: eenmaal(gebeurtenis, 'K'),
});
const verboden = ({ id, actie, doe, gebeurtenis, voor = [], verenigingen = {}, vereist }) => ({
  id,
  name: `${actie} namens een koepel zonder band met de vereniging -> 403, niets gewijzigd`,
  verenigingen: { ...KOEPEL, ...verenigingen },
  ...(vereist ? { vereist } : {}),
  stappen: [koepelMetPrivacy(), ...voor, doe('K', VERBODEN)],
  historiek: geen(gebeurtenis),
});
const beide = ([id202, id403], actie) => [toegestaan({ id: id202, ...actie }), verboden({ id: id403, ...actie })];

// Acties die enkel op een KBO-vereniging (VMER) bestaan. Die wordt op Test hergebruikt: een band met een koepel uit
// een vorige run is daar niet uit te sluiten. Daarom 202 namens de vereniging zelf, en 403 namens X (een nieuwe VZER,
// geen koepel). Geen historiek (hergebruikt).
const beideKbo = ([id202, id403], { actie, doe, kbo = true, voor = [] }) => [
  { id: id202, name: `${actie} namens de vereniging zelf -> 202`, kbo, stappen: [...voor, doe('A')] },
  { id: id403, name: `${actie} namens een vereniging zonder band -> 403`, kbo, verenigingen: { X: {} }, stappen: [...voor, doe('X', VERBODEN)] },
];

// ---------------------------------------------------------------- acties

const locatie = (naam, huisnummer) => ({ locatie: { locatietype: 'Activiteiten', isPrimair: false, naam, adres: { ...ADRES, huisnummer } } });
const voegLocatieToeVoor = (naam, huisnummer) => voorbereiding(`Voeg locatie ${naam} toe`, 'POST', 'locaties', locatie(naam, huisnummer), { bewaarId: 'locatieId' });
const contactgegeven = { contactgegeven: { contactgegeventype: 'E-mail', waarde: 'frodo@shire.example', beschrijving: 'Algemeen', isPrimair: false } };
const voegContactgegevenToeVoor = voorbereiding('Voeg contactgegeven toe', 'POST', 'contactgegevens', contactgegeven, { bewaarId: 'contactgegevenId' });
const bankrekening = { bankrekeningnummer: { iban: '{{ibanA}}', doel: 'Lidgeld', titularissen: ['Frodo Baggins'] } };
const voegRekeningToeVoor = voorbereiding('Voeg bankrekeningnummer toe', 'POST', 'bankrekeningnummers', bankrekening, { bewaarId: 'bankrekeningnummerId' });
const valideerRekeningVoor = voorbereiding('Valideer bankrekeningnummer', 'POST', 'bankrekeningnummers/{{bankrekeningnummerId}}/validaties', undefined, { initiator: OVO });
const vertegenwoordiger = (insz, voornaam, achternaam) => ({ vertegenwoordiger: { insz, voornaam, achternaam, isPrimair: false } });
const voegVertegenwoordigerToeVoor = (insz, voornaam, achternaam) =>
  voorbereiding(`Voeg vertegenwoordiger ${voornaam} toe`, 'POST', 'vertegenwoordigers', vertegenwoordiger(insz, voornaam, achternaam), { bewaarId: 'vertegenwoordigerId' });
const erkenning = { erkenning: { ipdcProductNummer: '{{testdata_ipdcProductNummer}}' } };
const registreerErkenningVoor = voorbereiding('Registreer erkenning', 'POST', 'erkenningen', erkenning, { initiator: OVO, bewaarId: 'erkenningId' });
const schorsErkenningVoor = voorbereiding('Schors erkenning', 'POST', 'erkenningen/{{erkenningId}}/schorsingen', { redenSchorsing: 'Onderzoek' }, { initiator: OVO });
const voegLidmaatschapBijLToeVoor = voorbereiding('Voeg lidmaatschap van A bij L toe', 'POST', 'lidmaatschappen', { andereVereniging: '{{vCodeL}}' }, { bewaarId: 'lidmaatschapId' });
const verfijnNaarFeitelijkeVoor = voorbereiding('Verfijn subtype naar feitelijke vereniging', 'PATCH', 'subtype', { subtype: 'FV' });
const markeerAlsDubbelVoor = voorbereiding('Markeer A als dubbel van B', 'POST', 'dubbelVan', { isDubbelVan: '{{vCodeB}}' });

// ================================================================ scenarios

const locaties = [
  {
    id: 'NM1',
    name: 'Voeg locatie toe namens de koepel van een subvereniging -> 202',
    verenigingen: KOEPEL,
    stappen: [koepelMetPrivacy(), subverenigingVan('K'), voegLocatieToe('K')],
    historiek: eenmaal(LOCATIE, 'K'),
  },
  {
    id: 'NM2',
    name: 'Voeg locatie toe namens de koepel van een actief lid -> 202',
    verenigingen: KOEPEL,
    stappen: [koepelMetPrivacy(), wachtOp('K'), lidmaatschap('K'), voegLocatieToe('K')],
    historiek: eenmaal(LOCATIE, 'K'),
  },
  {
    id: 'NM3',
    name: 'Voeg locatie toe namens de vereniging zelf -> 202',
    stappen: [voegLocatieToe('A')],
    historiek: eenmaal(LOCATIE, 'A'),
  },
  {
    id: 'NM4',
    name: 'Voeg locatie toe namens een koepel zonder band met de vereniging -> 403, niets gewijzigd',
    verenigingen: KOEPEL,
    stappen: [koepelMetPrivacy(), voegLocatieToe('K', VERBODEN)],
    historiek: geen(LOCATIE),
  },
  {
    id: 'NM5',
    name: 'Voeg locatie toe namens de koepel zonder geaccepteerde privacyverklaring -> 403, niets gewijzigd',
    verenigingen: KOEPEL,
    stappen: [koepelZonderPrivacy(), subverenigingVan('K'), voegLocatieToe('K', VERBODEN)],
    historiek: geen(LOCATIE),
  },
  ...beide(['NM6', 'NM7'], {
    actie: 'Wijzig locatie',
    voor: [voegLocatieToeVoor('Bag End', '1')],
    doe: bewerking('Wijzig locatie', 'PATCH', 'locaties/{{locatieId}}', { locatie: { naam: 'Rivendell' } }),
    gebeurtenis: 'LocatieWerdGewijzigd',
  }),
  ...beide(['NM8', 'NM9'], {
    actie: 'Verwijder locatie',
    // de laatste locatie kan niet verwijderd worden
    voor: [voegLocatieToeVoor('Bag End', '1'), voegLocatieToeVoor('Bree', '2')],
    doe: bewerking('Verwijder locatie', 'DELETE', 'locaties/{{locatieId}}'),
    gebeurtenis: 'LocatieWerdVerwijderd',
  }),
  ...beideKbo(['NM10', 'NM11'], {
    actie: 'Wijzig maatschappelijke zetel',
    kbo: 'testdata_kboNummersMetEmail',
    voor: [
      {
        naam: 'Lees maatschappelijke zetel',
        lees: { veld: 'locaties', match: { locatietype: 'Maatschappelijke zetel volgens KBO' }, bewaar: { locatieId: 'zetelId' } },
      },
    ],
    doe: bewerking('Wijzig maatschappelijke zetel', 'PATCH', 'kbo/locaties/{{zetelId}}', { locatie: { naam: 'Zetel {{$randomInt}}' } }),
  }),
];

const basisgegevens = [
  {
    id: 'NM20',
    name: 'Wijzig basisgegevens namens de koepel van een subvereniging -> 202',
    verenigingen: KOEPEL,
    stappen: [koepelMetPrivacy(), subverenigingVan('K'), wijzigKorteNaam('K')],
    historiek: eenmaal(KORTE_NAAM, 'K'),
  },
  {
    id: 'NM21',
    name: 'Wijzig basisgegevens namens de vereniging zelf -> 202',
    stappen: [wijzigKorteNaam('A')],
    historiek: eenmaal(KORTE_NAAM, 'A'),
  },
  {
    id: 'NM22',
    name: 'Wijzig basisgegevens namens een andere koepel dan die van de subvereniging -> 403, niets gewijzigd',
    verenigingen: TWEE_KOEPELS,
    stappen: [koepelMetPrivacy('K'), koepelMetPrivacy('L'), subverenigingVan('K'), wijzigKorteNaam('L', VERBODEN)],
    historiek: geen(KORTE_NAAM),
  },
  {
    id: 'NM23',
    name: 'Wijzig basisgegevens namens de koepel van een beëindigd lidmaatschap -> 403, niets gewijzigd',
    verenigingen: KOEPEL,
    stappen: [koepelMetPrivacy(), wachtOp('K'), lidmaatschap('K', { tot: '{{gisteren}}' }), wijzigKorteNaam('K', VERBODEN)],
    historiek: geen(KORTE_NAAM),
  },
  {
    id: 'NM24',
    name: 'Wijzig basisgegevens namens een vereniging die als geen koepel geïdentificeerd is -> 403, niets gewijzigd',
    verenigingen: KOEPEL,
    stappen: [koepelMetPrivacy(), wachtOp('K'), lidmaatschap('K'), geenKoepel(), wijzigKorteNaam('K', VERBODEN)],
    historiek: geen(KORTE_NAAM),
  },
  ...beideKbo(['NM25', 'NM26'], {
    actie: 'Wijzig basisgegevens van een KBO-vereniging',
    doe: bewerking('Wijzig roepnaam', 'PATCH', 'kbo', { roepnaam: 'Rivendell {{$randomInt}}' }),
  }),
];

const contactgegevens = [
  ...beide(['NM30', 'NM31'], {
    actie: 'Voeg contactgegeven toe',
    doe: bewerking('Voeg contactgegeven toe', 'POST', 'contactgegevens', contactgegeven),
    gebeurtenis: 'ContactgegevenWerdToegevoegd',
  }),
  ...beide(['NM32', 'NM33'], {
    actie: 'Wijzig contactgegeven',
    voor: [voegContactgegevenToeVoor],
    doe: bewerking('Wijzig contactgegeven', 'PATCH', 'contactgegevens/{{contactgegevenId}}', { contactgegeven: { beschrijving: 'Secretariaat' } }),
    gebeurtenis: 'ContactgegevenWerdGewijzigd',
  }),
  ...beide(['NM34', 'NM35'], {
    actie: 'Verwijder contactgegeven',
    voor: [voegContactgegevenToeVoor],
    doe: bewerking('Verwijder contactgegeven', 'DELETE', 'contactgegevens/{{contactgegevenId}}'),
    gebeurtenis: 'ContactgegevenWerdVerwijderd',
  }),
  ...beideKbo(['NM36', 'NM37'], {
    actie: 'Wijzig contactgegeven uit KBO',
    kbo: 'testdata_kboNummersMetEmail',
    voor: [
      {
        naam: 'Lees contactgegeven uit KBO',
        lees: { veld: 'contactgegevens', match: { bron: 'KBO' }, bewaar: { contactgegevenId: 'kboContactgegevenId' }, eerste: true },
      },
    ],
    doe: bewerking('Wijzig contactgegeven uit KBO', 'PATCH', 'kbo/contactgegevens/{{kboContactgegevenId}}', {
      contactgegeven: { beschrijving: 'Regressie {{$randomInt}}' },
    }),
  }),
];

const bankrekeningnummers = [
  ...beide(['NM40', 'NM41'], {
    actie: 'Voeg bankrekeningnummer toe',
    doe: bewerking('Voeg bankrekeningnummer toe', 'POST', 'bankrekeningnummers', bankrekening),
    gebeurtenis: 'BankrekeningnummerWerdToegevoegd',
  }),
  ...beide(['NM42', 'NM43'], {
    actie: 'Wijzig bankrekeningnummer',
    voor: [voegRekeningToeVoor],
    doe: bewerking('Wijzig bankrekeningnummer', 'PATCH', 'bankrekeningnummers/{{bankrekeningnummerId}}', { bankrekeningnummer: { doel: 'Varia' } }),
    gebeurtenis: 'BankrekeningnummerWerdGewijzigd',
  }),
  ...beide(['NM44', 'NM45'], {
    actie: 'Verwijder bankrekeningnummer',
    voor: [voegRekeningToeVoor],
    doe: bewerking('Verwijder bankrekeningnummer', 'DELETE', 'bankrekeningnummers/{{bankrekeningnummerId}}'),
    gebeurtenis: 'BankrekeningnummerWerdVerwijderd',
  }),
  ...beide(['NM46', 'NM47'], {
    actie: 'Valideer bankrekeningnummer',
    voor: [voegRekeningToeVoor],
    doe: bewerking('Valideer bankrekeningnummer', 'POST', 'bankrekeningnummers/{{bankrekeningnummerId}}/validaties', undefined, { initiator: OVO }),
    gebeurtenis: 'AanwezigheidBankrekeningnummerValidatieDocumentWerdBevestigd',
  }),
  ...beide(['NM48', 'NM49'], {
    actie: 'Maak validatie bankrekeningnummer ongedaan',
    voor: [voegRekeningToeVoor, valideerRekeningVoor],
    doe: bewerking('Maak validatie ongedaan', 'DELETE', 'bankrekeningnummers/{{bankrekeningnummerId}}/validaties', undefined, { initiator: OVO }),
    gebeurtenis: 'AanwezigheidBankrekeningnummerValidatieDocumentWerdOngedaanGemaakt',
  }),
];

const vertegenwoordigers = [
  ...beide(['NM50', 'NM51'], {
    actie: 'Voeg vertegenwoordiger toe',
    vereist: ALLEEN_LOKAAL,
    doe: bewerking('Voeg vertegenwoordiger toe', 'POST', 'vertegenwoordigers', vertegenwoordiger('{{insz1}}', 'Frodo', 'Baggins')),
    gebeurtenis: 'VertegenwoordigerWerdToegevoegd',
  }),
  ...beide(['NM52', 'NM53'], {
    actie: 'Wijzig vertegenwoordiger',
    vereist: ALLEEN_LOKAAL,
    voor: [voegVertegenwoordigerToeVoor('{{insz1}}', 'Frodo', 'Baggins')],
    doe: bewerking('Wijzig vertegenwoordiger', 'PATCH', 'vertegenwoordigers/{{vertegenwoordigerId}}', { vertegenwoordiger: { rol: 'Voorzitter' } }),
    gebeurtenis: 'VertegenwoordigerWerdGewijzigd',
  }),
  ...beide(['NM54', 'NM55'], {
    actie: 'Verwijder vertegenwoordiger',
    vereist: ALLEEN_LOKAAL,
    // de laatste vertegenwoordiger kan niet verwijderd worden
    voor: [voegVertegenwoordigerToeVoor('{{insz1}}', 'Frodo', 'Baggins'), voegVertegenwoordigerToeVoor('{{insz2}}', 'Samwise', 'Gamgee')],
    doe: bewerking('Verwijder vertegenwoordiger', 'DELETE', 'vertegenwoordigers/{{vertegenwoordigerId}}'),
    gebeurtenis: 'VertegenwoordigerWerdVerwijderd',
  }),
];

// Elke actie op een erkenning met dezelfde VR-Initiator als de registratie.
const erkenningen = [
  ...beide(['NM60', 'NM61'], {
    actie: 'Registreer erkenning',
    doe: bewerking('Registreer erkenning', 'POST', 'erkenningen', erkenning, { initiator: OVO }),
    gebeurtenis: 'ErkenningWerdGeregistreerd',
  }),
  ...beide(['NM62', 'NM63'], {
    actie: 'Wijzig erkenning',
    voor: [registreerErkenningVoor],
    doe: bewerking('Wijzig erkenning', 'PATCH', 'erkenningen/{{erkenningId}}', { redenVanWijziging: 'Correctie', hernieuwingsUrl: 'https://example.org/shire' }, { initiator: OVO }),
    gebeurtenis: 'ErkenningWerdGewijzigd',
  }),
  ...beide(['NM64', 'NM65'], {
    actie: 'Schors erkenning',
    voor: [registreerErkenningVoor],
    doe: bewerking('Schors erkenning', 'POST', 'erkenningen/{{erkenningId}}/schorsingen', { redenSchorsing: 'Onderzoek' }, { initiator: OVO }),
    gebeurtenis: 'ErkenningWerdGeschorst',
  }),
  ...beide(['NM66', 'NM67'], {
    actie: 'Corrigeer reden schorsing erkenning',
    voor: [registreerErkenningVoor, schorsErkenningVoor],
    doe: bewerking('Corrigeer reden schorsing', 'PATCH', 'erkenningen/{{erkenningId}}/schorsingen', { redenSchorsing: 'Andere reden' }, { initiator: OVO }),
    gebeurtenis: 'ErkenningRedenVanSchorsingWerdGecorrigeerd',
  }),
  ...beide(['NM68', 'NM69'], {
    actie: 'Hef schorsing erkenning op',
    voor: [registreerErkenningVoor, schorsErkenningVoor],
    doe: bewerking('Hef schorsing op', 'DELETE', 'erkenningen/{{erkenningId}}/schorsingen', undefined, { initiator: OVO }),
    gebeurtenis: 'SchorsingVanErkenningWerdOpgeheven',
  }),
  ...beide(['NM70', 'NM71'], {
    actie: 'Verwijder erkenning',
    voor: [registreerErkenningVoor],
    doe: bewerking('Verwijder erkenning', 'DELETE', 'erkenningen/{{erkenningId}}', undefined, { initiator: OVO }),
    gebeurtenis: 'ErkenningWerdVerwijderd',
  }),
];

// A is lid van K, en het lidmaatschap is bij L: de andere vereniging van een lidmaatschap is een koepel, en een
// subvereniging kan van geen enkele koepel lid worden (K6).
const LID_BIJ_L = { relatie: 'lid', verenigingen: { L: { kbo: true } } };
const lidmaatschappen = [
  ...beide(['NM80', 'NM81'], {
    actie: 'Voeg lidmaatschap toe',
    ...LID_BIJ_L,
    voor: [koepelMetPrivacy('L'), wachtOp('L')],
    doe: bewerking('Voeg lidmaatschap van A bij L toe', 'POST', 'lidmaatschappen', { andereVereniging: '{{vCodeL}}' }),
    gebeurtenis: 'LidmaatschapWerdToegevoegd',
  }),
  ...beide(['NM82', 'NM83'], {
    actie: 'Wijzig lidmaatschap',
    ...LID_BIJ_L,
    voor: [koepelMetPrivacy('L'), wachtOp('L'), voegLidmaatschapBijLToeVoor],
    doe: bewerking('Wijzig lidmaatschap', 'PATCH', 'lidmaatschappen/{{lidmaatschapId}}', { beschrijving: 'Lid van de Fellowship' }),
    gebeurtenis: 'LidmaatschapWerdGewijzigd',
  }),
  ...beide(['NM84', 'NM85'], {
    actie: 'Verwijder lidmaatschap',
    ...LID_BIJ_L,
    voor: [koepelMetPrivacy('L'), wachtOp('L'), voegLidmaatschapBijLToeVoor],
    doe: bewerking('Verwijder lidmaatschap', 'DELETE', 'lidmaatschappen/{{lidmaatschapId}}'),
    gebeurtenis: 'LidmaatschapWerdVerwijderd',
  }),
];

const koepels = [
  ...beide(['NM90', 'NM91'], {
    actie: 'Wijzig koepelgegevens',
    doe: bewerking('Identificeer A als geen koepel', 'PATCH', 'koepelgegevens', { koepelstatus: 'GeenKoepel' }),
    gebeurtenis: 'VerenigingWerdGeidentificeerdAlsGeenKoepel',
  }),
];

// Wijzig subtype naar FV of NB; A is lid van K (subvereniging is zelf een subtype). Verfijnen naar subvereniging heeft
// zijn eigen regels: NM96-99.
const maakSubverenigingVan = (koepel) =>
  bewerking(`Verfijn subtype naar subvereniging van ${koepel}`, 'PATCH', 'subtype', {
    subtype: 'SUB',
    andereVereniging: vCode(koepel),
  });
const maakSubvereniging = maakSubverenigingVan('K');
const wijzigSubvereniging = bewerking('Wijzig beschrijving van de subvereniging', 'PATCH', 'subtype', {
  subtype: 'SUB',
  beschrijving: 'Subvereniging van de Shire',
});
const VERFIJND_NAAR_SUB = 'VerenigingssubtypeWerdVerfijndNaarSubvereniging';
const subverenigingen = [
  ...beide(['NM92', 'NM93'], {
    actie: 'Verfijn subtype naar feitelijke vereniging',
    relatie: 'lid',
    doe: bewerking('Verfijn subtype naar feitelijke vereniging', 'PATCH', 'subtype', { subtype: 'FV' }),
    gebeurtenis: 'VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging',
  }),
  ...beide(['NM94', 'NM95'], {
    actie: 'Zet subtype terug naar niet bepaald',
    relatie: 'lid',
    voor: [verfijnNaarFeitelijkeVoor],
    doe: bewerking('Zet subtype terug naar niet bepaald', 'PATCH', 'subtype', { subtype: 'NB' }),
    gebeurtenis: 'VerenigingssubtypeWerdTerugGezetNaarNietBepaald',
  }),
  {
    id: 'NM96',
    name: 'Verfijn subtype naar subvereniging namens de koepel die de vereniging registreerde -> 202',
    geenRegistratie: true,
    verenigingen: KOEPEL,
    stappen: [koepelMetPrivacy(), registreerANamens('K'), maakSubvereniging('K')],
    historiek: {
      bevat: [
        { gebeurtenis: 'VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd', aantal: 1, ...metNamens('K') },
        { gebeurtenis: VERFIJND_NAAR_SUB, aantal: 1, ...metNamens('K') },
      ],
    },
  },
  {
    id: 'NM97',
    name: 'Verfijn subtype naar subvereniging namens een koepel die de vereniging niet registreerde -> 403, niets gewijzigd',
    verenigingen: KOEPEL,
    stappen: [koepelMetPrivacy(), maakSubvereniging('K', VERBODEN)],
    historiek: geen(VERFIJND_NAAR_SUB),
  },
  {
    id: 'NM98',
    name: 'Wijzig subvereniging namens haar koepel, die de vereniging niet registreerde -> 202',
    verenigingen: KOEPEL,
    stappen: [koepelMetPrivacy(), subverenigingVan('K'), wijzigSubvereniging('K')],
    historiek: eenmaal('SubverenigingDetailsWerdenGewijzigd', 'K'),
  },
  {
    id: 'NM99',
    name: 'Verfijn subtype naar subvereniging zonder vr-namens -> 202',
    verenigingen: KOEPEL,
    stappen: [koepelMetPrivacy(), maakSubvereniging(null)],
    historiek: eenmaal(VERFIJND_NAAR_SUB, null),
  },
  {
    id: 'NM140',
    name: 'Verfijn subtype naar subvereniging van een andere koepel dan vr-namens -> 403, niets gewijzigd',
    geenRegistratie: true,
    verenigingen: TWEE_KOEPELS,
    stappen: [
      koepelMetPrivacy('K'),
      koepelMetPrivacy('L'),
      registreerANamens('K'),
      maakSubverenigingVan('L')('K', VERBODEN),
    ],
    historiek: geen(VERFIJND_NAAR_SUB),
  },
  {
    id: 'NM141',
    name: 'Wijzig subvereniging zonder andereVereniging namens een andere koepel dan haar koepel -> 403, niets gewijzigd',
    verenigingen: TWEE_KOEPELS,
    stappen: [
      koepelMetPrivacy('K'),
      koepelMetPrivacy('L'),
      subverenigingVan('K'),
      wijzigSubvereniging('L', VERBODEN),
    ],
    historiek: geen('SubverenigingDetailsWerdenGewijzigd'),
  },
];

const stopzetting = [
  ...beide(['NM100', 'NM101'], {
    actie: 'Plaats vereniging in stopzetting',
    doe: bewerking('Plaats A in stopzetting', 'POST', 'in-stopzetting', { inStopzetting: true }, { initiator: VLO }),
    gebeurtenis: 'VerenigingWerdInStopzettingGeplaatst',
  }),
  ...beide(['NM102', 'NM103'], {
    actie: 'Stop vereniging',
    doe: bewerking('Stop A', 'POST', 'stop', { einddatum: '{{vandaag}}' }),
    gebeurtenis: 'VerenigingWerdGestopt',
  }),
];

// Een dubbele vereniging kan geen subvereniging meer worden: de band met K komt voor de markering.
const dubbelmerge = [
  ...beide(['NM110', 'NM111'], {
    actie: 'Markeer vereniging als dubbel',
    vereist: SUPERADMIN,
    verenigingen: { B: {} },
    doe: bewerking('Markeer A als dubbel van B', 'POST', 'dubbelVan', { isDubbelVan: '{{vCodeB}}' }),
    gebeurtenis: 'VerenigingWerdGemarkeerdAlsDubbelVan',
  }),
  ...beide(['NM112', 'NM113'], {
    actie: 'Corrigeer markering als dubbel',
    vereist: SUPERADMIN,
    verenigingen: { B: {} },
    voor: [markeerAlsDubbelVoor],
    doe: bewerking('Corrigeer markering als dubbel', 'DELETE', 'dubbelVan'),
    gebeurtenis: 'MarkeringDubbeleVerengingWerdGecorrigeerd',
  }),
];

const verwijderen = [
  ...beide(['NM120', 'NM121'], {
    actie: 'Verwijder vereniging',
    vereist: SUPERADMIN,
    doe: bewerking('Verwijder A', 'DELETE', undefined, { reden: 'Regressie namens-machtiging' }),
    gebeurtenis: 'VerenigingWerdVerwijderd',
  }),
];

const vrNamens = [
  {
    id: 'NM130',
    name: 'Zonder vr-namens -> geen controle, 202 zoals voorheen',
    stappen: [voegLocatieToe(null), wijzigKorteNaam(null)],
    historiek: {
      bevat: [
        { gebeurtenis: LOCATIE, aantal: 1, ...metNamens(null) },
        { gebeurtenis: KORTE_NAAM, aantal: 1, ...metNamens(null) },
      ],
    },
  },
  {
    id: 'NM131',
    name: 'Ongeldige vr-namens -> 400, niets gewijzigd',
    stappen: [voegLocatieToe('ongeldig', fout(BERICHT.vCodeFormaat))],
    historiek: geen(LOCATIE),
  },
  {
    id: 'NM132',
    name: 'Onbekende vereniging in vr-namens -> 403, niets gewijzigd',
    stappen: [voegLocatieToe(ONBEKENDE_VCODE, VERBODEN)],
    historiek: geen(LOCATIE),
  },
];

module.exports = {
  name: 'Namens-machtiging',
  description:
    'Machtiging op vr-namens: de vereniging in vr-namens mag een actie enkel doen op zichzelf, of als koepel (als koepel ' +
    'geïdentificeerd, privacyverklaring geaccepteerd) op haar subverenigingen en actieve leden. Anders 403. Zonder ' +
    'vr-namens is er geen controle. Dit geldt voor elke bewerking van een vereniging, behalve de relatieaanvragen en ' +
    'verfijnen naar subvereniging (eigen regels). Per feature heeft elke actie (voeg toe, wijzig, verwijder, ...) een ' +
    'scenario met 202 en een met 403.',
  setup: SETUP_DATUMS,
  groepen: [
    { name: 'Locaties', scenarios: locaties },
    { name: 'Basisgegevens', scenarios: basisgegevens },
    { name: 'Contactgegevens', scenarios: contactgegevens },
    { name: 'Bankrekeningnummers', scenarios: bankrekeningnummers },
    { name: 'Vertegenwoordigers', scenarios: vertegenwoordigers },
    { name: 'Erkenningen', scenarios: erkenningen },
    { name: 'Lidmaatschappen', scenarios: lidmaatschappen },
    { name: 'Koepels', scenarios: koepels },
    { name: 'Subverenigingen', scenarios: subverenigingen },
    { name: 'Stopzetting', scenarios: stopzetting },
    { name: 'Dubbelmerge', scenarios: dubbelmerge },
    { name: 'Verwijderen', scenarios: verwijderen },
    { name: 'vr-namens', scenarios: vrNamens },
  ],
};
