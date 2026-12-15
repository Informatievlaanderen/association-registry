// KBO-verenigingen opruimen
//
// Op Test hergebruiken de regressietesten bestaande KBO-verenigingen (kboModus 'bestaand': de nummers in
// testdata_kboNummers en testdata_kboNummersMetEmail). Wat een scenario toevoegt, blijft daarop staan en stapelt zich
// run na run op. Deze collectie ruimt dat op: per KBO-nummer alles wat niet uit de KBO komt.
// - lidmaatschappen en erkenningen: allemaal (geen van beide komt uit de KBO);
// - contactgegevens, locaties en bankrekeningnummers: enkel die met bron Initiator (bron KBO blijft staan).
// Niet opgeruimd:
// - de historiek: een event stream groeit altijd;
// - basisgegevens, werkingsgebieden, hoofdactiviteiten en koepelgegevens: die worden overschreven, niet opgestapeld,
//   en elk scenario zet zelf wat het nodig heeft;
// - vertegenwoordigers: komen uit de KBO, een vereniging met rechtspersoonlijkheid krijgt er geen bij;
// - relaties waarin de KBO-vereniging de koepel is: die staan op de leden en subverenigingen (nieuwe VZER's);
// - relatieaanvragen: een eigen stream, ze vervallen na de vervaltermijn.
//
// Draait enkel met kboModus 'bestaand' (Test); met 'random' (lokaal) wordt niets aangeraakt. Wekelijks via
// .github/workflows/postman-opruimen.yml, niet tegelijk met een regressierun (zelfde concurrency group).
//
// Verloop: drie requests die zichzelf herhalen met setNextRequest.
// 1. Registreer volgende KBO-vereniging: neemt het volgende nummer uit de wachtrij (bij de start opgebouwd uit de
//    environment) en registreert het (200: de bestaande vereniging, vCode uit Location).
// 2. Lees vereniging: zet de op te ruimen items in opruimenPaden (bv. { pad: 'locaties/3' }). Een erkenning krijgt de
//    OVO-code uit geregistreerdDoor als VR-Initiator (enkel die mag ze verwijderen); een geschorste erkenning krijgt
//    eerst een DELETE op .../schorsingen.
// 3. Verwijder: verwijdert één item per keer en herhaalt zichzelf; daarna het volgende nummer, of het einde.

const { script, test, jsonBody, BEHEER, JSON_HEADERS } = require('../../shared/builders');

const REGISTREER = 'Registreer volgende KBO-vereniging';
const LEES = 'Lees vereniging';
const VERWIJDER = 'Verwijder';
const MAX_POGINGEN = 10;

// Gedeeld door de tests: naar het volgende KBO-nummer, of het einde van de run.
const VOLGENDE = `const volgende = () => {
    if (JSON.parse(pm.collectionVariables.get('opruimenWachtrij') || '[]').length) {
        pm.execution.setNextRequest('${REGISTREER}');
    } else {
        pm.collectionVariables.unset('opruimenWachtrij');
        console.log('🧹 klaar');
        pm.execution.setNextRequest(null);
    }
};
const nummer = pm.collectionVariables.get('opruimenKboNummer');
// herhaalt dit request bij een tijdelijke fout (404 nog niet geprojecteerd, 412 gelijktijdige schrijfactie)
const opnieuw = (voorwaarde) => {
    const poging = Number(pm.collectionVariables.get('opruimenPoging') || 0);
    if (voorwaarde && poging < ${MAX_POGINGEN}) {
        pm.collectionVariables.set('opruimenPoging', poging + 1);
        console.log('🔁 ' + pm.info.requestName + ' opnieuw (' + (poging + 1) + '/${MAX_POGINGEN})');
        pm.execution.setNextRequest(pm.info.requestName);
        return true;
    }
    pm.collectionVariables.unset('opruimenPoging');
    return false;
};`;

const registreer = {
  name: REGISTREER,
  event: [
    script(
      'prerequest',
      `if ((pm.variables.get('kboModus') || 'random') !== 'bestaand') {
    console.log('🧹 kboModus is niet bestaand: er wordt niets opgeruimd');
    pm.collectionVariables.set('opruimenStop', 'kboModus');
    pm.execution.skipRequest();
} else {
    pm.collectionVariables.unset('opruimenStop');
    // bij de start (of na een afgebroken run: verder waar die stopte)
    if (pm.collectionVariables.get('opruimenWachtrij') === undefined) {
        const nummers = ['testdata_kboNummers', 'testdata_kboNummersMetEmail']
            .flatMap(k => String(pm.variables.get(k) || '').split(','))
            .map(x => x.trim())
            .filter(Boolean);
        pm.collectionVariables.set('opruimenWachtrij', JSON.stringify([...new Set(nummers)]));
        console.log('🧹 ' + new Set(nummers).size + ' KBO-nummers op te ruimen');
    }
    const wachtrij = JSON.parse(pm.collectionVariables.get('opruimenWachtrij') || '[]');
    const nummer = wachtrij.shift();
    pm.collectionVariables.set('opruimenWachtrij', JSON.stringify(wachtrij));
    if (!nummer) {
        console.log('🧹 geen KBO-nummers in de environment');
        pm.collectionVariables.unset('opruimenWachtrij');
        pm.collectionVariables.set('opruimenStop', 'geen nummers');
        pm.execution.skipRequest();
    } else {
        pm.collectionVariables.set('opruimenKboNummer', nummer);
        pm.collectionVariables.unset('opruimenVCode');
    }
}`
    ),
    test(`${VOLGENDE}
pm.test(nummer + ': registratie uit KBO geeft 200 of 202', () => pm.expect(pm.response.code, pm.response.text()).to.be.oneOf([200, 202]));
if (pm.response.code === 200 || pm.response.code === 202) {
    pm.collectionVariables.set('opruimenVCode', (pm.response.headers.get('Location') || '').split('/').pop());
} else {
    volgende();
}`),
  ],
  request: { method: 'POST', header: JSON_HEADERS, body: jsonBody({ kboNummer: '{{opruimenKboNummer}}' }), url: `${BEHEER}/kbo` },
};

const lees = {
  name: LEES,
  event: [
    script('prerequest', `if (pm.collectionVariables.get('opruimenStop')) pm.execution.skipRequest();`),
    test(`${VOLGENDE}
if (!opnieuw(pm.response.code === 404 || pm.response.code === 412)) {
    pm.test(nummer + ': detail geeft 200', () => pm.expect(pm.response.code, pm.response.text()).to.eql(200));
    if (pm.response.code !== 200) {
        volgende();
    } else {
        const v = pm.response.json().vereniging || {};
        const vanInitiator = (x) => String(x.bron || '').toUpperCase() !== 'KBO';
        // een erkenning: enkel de OVO-code die ze registreerde mag eraan komen (VR-Initiator),
        // en een geschorste erkenning kan pas weg na het opheffen van de schorsing
        const erkenning = (x) => {
            const initiator = (x.geregistreerdDoor || {}).ovoCode;
            const pad = 'erkenningen/' + x.erkenningId;
            return [
                ...(String(x.status || '').toLowerCase() === 'geschorst' ? [{ pad: pad + '/schorsingen', initiator }] : []),
                { pad, initiator },
            ];
        };
        const paden = [
            ...(v.lidmaatschappen || []).map(x => ({ pad: 'lidmaatschappen/' + x.lidmaatschapId })),
            ...(v.erkenningen || []).flatMap(erkenning),
            ...(v.contactgegevens || []).filter(vanInitiator).map(x => ({ pad: 'contactgegevens/' + x.contactgegevenId })),
            ...(v.locaties || []).filter(vanInitiator).map(x => ({ pad: 'locaties/' + x.locatieId })),
            ...(v.bankrekeningnummers || []).filter(vanInitiator).map(x => ({ pad: 'bankrekeningnummers/' + x.bankrekeningnummerId })),
        ];
        console.log('🧹 ' + nummer + ' (' + pm.collectionVariables.get('opruimenVCode') + '): ' + paden.length + ' op te ruimen');
        pm.test(nummer + ' (' + pm.collectionVariables.get('opruimenVCode') + '): ' + paden.length + ' op te ruimen', () => {});
        pm.collectionVariables.set('opruimenPaden', JSON.stringify(paden));
        if (!paden.length) volgende();
    }
}`),
  ],
  request: { method: 'GET', header: [], url: `${BEHEER}/{{opruimenVCode}}` },
};

const verwijder = {
  name: VERWIJDER,
  event: [
    script(
      'prerequest',
      `if (pm.collectionVariables.get('opruimenStop')) {
    pm.execution.skipRequest();
} else {
    const paden = JSON.parse(pm.collectionVariables.get('opruimenPaden') || '[]');
    const item = paden.shift() || { pad: '' };
    pm.collectionVariables.set('opruimenItem', JSON.stringify(item));
    pm.collectionVariables.set('opruimenPad', item.pad);
    pm.collectionVariables.set('opruimenPaden', JSON.stringify(paden));
    // overschrijft de standaard VR-Initiator van het root-script
    if (item.initiator) pm.request.headers.upsert({ key: 'VR-Initiator', value: item.initiator });
}`
    ),
    test(`${VOLGENDE}
const pad = pm.collectionVariables.get('opruimenPad');
// Na een 412 kan het item toch al weg zijn: de 412 betekent dat er net iets anders naar de stream schreef, en dat kan
// dezelfde verwijdering zijn (een tweede run tegelijk, of een request dat onderweg herhaald werd). De nieuwe poging
// geeft dan een 400 'niet gekend' (of 'niet geschorst' bij het opheffen van een schorsing): dat telt als verwijderd.
const naEen412 = Number(pm.collectionVariables.get('opruimenPoging') || 0) > 0;
const alWeg = naEen412 && pm.response.code === 400
    && /niet gekend|niet geschorst/i.test((pm.response.json() || {}).detail || '');
if (alWeg) {
    pm.collectionVariables.unset('opruimenPoging');
    console.log('🧹 ' + nummer + ': ' + pad + ' was al weg na een 412');
    pm.test(nummer + ': ' + pad + ' al verwijderd (na 412)', () => {});
    if (JSON.parse(pm.collectionVariables.get('opruimenPaden') || '[]').length) pm.execution.setNextRequest(pm.info.requestName);
    else volgende();
} else if (opnieuw(pm.response.code === 412)) {
    // hetzelfde item opnieuw: terug vooraan in de lijst
    pm.collectionVariables.set('opruimenPaden', JSON.stringify([JSON.parse(pm.collectionVariables.get('opruimenItem'))].concat(JSON.parse(pm.collectionVariables.get('opruimenPaden') || '[]'))));
} else {
    pm.test(nummer + ': verwijder ' + pad + ' geeft 202', () => pm.expect(pm.response.code, pm.response.text()).to.be.oneOf([200, 202]));
    if (JSON.parse(pm.collectionVariables.get('opruimenPaden') || '[]').length) pm.execution.setNextRequest(pm.info.requestName);
    else volgende();
}`),
  ],
  request: { method: 'DELETE', header: [], url: `${BEHEER}/{{opruimenVCode}}/{{opruimenPad}}` },
};

module.exports = {
  name: 'KBO-verenigingen opruimen',
  description:
    'Ruimt op Test (kboModus bestaand) de KBO-verenigingen uit testdata_kboNummers en testdata_kboNummersMetEmail op: ' +
    'alle lidmaatschappen en erkenningen, en de contactgegevens, locaties en bankrekeningnummers die niet uit de KBO komen. ' +
    'Draait wekelijks via .github/workflows/postman-opruimen.yml, nooit tegelijk met een regressierun. ' +
    'Met kboModus random (lokaal) wordt niets aangeraakt.',
  items: [registreer, lees, verwijder],
};
