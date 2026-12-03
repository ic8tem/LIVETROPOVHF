# Voorspellingshandboek

> Automatische vertaling door het Italiaans: bij twijfel is de Italiaanse gids geldig.

Het tabblad Voorspelling berekent zelf de verspreiding van de troposfer: een kaart van de index op het zichtbare gebied en het signaal tussen het station en een correspondent. Deze handleiding beschrijft alle gegevens, hoe het berekend wordt en uit welke bron het komt. De getallen tussen vierkante haakjes verwijzen naar de bronnen onderaan; in het programma hebben elke gegevens van de resultaten een strip (simbolo i) met dezelfde bron en de verwijzing naar de alinea.

## 1. Wat hij doet en wat hij doet

De voorspelling van de verticale temperatuur- en vochtigheidsprofielen van het GFS [1, 2] -model vloeit voort uit de reactiviteit van de luchtlaag per laag en schat in hoeveel het signaal toeneemt in vergelijking met een normale atmosfeer. Op het pad voegt de echte grond (Copernicus GLO-30 [3]), diffractie, troposcatter, kanalen en ontvanger lawaai.

Het is geen maatregel: het is een schatting gemaakt op een weermodel met verre niveaus honderden meters. Het dient om situaties te vergelijken (vandaag beter dan gisteren, 70 cm beter dan 2 m, deze behandeling beter dan dat), niet om een verbinding te garanderen. In paragraaf 14 wordt uitgelegd hoe bewijsmateriaal moet worden verzameld om het te valideren.


> "Prohibitie kan niet worden gegeneraliseerd, maar bestudeerd in relatie tot de lokale morfologie.
> Volker Grassmann, DF5AI, gerapporteerd door Flavio Egano, IK3XTV (Propagatie op 2 meter)

Het is het principe dat de punt-punt berekening leidt: elke route wordt berekend op zijn grond, met zijn horizon, zijn zee en zijn reliëfs; de kaart geeft het algemene beeld, behandelt het antwoord.

## 2. Taalopdrachten

- Band: 144, 222, 432, 1296 of 2320 MHz (222 en 2320 van 1.5.0). Kaart en berekening maken gebruik van de gekozen band. De 222 MHz zijn een band van alleen regio 2 (Amerikanen). Op 2320 MHz is de antennewinst die van een yogi zolang de aangegeven boom (formula DL6WU): voor een parabel zet je de boom die dezelfde winst geeft.
- Nu: de cursor verplaatst de prognose van nu tot 72 uur vooruit, binnen 3 uur.
- Updatevoorspelling (zichtbare zone): download de GFS-profielen op een raster van maximaal 240 punten over de zichtbare kaart. De rasterhoogte (0,5° of meer) hangt af van de vergroting.
- Stop: onderbreek een download of berekening.
- Details om te tonen (rechter paneel van de kaart): drie niveaus, Essentieel, Normaal en Complete, zet een groep van dozen; elke doos kan dan met de hand veranderen. De dozen zijn in drie groepen:
  - Op de kaart: isolinee del Gain, ook 3 De kleuren blijven altijd.
  - Bij de berekening van het signaal: alle lijnen van de berekening, vlak aardprofiel, rekenlogboek en gedetailleerd bestandslogboek.
  - Correcties en levende gegevens: weerscorrecties (Misme, daling), lucht-zee contrast, diepte weer (ICON/AROME, METAR), waarschijnlijkheid van leiding in winst (prova), media met vlekken (corridoi), APRS 2 m sprongen en LoRa, voorbij de berg zonder verliezen (paragrafen 4 bis, 9 bis, 9 quater, 9 kwinquies, 9 sexies en 10 bis).
  - Essentieel houdt alleen isolinees, weer en media correcties met vlekken; Normal voegt isobare, inversie, weerstekens, direct uitzicht, platte aarde, lucht-zee en APRS; Complete zet het aan. Het niveau verandert alleen wat je ziet en welke correcties er worden ingevoerd: de berekeningen blijven hetzelfde.
- Bron van gegevens en historisch geval: van waar de profielen komen en op welke dag je kijkt (paragrafen 3 bis en 3 ter).
- Mijn station en de bijbehorende: locator, antennes, stroom, kabels, lawaai (paragrafen 7 en 12).
- Bereken het signaal en Cover in optiek: de twee berekeningen op de grond (alinea's 8
- Berekeningen log: elke stap met de gebruikte nummers, ook in het Data / forecast-calcoli.log bestand.

## 3. Van GFS-gegevens naar profiel

Voor elk punt van het rooster en elk uur lezen we de druk op de grond, temperatuur en vochtigheid op 2 m, de wind op 10 m, de hoogte van de grenslaag, de CAPE en temperatuur en vochtigheid ten opzichte van 1000, 975, 950, 925, 900, 850, 800, 700, 600 en 500 hPa. Vanaf 1.3.0 kunt u ook de wind lezen tot 850 hPa en de verticale snelheid tot 850 en 700 hPa (punt 9 bis).

De niveaus worden berekend met de ipsometrische formule en de virtuele temperatuur; de niveaus onder de grond zijn schaars. Voor elk niveau:

- N = 77,6/T · (P + 4810·e/T), met T in kelvin, P en in hPa, en door de verzadigingsdruk van ITU-R P.453-14, eq. 9, met de EF-correctiefactor (hercontroleerd op de officiële tekst) [4].
- M = N + 157·h, met h in km: de gewijzigde reactiviteit. Waar M naar boven gaat is een leiding.

## 3 bis. Gegevensbron

Het Data Source menu kiest waar de profielen vandaan komen:

- Automatische (aanbevolen): GFS eerst van NOMADS [14], de NOAA service die het model distribueert: voor elk moment vraagt het programma twee uitsparingen van het gebied in GRIB2-formaat en leest ze van zichzelf; NOMADS heeft geen dagelijkse limiet, slechts één per minuut die het programma respecteert. Met brede roosters (van 0.5° naar boven) gebruik bestanden tot 0.5° of 1e elke 3 uur, veel lichter. De punten die NOMADS niet geeft, of alle als NOMADS niet reageert, vraag Open-Meteo [2]. De twee bronnen geven hetzelfde model en dezelfde run, zodat je in hetzelfde raster kunt mengen.
- GFS van Open-Meteo: alleen Open-Meteo, zoals in 1.2 (op de limiet per minuut wordt verwacht).
- GFS van NOAA NOMADS: alleen NOMADEN. Langzamer om te downloaden (twee bestanden per uur, een halve seconde tussen een verzoek en de andere om de NOAA-limiet niet te overschrijden), maar verbruikt de Open-Meteo-limiet niet.
- ICON-EU (DWD) en ECMWF IFS 0,25°, van Open-Meteo: andere modellen dan de GFS, die van toepassing zijn op het hele net en voor de routes. Ze mengen zich niet met de GFS: vergelijk twee modellen tegelijkertijd is een eenvoudige manier om te zien hoe de prognose onzeker is. ICON-EU heeft alleen betrekking op Europa; ECMWF heeft niet alle GFS-drukniveaus (de ontbrekende niveaus springen) en heeft mogelijk niet de limietlaag.

De gebruikte bron is geschreven in de statusregel en in de eerste regel van de resultaten (Data Source), met hoeveel punten kwamen uit elke dienst en hoeveel uit de cache. De schijfcache wordt gescheiden door model.

## 3 ter. Historische zaken

Het menu Historical Case beschrijft een gedocumenteerde opening met het Open-Meteo [15] archief GFS voorspellingen: de kaart verhuist naar het gebied van de zaak, de band zet zichzelf en de tijdcursor vertrekt vanaf de eerste dag van de zaak. Door op Updatevoorspelling te drukken download je de profielen van die dagen; de signaalberekening werkt zoals voor de huidige prognose. Het dient om het model te vergelijken met wat er echt gebeurd is.

Het eerste geval is dat van 14 De tweede is de opening tussen 29 december 2021 en 2 januari 2022 op het Tyrreense en het westelijke Middellandse Zeegebied op 144 MHz, uit de rapporten van IC8TEM: eerste openingen op 29 (tot 737 km), breder op 31 ( IT9GSF EB5EA 1217 km), grote opening op 1 januari tussen Italië, Sicilië en Spanje. Voor oudere zaken (bijv. september 2000) heeft het Open-Meteo archief geen gegevens. In het archief ontbreekt de hoogte van de limietlaag: daar is de correctie niet van toepassing. [23] FT8 Q65

## 4. De index en kleuren

Voor elke laag tussen twee niveaus vergelijkt het programma de N-val met de drempels van tabel 6.5 van Bean en Dutton [5]: bijvoorbeeld tussen 1000 en 850 hPa is een afname tot 60 N/km normaal, meer dan 100 N/km is super-breking. Een super-refractieve laag is 10 tot 15 dB winst waard; een leiding die de band van 20 tot 25 dB valt, volgens het tekort van M. Sterke wind op de grond, hoge limietlaag en hoge CAPE verminderen de winst, omdat ze de lagen verwijderen of breken [5, § 4.4].

De kleur is de geschatte winst in dB, met een vaste schaal gelijk in alle thema's:

| Winst | Kleur | Betekenis |
| Minder dan 7 dB | Niemand. | bijna normale atmosfeer |
| 7 | blauw | gradiënt over normaal |
| 10 | Groene | super-refractieve laag |
| 13,16 dB | geel | sterke laag, maar zonder kanaal voor band |
| 18,5 dB | oranje | zeer sterke laag of te dunne buis |
| 18,5 | rood | Conduit Trapband |
| van 21 dB | Paars | Sterk en diep kanaal |

Met de display box ook 3 Een gestippeld paneel maakt het door zijn eigen prognose bestreken gebied af en toont de maximale zichtbare winst: als de kaart onder 7 dB blijft zonder kleuren omdat de atmosfeer bijna normaal is, niet omdat de gegevens ontbreken. Tijdens het downloaden van een nieuwe klik op Update voorspelling niet onderbreken; om te stoppen is er Stop.

De kleuren zijn ondoorzichtig tot 82%, dus de achtergrond van het thema verandert ze gewoon. De locator raster en vierkante namen zijn ontworpen over de kleuren. Waar uw voorspelling er niet is maar Hepburn of F5LEN geven 5 of meer schaakkaarten verschijnen met de kleur van die bron.

De kaart beoordeelt elk punt alleen. De berekening van het signaal bepaalt in plaats daarvan dat de laag continu is langs de route (punt 9): een route die heel geel kruist kan minder geven dan de kaart doet denken.

## 4 bis. Gemiddelde prognose voor commercials: corridors (vanaf 1.3.3)

Criteria van de auteur: een link alleen mag nooit een geleider trekken. Een geïsoleerde en korte ontvangst kan zijn de verstrooiing van een transiting vliegtuig (het APRS pakket is zeer kort), een opening van een paar minuten of een fout, en zou geven "drop-geleiding" ze misleiden. Het programma herkent een corridor wanneer, in dezelfde band:

- ten minste 3 paar onafhankelijke stations (geen gedeeld station) werken op routes van ten minste 300 km;
- de routes lopen parallel: azimut binnen ±15°, gemiddelde punten binnen 150 km van de gemeenschappelijke as;
- alle in de laatste 30 minuten, waarbij de bundel zich op afstand van ten minste 10 minuten herhaalt (persistentie);
- voor de ARS telt een sprong alleen als dezelfde sprong wordt herhaald;
- Van 1.3.4 tellen de routes van meer dan 1500 km alleen als de straal afkomstig is van ten minste twee verschillende bronnen (bijvoorbeeld PSKReporter en een cluster): van één bron, tot die afstanden in 2 m, zijn vaker EME, scatter meteoor of verkeerde locators dan tropo.
- vanaf 1.3.4 tellen ze de stations "tot stralen": die in het laatste uur ten minste 5 correspondenten over 1000 km verspreid over een ventilator van ten minste 150° heeft. In 2 m is de trope gericht; een ontvanger die samen Israël, Portugal, Engeland en Italië "vrij" vanaf 2000.3700 km, vaak met positieve signalen, heeft bijna zeker de frequentie slecht geconfigureerd. In het 17 I5MZY OH6HLH OZ1ITS F4LUK OM8ABC SP2JLR

Bronnen: clusterspots (niet die gemarkeerd met AS/ACS), PSKReporter via MQTT, hun QSO's en WSJT-X/JTDX/MSHV decoderingen, en APRS springt in 2 m en LoRa 433/868 MHz.

2 m en LoRa. Het APRS-IS read-only programma (rotate. aprs2.net, filter op Europa) en haalt radiosprongen tussen bekende locatiestations (sorgente → digipeater → Igate), zoals de VHF-kaart van DXView en APRS PropView (RF-YVY, Apache 2.0). Drie banden zijn de moeite waard: 2 m, LoRa 433 MHz (bandcorridors 432) en LoRa 868 MHz (corridoi die 1296 tellen: een geleider die de 868 MHz ook de hoogste frequenties brengt). De band komt uit de LoRa tocall (aprs-deviceid lijst) en uit de frequenties of woorden in het commentaar; een sprong is alleen geldig tussen twee stations van dezelfde band.

Het delicate punt is de actieve repeaters: een signaal ontvangen op 500 km kan worden bereikt met twee of drie digipeater relais. Een sprong telt dus alleen als het tussen twee echte en opeenvolgende zenders zit:

- het pad moet worden getraceerd: elk digipeater dat is doorgestuurd heeft zijn naam gezet, en de sprong wordt gemeten tussen de ene en de volgende; een alias gebruikt zonder nominatieve (WIDE1*, WIDE2*, regionale alias) breekt de keten en dat stretch telt niet;
- verborgen doorgiftes: het programma herinnert aan het pad dat elke bron gewoonlijk vraagt (bijvoorbeeld WIDE2-2). Als een pakket wordt geleverd met een sprong in minder (WIDE2-1) en geen nominatieve verklaart het, een digipeater opnieuw verzonden zonder tracking en het pakket wordt weggegooid; de bronnen nooit eerder gezien niet tellen;
- digipeater in het midden van de weg: als er tussen de twee stations, min of meer op de weg, een digipeater van dezelfde actieve band in de laatste drie uur is, wordt de sprong weggegooid, omdat het had kunnen worden teruggezet (het is vooral voor de digipeater LoRa die terugzenden zonder het pad te veranderen);
- niet-radiopakketten (qAC, qAX, TCPIP), die welke via internet worden geëxploiteerd via radio vanuit een IGate (derde partijen), HF en verschillende frequenties, stations op een hoogte van meer dan 1500 m (palloni, vliegtuigen) en springen over 1500 km.

Effect op de kaart (van 1.3.4). Het trekt alleen het gebied waar het minimum wordt gegarandeerd: een band van ±60 km rond het centrale deel van elke route (van 15% tot 85% van de lengte), niet op de stations aan de uiteinden, waar de leiding er mogelijk niet is. De banden van alle gangen zijn bij elkaar getekend, in een neutrale kleur (de tekst) en semi-transparant: de overlappingen worden niet toegevoegd, en de kleur wordt niet verward met de paarse van de schaal (21 dB en verder). De etiketten (sporen, gemiddelde afstand, minimale winst) worden met elkaar gescand; met de muis passerend op een etiket verschijnen de routes van de gang.

In het gebied, en slechts in de buurt van de huidige tijd (±90 minuten), valt de prognose niet onder een minimum. De redenering is: als de stations echt passeren, de voortplanting is er, wat het weermodel zegt.

Omdat de korte routes weinig waard zijn (van 1.3.4). In 2 m, tussen 300 en 600 km, verbinden twee goede stations (sommige honderd watt, antennes, FT8 of CW) bijna elke dag, zelfs met de normale atmosfeer, voor troposcatter: het signaal verspreid door de kleine onregelmatigheden van de lucht in het gemeenschappelijke volume van de twee bundels. Drie of vier plaatsen op 500 km zeggen dat de band werkt zoals gebruikelijk, niet dat er een opening: GEKO Magazine n. 69 ( IU3QEZ) schattingen voor de troposcatter met 2×10 vloeiende elementen van ongeveer 440 km in SSB QRP, 510 km in SSB met 50 W, 600 km in CW QRP en 640 km in SSB met 500 W (bronnen, elf ronden). Slechts 600 Tot 1.3.3 heeft een corridor van 450

De startwaarde gaat dan samen met de gemiddelde afstand van de routes:

- tot 400 km: 3 dB;
- van 400 tot 700 km: lineair zout van 3 tot 10 dB (500 km → 5,3 dB; 600 km → 7,7 dB);
- van 700 tot 900 km: van 10 tot 16 dB; meer dan 900 km blijft bij 16 dB.

Onder de 7 dB, dat wil zeggen, onder het begin van de schaal, blijft het minimum dat: de gang wordt getekend met het label, wordt gezien dat de band werkt, maar de kleuren van de kaart niet veranderen (met de Toon ook 3 Boven de 7 dB wordt de waarde, half en half, gewogen met het aantal onafhankelijke routes (3 routes → 0,25; 6 of meer → 1) en met de mediane S/N van de relaties (−20 dB → 0,5; 0 dB of meer → 1; niet bekend, zoals op de plekken van de clusters, → 0,75), vanaf 7 dB.

De minimumafstand blijft 300 km: het verhogen tot 500 km zou ook de echte korteafstandsopeningen hebben verwijderd (bijvoorbeeld een leiding op het Tyrreense op 400 km, die wordt herkend aan de weersvoorspelling en zeer sterke signalen meer dan van de afstand alleen). In het I5MZY archief, op 22/11/2026 om 10:53 UTC, met deze regel en het straalfilter waren de langste gangen 615 km (7.7 dB) en 540 km (6.3 dB); met de regels van 1.3.3 bereikte het 2175 km en 16 dB.

Tot 1.3.3 was het minimum geldig op alle rechthoeken van de gang en was alleen afhankelijk van de afstand (van 10 dB tot 300 km tot 16 dB tot 900 km): met veel lange gangen samen (bijvoorbeeld 22/11/2026, twaalf gangen tot 2620 km) tilde bijna heel Europa op tot 16 dB.

De gain curven trekken niet langer Gocce: de kleinere eilanden van 220 km in alle twee richtingen blijven gekleurd, maar zonder gesloten curve, tenzij een gang bevestigt. Het schakelt uit met het "Voorzicht gemedieerd door de vlekken."

## 4 ter. Live sensoren: FM-DX webserver en AIS ontvanger (vanaf 1.4)

Twee andere bronnen van echte waarnemingen, die de gangen van de band van 2 m en het oordeel van betrouwbaarheid (§ 10 septies) betreden. Ze zetten aan en uit in de tab Details tab.

Webserver FM-DX. Veel remote ontvangst liefhebbers in FM (88 Elke server zegt, op de pagina /api, de afgestemde frequentie, het signaal in dBf en, als het decodeerde de RDS, de zender herkend door zijn database. Het programma: [28]

- de lijst elke 30 minuten downloaden en de 60 dichtstbijzijnde online servers binnen 1500 km van QTH houden;
- ondervraagt ze één voor één, verdeeld over 3 minuten, met een maximale tijd van 8 seconden (geen server ontvangt meer dan één verzoek per 3 minuten);
- houdt een ontvangst bij wanneer de zender 150 km of meer is en het signaal minstens 10 dBf is; de positie van de zender is afgeleid van die van de server, de azimut en de afstand.

De FM-band is lager dan 2 m, en de kanalen die hem dragen dragen niet altijd de 144 MHz; maar een FM ontvangst op 300 Op de kaart zijn de recepties paarse lijnen "FM n km"; in de statusbalk de tel, met de lijst in het stripboek.

AIS van je ontvanger. Schepen zenden hun positie uit op 161,975 en 162,025 MHz (ITU-R M.1371 [31]), bijna dezelfde frequentie als 2 m. Een AIS-ontvanger (AIS-catcher, rtl-ais, een speciale ontvanger) die de zinnen NMEA doorstuurt! AIVDM in UDP op poort 10110 transformeert elk schip weg in een geleidingssensor: het programma decodeert positieberichten (types 1, 2, 3, 4, 18, 19 en 21, zelfs op meerdere fragmenten) en vergelijkt de afstand met de normale radiohorizon

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

met de hoogte van de antenne van het schip, berekend vanaf het type (20 m voor de vrachtschepen, 30 m voor de passagiers, 6 m voor visserij en plezier, 10 m voor de anderen) en die van de antenne van de ontvangerset (basis 10 m). Een schip dat meer dan 1,5 keer de horizon en meer dan 50 km is een ontvangst door leiding: het verschijnt op de kaart als een blauwe lijn van de QTH met een gebrul en n km. Het is hetzelfde idee als de CSIRO [10] studie, die 162 MHz AIS recepties gebruikte om de voorspelling van GFS pijpleidingen te verifiëren. Het is uitgeschakeld basis: het dient een goede ontvanger.

AIS van Noorse kuststations. Wie geen ontvanger heeft, kan gebruik maken van de open stroom van de Noorse Kustadministratie (Kystverket [32], NLOD licentie, zonder registratie): de rauwe zinnen van meer dan 50 basisstations langs de kust, alleen ontvangst vanaf de grond (de satelliet is in het gesloten deel van het netwerk). Het programma verwijdert de berichten die door de repeaters worden doorgegeven (herhaal indicator verschillend van nul) en leert de locatie van de basisstations van hun type 4 berichten. Als de zin de identiteit van het ontvangende station draagt, wordt de afstand gemeten van die; anders van het basisstation dat het dichtst bij het schip ligt, wat een veilige ondergrens is: wie het schip heeft ontvangen was ten minste die afstand. Met de antenne van de bases geschat op 300 m (veel zijn op hoogte), een schip over 150 km en meer dan 1,5 keer de horizon is een ontvangst door leiding; het basisschip paren in de gangen zoals de andere bronnen. Dek de Noordzee en de Zee van Noorwegen; voor de Middellandse Zee is er geen open bron met de bekende ontvanger. Het is uitgeschakeld omdat het een continue stroom is van ongeveer 3 kB/s.

## 5. Optionele lijnen en vergelijking met druk en inversie

Gain curves: lijnen op 7, 10, 13, 16, 18,5 en 21 dB, de randen van de schaal, getekend op het veld gladgemaakt met de methode van marcheren pleinen, met het label in dB.

Isobare: druk op zeeniveau elke 4 hPa van dezelfde GFS, tot het uur van voorspelling, met centra H en L.

Thermische inversie: bochten bedekt met hoeveel lucht bij 925 of 850 hPa warmer is dan bij 2 m, bij +1, +3, +5 en +8 °C.

Onder de controle geeft een lijn de winst overeenkomst met de druk en met de omgekeerde op het zichtbare gebied: de correlatiecoëfficiënt van Pearson, van −1 tot +1. De kanalen worden vaak geboren in anticyclones (de lucht die verwarmt en vormt het omgekeerde), dus een positieve overeenkomst met de druk is normaal; maar binnen dezelfde anticycline de winst verandert veel tussen zee, kust en bergen. Het omgekeerde alleen is niet genoeg: buig de golven alleen als boven de lucht is ook droger [5]. De lijn dient om te zien, voor nu, welke van de twee beste verklaart de gekleurde gebieden. Dezelfde vergelijking staat in het register.

## 6. Potentiële pijpleidingen: dubbele berekening

GFS-niveaus variëren van 200 tot 1000 m: een dunne inversie wordt verspreid en het model ziet de leiding niet. Als tussen twee niveaus de N-daling boven de normale waarde (40 N/km) ligt, is de lucht stabiel (thermische gradiënt onder 3 K/km) en is boven droog (specifieke vochtigheidsverhouding onder 0.8), overweegt het programma een potentieel kanaal en berekent het op twee manieren:

- Berekening A: alle geconcentreerde overschrijding van 50 m.
- Berekening B: dezelfde daling verdeeld over de typische dikte van de pijpleidingen van dat gebied, genomen uit de klimaatkaarten van ITU-R P.453 [4] (grond of hoog).

Voor het tekort en voor de maximaal gevangen golflengte wordt de laagste waarde aangehouden: het is een voorzichtige schatting.

ITU-R P.453 gegevens zijn © ITU en kunnen worden gebruikt voor persoonlijke en niet-commerciële doeleinden door vermelding van de bron, maar kunnen niet worden herverdeeld: daarom zijn ze niet in het programmapakket. Om de berekening B aan te zetten, downloadt u gewoon de P.453 kaarten van de ITU in het tabblad: het programma, na het tonen van de gebruiksvoorwaarden, downloadt het archief van de pijpleidingen van de ITU site (verhoogde en oppervlakte kanaal.zip) voor persoonlijk gebruik van de gebruiker, haalt de bestanden in Data/ P453 en zet de berekening aan zonder opnieuw op te starten. Als alternatief downloaden ze van de ITU-R studiegroep 3 digitale productpagina (itu.int, ITU-R studiegroep 3, digitale producten, P.453, oppervlaktegegevens en verhoogde kanaalgegevens) en zetten de zeven S OCCUR-bestanden. TXT, Shick. TXT, STREN. TXT, E OCCUR. TXT, E-basis. TXT, E Trick. TXT en E STREN. TXT in de Data/ P453 map naast het programma, herstart dan. Zonder de bestanden gebruikt het programma alleen de berekening A en schrijft het in het tabblad en in het register. De verhouding tussen het tekort A en de typische intensiteit P.453 is anomalie: hoe vaak de huidige pijpleiding is sterker dan normaal.

## 7. Stations en locators

De verhuurder kan 4, 6, 8 of 10 karakters hebben. Met 8 of 10 karakters is de positie nauwkeurig en het bodemaandeel komt van Copernicus GLO-30: de hoogte van de antenne is voldoende vanaf de grond. Met 4 of 6 tekens is het vierkant te groot: het is beter om het quotum van de antenne op de zee te schrijven; als het programma 0 blijft de schatting met de SRTM bodem in het midden van het vierkant plus de hoogte van de grond en signalen in de resultaten. Voor de overeenkomstige standaard hoogte is de 3 m van de grond; met hoogte op zee 0 wordt de SRTM bodem gebruikt plus hoogte.

## 8. Land, diffractie en troposcatter

Het profiel van de route wordt bemonsterd op Copernicus GLO-30 om de 30 m (meer dan 120 km breed). Het equivalent van de aardstraal is k = 157/(157 + ΔN), met ΔN de daling van N in de eerste km van de GFS-profielen langs de [6, 7] -route.

Reliefs close to stations (vanaf 1.3.2, auteurscriterium). P.452 betaalt de horizonhoek lineair, 0,573 dB per mrad: een reliëf van enkele tientallen meters op een paar honderd meter van de antenne kost tientallen dB, veel meer dan wordt waargenomen. Om deze reden kunnen de reliëfs binnen 20 km van elk station oplopen tot 6 dB: de horizonhoek als gevolg daarvan is beperkt tot die van de meest verre reliëfs plus 10,5 mrad. Het is geldig voor uw post en voor de correspondent. De lijn

Bron van de grond (vanaf 1.3.2). De quota zijn afkomstig van Copernicus DEM GLO-30 [3]: 1 tweede boog, de zee is 0 en de kust is helder. Tot 1.3.1, het programma gebruikt de Terrain Tegels "skadi" van AWS. Vlakbij de kust mengen die pleinen de SSRTM met lage resolutie zeebodemgegevens en spreiden het aandeel van het eiland op zee: rond Capri creëren ze een spookring van 80 Op 21 november 2026 meldde IC8TEM een niet-bestaande horizon in het noordwesten; de puntsgewijze vergelijking met Copernicus bevestigde het (94 m op zee ten noordwesten van Marina Grande tegen 0). Die valse horizon, van +2,6°, kostte ongeveer 26 dB troposcatter aan de kuststations. De skadi ruiten blijven alleen als reserve als Copernicus niet reageert. De Copernicus-frames wegen 15

- Vrije ruimte: Lfs = 92,44 + 20 log f(GHz) + 20 log d(km) [8].
- Diffractie: Bullington methode op het echte profiel plus ITU-R P.452-16 § 4.2 [6] delta-Bullington sferische landcorrectie, met ITU-R P.526 [9] sferisch verlies.
- Eerste Fresnel-zone: straal √(λ·d1·d2/d); vrij indien de bodem ten minste 0,6 van de straal verlaat. Voor elk obstakel ziet u de parameter v en verlies J(ν) van de mesrand [9].
- In het ontwerp van het profiel is de directe straal groen in optisch en rood zicht als het onder de grond of onder de kromming van de aarde gaat; de rode stippen zijn de obstakels die het 1e gebied van Fresnel binnenvallen (travio lijn). Op zee is de "rode punt" op hoogte 0 m geen berg: het is de zee stijgend voor de kromming. Het passeren met de muis op de straal of op een punt verschijnt een strip met uitleg en waarden.
- Wanneer een reliëf bij de antenne de richting sluit (bijvoorbeeld een horizon van tientallen graden), geven diffractie en troposcatter verliezen van honderden dB: boven 300 dB schrijft het programma "> 300 dB" en "richting gesloten door een naburig obstakel," het signaal "< −230 dB" en de S/N ratio "−60 dB." In dat geval is het aan te raden om te kijken naar de aanbevolen plant.
- Troposcatter: ITU-R P.452-16 eq. 45 tot 50% van de [6] -tijd, met hoekafstand van de horizonten en N0 van de profielen.
- Zonder tropo: som van de krachten van diffractie en troposcatter, nooit onder de vrije ruimte.

## 8 bis. Troposcatter: vier modellen en onzekerheid

Naast P.452 berekent het programma de troposcatter met drie andere modellen, evenals het TropoLink [16] programma, en toont het hun verschil als onzekerheid:

- NBS TN101 § 9 [25] (vanaf 1.3.5), mediaan: L = 30 log f − 20 log d + F(θd) − F0 + H0 + Lgp. F(θd) is de dempingsfunctie van bijlage III in zijn analytische vormen (Ns 301) met de correctie voor Ns, H0 de frequentiewinstfunctie van § 9.2: bij 144 MHz, met lage antennes in golflengten, wist de reflectie van de grond het veld in het onderste deel van het gemeenschappelijke volume en het verlieszout van 3 Ns is die van het uur GFS-profielen, de effectieve horizonten en hoogten komen uit het Copernicusprofiel, Lgp = 0,07·e^(0,055(Gt+Gr)))) is het openingskoppelverlies. Het is dezelfde vorm die het ITG gebruikt in zijn interieur, maar met de reactiviteit van vandaag in plaats van die van het klimaat. Het test op platte secties op 144 MHz met antennes op 20 m: binnen 2 TN101 H0

- ITU-R P.617-5 [17], mediaan: L = F + 22 log f + 35 log θ + 17 log d + Lc, met f in MHz, θ in mrad, d in km, F = 0,18· N0 ·e^(−hs/7,35) − 0,23·ΔN en Lc = 0,07·e^(0,055(Gt+Gr)). Meestal worden N0 en ΔN genomen uit de klimaatkaarten van de ITU; hier gebruiken we elk uur de GFS profielen ( N0 ·e^(−hs/7,35) is de reactiviteit naar de grond, ΔN de daling in de eerste km), dus ook de troposcatter volgt de tijd.
- RSGB VHF/UHF-Handboekformule, DL2FZN [18]: L = Lfs + 24,44 + 4.283 In f + 0,06656 d. De helling met de afstand is bijna gelijk aan die van PROPBER (0,067 dB/km).

Gemeenschappelijk volume (vanaf 1.3.1): het is het punt waar de stralen van de twee stations elkaar ontmoeten, elk ten opzichte van zijn horizonhoek, op een aarde met een gelijkwaardige straal ae = k·6371 km. Van de TX stijgt de straal als z = hTX + x·θt + x2/(2·ae); gelijk aan die van de RX krijg je de afstand x = (hRX − hTX + d·θr + d2/(2·ae)) / θ, met θ = d/ae + θt + θr. Met vlakke horizonten en antennes op dezelfde hoogte is de basis de moeite waard d2/(8·ae): ongeveer 1,3 km tot 300 km, 3,7 km tot 500 km, 9,4 km tot 800 km. Hoe hoger het volume, hoe meer de lucht droog en zeldzaam is en hoe minder het verspreidt: om deze reden meer dan 800 In de resultaten zijn het aandeel en de positie van de basis, de reactiviteit, de gradiënt en de vochtigheid van de GFS op die hoogte, en de gelijkwaardige afstand van Bray (QST, november 1961): elke graad van horizon in ongeveer 111 km afstand. Referentie: presentatie "Over de horizon in VHF" door IU3QEZ (GEKO Magazine n. 69).

De Troposcatter lijn, andere modellen toont de twee verliezen en onzekerheid als de helft van het verschil tussen het meest optimistische model en de meest pessimistische. Het zijn slechts vergelijkingen: het verlies zonder tropo blijft dat van P.452.

## 8 uur 's middags troposcatter over reliëfs (van 1.3.4)

IK3XTV, uit Thiene ( JN55, met de Alpen op 10 km), werkt in de zomermiddag Zuid-Duitsland op 400 De observatie wordt bevestigd; de verklaring in het programma is een andere, fysiek meer solide.

's Middags roert de zon de lucht over de reliëfs en stijgt de limietlaag tot 2,3 km. Bovenaan komt de vochtige lucht boven de droge lucht: daar is de turbulentie van de brekingsindex (de grootte die de troposcatter regelt) maximaal. Wanneer die top het gemeenschappelijke volume van de route bereikt, die op 400 Dit verklaart de middagtijd, hoge druk (stille cilindrische, sterke verwarming) en snelle evanescence, typisch voor diffusie en niet van de kanalen. De convectiecellen fungeren niet als lenzen: ze produceren turbulentie, en het is turbulentie aan de bovenkant van de heruitgegeven laag die het signaal verspreidt.

Gevolgen voor het lezen van prognoses:

- Op aarde is de eerste middag de slechtste tijd voor de lage kanalen en lagen, maar niet voor de troposcatter achter de bergen; de twee dingen worden afzonderlijk gelezen;
- het programma heeft al de twee gegevens die dienen, de hoogte van de limietlaag verstrekt door het model en het aandeel van het gemeenschappelijke volume van de route (registreer "Common Volume" in de resultaten): wanneer ze dicht zijn, kan een bergroute van de middag beter gaan dan de berekening in de normale atmosfeer;
- van 1.3.4 de punt-punt berekening houdt rekening met: als het gemeenschappelijke volume op de aarde is, langs de route zijn er reliëfs van ten minste 800 m, de zon is meer dan 15° en de limietlaag meer dan 800 m, en de bovenkant van de laag hervormen (model bodemsnelheid + limietlaag hoogte) is binnen 500 m van de basis van het gemeenschappelijke volume, de troposcatter wint 3 dB; tussen 500 en 1000 m de lineaire winst daalt tot nul. De lijn "Troposcatter namiddag." Met sneeuw langs de route (minstens 10 cm op de grond volgens het model, sneeuwdiepte variabele van Open-Meteo of SNOD van de GFS van NOMADS) is de versterking niet van toepassing: op de sneeuw blijft de bodem koud en groeit de nieuwe laag niet. De waarde van 3 dB is tijdelijk en moet worden gekalibreerd met echte verbindingen; het wordt uitgeschakeld met weercorrecties.

Bronnen: waarnemingen door F. Egano IK3XTV (Radio Rivista e www.qsl.net/ik3xtv,

## 9. De grondlaag langs de route

Het is het hart van signaalberekening. Langs de route worden GFS profielen elke ongeveer 25 km genomen. Voor elke druklaag, het langste stuk waarin dezelfde laag aanwezig is op opeenvolgende punten; tel als kanaal alleen dikke lagen ten minste 40 m [10]. Zij meten:

- continuïteit: van welke km tot welke km en de fractie van de route;
- boven en onderkant, en helling in m/km;
- grond in de laag: de km waar de bergen boven de basis uitstijgen;
- bedekte grond: op zee is de leiding vrijwel altijd, beslist over het stuk land [10]. Als de grond meer dan 10% van de route bedraagt, is de gebruikte fractie het minimum tussen continuïteit en landbedekking.

De trope gain is de winst van de laag voor de gebruikte fractie. Als meer dan de helft van de profielen sub-refractive zijn, is de winst negatief.

## 9 bis. Weercorrecties: stabiliteit, daling, staking

Vanaf 1.3.0 geeft het profiel ook drie meteorologische informatie, die te zien is in het register (regave

- Stabiliteit van Misme [5, hoofdstuk 6]. Misme bindt het veld buiten de horizon aan een samengestelde parameter: M = a·(ge − 40 + b·ΔW), met a = 0,5 dB per N/km, de equivalente gradiënt en de thermische stabiliteit ΔW, het werk om de lucht van 1 km te verhogen. Het programma berekent ΔW = g·∫(θ − θ0)/θ0 dz tussen bodem en 1 km boven, met θ potentiële temperatuur; de standaard atmosfeer is ongeveer 56 J/kg. De term toegevoegd aan de gain is 0,07 dB voor J/kg verder dan de standaard, beperkt tussen −4 en +6 dB, en telt alleen wanneer geen leiding valt de band (de gradiënt is al in de Bean en Dutton index). De kalibratie is tijdelijk: deze moet worden gecontroleerd met de ratio's (punt 14).
- Subsidence en uphill air [19]. Moler en Holden vonden op routes van 125 ha/l km naar de zee op 1365 en 9380 MHz het hoogste signaal van gemiddeld ongeveer 2,5 dB met lucht naar beneden dat met lucht stijgt, en in een geval een versterking van ongeveer 20 dB gedurende 3 uur aan het begin van de daling, gevolgd door een daling van 22 dB wanneer de lucht terugkeerde om te convergen. De GFS geeft de verticale snelheid aan 850 en 700 hPa. Als op beide niveaus de lucht daalt meer dan 1 cm/s en er een omgekeerde of een scherpe daling in de potentiële brekingsindex K (N gemeld adiabatisch aan 1000 hPa, die de droge en warme lucht van de bovenste [5] benadrukt), 1,5 dB wordt toegevoegd; als de lucht stijgt met meer dan 5 cm/s, ze opstijgen 2.
- Scirocco [20]. Hete en droge lucht uit de Sahara boven frisse zeelucht geeft zeer sterke inversies van de oostelijke Middellandse Zee naar Gibraltar. Het S bord verschijnt waar bij 850 hPa de wind van 100.200° met ten minste 7 m/s en de temperatuur is ten minste 16 °C, op de Middellandse Zee. Het is slechts een indicatie: de winst bepaalt de lagen van het profiel.

Zonder een leiding die de band vangt is de totale winst niet hoger dan 16 dB, het einde van het geel: de correcties maken de sterke lagen duidelijker maar geven ze niet door via kanalen (rood en paars blijven aan de kanalen).

- Persistentie (vanaf 1.3.1). De grootste openingen komen na goede hogedrukdagen (VHF/UHF DX Book; Biancomano en Leyshon 1998, regel van 12 uur; de rapporten van 29/12/2021 Voor elke cel telt het programma de uren van de vorige 24 met een winst van ten minste 13 dB en telt het op tot 2 dB in verhouding, alleen wanneer de winst al ten minste 10 dB is. De signaalberekening maakt gebruik van het gemiddelde langs de route.

Hoe lees je de borden op de kaart (Wijzig Weertekens; vanaf 1.3.2 is het symbool groot dubbel en passerend met de muis over een teken verschijnt een strip met de uitleg en waarden van de cel):

| Teken | Kleur | Wat betekent dat? | Effect op de trope |
|---|---|---|---|
|  ↓  | Groene | Verzakking: luchtdruppels (anticycline), verwarmt voor compressie en droog, versterkt de achterkant en houdt het stevig | gunstig, +1,5 dB |
|  ↑  | rood | opwaartse lucht (front, lage druk, convectie): mengt lage lagen en breekt inversies en kanalen | ongunstige, −2 dB |
|  S  | oranje | Stroop: warme en droge lucht uit Sahara boven frisse zeelucht | gunstige aanwijzing, geen correctie: bepaal de lagen |

Een gebied vol groen ↓ onder een anticycline is het klassieke teken van een harde opening; rode ↑ pijlen langs de route zeggen dat de lagen breken, hoewel de kleur van de cel is nog steeds goed.

De doos Weercorrecties schakelt deze correcties uit om het model van 1.2. te zien.

Validatie (punt 14): bij de 593 aansluitingen op 144 MHz tussen 29 december 2021 en 2 januari 2022, vergeleken met dezelfde routes en twee weken later, bedraagt de scheidingsindex (0,5 = geen, 1 = perfect) 0,79 zonder correcties en 0,91 met correcties (vóór het dak op 16 dB). Dezelfde vergelijking toont de belangrijkste limiet: de leiding op de zee op lage hoogte, die in die dagen de signalen tussen Campanië en Liguria bracht, is niet zichtbaar op het niveau van de GFS.

## 9 ter. Nieuws 1.3.2: twee schattingen, plafond, hoge druk, zee, stations, richels

Een voorzichtige en agressieve schatting. De winst van de gradiënt stijgt van 0 dB tot de grens van normaal tot 10 dB tot de drempel van superbreking. In de 1000 De punt-punt berekening toont de twee verliezen geflankeerd; met een leiding die de band valt samenvallen. De kaart is voorzichtig.

Zolder van 2500 m. Wegen en kanalen worden slechts tot 2500 m boven de grond gezocht: hoe hoger de antennes van amateurradio's ze niet exploiteren. Met 1500 m verloor de validatie een scheidingspunt en 4% van de verbindingen boven 16 dB, want in de winter liggen de omkeringen vaak tussen 1500 en 2500 m.

Hoge druk verlengd. +1 dB waarbij ten minste 7 van de 9 cellen rond de zee een verminderde druk van 1020 hPa of meer hebben en de wind zwak is in de lage lagen (10 m onder 5 m/s, 850 hPa onder 8 m/s), behalve voor stijgende bewegingen.

Zeegewicht. In de punt-punt berekening wordt de winst van de lagen vermenigvuldigd met 0,8 + 0,4·μ1, waarbij μ1 de factor is van ITU-R P.452 (eq. 51) op het langere ononderbroken stuk land: 1 op de open zee, klein met lange stukken land.

Stations en uitgevoerd. Wanneer een geleider die de band slechts een deel van het traject bedekt, wordt het aandeel van elke antenne vergeleken met de basis en de bovenkant van de leiding aan het begin en einde van het afgedekte gedeelte; de winst wordt vermenigvuldigd met 0,5 + 0,5·(−ΔhTX/300)·e^(−ΔhRX/300)), met Δh de afstand in meters buiten het kanaal. Met de leiding op bijna alle route is de koppeling van § 10.

Lagen en richels. Als de bovenkant van de grenslaag van de GFS (bodemsnelheid van het model van de grootste grenslaaghoogte) de hellingen van de route overschrijdt (maximaal lokaal meer dan 300 m, indien het hoogste meer dan 500 m bedraagt), gaat de laag over de bergen zonder te breken: +1,5 dB voor de fractie van bedekte ribbels. Het is de observatie van IT9GSF op de openingen van Sicilië naar Duitsland met gunstige Tyrreense.

Niveaus dicht bij de grond op zee. Met de NOMADS bron downloadt het programma ook de oppervlaktetemperatuur (op zee is de SST), temperatuur en vochtigheid op 80 m en in de laag 30 Op zeepunten (modelsnelheid onder 5 m) worden deze niveaus toegevoegd aan het profiel, onder het eerste drukniveau, om het kanaal te zien op 100 Op de aarde worden geen lagen gebruikt: de nacht- en daglagen zijn nog niet geldig. Open-Meteo geeft alleen de oppervlaktetemperatuur.

Verdampingspijpleiding. Van SST, van temperatuur en vochtigheid tot 2 m wordt de δ hoogte van de verdampingsleiding geschat met het neutrale logaritmeprofiel (zoals in het model van Paulus en Jeske, zonder de correctie van stabiliteit): de lucht aan het haar van het water is verzadigd tot de SST (98% voor het zout), dus

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

beperkt tussen 0 en 40 m. Om 144 MHz te vangen zou het ongeveer 180 m (Kerr) duren, dan op 144 MHz versterkt het verdampingskanaal weinig; vanaf 432 MHz omhoog, met lage antennes op zee, veel (punt 11 bis). Voer de parabolische vergelijking en in de lijn Correcties 1.3.2.

Tijd van de dag (bezoek). Het programma berekent de hoogte van de zon op elk punt. Van dag tot dag op aarde, met de zon boven 15° en limietlaag over 800 m of wind over 5 m/s, waarschuwt dat de grondkanalen opnieuw worden gevormd; 's nachts, met zon onder −3°, wind onder 3 m/s en een limietlaag onder 300 m, waarschuwt dat met serene lucht worden uitgevoerd door bestraling, die vallen na zonsopgang. Niet op zee. Voorlopig zijn ze gespot, geen nummers: Decembervalidatie heeft niet genoeg zomerdagen om ze te kalibreren. Dit zijn twee punten die de auteur belangrijk acht, uit dagelijkse observatie.

Normaal profiel CRPL (alternatief). In plaats van 40 N/km werd de normale daling vastgesteld na de exponentiële referentieatmosfeer CRPL: N(h) = Ns·e^(−c·h), met −ΔN in de eerste km = 7.32·e^(0,005577·Ns) (Bean en Thayer 1959). Met natte lucht (Ns hoog) is het normaal steiler en dient een sterkere helling om winst te geven; op hoogte is het zoeter. Het blijkt slecht te zijn tot de validatie zegt dat het helpt.

## 9 quater. Contrast lucht-zee en lage zee: de Adriatische Zee (vanaf 1.3.3)

Radiogolven voelen de zeebodem niet: ze voelen het contrast tussen de lucht en het wateroppervlak. De diepte telt omdat het bepaalt hoe snel de temperatuur van de zee die van de lucht volgt.

De Adriatische Zee is een lage zee. De gemiddelde diepte is ongeveer 250 m, maar het noordelijke bekken is zelden meer dan 100 m en de Golf van Triëst blijft onder 25 m; alleen naar het zuiden daalt meer dan 1200 m. Een laag water zo dun warmt op en koelt in een paar dagen, het Tyrreense in weken. Er zijn drie typische situaties:

1. Voorjaar en vroege zomer, gunstig. De zee is nog steeds koud, zelfs voor het zoet water van de Alpine en Po rivieren; het komt warme en droge lucht uit de vlakte of de Balkan. Hete lucht boven koud water vormt een omkering op zee (advectieleiding): het is de klassieke conditie van de openingen tussen Italië, Slovenië en Kroatië.
2. Herfst en winter met bora, ongunstig. Koude lucht boven een warmere zee: de lage laag wordt onstabiel, mengt en de leiding breekt.
3. Na een bora, kans. Gewoon omdat de zee laag is, koelt een bora het af in een paar dagen. Als u een anticycline met hete lucht intreedt, is het lucht-zee contrast sterk en de leiding robuuster dan normaal.

De Adriatische Zee is ook een gesloten kanaal tussen Apennijnen en Dynastie, minder dan 200 km breed: de zeelaag blijft beperkt, en de routes langs de as (Apulia

Wat het programma berekent. Op de zeepunten, met de weerscorrecties en de box Contrasto aria-merrie

| Voorwaarde | Correctie |
| --- | --- |
| potentiële temperatuur bij 925 hPa (of 950) over de SST van 4 K |  |
| voorbij de SST van 7 K | +2 dB |
| met luchtvochtigheid bij 925 hPa (meer dan 80%) | −0,5 dB op deze bonussen |
| gekoelde zee van 1,5 °C of meer in 72 uur daarvoor, met een gunstig contrast |  |
| warmere luchtzee bij 2 m van 2 °C (mixing) | −1,5 dB |
| warmere zee van 4 °C | −3 dB |

De totale correctie blijft tussen −3 en +3 dB en zonder leiding blijft de winst onder het gele dak. De drempels zijn tijdelijk: in de standaardatmosfeer is de potentiële temperatuur tot 925 hPa hoger dan die van de zee van ongeveer 20.000 K, dan geeft 4 K al een omgekeerde.

De herinnering aan SST. Modellen houden de zeetemperatuur bijna stabiel tijdens de voorspelling. De recente daling is afgeleid van de analyse van de drie dagen ervoor (Open-Meteo, alleen oppervlaktetemperatuur, alleen zeecellen): maximaal 72 uur vóór minus de huidige waarde. Als de service niet reageert, is de geheugenbonus niet van toepassing.

Limieten. De SST van de modellen onder de kust en in de bovenste Adriatische Zee is grof; de koude pen van de Po, bijvoorbeeld, is slecht opgelost. Batimetrie komt niet in de berekening: de bronnen geven altijd de SST, die al het effect van de zeebodem weergeeft. Het lucht-zee contrast overlapt gedeeltelijk aan het einde van Misme stabiliteit (§ 9 bis); daarom zijn de bonussen klein. De drempels zullen worden ge tarate met de corridors van commercials en de QSO door de Adriatische Zee.

## Negen quinquies. Nauwkeurig weer: koude lucht op de grond, warme zee en haak aan de hoogtelagen (vanaf 1.6.0)

De GFS heeft cellen van ongeveer 25 km en weinig niveaus in de buurt van de grond: het ziet niet de koude lucht die wordt gevormd in een rustige nacht en rust rond het station, noch het ware verschil tussen lucht en zee langs de kust. Met de "In-depth Method (ICON/AROME, METAR) " box vraagt de berekening van de route om iets meer.

Data. In de twee uitersten en in 2 Het neemt de temperatuur tot 2, 80, 120 en 180 m, dauw, wind tot 10 m, oppervlaktetemperatuur (op zee is SST) en druk. De dichtstbijzijnde luchthaven is METAR (aviationweather.gov, NOAA), als het binnen 40 km en met minder dan 200 m hoogteverschil: temperatuur en dauw waargenomen, op het aandeel van het station (−6,5 K/km en −2 K/km), vervangen door het model op 2 m. De gegevens worden 30 minuten bewaard; in historische gevallen vragen ze niet.

Koude lucht op de grond in het uiterste. Met de specifieke vochtigheid van de 2 m constante gehouden (prutent hypothese), berekent het programma de brekingsgradiënt tussen 2 m en het hoogste beschikbare niveau (180, 120 of 80 m) en, als M daalt, het tekort en de maximale ingesloten golflengte (Kerr).

| Extreme conditie (antenne in de laag) | Correctie |
| --- | --- |
| inversie (hete lucht ten minste 1 K) met grondkanaal dat de band vangt | +3 |
| inversie met superbreking (dN/dh ≤ −79 N/km) |  |
| antenne over de achterkant, of geen omgekeerde |  0  |

Het totaal van de twee extremen is hoogstens +4 dB. Bij 144 MHz valt een omkering van 100 Voorlopige waarden, te gekalibreerd met vlekken.

Het heetste zee in de lucht. In de winter, aan een kust als de Tyrreense kust, is de zee vaak warmer dan de lucht (10 De koude lucht boven het warme water verwarmt vanaf de bodem, wordt onstabiel en mengt zich: op het zeekanaal verdwijnen de kanalen naar de grond en die van verdamping. Er blijft een laag op hoogte (bv. een omkering van de daling bij 950 Daarom geldt vanaf 1.6.0, de lucht-zeestraf van § 9 quater (−1,5 en −3 dB) alleen voor de lagen dicht bij de grond; voor een laag met de basis meer dan 150 m van de grond wordt niets verwijderd, zowel op de kaart als bij de berekening van de route. Bij de berekening van de route komt het lucht- en zeeafval van de fijne modellen, en het resultaat zegt het duidelijk: "de warmere zee van de lucht van 6 °C: op het zeekanaal wordt de lucht geroerd, geen leidt naar de grond of verdamping; het telt alleen de laag op hoogte."

Ik hecht me aan een laag op hoogte (kritische hoek). Een verhoogde laag brengt alleen het signaal naar binnen. Een horizontale partijradius van een antenne bereikt Δ meter hoger met een hoek van ongeveer √(2Δ/ae), met ae 8500 km; het kanaal houdt het vast als de hoek niet groter is dan de kritische hoek √(2·deficit·10−6). De maximale onthechting tussen antenne en laag:

Δmax = ae · tekort · 10−6 ≈ 8,5 m voor elke M-tekorteenheid

Met een tekort van 20 M komt het signaal binnen als de antenne zich binnen ongeveer 170 m van de basis van de laag bevindt. De berekening maakt gebruik van Δmax in twee punten: in de leiding op de gehele sectie (§ 10) telt de koppeling alleen de onthechting boven Δmax (3 dB + 1 dB elke 10 m meer); in de partiële leiding bedraagt de factor op de stations 0,3 + 0,7·√(fT·fR), met f = e^(((distacco − Δmax)/200 m). Als geen van de twee antennes op de laag komt, geeft het resultaat het aan: zwakke koppeling, onwaarschijnlijke opening tenzij de laag naar de kust of met een antenne op hoogte daalt (zie "bergweg," § 10 bis).

De "lokale methode" lijn van het resultaat toont de gebruikte modellen, de METAR, de omkering naar de twee uitersten, de teruggooi lucht-zee en de haak. De doos kan worden uitgeschakeld om terug te keren naar de berekening van 1.5.

## 9 sexies. Waarschijnlijkheid van radiooverstroming (vanaf 1.7.0)

De GFS heeft weinig niveaus dicht bij de grond (2 m, dan 1000, 975, 950, 925 hPa): een 30 Vergeleken met een jaar radiogolf met het archief GFS, is gebleken dat de GFS brekingsgradiënt tussen de grond en 100 m alleen al de pijpleidingen net beter herkent dan het geval (AUC 0,58). Veel beter maken ze andere maten die de GFS goed geeft.

Opleidingsgegevens. 13 297 radiogolven (00 en 12 UTC) van 22 stations van de Middellandse Zee (IGRA v2 archief van NOAA, december 2021 Voor elke enquête wordt een leiding gezocht in de eerste 500 m (dN/dh ≤ −157 N/km tussen twee niveaus): er is in 34% van de gevallen, op de grond (basis onder 50 m) in 23%, verhoogd in 11%. De GFS van hetzelfde punt en van dezelfde tijd komt van Open-Meteo, met dezelfde variabelen die het programma downloadt.

Variabele. Het model ziet er als volgt uit: de hellingen van N in 0 De meest nuttige zijn de vochtigheidssprong, de temperatuur op 2 m, de warmere of koudere lucht van het oppervlak en het omgekeerde.

Model. Een set van 200 ondiepe beslissing bomen (gradient stimuleren) voor elk van de drie gevallen: uitgevoerd, op de grond, verhoogd. Bomen worden in het programma geschreven als tabellen (geen externe bibliotheek, het werkt ook op Windows 7). Controle van de helft van de maanden die nog niet zijn getraind:

| Methode | AUC | CSI Beste |
| --- | --- | --- |
| alleen GFS 0 |  0,58  |  0,34  |
| radiogolf model, uitgevoerd |  0,78  |  0,45  |
| model, alleen grondkanalen |  0,73  |  —  |
| model, alleen verhoogde kanalen |  0,83  |  —  |

Het verlaten van een heel station op een moment (het geval van een plaats zonder radiosons) de AUC blijft tussen 0,68 en 0,89 bijna overal: eilanden en kusten 0,68 Het werkt niet in het binnenland van Anatolië (Smirne, Isparta, 0.5): buiten het mediterrane kustklimaat moet de waarde met voorzichtigheid worden genomen. Een model getraind op ERA5 in plaats van radiopieken was erger (AUC 0,67) en wordt niet gebruikt.

Gebruik bij berekening. De waarschijnlijkheid wordt berekend op elk punt van het raster en langs de route. De "Conduit waarschijnlijkheid" lijn van het resultaat toont het gemiddelde langs de route, op de grond en boven, en de klimatologische frequentie (34%).

Met de waarschijnlijkheid van conduit in gain (proberen)

| Waarschijnlijkheid | Correctie |
| --- | --- |
| boven 34% | van 0 tot +4 dB (100% → +4 dB) |
| minder dan 34% | van 0 tot −2 dB (0% → −2 dB) |

Zonder leiding opgelost blijft de winst echter onder het dak van geel (16 dB).

Omdat de doos is uitgeschakeld. Op de decoderingen FT8 van april 2022 (§ 14) worden de openingsdagen noch de waarschijnlijkheid, noch de correctie gescheiden van die van vergelijking. De gemiddelde waarschijnlijkheid langs de ontvangen routes was lager bij openingsdagen dan twee weken later: AUC 0,38 voor elk kanaal, 0,36 voor het bovenstaande. Toegevoegd aan de winst, wordt de scheiding verlaagd van 0,53 naar 0,50 Het model herkent de kanalen gemeten door radiosons, bijna altijd laag en vaak boven de grond, niet openingen op 144 MHz op honderden kilometers zee. Eind december 2021 moet de zaak nog worden getest. Tot dan zijn de gegevens slechts een informatie.

De studie en het script dat bomen genereert zijn in tools/netwerken (studie. py).

## 10. Geleverd op de hele route

Als de laag de band op ten minste 80% van de gebruikte fractie valt en de stations niet in zicht zijn, wordt ook het verlies in de leiding berekend: vrije ruimte, plus koppeling van de antennes (3 dB als ze zich in de leiding bevinden, meer indien ze boven of beneden), plus restdemping γd = 5·10−5·ae·f^(1/3) dB/mrad van IQTU-R P452. Als het minder is dan verlies zonder trope wordt het verwachte verlies. [6]

Een band blijft alleen in de geleider zitten als de golflengte niet groter is dan λmax = 2√2·(2/3)·√(ΔM·10−6)·d (Kerr, eq. 17 [11]). Hiervoor kan dezelfde laag de 23 cm en 70 cm maar niet de 2 m vangen. Echter, de limiet is niet netto: Kerr waarschuwt dat zelfs golven meerdere malen langer lijden veel van de leiding, en Hepburn en het VHF/UHF DX Boek spreken van "gesphereerde" randen en "verloren" kanalen. Vanaf 1.3.1 maakt het programma gebruik van een zachte leiding: als λmax tussen λmax en 3·λmax ligt, gaat de toename geleidelijk over van 15 dB (λ = 3·λmax) naar de volledige leidingwinst (λ = λmax), met de s = (λmax/λ − 1/3)/(2/3). In dat geval zijn de kanaalkleuren toegestaan. De log en de Meteo lijn langs de route geven de punten met zachte kanaal.

## 10 bis. Via Monte

Wanneer de correspondent achter de horizon wordt gesloten, zoekt het programma de beste richting om de antennes te wijzen: de verlichte helling verspreidt het signaal als radardoel. Het loopt de horizon om de 5e (behalve ±15° rond de correspondent) en neemt in elke richting het verlichte horizonpunt, meer dan 100 m en tussen 1 en 60 km. Een snelle schatting (vrije ruimte, bitactische conversie en 10 dB voor elk niveau van de horizon van de diffuser naar de correspondent) kiest de 4 meest veelbelovende, ten minste 15° van elkaar; voor elk:

- behandelen 1, station → reliëf, in de vrije ruimte;
- behandelt 2, relief → correspondent, berekend als de relief overgedragen van 10 m boven de top, met dezelfde voorspelling (zonder paraboolvergelijking);
- conversie met bistatische radarvergelijking, met σ = σ0·A, σ0 = −15 dB (berg in VHF/UHF) en A het gebied verlicht door de R1 -straal (tot 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

De lijn "Recommended Point" geeft de azimut van de beste route aan, indien deze minder kost dan de directe route. Bij 144 MHz, met een reliëf op 20 km en een 15° yagi, kost de bergweg ongeveer 45 dB meer dan de 2 route alleen: het gebeurt alleen wanneer de directe wordt gesloten door naburige obstakels. De schatting is bruto (±10 dB), vooral voor σ0.


Zonder verlies aan de berg (optie, van 1.3.2). Met de "Via monte zonder verlies tot aan de berg" wordt de val tussen het station en het diffractiepunt als nul beschouwd: het is als het dragen van het station op de top (antenne op 10 m boven het punt, dezelfde kracht, antenne en kabel). De horizonronde kiest dan het punt met de meest vrije horizon naar de correspondent (in pariteit, het hoogste) en het resultaat toont de route van het punt naar de correspondent, met signaal en S/N, naast het totaal met de diffusie. Het is een optimistische limiet: het zegt als de richting opent wanneer de berg het signaal goed verhoogt, of waar te gaan in laptop. Elk punt wordt gegeven met de tien tekens.

## 10 ter. Toegang tot een verre leiding

Als de leiding die de band vangt ver begint, voorbij de horizon van het station, moet het signaal aankomen. Het programma brengt het signaal naar het startpunt, in het midden van de leiding, voor diffractie: langs het Copernicus profiel GLO-30 zoekt de rand met de hoogste Fresnel parameter (ITU-R P.526), met de zwelling van het gelijkwaardige land,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

meer de demping als gevolg van de kromming van de bovenkant (afgerond obstakel, P.526-16 § 4.2), waarbij de R-straal wordt geschat vanaf de grond van Copernicus GLO-30 tot ±1 km van de rand;

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(voor m·n > 4 is het formulier 34b van de aanbeveling). Barsis (NBS, 1963) gemeten op drie lange routes over een berg (Colorado, Alaska, Europa) gemiddelde verliezen 10 Het resultaat vergelijkt met diffractie op gladde sferische grond; het is het ergste. Vervolgens reist het signaal in de leiding: vrije ruimte op de gehele route, resterende demping van P.452 op de sectie in de leiding en koppeling van de overeenkomstige (3 dB binnen, 1 dB om de 10 m buiten). Als dit verlies lager is dan het verwachte verlies, wordt het het mechanisme ("gedrag (input door diffractie)"). Het is de premisse van de auteur over de Italiaanse geografie: met een obstakel in de buurt van de lijn, v is negatief en de ingang kost weinig; met een dorsale front kost 15

## 10 quater. ITG (Longley-Rice) en output van kanaal

Vanaf 1.3.2 bevat het programma het Irregular Terrain Model 1.2.2 van NTIA/ITS (Longley and Rice, ESSA ERL 79-ITS 67, 1968; Hufford, Longley and Kissick, NTIA 82-100, 1982), vertaald in C# door de officiële code van de Amerikaanse overheid, die vrij is van rechten. De vertaling geeft dezelfde nummers als het origineel: automatische compilatie vergelijkt het telkens met de NTIA C++ code op vijf testcases (onder 0,01 dB).

Het ITG berekent het verlies in de normale atmosfeer op het echte profiel Copernicus GLO-30: gezien met de reflectie van de grond, diffractie (spigol en bolland gewogen op de ruwheid van de bodem Δh, dat is het verschil tussen de 10e en 90° De reactiviteit van de bodem wordt teruggebracht tot het gemiddelde gedeelte van de route, $N_s = N_0\,e^{-h/9460}$, en geeft de kromming van het equivalente land,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

Het programma maakt gebruik van het radioklimaat van de gekozen route zoals in § 10 sexies (tot 1.3.4 altijd de gematigde zee, met N0 320 op het land en 350 op zee), met N0 van de gemiddelde reactiviteit van de plaats (bodem εr 15, σ 0,005 S/m; zee εr 81, σ 5 S/m), horizontale polarisatie en variabiliteit in de tijd zonder die plaats (het profiel is bekend). Hieruit blijkt dat het verlies in 50% van de tijd en het verlies in 10% en 1% van de beste tijd is overschreden. Het ITG modelleert de kanalen niet: de variabiliteit in de tijd is statistisch, per klimaat. Het dient als een tweede berekening van de basislijn naast P.452; het verschil tussen beide geeft een idee van onzekerheid.

Het tweede gebruik is het laatste stuk na een leiding die eindigt voor de overeenkomstige. Bij het uitgangspunt wordt een virtuele antenne halverwege de leiding geplaatst en het ITG berekent het traject naar de overeenkomstige antenne, als overmaat over de vrije ruimte bij 50% van de tijd. Totaal verlies is

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

waarbij een TX de koppeling is van de antenne (3 dB binnen, 1 dB buiten, 1 dB om de 10 m) als de leiding dichtbij begint, anders de ingangsdiffractie van § 10 ter. Het is de limiet die de auteur zichzelf heeft gegeven: de continuïteit van de laag plus, hooguit, de resterende demping. Als het lager is dan het verwachte verlies wordt het het mechanisme ("conduct (exit and final stretch ITG)").

## 10 quinquies. Verdieping: eilanden, zee-engte en aardse zee-ontsluiting

Een voorbeeld van de Golf van Napels (Anacapri, JN70CN) naar de westelijke Middellandse Zee toont waar de routes over de eilanden:

| Bestemming | Azimut | Waar het de eilanden oversteekt | Obstakel |
| --- | --- | --- | --- |
| Barcelona |  279°  | ten noorden van Sardinië (Gallura) tot 41,05° NB, tussen 420 en 490 km | ongeveer 30 km ten zuiden van de Bocche di Bonifacio; de Limbara (1359 m) ongeveer 20 km van de lijn |
| Bocche di Bonifacio |  282°  | de smalle tot 41,3° NB | ongeveer 11 km |
| Marseille |  296°  | Centraal Corsica bij 42,2° NB | bergen tot 2700 m: er stopt een leiding onder 2 km |
| Valencia, Balearen |  260–265°  | Centraal Sardinië | interne reliëfs |

Voor Barcelona is het genoeg om te wijzen naar 282° in plaats van 279/° omdat de as uit de monden gaat: 3e, binnen de straal van een normale yagi.

Zijn de monden lastig? Voor de lage kanalen, onder een paar honderd meter, ja: de eilanden zijn ommuurd, en boven de aarde, overdag, de verwarming breekt de inversie. De straat zelf is breed genoeg: ongeveer 11 km, tegen een eerste zone van Fresnel minder dan een kilometer tot de helft van een 1000 km route in 144 MHz. Het probleem is het weer. De Monden zijn een trechter voor de wind: mager en mistral versnellen en de lage laag verwijderen. Vaak is de passage open als geometrie maar verstoord als atmosfeer. Met een stabiele anticycline en weinig wind kan in plaats daarvan de goede doorgang zijn.

Aardzeeverschillen. Ze tellen. Een leiding gevormd aan de Tyrreense kust wordt onderbroken: het signaal komt uit de leiding (het gedeelte na de uitgang, § 10 quater) en moet terugkeren naar een andere leiding op de zee van de Balearen, betalen opnieuw de koppeling. De leidingen op hoogte, boven 1500 m, passeren over de Gallura zonder het te beseffen; voor centraal Corsica is niet van toepassing.

In de praktijk: als de route een bergachtig eiland oversteekt, probeer dan wat correctie in de richting van het stuk vrije zee, maar reken niet op de passage met sterke wind in de smalle.

## Tien sexies. TN101 radioklimaat en tijdvariabiliteit (vanaf 1.3.5)

De TN101 § 10 [25] beschrijft hoe het verlies van een route voorbij de horizon varieert over de lange periode rond de mediaan, met verschillende curves per klimaat: de functie Y(q) zegt hoeveel dB het verlies daalt in de q% van de beste tijd. Het ITG bevat deze rondingen voor zeven klimaten. Het klimaat telt veel: op zee in het gematigde mariene klimaat, op 144 MHz, in 10% van de tijd verdien je veel meer dB dan op het land in het continentale klimaat, omdat de kanalen vaker voorkomen.

Het programma lost het klimaat niet meer op: het kiest het voor elk mediumpunt, dus het werkt over de hele wereld en niet alleen in Europa. Download van Open-Meteo [26] drie jaar aan dagelijkse waarden van ERA5 heranalyse (temperatuur, vochtigheid en bodemdruk, regen) voor de cel van 0,5° van het gemiddelde punt, slechts eenmaal; waarden blijven in Data/CLIMA. Herstel van de bodem

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

dag na dag, dan het jaarlijkse gemiddelde en excursie tussen maandelijkse gemiddelden, gemiddelde vochtigheid en jaarlijkse regen. De regels volgen de beschrijvingen van de klimaten van de TN101 § 10.2; de grenzen tussen het ene klimaat en het andere zijn een criterium van de auteur:

- meer dan 60° breedtegraad: continentaal gehard (de TN101 heeft geen bochten voor het poolklimaat);
- minder dan 250 mm regen per jaar en gemiddelde vochtigheid onder 50%: woestijn (Ns typisch 280);
- binnen 20° van de evenaar, Ns van ten minste 350 en excursie tot 30: equatoriaal (Ns type 360);
- binnen 32° en excursie van ten minste 60: subtropisch continentaal, d.w.z. moessons (typische excursie 60/100);
- tussen 10° en 32° met Ns van ten minste 340: subtropisch marien (Ns typisch 370);
- beide horizonten op zee, meer dan 20°: gematigde zee op zee (het is de definitie van de TN101);
- excursie tot 30 nabij de zee (zee op de route of gemiddelde vochtigheid van ten minste 75%): gematigde zee op aarde;
- anders gematigd continentaal (typische excursie 20

N0 voor ITG is het gemiddelde gereduceerd tot zeeniveau, N0 = Ns·e^(h/9460). Zonder netwerk wordt een reserveregel gebruikt met alleen de breedtegraad en de zeefractie, en de lijn zegt het.

Tests met data ERA5 en ››2025: Capri Ns 339 met excursie 45 (continentaal getemperd op de aarde, zee gematigd wanneer beide horizonten zijn op de zee); Londen 327 en 16 (getemperde ster); Wenen 319 en 24 Abidjan 381 en 11 (equatoriaal); Miami 365 en 36 (subtropische echtgenoot); Delhi 337 en 82 (subtropisch concontinentaal); Riad 278 en 37, 90 mm regen (woestijn). In Chili: Antofagasta 341 en 19 (subtropische naad: de kust van Atacama, met de bijna vaste lage Stille Oceaan achteruit), Calama 232 op de grond, 2257 m, 14 mm regen (woestijn), Valparaíso 331 en 11 (getemperde naad), Punta Arenas 313 en 5 (getemperde naad).

De lijn "Radio klimaat ( TN101) " toont het klimaat, de reden, Ns met de helft van de excursie en Y: hoeveel dBs verdienen in 10% en 1% van de tijd en hoeveel verliezen in 90%. Het is lange termijn statistieken en blijft gescheiden van de prognose: het verwachte verlies volgt de tijd van vandaag met de GFS profielen, en som de twee dingen zou twee keer dezelfde abnormale voortplanting tellen.

## 10 septies. Betrouwbaarheid van voorspelling en verificatie met radiosons (vanaf 1.4)

Radioson check. De GFS ziet de kanalen minder goed dan het lijkt: de verticale resolutie bij de grond is ongeveer tien meter, en de laag van een omgekeerde is vaak dunner. Om te weten hoeveel om het model te vertrouwen hier en deze dagen, het programma vergelijkt het met de echte radiogolven van het dichtstbijzijnde station, uit het archief IGRA v2 van NOAA [27] (publiek domein):

- neemt van de lijst van stations de dichtstbijzijnde actieve binnen 600 km (voor Capri, Praktijk van Mare, ITM00016245);
- download het huidige jaarbestand (om de paar dagen wordt het bijgewerkt) en houdt de lanceringen van 00 en 12 UTC de laatste 15 dagen;
- voor elke lancering wordt het reactiviteit N-niveau afgeleid naar niveau (met het vocht of de depressie van het dauwpunt), de quota van de niveaus die deze niet hebben met de ipsometrische vergelijking die begint met de hoogte van het station, de helling van de eerste km en de sterkste leiding onder de 3000 m (M die valt met het quotum van ten minste 2 eenheden);
- download van de service van historische voorspellingen van Open-Meteo [15] de GFS-profielen van hetzelfde punt op dezelfde uren en analyseer ze met dezelfde prognosecode;
- telt de waargenomen kanalen die de GFS heeft gezien, de ontbrekende en valse alarmen, en de gemiddelde en vierkante teruggooi van de gradiënt.

De verificatie loopt op de achtergrond van de eerste berekening van een traktatie, ten hoogste elke 12 uur; de bestanden blijven in Data/IGRA en de nummers in het rekenlog. De radiosonde berichten afkomstig van het wereldweernetwerk (TEMP) hebben alleen de standaard en significante niveaus: de zeer dunne kanalen ontsnappen ook naar hen, en de vergelijking zegt vooral als de GFS is zeer verkeerd op een of andere manier.

Betrouwbaarheid. De lijn "Affidability" geeft een hoog, gemiddeld of laag oordeel over de verwachte winst. Het is geen gekalibreerde waarschijnlijkheid, die jaren van vergelijking met echte links vereist (§ 14), maar een som van punten over hoe onafhankelijke aanwijzingen (author's code):

| Adres | Punten |
|---|---|
| Overeenkomst tussen de modellen: gemiddelde afwijking tussen het verwachte verlies en P.452 met de kanalen, de parabolische vergelijking en tussen de basislijn en het ITG | tot 3 dB +1; meer dan 8 dB −1 |
| Voorjaarsprognoses | binnen 24 uur +1; meer dan 72 uur −1 |
| Continuïteit van de basislaag op de behandeling | minimaal 70% +1; minder dan 30% −1 |
| Persistentie van de laag in de naburige uren | ten minste 70% +1 |
| Controle radiosonde | GFS slechts ten minste 3 keer van 4 +1; minder dan 1 op 2 −1; verkeerde gradiënt van meer dan 15 N/km −1 (maximaal −1 in totaal) |
| Live bevestiging langs de route (cluster, PSKReporter, APRS, FM-DX), alleen voor de huidige tijd | 1 |

Hoog van 3 punten, gemiddeld van 0 tot 2, laag onder nul. Een live bevestiging telt als een paar verschillende stations, in de richting binnen 20° van die van de route en met het gemiddelde punt binnen 150 km van de lijn, in het laatste anderhalf uur. In het geval van archieven (§ 3 ter) zijn er geen radiosons of live bevestigingen.

## 11. Vergelijking met ITU-R P.452

De vergelijkingslijn P.452 past de ITU-methode voor kanalen en reflectie op lagen (P.452 § 4.5 [6]) toe met de ΔN mediaan van de GFS in plaats van de klimatologische en p = 20% als kalibratieconstante, zoals in het onderzoek CSIRO [10]. Het omvat het verlies van empirische koppeling Alf onder 0,5 GHz (ongeveer 28 dB tot 144 MHz, 3.5 Het is slechts een vergelijking: het verwachte verlies blijft dat van paragraaf 9.

Uit 1.4: P.452-18 compleet en geverifieerd. De vergelijking maakt nu gebruik van alle basismethodes van de P.452-18 [29] (§ 4.1 De ΔN en de N0 komen van de GFS en van de plaats in plaats van de ITU kaarten. De code is geverifieerd met de officiële testcases van de ITU-studiegroep 3 (in het project Py452 [29] verzameld): op de 194 gevallen tot 2 GHz zonder de grond te verzwelgen bedraagt de gemiddelde afwijking op het totale verlies 0,06 dB, de maximale 0,54 dB; diffractie 0,10 dB gemiddeld, troposcatter 0,002 dB. De verificatie heeft twee fouten van de vorige versies gecorrigeerd: de term van koppeling van de kanalen gebruikt de frequentie in MHz in plaats van in GHz (ongeveer 60 dB van te veel, elders gecompenseerd), en de diffractie afgeweken van quota van het gladde oppervlak al beperkt, met fouten tot 15 dB op bepaalde profielen.

Het ITG (§ 10 quater) is ook vergeleken met de testcases van de NTIA [30] -code (punt-punt): de vijf secties van het officiële dossier geven dezelfde waarden per procent dB.

## 11 bis. Parabolische vergelijking (vanaf 1.3.1)

De Parabool Equation Line is een vierde berekening, alleen van vergelijking, gemaakt als professionele programma's voor de kanalen (PETOOL; de golf-propagatie kader van M. Lytaev, MIT licentie): in plaats van het schatten van de winst uit de lagen, de golf vordert langs de route met de split-step methode van Fourier binnen het gewijzigde M brekingsprofiel van de GFS, genomen van het punt van prognose dichter bij elke afstand. De GFS niveaus worden toegevoegd aan de geschatte sprongen van de potentiële kanalen (calculum A, 50 m in halve laag). De grond Copernicus GLO-30 treedt stappen (onder de grond het veld is nul), de grond is geleider en de straal van de antenne is een Gaussian met de geschatte opening van de winst. De berekening ziet de leidingen, degenen die verliezen, de diffractie en de koppeling van de antennes; het ziet niet de troposcatter, die wordt toegevoegd uit elkaar. Volgende is de 'profile match': hetzelfde met standaard sfeer minder die met het verwachte profiel.

van 1.3.2:

- de propagator zich in een brede hoek bevindt, met de exacte fase van de vrije ruimte:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- de bodem op zee en op de kustvlakte op nulhoogte weerspiegelt met de coëfficiënt van Fresnel in horizontale polarisatie, εc = εr − j·60·λ·σ (zee εr = 81 en σ = 5 S/m; land 13 en 0,006 S/m), onder de duidelijke hoek van de route:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- de ruwheid van de zee vermindert de consistente reflectie volgens Miller en Brown, met de effectieve hoogte van de golven van de wind tot 10 m (σh = 0,0051·U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- op zee omvat profiel M het verdampingskanaal (punt 9 ter) met het neutrale logaritmeprofiel:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Het test met het prototype (10 m antenne op zee, winst op de standaardatmosfeer op 100 Bij 144 MHz in horizontale polarisatie reflecteert de zee bijna als metaal (ongeveer 0,99 tot enkele tienden) en ruwheid telt weinig: de nieuwe bodem verandert enkele tienden van dB; het telt meer van 432 MHz tot.

Grenzen: boven de aarde blijft het verticale profiel dat van de GFS-niveaus, zodat de dunne kanalen onzichtbaar blijven; de grond in stappen is bij benadering; de straal blijft binnen de 6e.

## 12. antennes, signaal en geluid

- Yagi DL6WU: ≈ 9,4 + 7,8·log10(boom/λ) dBd (2,35 dB voor dubbele boom, DL6WU maatregelen voor VHF-communicatie 3/1982), plus 2,15 voor dBi [12].
- EIRP = power − kabel + TX gain.
- Signaal ontvangen = EIRP − verwacht verlies + RX gain − RX kabel. S-meter IARU: S9 = −93 dBm, 6 dB per eenheid.
- Externe ruis volgens ITU-R P.372 [13]: galactisch (Fa = 52 − 23 log f) meer kunstmatig volgens de omgeving (stad, residentiële, landelijke, rustige landelijke) of een handgeschreven antennetemperatuur.
- Tsys = Ta + Tpre + [290(Lc − 1) + 290(Fr − 1)·Lc] / Gpre naar de terminals van de antenne (Friis formule). Vanaf 1.3.5 heeft het ontvangststation altijd een antennepreamp, vaste parameter: ruisfiguur 0,8 dB (Tpre = 59 K) en winst 20 dB. Achter de kabel (loss Lc) en de radio, met basis Fr noise nummer 6 dB. Met 1 dB kabel daalt de kabel en radiobijdrage van ongeveer 1160 K naar 12 K: het geluid bepaalt de lucht, het milieu en de preamp. De winst van 20 dB is een typische waarde gekozen door het programma.
- S/N in SSB, CW en FT8 in de band van elke manier, vergeleken met de drempelwaarde.
- Waarschijnlijkheid voor periode (vanaf 1.3.2): evanescence binnen het uur is een normale verdeling van de S/N rond de gemiddelde uurwaarde. Bray (QST, november 1961, blz. 39, op de bochten van Norton 1959) geeft een amplitude van 13,5 dB over ongeveer 100 mijl, d.w.z. ongeveer 7 dB onder en 7 boven het gemiddelde, die bijna recht onder 100 mijl valt (3,5 dB tot 50 mijl); voor een 'vaste' verbinding neemt het 7 dB uit het budget. Overgenomen ±7 dB als ±2σ: σ = 3,4 dB over 160 km, evenredig met de afstand hieronder. De kans dat een periode de drempel van de weg overschrijdt is

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  met Φ normale distributiefunctie: marge 0 dB = 50%, +3,4 dB = 84%, +7 dB (de 'vaste' marge van Bray) = 98%. Het omvat niet de onzekerheid van het model, dat groter is.
- Digitale manieren: S/N in 2500 Hz in vergelijking met de drempels gemeten bij 50% decoderen, zonder voorafgaande informatie (AP). FT8 −21 dB en FT4 −17,5 dB op wit geluid; wanneer het mechanisme troposcatter is, worden de drempels gebruikt met evanescence "mediale breedtegraad verstoord," FT8 −18,5 dB en FT4 −15,2 dB [21]. B en C hebben tonen 2 en 4 keer breder en, met de kleine Doppler uitbreiding van de 144 MHz troposfeer, dezelfde drempel. In vliegtuigen scatter de Doppler kan hoger zijn dan de tonen van Q65 -60A (6,7 Hz): er zijn betere 30B of 15C. JT65A −25 dB [22]. De AP decodering (naam van de reeds bekende of einde van QSO) geeft ongeveer 2 dB extra voor FT8 en 1,5 tot 2,6 dB voor Q65; komt niet in de drempel omdat het niet geldig is voor alle QSO. De waarden die vaak worden gelezen voor FT8 zijn de limiet van WSJT-X relaties of AP decodering, niet de drempel bij 50%. Q65 Q65 Q65 [24]

## 13. Respons en datatijden

Elke berekening meet zijn eigen tijd: GFS profielen (netwerk, analyse, verplichte breuken van 20 s tussen de partijen voor de Open-Meteo limiet), Copernicus GLO-30 terrein (met de download van de ruiten, 15 De Response Time regel vat ze samen; in het register beginnen de rijen met TEMPI. Bij het upgraden van het raster, meldt het register ook de gebruikte GFS race, toen het beschikbaar werd en hoe oud de gegevens zijn.

Vanaf 1.3.2 kunt u ook kiezen voor ICON-2I, het model van het Agentschap ItaliaMeteo en Arpae op Italië op ongeveer 2,2 km, via Open-Meteo (model italia meteo arpae icoon 2i, twee wedstrijden per dag, 3 dagen). Het bestrijkt alleen Italië en de nabijgelegen zeeën en heeft minder lage niveaus van de GFS (1000, 925, 850, 700, 500 hPa): voor de kanalen op hoogte is niet beter dan de GFS, maar het fijne raster beschrijft goed kusten, eilanden en zee op 2 m, dat is de verdampingskanaal. De variabelen die een model niet heeft (snelheidslimiet, temperatuur van het oppervlak...) verwijderen zich van het verzoek. Vanaf 1.3.2 gebruikt de automatische bron alleen NOMADS; Open-Meteo dient als NOMADS niet reageert en voor historische gevallen. Met de "Update by self" box (opgelicht door fout) wordt de prognose ongeklikt: bij de opening, bij elke nieuwe GFS race op NOMADS (ongeveer 5 uur na de tijd van de wedstrijd) en wanneer het zichtbare gebied komt voor meer dan een kwart van het raster; ten hoogste een poging om de 15 minuten, nooit met een historische zaak.

Open-Meteo aanvragen hebben limieten per minuut, per uur en per dag voor elk internetadres. De gedownloade profielen worden opgeslagen op de schijf (Dati/cache-gfs) voor elke race en elk model: met dezelfde race, die elke 6 uur verandert, vragen de reeds gedownloade punten niet opnieuw. Met de automatische bron start je bij NOMADS en Open-Meteo alleen voor ontbrekende punten; met de Open-Meteo alleen, op het moment of de dagelijkse limiet stop je onmiddellijk en zeg je wanneer je het opnieuw probeert. Historische zaken worden niet gecached.

## 14. Valideren van het model

De prognose moet worden vergeleken met echte verbindingen. De berekening log houdt elk nummer; het programma archief houdt advertenties en decoderingen. Voor 432 en 1296 MHz, waar de spots weinig zijn, hebben ze rapporten nodig van de operators: wie maakte de verbinding, hoe laat, met welk signaal. Vergelijk gedurende vele uren de verwachte winst met het gemeten signaal geeft aan of de drempels moeten worden verplaatst.

Testprogramma's voor P.452 en ITG bevinden zich in de map broncodegereedschappen; ITU-testcases moeten afzonderlijk worden gedownload, omdat het programma geen ITU-gegevens herdistribueert.

## Bronnen

1. NOAA/NCEP, Global Forecast System (GFS), wereldwijd model op 0,25°, vier vluchten per dag.
2. Open-Meteo, prognose API (open-meteo.com), gfs naadloos model, variabelen op drukniveau en racemetadata.
3. © Airbus Defence and Space GmbH 2014 Reserve: NASA/USGS Copernicus GLO-30 in Terrain Tegels "skadi" van AWS.
4. ITU-R P.453, De radio brekingsindex: de formule en brekingsdatum, met digitale kanaalkaarten (Studiegroep 3, © ITU, persoonlijk en niet-commercieel gebruik).
5. B. R. Bean, E. J. Dutton, Radio Meteorology, NBS Monograph 92, 1966: Tabel 6.5 en § 4.4.
6. ITU-R P.452-16, Voorspellingsprocedures voor de evaluatie van interferentie tussen stations op het aardoppervlak bij frequenties boven ongeveer 0,1 GHz: § 4.2 (differentieel), eq. 45 (troposcatter), § 4.5 en eq. 49 (geleid).
7. ITU-R P.834, effecten van troposferische refractie op radiogolf voortplanting.
8. ITU-R P.525, Berekening van de demping van de vrije ruimte.
9. ITU-R P.526, Propagation by diffractie: eq. 31 (cutcheon) en § 3 (sferisch land).
10. B. Indermuehle, H. Suzuki, Tropospheric Ducting Prediction gebaseerd op GFS Model Data in Inyarrimanha Ilgari Bundara, de CSIRO Murchison Radio-astronomie Observatory, Publicaties van de Astronomische Vereniging van Australië, 2026 (arXiv 2608.12861).
11. D. E. Kerr, Propagation of Short Radio Waves, MIT Radiation Laboratory Series vol. 13, 1951: eq. 17 en 18.
12. G. Hoch DL6WU,
13. ITU-R P.372, Radiolawaai: galactisch en kunstmatig lawaai voor het milieu.
14. NOAA/NCEP, NOMADS, GRIB filter van de GFS 0,25° tijd (nomads.ncep.noa.gov); WMO GRIB2-formaat, complexe verpakking met ruimtelijke verschillen.
15. Open-Meteo, Historical Forecast API (modelvoorspelling archief van rond 2021).
16. LukiBox, TropoLink, ontwerp van troposcatter routes met P.617, NBS TN101 en ITG flanked (GitHub, Apache 2.0 licentie).
17. ITU-R P.617-5, Propagatievoorspellingstechnieken en gegevens die nodig zijn voor het ontwerp van trans-hirizon-radio-relaysystemen, 2019.
18. RSGB, VHF/UHF Handboek; DL2FZN implementatie (andi-f/troposcatter op GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Troposferische verstrooiing en atmosferische circulaties," Journal of Research of the NBS 64D, 1960, doi 10.6028/jres.064d.014: signaal voorbij de horizon (1365 en 9380 MHz, op zee) en verticale beweging van de lucht.
20. ARRL Handboek 2022 (99a ed.), § 19.4.3
21. S. Franke, B. Somerville, J. Taylor, The FT4 and FT8 Communication Protocols, QEX juli/augustus 2020.
22. W3SZ, digital slow mode drempels ( JT65, JT9, QRA64) en modus keuze volgens voortplanting, 2019.
23. QST, "The World Above 50 MHz," november 2022: opening van 14 maart 2022 tussen Manitoba en Kansas/Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Quick-Start Guide to Q65, 3 April 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss Predictions for Troposferic Communication Circuits, NBS Technical Note 101, 1967 magazine edition: § 9 (troposcatter, F(θd), H0), § 10 en bijlage III (radio klimaten en variabiliteit in de tijd).
26. Open-Meteo, Historisch weer API (ECMWF ERA5 review sinds 1940; Copernicus Climate Change Service, CC BY 4.0 licentie).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), versie 2, NOAA National Centers for Environmental Information, doi 10.7289/ V5X63K0Q (public domain): data format igra2-data-format.txt en stationslijst.
28. FM-DX Webserver (NoobishSVK en medewerkers, licentie GPL-3.0) en publieke lijst van serverservers.fmdx. Org.
29. ITU-R P.452-18, voorspellingsprocedures voor de evaluatie van interferentie tussen stations op het aardoppervlak bij frequenties hoger dan 0,1 GHz, 2023; testcases van studiegroep 3 (validatievoorbeelden), zoals verzameld in I. Stevanovic, Py452 (GitHub).
30. NTIA/ITS, Onregelmatig Terrain Model (ITM) 1.2.2, referentiecode en punttestcases (GitHub NTIA/itm).
31. ITU-R M.1371, Technische kenmerken voor een automatisch identificatiesysteem waarbij gebruik wordt gemaakt van tijdverdeling met meerdere toegangen in de VHF maritieme mobiele frequentieband.
32. Kystverket (Norwegian Coastal Administration), AIS data open in real time, IEC stroom 62320-1 op 153.44.253.27:5631, NLOD licentie.
