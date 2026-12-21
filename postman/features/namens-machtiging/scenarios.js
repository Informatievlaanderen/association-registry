// Namens-machtiging
//
// Rules: NamensMachtiging (domein) via NamensMachtigingMiddleware, voor elk command met ITargetsVereniging: elke
// bewerking van een vereniging (de guard-test Every_Edit_Command_Targets_A_Vereniging houdt dat bij).
// - Zonder vr-namens: geen controle (een beheerder of een proces handelt).
// - Met vr-namens: toegestaan als het dezelfde vereniging is, of haar koepel: als koepel geïdentificeerd, niet gestopt,
//   en de vereniging is haar subvereniging of heeft een lidmaatschap dat vandaag loopt.
// - De historiek toont bij elke gebeurtenis namens wie ze gebeurde (namens = vr-namens; zonder vr-namens geen namens):
//   elk 202-scenario controleert dat.
// - Een lidmaatschap loopt vandaag als het de status Actief heeft en vandaag binnen van/tot valt: een beëindigd of
//   toekomstig lidmaatschap geeft geen rechten.
// - Anders 403, met één bericht voor elke reden. Een ongeldige vCode in vr-namens geeft 400, op elk endpoint.
// - Lezen (NamensLeesmachtiging) volgt dezelfde regels: beheer detail en historiek geven 403. De status van de
//   vereniging speelt daar geen rol: een koepel leest ook haar gestopte lid. Zoeken vindt zichzelf, en als koepel haar
//   leden met een actief lidmaatschap (op status) en haar subverenigingen, maar geen gestopte. GET koepelgegevens en de
//   relatieaanvragen zijn niet beperkt (geen persoonsgegevens).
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
// en NM140-149, stopzetting NM100-109, dubbelmerge NM110-119, verwijderen NM120-129, vr-namens en registratie
// NM130-139, lezen NM150-169 en NM190-199, hoofdactiviteiten en werkingsgebieden NM170-179, relatieaanvragen NM180-189.
// Folders: Wijzigen en Lezen, met per feature (per GET) een scenario met 202 (200) en een met 403, en een folder
// Machtigingsregels met elke reden voor 202 of 403.

const { bevatOp, zonderOp, lijstOp } = require('../../shared/builders');

// ================================================================ test data

const ONBEKENDE_VCODE = 'V9999999';

const BERICHT = {
  nietGemachtigd: 'De vereniging in vr-namens is niet gemachtigd om deze vereniging te beheren.',
  vCodeFormaat: "Formaat van de VCode moet 'V0000000' zijn",
  geenPartij: 'De aanvrager moet een partij van de relatieaanvraag zijn.',
  nietDeOntvanger: 'Enkel de ontvanger van de relatieaanvraag kan ze bevestigen of weigeren.',
  nietDeAanvrager: 'Enkel de aanvrager van de relatieaanvraag kan ze intrekken.',
};

const SETUP_DATUMS = `const dag = (n) => { const d = new Date(); d.setUTCDate(d.getUTCDate() + n); return d.toISOString().slice(0, 10); };
pm.collectionVariables.set('gisteren', dag(-1));
pm.collectionVariables.set('vandaag', dag(0));
pm.collectionVariables.set('morgen', dag(1));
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
const alsKoepel = (rol = 'K') => koepelgegevens(rol, `Identificeer ${rol} als koepel`, { koepelstatus: 'Koepel' });
const terugNaarOnbekend = (rol = 'K') => koepelgegevens(rol, `Zet koepelstatus van ${rol} terug op Onbekend`, { koepelstatus: 'Onbekend' });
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
const lidmaatschap = (rol, { van, tot } = {}) => ({
  naam: `Voeg lidmaatschap van A bij ${rol} toe${van ? ' vanaf ' + van : ''}${tot ? ' tot ' + tot : ''}`,
  actie: 'POST',
  pad: 'lidmaatschappen',
  body: { andereVereniging: vCode(rol), ...(van ? { van } : {}), ...(tot ? { tot } : {}) },
});

const KOEPEL = { K: { kbo: true } };
const TWEE_KOEPELS = { K: { kbo: true }, L: { kbo: true } };

// historiek van A
// namens: de vereniging in vr-namens die de historiek bij de gebeurtenis toont (een rol); null = zonder vr-namens
const metNamens = (namens) => (namens === undefined ? {} : { namens: namens === null ? null : vCode(namens) });
// data: a subset of the gebeurtenis data, to tell it apart from the same gebeurtenis in the preparation (e.g. the
// lidmaatschap with K that makes A an actief lid, next to the lidmaatschap at L that the scenario adds).
const eenmaal = (gebeurtenis, namens, data) => ({ bevat: [{ gebeurtenis, aantal: 1, ...(data ? { data } : {}), ...metNamens(namens) }] });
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
const toegestaan = ({ id, actie, doe, gebeurtenis, data, voor = [], relatie = 'sub', verenigingen = {}, vereist }) => ({
  id,
  name: `${actie} namens de koepel van ${relatie === 'sub' ? 'een subvereniging' : 'een actief lid'} -> 202`,
  verenigingen: { ...KOEPEL, ...verenigingen },
  ...(vereist ? { vereist } : {}),
  stappen: [alsKoepel(), ...(relatie === 'sub' ? [subverenigingVan('K')] : [wachtOp('K'), lidmaatschap('K')]), ...voor, doe('K')],
  historiek: eenmaal(gebeurtenis, 'K', data),
});
const verboden = ({ id, actie, doe, gebeurtenis, voor = [], verenigingen = {}, vereist }) => ({
  id,
  name: `${actie} namens een koepel zonder band met de vereniging -> 403, niets gewijzigd`,
  verenigingen: { ...KOEPEL, ...verenigingen },
  ...(vereist ? { vereist } : {}),
  stappen: [alsKoepel(), ...voor, doe('K', VERBODEN)],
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
    stappen: [alsKoepel(), subverenigingVan('K'), voegLocatieToe('K')],
    historiek: eenmaal(LOCATIE, 'K'),
  },
  {
    id: 'NM4',
    name: 'Voeg locatie toe namens een koepel zonder band met de vereniging -> 403, niets gewijzigd',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), voegLocatieToe('K', VERBODEN)],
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
  ...beide(['NM20', 'NM28'], {
    actie: 'Wijzig basisgegevens',
    doe: wijzigKorteNaam,
    gebeurtenis: KORTE_NAAM,
  }),
  ...beideKbo(['NM25', 'NM26'], {
    actie: 'Wijzig basisgegevens van een KBO-vereniging',
    doe: bewerking('Wijzig roepnaam', 'PATCH', 'kbo', { roepnaam: 'Rivendell {{$randomInt}}' }),
  }),
];

// hoofdactiviteiten en werkingsgebieden wijzigen via PATCH basisgegevens (hun eigen features in de regressie)
const hoofdactiviteiten = beide(['NM170', 'NM171'], {
  actie: 'Wijzig hoofdactiviteiten',
  doe: bewerking('Wijzig hoofdactiviteiten', 'PATCH', undefined, { hoofdactiviteitenVerenigingsloket: ['BIAG', 'HOSP'] }),
  gebeurtenis: 'HoofdactiviteitenVerenigingsloketWerdenGewijzigd',
});
const werkingsgebieden = beide(['NM172', 'NM173'], {
  actie: 'Wijzig werkingsgebieden',
  doe: bewerking('Zet werkingsgebieden op niet van toepassing', 'PATCH', undefined, { werkingsgebieden: ['NVT'] }),
  gebeurtenis: 'WerkingsgebiedenWerdenNietVanToepassing',
});

// De regels van NamensMachtiging, op een locatie of de korte naam: elke reden voor 202 of 403.
const regelsWijzigen = [
  {
    id: 'NM2',
    name: 'Namens de koepel van een actief lid -> 202',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), wachtOp('K'), lidmaatschap('K'), voegLocatieToe('K')],
    historiek: eenmaal(LOCATIE, 'K'),
  },
  {
    id: 'NM3',
    name: 'Namens de vereniging zelf -> 202',
    stappen: [voegLocatieToe('A')],
    historiek: eenmaal(LOCATIE, 'A'),
  },
  {
    id: 'NM21',
    name: 'Namens de vereniging zelf, een basisgegeven -> 202',
    stappen: [wijzigKorteNaam('A')],
    historiek: eenmaal(KORTE_NAAM, 'A'),
  },
  {
    id: 'NM5',
    name: 'Namens de koepel die terug op Onbekend staat, met haar subvereniging -> 403, niets gewijzigd',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), subverenigingVan('K'), terugNaarOnbekend(), voegLocatieToe('K', VERBODEN)],
    historiek: geen(LOCATIE),
  },
  {
    id: 'NM22',
    name: 'Namens een andere koepel dan die van de subvereniging -> 403, niets gewijzigd',
    verenigingen: TWEE_KOEPELS,
    stappen: [alsKoepel('K'), alsKoepel('L'), subverenigingVan('K'), wijzigKorteNaam('L', VERBODEN)],
    historiek: geen(KORTE_NAAM),
  },
  {
    id: 'NM23',
    name: 'Namens de koepel van een beëindigd lidmaatschap -> 403, niets gewijzigd',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), wachtOp('K'), lidmaatschap('K', { tot: '{{gisteren}}' }), wijzigKorteNaam('K', VERBODEN)],
    historiek: geen(KORTE_NAAM),
  },
  {
    id: 'NM27',
    name: 'Namens de koepel van een lidmaatschap dat pas morgen begint -> 403, niets gewijzigd',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), wachtOp('K'), lidmaatschap('K', { van: '{{morgen}}' }), wijzigKorteNaam('K', VERBODEN)],
    historiek: geen(KORTE_NAAM),
  },
  {
    id: 'NM24',
    name: 'Namens een vereniging die als geen koepel geïdentificeerd is -> 403, niets gewijzigd',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), wachtOp('K'), lidmaatschap('K'), geenKoepel(), wijzigKorteNaam('K', VERBODEN)],
    historiek: geen(KORTE_NAAM),
  },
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
    voor: [alsKoepel('L'), wachtOp('L')],
    doe: bewerking('Voeg lidmaatschap van A bij L toe', 'POST', 'lidmaatschappen', { andereVereniging: '{{vCodeL}}' }),
    gebeurtenis: 'LidmaatschapWerdToegevoegd',
    data: { andereVereniging: '{{vCodeL}}' },
  }),
  ...beide(['NM82', 'NM83'], {
    actie: 'Wijzig lidmaatschap',
    ...LID_BIJ_L,
    voor: [alsKoepel('L'), wachtOp('L'), voegLidmaatschapBijLToeVoor],
    doe: bewerking('Wijzig lidmaatschap', 'PATCH', 'lidmaatschappen/{{lidmaatschapId}}', { beschrijving: 'Lid van de Fellowship' }),
    gebeurtenis: 'LidmaatschapWerdGewijzigd',
  }),
  ...beide(['NM84', 'NM85'], {
    actie: 'Verwijder lidmaatschap',
    ...LID_BIJ_L,
    voor: [alsKoepel('L'), wachtOp('L'), voegLidmaatschapBijLToeVoor],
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
    stappen: [alsKoepel(), registreerANamens('K'), maakSubvereniging('K')],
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
    stappen: [alsKoepel(), maakSubvereniging('K', VERBODEN)],
    historiek: geen(VERFIJND_NAAR_SUB),
  },
  {
    id: 'NM98',
    name: 'Wijzig subvereniging namens haar koepel, die de vereniging niet registreerde -> 202',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), subverenigingVan('K'), wijzigSubvereniging('K')],
    historiek: eenmaal('SubverenigingDetailsWerdenGewijzigd', 'K'),
  },
  {
    id: 'NM99',
    name: 'Verfijn subtype naar subvereniging zonder vr-namens -> 202',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), maakSubvereniging(null)],
    historiek: eenmaal(VERFIJND_NAAR_SUB, null),
  },
  {
    id: 'NM140',
    name: 'Verfijn subtype naar subvereniging van een andere koepel dan vr-namens -> 403, niets gewijzigd',
    geenRegistratie: true,
    verenigingen: TWEE_KOEPELS,
    stappen: [
      alsKoepel('K'),
      alsKoepel('L'),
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
      alsKoepel('K'),
      alsKoepel('L'),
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

// Zonder, ongeldige of onbekende vr-namens (op een locatie).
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

// Registreren met vr-namens (GeregistreerdNamensMiddleware), een VZER en een vereniging met rechtspersoonlijkheid (KBO):
// de vereniging in vr-namens moet bestaan (niet verwijderd, niet dubbel); of ze een koepel is, telt pas wanneer ze later
// namens die registratie handelt. De historiek toont namens wie. Enkel een VZER bewaart namens wie ze geregistreerd werd
// (verfijnen naar subvereniging, zie Subverenigingen): een KBO-vereniging geeft de koepel geen rechten. Een KBO-vereniging
// die al geregistreerd was (200) verandert niet.
const registreerNamens = (namens, verwacht = ok()) => ({
  naam: `Registreer vereniging ${namensTekst(namens)}`,
  actie: 'POST',
  url: '{{registreerVereniging}}',
  headers: namensHeader(namens),
  body: { naam: 'Regressie namens ' + namens + ' {{$randomUUID}}' },
  verwacht,
  ...(verwacht.status === 202 ? { bewaarId: 'vCodeA' } : {}),
});
// Een vereniging met rechtspersoonlijkheid, als stap (na de koepel), met een nieuw KBO-nummer (op Test een bestaand:
// enkel bruikbaar voor een weigering, die vóór de registratie komt).
const registreerKboNamens = (namens, verwacht = ok()) => ({
  naam: `Registreer vereniging met rechtspersoonlijkheid ${namensTekst(namens)}`,
  actie: 'POST',
  url: 'kbo',
  setup: "pm.collectionVariables.set('kboNummerNamens', funcs.kboNummer() || '');",
  headers: namensHeader(namens),
  body: { kboNummer: '{{kboNummerNamens}}' },
  verwacht,
  ...(verwacht.status === 202 ? { bewaarId: 'vCodeA' } : {}),
});
const wijzigRoepnaam = bewerking('Wijzig roepnaam van A', 'PATCH', 'kbo', { roepnaam: 'Rivendell {{$randomInt}}' });
const KBO_GEREGISTREERD = 'VerenigingMetRechtspersoonlijkheidWerdGeregistreerd';
const ROEPNAAM = 'RoepnaamWerdGewijzigd';
const registratie = [
  {
    id: 'NM133',
    name: 'Registreer een vereniging namens een koepel -> 202, de historiek toont namens wie',
    geenRegistratie: true,
    verenigingen: KOEPEL,
    stappen: [registreerNamens('K')],
    historiek: eenmaal('VerenigingZonderEigenRechtspersoonlijkheidWerdGeregistreerd', 'K'),
  },
  {
    id: 'NM134',
    name: 'Registreer een vereniging namens een onbekende vereniging -> 403',
    geenRegistratie: true,
    stappen: [registreerNamens(ONBEKENDE_VCODE, VERBODEN)],
  },
  {
    id: 'NM135',
    name: 'Registreer een vereniging met rechtspersoonlijkheid namens een koepel -> 202, de historiek toont namens wie; de koepel krijgt er geen rechten door',
    // op Test bestaat elk KBO-nummer al (200)
    vereist: ALLEEN_LOKAAL,
    geenRegistratie: true,
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), registreerKboNamens('K'), wijzigRoepnaam('K', VERBODEN)],
    historiek: { ...eenmaal(KBO_GEREGISTREERD, 'K'), ...geen(ROEPNAAM) },
  },
  {
    id: 'NM136',
    name: 'Registreer een vereniging met rechtspersoonlijkheid die al geregistreerd is, namens een andere vereniging -> 200, niets gewijzigd',
    kbo: true,
    verenigingen: { X: {} },
    stappen: [
      {
        naam: 'Registreer A opnieuw namens X',
        actie: 'POST',
        url: 'kbo',
        headers: namensHeader('X'),
        body: { kboNummer: '{{kboNummer}}' },
        verwacht: { status: 200, locatie: '{{vCodeA}}' },
      },
    ],
    historiek: { bevat: [{ gebeurtenis: KBO_GEREGISTREERD, aantal: 1 }] },
  },
  {
    id: 'NM137',
    name: 'Registreer een vereniging met rechtspersoonlijkheid namens een onbekende vereniging -> 403, met een ongeldige vr-namens -> 400',
    geenRegistratie: true,
    stappen: [registreerKboNamens(ONBEKENDE_VCODE, VERBODEN), registreerKboNamens('ongeldig', fout(BERICHT.vCodeFormaat))],
  },
  {
    id: 'NM138',
    name: 'Registreer een vereniging namens een verwijderde vereniging -> 403',
    vereist: SUPERADMIN,
    geenRegistratie: true,
    verenigingen: { X: {} },
    stappen: [
      voorbereiding('Verwijder X', 'DELETE', undefined, { reden: 'Regressie namens-machtiging' }, { op: 'X' }),
      registreerNamens('X', VERBODEN),
      registreerKboNamens('X', VERBODEN),
    ],
  },
  {
    id: 'NM139',
    name: 'Registreer een vereniging namens een vereniging die als dubbel gemarkeerd is -> 403',
    vereist: SUPERADMIN,
    geenRegistratie: true,
    verenigingen: { X: {}, B: {} },
    stappen: [
      voorbereiding('Markeer X als dubbel van B', 'POST', 'dubbelVan', { isDubbelVan: '{{vCodeB}}' }, { op: 'X' }),
      registreerNamens('X', VERBODEN),
      registreerKboNamens('X', VERBODEN),
    ],
  },
];

// Relatieaanvragen: vr-namens is verplicht en moet een partij zijn. De verkeerde partij geeft 403: indienen namens een
// vereniging die geen partij is, bevestigen of weigeren namens de aanvrager, intrekken namens de ontvanger.
// A dient een lidmaatschapsaanvraag in bij K: A is de aanvrager, K de ontvanger.
const AANVRAAG = '{{aanvraagId}}';
const dienLidmaatschapsaanvraagIn = (namens, verwacht = ok()) => ({
  naam: `Dien lidmaatschapsaanvraag van A bij K in ${namensTekst(namens)}`,
  actie: 'POST',
  beheerPad: 'v1/relatieaanvragen',
  headers: namensHeader(namens),
  body: { koepelVCode: '{{vCodeK}}', verenigingVCode: '{{vCodeA}}', relatieType: 'Lidmaatschap' },
  verwacht,
  ...(verwacht.status === 202 ? { bewaarId: 'aanvraagId' } : {}),
});
const handelAanvraagAf = (afhandeling, naam, body) => (namens, verwacht = ok()) => ({
  naam: `${naam} ${namensTekst(namens)}`,
  actie: 'POST',
  beheerPad: `v1/relatieaanvragen/${AANVRAAG}/${afhandeling}`,
  headers: namensHeader(namens),
  ...(body === undefined ? {} : { body }),
  verwacht,
});
const bevestigAanvraag = handelAanvraagAf('bevestiging', 'Bevestig de aanvraag', {});
const weigerAanvraag = handelAanvraagAf('weigering', 'Weiger de aanvraag');
const trekAanvraagIn = handelAanvraagAf('intrekking', 'Trek de aanvraag in');
const aanvraagStatus = (status) => ({
  naam: `Relatieaanvraag: ${status}`,
  pad: `v1/relatieaanvragen/${AANVRAAG}?expectedSequence={{sequence}}`,
  spec: { props: { aanvraagId: AANVRAAG, status } },
});
const MET_AANVRAAG = [alsKoepel(), dienLidmaatschapsaanvraagIn('A')];
const relatieaanvragen = [
  {
    id: 'NM180',
    name: 'Dien relatieaanvraag in namens de vereniging -> 202',
    verenigingen: KOEPEL,
    stappen: MET_AANVRAAG,
    controles: [{ ...aanvraagStatus('Aangevraagd'), spec: { props: { aanvraagId: AANVRAAG, status: 'Aangevraagd', aangevraagdDoor: '{{vCodeA}}' } } }],
  },
  {
    id: 'NM181',
    name: 'Dien relatieaanvraag in namens een vereniging die geen partij is -> 403, geen aanvraag',
    verenigingen: { K: { kbo: true }, X: {} },
    stappen: [alsKoepel(), dienLidmaatschapsaanvraagIn('X', { status: 403, detail: BERICHT.geenPartij })],
    controles: [{ naam: 'Relatieaanvragen van A: geen', pad: 'v1/verenigingen/{{vCodeA}}/relatieaanvragen?expectedSequence={{sequence}}', spec: lijstOp('relatieaanvragen', []) }],
  },
  {
    id: 'NM182',
    name: 'Bevestig relatieaanvraag namens de ontvanger -> 202, lidmaatschap',
    verenigingen: KOEPEL,
    stappen: [...MET_AANVRAAG, bevestigAanvraag('K')],
    historiek: { bevat: [{ gebeurtenis: 'LidmaatschapWerdToegevoegd', aantal: 1 }] },
    controles: [aanvraagStatus('Bevestigd')],
  },
  {
    id: 'NM183',
    name: 'Bevestig relatieaanvraag namens de aanvrager -> 403, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [...MET_AANVRAAG, bevestigAanvraag('A', { status: 403, detail: BERICHT.nietDeOntvanger })],
    historiek: geen('Lidmaatschap'),
    controles: [aanvraagStatus('Aangevraagd')],
  },
  {
    id: 'NM184',
    name: 'Weiger relatieaanvraag namens de ontvanger -> 202',
    verenigingen: KOEPEL,
    stappen: [...MET_AANVRAAG, weigerAanvraag('K')],
    controles: [aanvraagStatus('Geweigerd')],
  },
  {
    id: 'NM185',
    name: 'Weiger relatieaanvraag namens de aanvrager -> 403, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [...MET_AANVRAAG, weigerAanvraag('A', { status: 403, detail: BERICHT.nietDeOntvanger })],
    controles: [aanvraagStatus('Aangevraagd')],
  },
  {
    id: 'NM186',
    name: 'Trek relatieaanvraag in namens de aanvrager -> 202',
    verenigingen: KOEPEL,
    stappen: [...MET_AANVRAAG, trekAanvraagIn('A')],
    controles: [aanvraagStatus('Ingetrokken')],
  },
  {
    id: 'NM187',
    name: 'Trek relatieaanvraag in namens de ontvanger -> 403, aanvraag blijft open',
    verenigingen: KOEPEL,
    stappen: [...MET_AANVRAAG, trekAanvraagIn('K', { status: 403, detail: BERICHT.nietDeAanvrager })],
    controles: [aanvraagStatus('Aangevraagd')],
  },
];

// ================================================================ lezen
//
// Elke GET van de Admin API die vr-namens leest. Beheer detail, historiek en zoeken zijn beperkt (NamensLeesmachtiging,
// dezelfde regels als wijzigen): 200 en 403 (zoeken: gevonden en niet gevonden). Koepelgegevens en de relatieaanvragen
// zijn niet beperkt (geen persoonsgegevens, beslist op 2026-12-09): 200 namens een partij en 200 namens een vereniging
// zonder band.
// Een geslaagde lezing is een controle (herhaald tot 200: de detail en historiek kunnen achterlopen, 412); een geweigerde
// een GET die herhaald wordt tot 403. Zoeken heeft geen sequence: eerst wachten tot A zonder vr-namens gevonden wordt,
// pas dan betekent 'niet gevonden' met vr-namens iets.
const DETAIL = 'v1/verenigingen/{{vCodeA}}?expectedSequence={{sequence}}';
const HISTORIEK = 'v1/verenigingen/{{vCodeA}}/historiek?expectedSequence={{sequence}}';
const ZOEK_A = 'v1/verenigingen/zoeken?q=vCode:{{vCodeA}}';
const leesDetail = (namens) => ({
  naam: `Beheer detail van A ${namensTekst(namens)}`,
  pad: DETAIL,
  headers: namensHeader(namens),
  spec: { props: { vereniging: { vCode: '{{vCodeA}}' } } },
});
const leesHistoriek = (namens) => ({
  naam: `Historiek van A ${namensTekst(namens)}`,
  pad: HISTORIEK,
  headers: namensHeader(namens),
  spec: { props: { vCode: '{{vCodeA}}' } },
});
const LEZEN_TOEGESTAAN = (namens) => [leesDetail(namens), leesHistoriek(namens)];
const weigerLezen = (wat, pad) => (namens, verwacht = VERBODEN) => ({
  naam: `Lees ${wat} van A ${namensTekst(namens)}`,
  actie: 'GET',
  beheerPad: pad,
  headers: namensHeader(namens),
  verwacht,
  herhaal: true,
});
const weigerDetail = weigerLezen('beheer detail', DETAIL);
const weigerHistoriek = weigerLezen('historiek', HISTORIEK);
const LEZEN_VERBODEN = (namens) => [weigerDetail(namens), weigerHistoriek(namens)];
const zoekA = (namens, gevonden) => ({
  naam: `Zoek A ${namensTekst(namens)}: ${gevonden ? 'gevonden' : 'niet gevonden'}`,
  pad: ZOEK_A,
  headers: namensHeader(namens),
  spec: (gevonden ? bevatOp : zonderOp)('verenigingen', [{ vCode: '{{vCodeA}}' }]),
});
// Pas als de zoekindex A als gestopt kent, is ook het lidmaatschap verwerkt (een eerder event): dan betekent 'niet
// gevonden' met vr-namens dat de gestopte uitgefilterd werd.
const zoekAGestopt = {
  naam: 'Zoek A zonder vr-namens: gestopt',
  pad: ZOEK_A,
  headers: namensHeader(null),
  spec: bevatOp('verenigingen', [{ vCode: '{{vCodeA}}', status: 'Gestopt' }]),
};
// Pas als de zoekindex het actieve lidmaatschap van A bij K kent, betekent 'niet gevonden' met vr-namens dat de filter
// faalt en niet dat de index achterloopt (op Test kan dat langer duren dan de herhalingen van één controle).
const zoekALidVanK = {
  naam: 'Zoek A zonder vr-namens: actief lid van K',
  pad: ZOEK_A,
  headers: namensHeader(null),
  spec: bevatOp('verenigingen', [{ vCode: '{{vCodeA}}', lidmaatschappen: [{ andereVereniging: vCode('K'), status: 'Actief' }] }]),
};
const stopA = { naam: 'Stop A', actie: 'POST', pad: 'stop', body: { einddatum: '{{vandaag}}' } };
const ACTIEF_LID = [alsKoepel(), wachtOp('K'), lidmaatschap('K')];

const leesBeheerDetail = [
  { id: 'NM151', name: 'Beheer detail namens de koepel van een actief lid -> 200', verenigingen: KOEPEL, stappen: ACTIEF_LID, controles: [leesDetail('K')] },
  { id: 'NM153', name: 'Beheer detail namens een koepel zonder band met de vereniging -> 403', verenigingen: KOEPEL, stappen: [alsKoepel(), weigerDetail('K')] },
];
const leesHistoriekScenarios = [
  { id: 'NM166', name: 'Historiek namens de koepel van een actief lid -> 200', verenigingen: KOEPEL, stappen: ACTIEF_LID, controles: [leesHistoriek('K')] },
  { id: 'NM167', name: 'Historiek namens een koepel zonder band met de vereniging -> 403', verenigingen: KOEPEL, stappen: [alsKoepel(), weigerHistoriek('K')] },
];
const leesZoeken = [
  { id: 'NM159', name: 'Zoek namens de koepel van een actief lid -> gevonden', verenigingen: KOEPEL, stappen: ACTIEF_LID, controles: [zoekALidVanK, zoekA('K', true)] },
  { id: 'NM160', name: 'Zoek namens een koepel zonder band met de vereniging -> niet gevonden', verenigingen: KOEPEL, stappen: [alsKoepel()], controles: [zoekA(null, true), zoekA('K', false)] },
];
const koepelgegevensVanK = (namens) => ({
  naam: `Koepelgegevens van K ${namensTekst(namens)}`,
  pad: 'v1/verenigingen/{{vCodeK}}/koepelgegevens?expectedSequence={{sequence}}',
  headers: namensHeader(namens),
  spec: { props: { vCode: '{{vCodeK}}' }, ...bevatOp('koepelgegevens.leden', [{ vCode: '{{vCodeA}}' }]) },
});
const leesKoepelgegevens = [
  { id: 'NM168', name: 'Koepelgegevens namens de koepel zelf -> 200, met haar lid', verenigingen: KOEPEL, stappen: ACTIEF_LID, controles: [koepelgegevensVanK('K')] },
  {
    id: 'NM165',
    name: 'Koepelgegevens namens een vereniging zonder band -> 200, niet beperkt door vr-namens',
    verenigingen: { K: { kbo: true }, X: {} },
    stappen: ACTIEF_LID,
    controles: [koepelgegevensVanK('X')],
  },
];
const relatieaanvragenVanA = (namens) => ({
  naam: `Relatieaanvragen van A ${namensTekst(namens)}`,
  pad: 'v1/verenigingen/{{vCodeA}}/relatieaanvragen?expectedSequence={{sequence}}',
  headers: namensHeader(namens),
  spec: lijstOp('relatieaanvragen', [{ aanvraagId: AANVRAAG }]),
});
const relatieaanvraagDetail = (namens) => ({
  ...aanvraagStatus('Aangevraagd'),
  naam: `Detail relatieaanvraag ${namensTekst(namens)}`,
  headers: namensHeader(namens),
});
const leesRelatieaanvragen = [
  { id: 'NM190', name: 'Relatieaanvragen van een vereniging namens de vereniging zelf -> 200', verenigingen: KOEPEL, stappen: MET_AANVRAAG, controles: [relatieaanvragenVanA('A')] },
  {
    id: 'NM191',
    name: 'Relatieaanvragen van een vereniging namens een vereniging zonder band -> 200, niet beperkt door vr-namens',
    verenigingen: { K: { kbo: true }, X: {} },
    stappen: MET_AANVRAAG,
    controles: [relatieaanvragenVanA('X')],
  },
];
const leesRelatieaanvraag = [
  { id: 'NM192', name: 'Detail relatieaanvraag namens de aanvrager -> 200', verenigingen: KOEPEL, stappen: MET_AANVRAAG, controles: [relatieaanvraagDetail('A')] },
  {
    id: 'NM193',
    name: 'Detail relatieaanvraag namens een vereniging die geen partij is -> 200, niet beperkt door vr-namens',
    verenigingen: { K: { kbo: true }, X: {} },
    stappen: MET_AANVRAAG,
    controles: [relatieaanvraagDetail('X')],
  },
];

// De regels van NamensLeesmachtiging: elke reden voor 200 of 403 (zoeken: gevonden of niet).
const regelsLezen = [
  { id: 'NM150', name: 'Lees detail en historiek namens de koepel van een subvereniging -> 200', verenigingen: KOEPEL, stappen: [alsKoepel(), subverenigingVan('K')], controles: LEZEN_TOEGESTAAN('K') },
  { id: 'NM152', name: 'Lees detail en historiek namens de vereniging zelf -> 200', controles: LEZEN_TOEGESTAAN('A') },
  {
    id: 'NM194',
    name: 'Lees detail en historiek namens de vereniging zelf, die gestopt is -> 200',
    stappen: [stopA],
    controles: [{ ...leesDetail('A'), spec: { props: { vereniging: { vCode: '{{vCodeA}}', status: 'Gestopt' } } } }, leesHistoriek('A')],
  },
  {
    id: 'NM154',
    name: 'Lees detail en historiek namens de koepel die terug op Onbekend staat, met haar subvereniging -> 403',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), subverenigingVan('K'), terugNaarOnbekend(), ...LEZEN_VERBODEN('K')],
  },
  {
    id: 'NM155',
    name: 'Lees detail en historiek namens de koepel van een beëindigd lidmaatschap -> 403',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), wachtOp('K'), lidmaatschap('K', { tot: '{{gisteren}}' }), ...LEZEN_VERBODEN('K')],
  },
  {
    id: 'NM156',
    name: 'Lees detail en historiek namens de koepel van een lidmaatschap dat pas morgen begint -> 403',
    verenigingen: KOEPEL,
    stappen: [alsKoepel(), wachtOp('K'), lidmaatschap('K', { van: '{{morgen}}' }), ...LEZEN_VERBODEN('K')],
  },
  {
    id: 'NM157',
    name: 'Lees detail en historiek namens een vereniging die als geen koepel geïdentificeerd is -> 403',
    verenigingen: KOEPEL,
    stappen: [...ACTIEF_LID, geenKoepel(), ...LEZEN_VERBODEN('K')],
  },
  {
    id: 'NM158',
    name: 'Lees detail en historiek namens de koepel van een gestopt lid -> 200',
    verenigingen: KOEPEL,
    stappen: [...ACTIEF_LID, stopA],
    controles: [{ ...leesDetail('K'), spec: { props: { vereniging: { vCode: '{{vCodeA}}', status: 'Gestopt' } } } }, leesHistoriek('K')],
  },
  { id: 'NM161', name: 'Zoek namens de koepel van een gestopt lid -> niet gevonden', verenigingen: KOEPEL, stappen: [...ACTIEF_LID, stopA], controles: [zoekAGestopt, zoekA('K', false)] },
  { id: 'NM169', name: 'Zoek namens de koepel van een subvereniging -> gevonden', verenigingen: KOEPEL, stappen: [alsKoepel(), subverenigingVan('K')], controles: [zoekA(null, true), zoekA('K', true)] },
  {
    id: 'NM162',
    name: 'Zoek namens de vereniging zelf -> gevonden, namens een andere vereniging niet',
    verenigingen: { X: {} },
    controles: [zoekA(null, true), zoekA('A', true), zoekA('X', false)],
  },
  {
    id: 'NM163',
    name: 'Lees met een ongeldige vr-namens -> 400',
    stappen: [
      weigerDetail('ongeldig', fout(BERICHT.vCodeFormaat)),
      weigerHistoriek('ongeldig', fout(BERICHT.vCodeFormaat)),
      weigerLezen('zoekresultaten', ZOEK_A)('ongeldig', fout(BERICHT.vCodeFormaat)),
    ],
  },
  {
    id: 'NM164',
    name: 'Lees namens een onbekende vereniging -> detail en historiek 403, zoeken vindt niets',
    stappen: LEZEN_VERBODEN(ONBEKENDE_VCODE),
    controles: [zoekA(null, true), zoekA(ONBEKENDE_VCODE, false)],
  },
];

module.exports = {
  name: 'Namens-machtiging',
  description:
    'Machtiging op vr-namens: de vereniging in vr-namens mag een actie enkel doen op zichzelf, of als koepel (als koepel ' +
    'geïdentificeerd, niet gestopt) op haar subverenigingen en actieve leden. Anders 403. Zonder ' +
    'vr-namens is er geen controle. Wijzigen: per feature elke actie met een scenario met 202 en een met 403 (de ' +
    'relatieaanvragen en verfijnen naar subvereniging hebben eigen regels). Lezen: elke GET met vr-namens, 200 en 403; ' +
    'koepelgegevens en relatieaanvragen zijn niet beperkt. De machtigingsregels zelf (elke reden) staan in een eigen folder.',
  setup: SETUP_DATUMS,
  groepen: [
    {
      name: 'Wijzigen',
      groepen: [
        { name: 'Machtigingsregels', scenarios: regelsWijzigen },
        { name: 'vr-namens', scenarios: vrNamens },
        { name: 'Registratie', scenarios: registratie },
        { name: 'Locaties', scenarios: locaties },
        { name: 'Basisgegevens', scenarios: basisgegevens },
        { name: 'Hoofdactiviteiten', scenarios: hoofdactiviteiten },
        { name: 'Werkingsgebieden', scenarios: werkingsgebieden },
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
        { name: 'Relatieaanvragen', scenarios: relatieaanvragen },
      ],
    },
    {
      name: 'Lezen',
      groepen: [
        { name: 'Machtigingsregels', scenarios: regelsLezen },
        { name: 'Beheer detail', scenarios: leesBeheerDetail },
        { name: 'Historiek', scenarios: leesHistoriekScenarios },
        { name: 'Beheer zoeken', scenarios: leesZoeken },
        { name: 'Koepelgegevens', scenarios: leesKoepelgegevens },
        { name: 'Relatieaanvragen van een vereniging', scenarios: leesRelatieaanvragen },
        { name: 'Detail relatieaanvraag', scenarios: leesRelatieaanvraag },
      ],
    },
  ],
};
