# Prognosmanual

> Automatisk oversettelse av italiensk: i tilfelle av tvil den italienske guiden er gyldig.

Fliken Prognose beregner i seg selv troposfer-utbredelsen: et kart over indeksen på det synlige område og signalet som er gitt mellom dens stasjon og en korrespondent. Denne manualen beskriver alle data, hvordan det beregnes og hvilken kilde det kommer fra. Tallene i firkantet parentes refererer til kildene i bunnen; i programmet hver data av resultatene har en tegneserie (simbolo i) med samme kilde og referanse til avsnittet.

## 1. Hva han gjør og hva han gjør

Forutsigelsen av GFS [1, 2] -modellens vertikale temperatur- og fuktighetsprofiler kommer fra reaktiviteten til luftlaget etter lag og anslår hvor mye signalgevinstene sammenlignet med en normal atmosfære. På ruten tilfører det den virkelige bakken (Copernicus GLO-30 [3]), diffraksjon, troposcatter, kanaler og mottakerstøy.

Det er ikke et mål: det er et estimat på en værmodell med fjerne nivåer hundrevis av meter. Det tjener til å sammenligne situasjoner (i dag bedre enn i går, 70 cm bedre enn 2 m, dette behandler bedre enn det), for ikke å garantere en forbindelse. Nr. 14 forklarer hvordan du samler inn bevis for å validere det.


> Utbredelsen kan ikke generaliseres, men studeres i forhold til lokal morfologi.
> — Volker Grassmann, DF5AI, rapportert av Flavio Egano, IK3XTV (Propagasjon på 2 meter)

Det er prinsippet som styrer punktpunktberegningen: hver rute beregnes på bakken, med sin horisont, havet og dens relieffs; kartet gir det generelle bildet, behandler svaret.

## 2. Språkkommandoer

- Band: 144, 222, 432, 1296 eller 2320 MHz (222 og 2320 fra 1.50). Kart og beregning bruk det valgte bandet. 222 MHz er et band av kun Region 2 (Amerikk). På 2320 MHz er antennen gevinst av en yagi så lenge den angitte boom (formula DL6WU): for en likning du setter boom som gir samme gevinst.
- Nå: markøren beveger prognosen fra nå til 72 timer foran, innen 3 timer.
- Oppdateringsvarsel (synlig område): Last ned GFS-profilene på et rutenett på det meste 240 poeng som dekker det synlige kartet. Rutehøyden (0,5° eller mer) avhenger av forstørrelsen.
- Stopp: avbryte nedlasting eller beregning.
- Detaljer å vise (høyre bilde av kartet): tre nivåer, essensielt, normalt og komplett, slå på en gruppe bokser; hver boks kan deretter endres for hånd. Boksene er i tre grupper:
  - På kartet: isolinee del Gain, også 3–7 dB (trekker), isobar, termisk inversjon, værtegn S ↓ ↑, korrelasjonsgevinst/trykk, sone med direkte syn (nr. 4, 5, 7 og 9 bis). Fargene blir alltid.
  - I beregningen av signalet: alle linjer i beregningen, flat jordprofil, beregningslogg og detaljert fillogg.
  - Korreksjoner og levende data: værkorreksjon (Misme, subsidens), luft-sjøkontrast, dype vær (ICON/AROME, METOR), medier med flekker (corridoi), APRS 2 m hopp og LoRa, utenfor fjellet uten tap (nr. 4 bis, 9 bis, 9 quater, 9 quinquies og 10 bis).
  - Essential inneholder bare isolines, vær og media rettelser med flekker; Normal legger til isobar, inversjon, værsignaler, direkte utsikt, flat jord, lufthav og APRS; Komplett slår det på. Nivået endrer bare det du ser og hvilke rettelser inntaster: beregningene forblir de samme.
- Kilde til data og historisk tilfelle: fra hvor profilene kommer og hvilken dag du ser (nr. 3 bis og 3 ter).
- Min stasjon og korrespondent: locator, antenner, strøm, kabler, støy (nr. 7 og 12).
- Beregn signalet og dekket i optikken: de to beregningene på bakken (nr. 8-13).
- Beregningslogg: hvert steg med tallene som brukes, også i filen Data/project-calcoli.log.

## 3. Fra GFS-data til profil

For hvert punkt i rutenettet og hver time leser vi trykket til bakken, temperatur og fuktighet på 2 m, vinden på 10 m, høyden på grenselaget, CAPE og temperatur og fuktighet i forhold til 1000, 975, 950, 925, 900, 850, 800, 700, 600 og 500 hPa. Fra 1.30 kan du også lese vinden til 850 hPa og vertikal hastighet til 850 og 700 hPa (punkt 9 bis).

Nivåene beregnes med ipsometrisk formel og den virtuelle temperatur; nivåene under bakken kastes. For hvert nivå:

- N = 77,6/T · (P + 4810·e/T), med T i kelvin, P og i hPa, og ved metningstrykket i ITU-R P.453-14, ekv. 9, med EF-korrigeringsfaktor (omstyrt på den offisielle teksten) [4].
- M = N + 157·h, med time i km: modifisert reaktivitet. Når M faller opp er det en kanal.

## 3 bis. Datakilde

Menyen Datakilde velger hvor profilene kommer fra:

- Automatisk (anbefalt): GFS først fra NOMADS [14], NOAA-tjenesten som distribuerer modellen: for hvert øyeblikk programmet ber to utskjæringer av området i GRIB2-format og leser dem av seg selv; NOMADS har ingen daglig grense, bare ett i minuttet som programmet respekterer. Med brede rutenett (fra 0,5° til over) bruker den 0,5° eller 1. fil hver 3. time, mye lettere. Poengene som NOMADS ikke gir, eller alle hvis NOMADS ikke reagerer, spør Open-Meteo [2]. De to kildene gir samme modell og samme kjøre, slik at du kan blande i samme rutenett.
- GFS fra Open-Meteo: Bare Open-Meteo, som i 1,2 (ved grensen per minutt er forventet).
- GFS fra NOAA NOMADS: Bare NOMADS. Langsommere å laste ned (to filer i timen, et halvt sekund mellom ett forespørsel og det andre å ikke overstige NOAA-grensen), men bruker ikke Open-Meteo-grensen.
- ICON-EU (DWD) og ECMWF IFS 0,25°, fra Open-Meteo: andre modeller enn GFS, som gjelder i hele rutenettet og for rutene. De blander seg ikke med GFS: Sammenlign to modeller på samme tid er en enkel måte å se hvordan prognosen er usikker på. ICON-EU dekker bare Europa; ECMWF har ikke alle GFS-trykknivå (manglende nivåhopp) og har kanskje ikke grenselaget.

Kilden som brukes er skrevet i statuslinjen og i den første linjen av resultatene (datakilden), hvor mange poeng kom fra hver tjeneste og hvor mange fra cache. Disk cache er separert etter modell.

## 3 ter. Historiske saker

Menyen Historisk sak vurderer en dokumentert åpning med Open-Meteo [15] -arkivet GFS-prognoser: kartet beveger seg til sakens område, bandet setter seg og tidsmarkøren forlater fra den første dagen i saken. Ved å trykke på Oppdater prognose laster du ned profilene i de dagene; signalberegningen fungerer som for gjeldende prognose. Det tjener til å sammenligne modellen med det som virkelig skjedde.

Det første tilfellet er det av 14–15. august 2022 fortalt i QST (november 2022, "The World Over 50 MHz" [23]): en åpning under et høyt trykk mellom Manitoba og Kansas/Missouri, fra 144 til 1296 MHz nesten alle i FT8, med den kanadiske rekorden på 10 GHz på 1228,56 km i Q65 og signaler opp til 1941 km. Den andre er åpningen mellom 29. desember 2021 og 2. januar 2022 på Tyrrensk og det vestlige Middelhavet på 144 MHz, fra rapporter fra IC8TEM: første åpninger på 29 (opp til 737 km), bredere på 31 ( IT9GSF – EB5EA 1217 km), stor åpning den 1. januar mellom Italia, Sicilia og Spania. For eldre tilfeller (f.eks. september 2000) har Open-Meteo-arkivet ingen data. I arkivet er det ingen grensehøyde på lag: der gjelder ikke korreksjonen.

## 4. Indeksen og fargene

For hvert lag mellom to nivåer sammenligner programmet N-dråpen med terskelverdiene i tabellen 6,5 i Bean og Dutton [5]: f.eks. mellom 1000 og 850 hPa er en reduksjon opp til 60 N/km normal, over 100 N/km er super-brytning. Et superrefraktivt lag er verdt 10 til 15 dB gevinst; en kanal som fanger båndet fra 20 til 25 dB, i henhold til underskuddet til M. Sterk vind på bakken, høy grenselag og høy CAPE reduserer gevinsten, fordi de fjerner eller bryter lagene [5, § 4.4].

Fargen er den estimerte gevinsten i dB, med en fast skala lik i alle temaer:

| Gain | Farge | Betydning |
| Under 7 dB | Ingen | nesten normal atmosfære |
| 7-10 dB | blå | gradient over normal |
| 10–13 dB | grønn | superrefraktivt lag |
| 13–16 dB | gul | sterkt lag, men uten kanal for band |
| 16-8,5 dB | oransje | meget sterkt lag eller for tynn kanal |
| 18,5–21 dB | rød | Conduit Trapping Band |
| fra 21 dB | Lilla | Sterk og dyp kanal |

Med skjermboksen også 3-7 dB-soner mellom 3 og 7 dB, hvor noe blir dannet, men forblir under skalaen, kan du se med en lysgrå frakobling; farger endres ikke. En prikket rute avgrenser området dekket av sin egen prognose og viser den maksimale synlige gevinsten: hvis under 7 dB kartet forblir uten farger fordi atmosfæren er nesten normal, ikke fordi dataene mangler. Under nedlasting av et nytt klikk på oppdateringsvarsel avbryter det ikke; å stoppe det er Stop.

Fargene er ugjennomsiktige til 82%, så bakgrunnen for temaet bare endrer dem. Locators rutenett og kvadratnavn er designet over fargene. Hvor din forutsigelse ikke er der, men Hepburn eller F5LEN gir 5 eller flere sjakkkort vises med fargen på den kilden.

Kartet dømmer hvert poeng alene. Beregningen av signalet i stedet kontrollerer at laget er kontinuerlig langs ruten (punkt 9): en rute som krysser meget gult kan gi mindre enn kartet får deg til å tenke.

## 4 bis. Spot-mediert værvarsel: korridorer (fra Kinshasa)

Forfatterens kriterier: En link alene må aldri tegne en kanal. En isolert og kort mottak kan være spredning av et transittplan (APRS-pakken er veldig kort), en åpning på noen minutter eller en feil, og vil gi - dråpeledende - de bedrager. Programmet gjenkjenner en korridor når i samme band:

- minst 3 par uavhengige stasjoner (ingen delt stasjon) arbeider på ruter på minst 300 km;
- rutene er parallelle: azimut innen ±15°, gjennomsnittlige punkt innen 150 km fra fellesaksen;
- alle i de siste 30 minutter, med strålen som gjentas i avstand av minst 10 minutter (persistens);
- for ARS, et hopp teller bare hvis samme hopp gjentas;
- fra Copalia teller kun rutene over 1500 km hvis strålen kommer fra minst to forskjellige kilder (f.eks. PSKReporter og en klynge): fra en enkelt kilde til de avstander på 2 m, er oftere EME, strø meteor eller feil lokatorer enn tropo.
- De teller ikke stasjonene " til stråler": som i den siste timen har minst 5 korrespondenter over 1000 km spredt over en vifte på minst 150°. I 2 m er tropen retningsbestemt; en mottaker som " fri" sammen Israel, Portugal, England og Italia fra 2000–3700 km, ofte med positive signaler, har nesten sikkert frekvensen konfigurert dårlig. I 17–22/11/2026 I5MZY arkiv 72% av overnattingsstedet i 2 m over 1000 km kom fra stasjoner så; på 22/11 på 10:53 UTC var OH6HLH, OZ1ITS, F4LUK, OM8ABC og SP2JLR, og med filteret den lengste korridoren ned fra 2175 km (regole Kineret) til 615 km.

Kilder: klyngeflekk (ikke AS/ACS), PSKReporter via MQTT, dets QSO og WSJT-X/JTDX/MSHV dekodinger, og APRS hopper i 2 m og LoRa 433/868 MHz.

APRS: 2 m og LoRa. APRS-IS lesebeskyttet program (rotate. aprs2.net, filter på Europa) og trekker ut radio hopper mellom kjente plasseringsstasjoner (sorgente → digipeater → IGate), som VHF-kart over DXView og APRS PropView (RF-YVY, Apache 2.0). Tre bånd er verdt: 2 m, LoRa 433 MHz (båndkorridorer 432) og LoRa 868 MHz (corridoi som teller for 1296: en kanal som gir 868 MHz også de høyeste frekvensene). Bandet kommer fra LoRa tocall (aprs-deviceid-listen) og fra frekvensene eller ordene i kommentaren; et hopp er kun gyldig mellom to stasjoner av samme band.

Det delikate punktet er aktive repeaters: et signal som mottas på 500 km kan ankommes med to eller tre Digipeater retransmissions. Et hopp teller derfor bare hvis det er mellom to ekte og påfølgende sendere:

- stien må spores: hvert Digipeater som er gjengitt, har satt sitt navn, og hoppet måles mellom det ene og det neste; et alias som brukes uten nominativt (WIDE1*, WIDE2*, regionalt alias) bryter kjeden og som strekker seg ikke teller;
- skjult retransmissions: programmet husker stien som hver kilde vanligvis spør (for eksempel WIDE TEXT. Hvis en pakke kommer med et sprang i mindre (WIDE2-1) og ingen nominativ forklarer det, sendte en Digipeater den på nytt uten sporing og pakken kasseres; kildene aldri sett før teller;
- Digipeater i midten av veien: Hvis mellom de to stasjonene, mer eller mindre på veien, det er en Digipeater av det samme aktive bandet i de siste tre timene, hoppet kastes, fordi det kan ha blitt sendt tilbake (det er spesielt for Digipeater LoRa som sender tilbake uten å endre banen);
- ikke-radiopakker (qAC, qAX, TCPIP), som drives av Internett på radio fra en IGate (tredjepart), HF og forskjellige frekvenser, stasjoner i høyde over 1500 m (palloni, fly) og hopper over 1500 km.

Effekt på kartet (fra Copalia). Den trekker bare området der det minste er garantert: et bånd på ± 60 km rundt den sentrale delen av hver rute (fra 15 til 85% av dens lengde), ikke på stasjonene i endene, hvor kanalen ikke kan være der. Bandene til alle korridorer trekkes sammen, i en nøytral farge (teksten) og halvgjennomsiktig: overlappene legger ikke opp, og fargen forvirrer ikke med den lilla i skalaen (21 dB og videre). Merkene (traits, gjennomsnittlig avstand, minste gevinst) skannes med hverandre; passerer med musen på en etikett rutene i korridoren vises.

I området, og bare nær gjeldende tid (±90 minutter) faller ikke værvarselet under et minimum. Begrunnelsen er: Hvis stasjonene virkelig passerer, er spredningen der, uansett hva værmodellen sier.

Fordi korte ruter er verdt lite (fra Swiss). I 2 m, mellom 300 og 600 km, forbinder to gode stasjoner (noen hundre watt, antenner, FT8 eller CW) nesten hver dag selv med den normale atmosfæren, for troposcatter: signalet diffusert av de små uregelmessighetene i luften i det felles volumet av de to buntene. Tre eller fire steder på 500 km sier at bandet fungerer som vanlig, ikke at det er en åpning: GEKO Magazine n. 69 ( IU3QEZ) estimater for troposcatter med 2×10 flytende elementer på ca 440 km i SSB QRP, 510 km i SSB med 50 W, 600 km i CW QRP og 640 km i SSB med 500 W (kilder, elleve runde). Bare over 600–700 km er troposcatter ikke lenger nok og en rekke parallelle forbindelser indikerer virkelig en ledning eller lag. Opp til Perjeta en korridor på 450–600 km hevet prognosen til 9–12 dB, og kartet viste en forbedring som ikke var der.

Utgangsverdien går derfor med gjennomsnittlig avstand av rutene:

- opp til 400 km: 3 dB;
- fra 400 til 700 km: salt på lineær måte fra 3 til 10 dB (500 km → 5,3 dB; 600 km → 7,7 dB);
- fra 700 til 900 km: fra 10 til 16 dB; over 900 km forblir til 16 dB.

Under 7 dB, det vil si i begynnelsen av skalaen, er det minste gjenstår at: korridoren er tegnet med sin etikett, det er sett at bandet fungerer, men fargene på kartet endrer seg ikke (med Vis også 3-7 dB boks den grå frigjøringen vises). Over 7 dB er verdien veid, halvparten og halvparten, med antall uavhengige ruter (3 slag → 0,25; 6 eller mer → 1) og med medianen S/N av relasjonene (−20 dB → 0,5; 0 dB eller mer → 1; ikke kjent, som i punktene i klyngene, → 0,75), fra 7 dB.

Minimumsavstanden forblir 300 km: å heve den til 500 km ville også ha fjernet de virkelige kortdistanseåpningene (for eksempel en kanal på Tyrrenian på 400 km, som er anerkjent ved værvarsel og svært sterke signaler mer enn fra avstanden alene). I I5MZY -arkivet, den 22/11/2026 på 10:53 UTC, med denne regelen og strålefilter var de lengre korridorene 615 km (7,7 dB) og 540 km (6,3 dB); med reglene for Perjeta det nådde 2175 km og 16 dB.

Fram til Kinshasa var det minste gyldig på alle korridorens rektangel og var bare avhengig av distansen (fra 10 dB til 300 km til 16 dB til 900 km): med mange lange korridorer sammen (f.eks. 22/11/2026 løftet tolv korridorer opp til 2620 km) nesten hele Europa til 16 dB.

Vinningskurvene trekker ikke lenger «gocce»: de mindre øyene på 220 km i alle to retninger forblir farget, men uten lukket kurve, med mindre en korridor bekrefter dem. Den slår av med " Prevision mediert av flekkene".

## 4 ter. Live sensorer: FM-DX webserver og AIS mottaker (fra 1.4)

To ytterligere kilder til reelle observasjoner, som går inn i korridorene til bandet på 2 m og dommen av pålitelighet (§ 10 septies). De slår på og slår av i kategorien Detaljer.

Webserver FM-DX. Mange eksterne mottak entusiaster i FM (88-08 MHz) holde på en Internett-tilkoblet mottaker med FM-DX Webserver gratis program (GPL-3.0); den offentlige listen er servers.fmdx.org [28]. Hver server sier, på siden /api, den avgrensede frekvensen, signalet i dBf og, hvis det dekodet RDS, senderen og gjenkjent fra databasen. Programmet:

- Last ned listen hvert 30. minutt og hold de 60 nærmeste nettservere innen 1500 km fra QTH;
- Forhører dem én om gangen, sprer seg over 3 minutter, med maksimal tid på 8 sekunder (ingen server mottar mer enn én forespørsel hvert tredje minutt);
- holde en mottakelse når senderen er 150 km eller mer og signalet er minst 10 dBf; posisjonen til senderen er avledet fra serveren, azimuten og avstanden.

FM-båndet er lavere enn 2 m, og kanalene som bærer det ikke alltid bærer 144 MHz; men en FM-mottak ved 300-600 km utenfor horisonten er nesten alltid tropo (eller om sommeren E sporadisk, at ved 100 MHz kommer over 900 km: for dette utover 1500 km spør korridorregelen to forskjellige kilder, § 4 bis. På kartet er resepsjonene lilla linjer " FM n km"; i statuslinjen teller, med listen i tegneserien.

AIS fra mottakeren. Skip overfører sin posisjon til 161 975 og 162 025 MHz (ITU-R M.1371 [31]), nesten samme frekvens som 2 m. En AIS-mottaker (AIS-fanger, rtl-ais, en dedikert mottaker) som videresender frasene NMEA! AIVDM i UDP på port 10110 forvandler hvert skip bort til en kanalsensor: programmet dekoder posisjonsmeldingene (type 1, 2, 3, 4, 18, 19 og 21) og sammenligner avstanden med den normale radiohorisonten.

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

med høyden av antennen til skipet estimert fra typen (20 m for lasteskipene, 30 m for passasjerene, 6 m for fiske og nytelse, 10 m for de andre) og antennen til mottakersettet (grunnleggende 10 m). Et skip mer enn 1,5 ganger horisonten og mer enn 50 km er en mottakelse ved kanal: det vises på kartet som en blå linje fra QTH med et brøl «AIS n km». Det er den samme ideen som CSIRO [10] -studien, som brukte 162 MHz AIS-mottak til å verifisere forutsigelsen av GFS-rørledninger. Det er slått av grunnleggende: det tjener en riktig mottaker.

AIS fra norske kyststasjoner. De som ikke har en mottaker kan bruke den åpne strømmen av Den norske kystadministrasjonen (Kystverket [32], NLOD-lisensen uten registrering): rå fraser på over 50 basestasjoner langs kysten, kun mottak fra bakken (satellitten ligger i den lukkede delen av nettverket). Programmet kasserer meldingene som overføres av repeaterene (repeat-indikatoren forskjellig fra null) og lærer plasseringen av basestasjonene fra deres type 4 meldinger. Hvis frasen bærer identiteten til mottakerstasjonen, måles avstanden fra den, ellers fra grunnstasjonen som ligger nærmest skipet, som er en sikker lavere grense: som mottok skipet var minst den avstanden. Med antennen til basene estimert til 300 m (mange er på høyder), et skip over 150 km og mer enn 1,5 ganger horisonten er en mottakelse ved kanal; base-skipet par inn i korridorene som de andre kildene. Dekker Nordsjøen og Norgeshav, for Middelhavet er det ingen åpen kilde hos den kjente mottakeren. Det er slått av fordi det er en kontinuerlig strømmen på rundt 3 kB/s.

## 5. Valgfrie linjer og sammenligning med trykk og inversjon

Gain kurver: linjer ved 7, 10, 13, 16, 18,5 og 21 dB, kantene på skalaen, trukket på feltet glatt med metoden for marsjering av firkanter, med etiketten i dB.

Isobare: trykk på havet hver 4. HPa fra samme GFS til timen for prognose, med sentre H og L.

Termisk inversjon: kurver dekket med hvor mye luft ved 925 eller 850 hPa er varmere enn det ved 2 m, ved +1, +3, +5 og +8 °C.

Under kontrollene gir en linje gevinstavtalen med trykket og med det reverse på det synlige område: korrelasjonskoeffisienten til Pearson, fra −1 til +1. Kanalene er ofte født i antisykloner (luften som faller varme og danner inversjonen), derfor er en positiv avtale med trykket normalt; men innen samme antisyklon endres gevinsten mye mellom sjø, kyst og fjell. Den reverse alene er ikke nok: bøye bølgene bare hvis over luften er også tørketrommel [5]. Linjen tjener til å se, nå for tiden, som av de to beste forklarer de fargede områdene. Den samme sammenligningen er skrevet i registeret.

## 6. Potensielle rørledninger: dobbel beregning

GFS-nivåer varierer fra 200 til 1000 m: en tynn inversjon er spredt og modellen ser ikke kanalen. Hvis mellom to nivåer N-reduksjonen overstiger det normale (40 N/km), er luften stabil (termisk gradient under 3 K/km) og over er tørr (spesifikk fuktighetsforhold under 0,8), vurderer programmet en potensiell kanal og beregner den på to måter:

- Beregning A: alle konsentrerte overskuddsfall i 50 m.
- Beregning B: den samme reduksjon fordelt på den typiske tykkelsen av rørledningene i dette området, tatt fra klimakartene til ITU-R P.453 [4] (grunn eller høy).

For underskuddet og for den maksimale fanget bølgelengde holdes den laveste verdien: det er et forsiktig estimat.

ITU-R P.453 data er © ITU og kan brukes til personlige og ikke-kommersielle formål ved å sitere kilden, men kan ikke videreformidles. Hvis du vil slå på beregningen B, laster du bare ned P.453-kartene fra ITU i kategorien: programmet, etter å ha vist bruksbetingelser, last ned arkivet til rørledningene fra ITU-området (opphøyet og overflatekanalen.zip) for brukerens personlige bruk, trekk ut filene i Data/ P453 og slå på beregningen uten å starte om. Alternativt laster de ned fra ITU-R Study Group 3 digitale produktsiden (itu.int, ITU-R Study Group 3, Digitale produkter, P.453, Overflatedata og forhøyede kanaldata) og legger de syv S OCCUR-filene. TXT, THICK. TXT. TXT, E OCCUR. TXT, E-base. TXT, E THICK. TXT og E STREN. TXT i data/ P453 -mappen ved siden av programmet, og deretter omstart. Uten filene bruker programmet bare beregningen A og skriver den i fanen og i registeret. Forholdet mellom underskuddet A og den typiske intensiteten P.453 er anomalisk: hvor mange ganger dagens rørledning er sterkere enn normalt.

## 7. Stationer og lokatorer

Leieren kan ha 4, 6, 8 eller 10 tegn. Med 8 eller 10 tegn er posisjonen nøyaktig og jordandelen kommer fra Copernicus GLO-30: høyden på antennen er nok fra bakken. Med 4 eller 6 tegn er kvadratet for stort: det er bedre å skrive kvoten til antennen på havet; hvis programmet forblir 0 estimatet med SRTM-jorden i midten av kvadratet pluss høyden fra bakken og signalerer det i resultatene. For den tilsvarende standardhøyden er 3 m fra bakken; med høyde på havet 0 brukes SRTM-jorden pluss høyde.

## 8. Land, diffraksjon og troposcatter

Profilen til ruten prøves på Copernicus GLO-30 hver 30. m (mer enn 120 km bred). Jordradiusekvivalenten er k = 157/(157 + ΔN), med ΔN nedgangen av N i de første km fra GFS-profilene langs [6, 7] -ruten.

Relieff nær stasjoner (fra ICAO, forfatterens kriterium). P.452 betaler horisontvinkelen lineært, 0,573 dB pr. mrad: en relieff på noen få titalls meter til et par hundre meter fra antennen koster titalls dB, mye mer enn observert. Av denne grunn kan relieffene innen 20 km fra hver stasjon tilsettes opp til 6 dB: horisontvinkelen på grunn av dem er begrenset til de mest fjerne relieffene pluss 10,5 mrad. Det er gyldig for din stasjon og korrespondent. Linjen \"Nær relieffs\" sier hvor mange dBs har tatt av.

Landekilde (f.eks. Kottene kommer fra Copernicus DEM GLO-30 [3]: 1 sekundbue, havet er 0 og kysten er klar. Inntil 1.10.1, programmet brukte Terrain fliser 'skadi' bokser av AWS. I nærheten av kysten blander disse firkantene SSRTM med lavoppløselige havbunndata og sprer øyas andel på havet: rundt Capri skaper en spøkelsesring på 80–100 m mellom 0,5 og 1 km fra stranden. Den 21. november 2026 IC8TEM rapporterte en ueksisterende horisont nord-vest; punkt-for-punkt sammenligning med Copernicus bekreftet den (94 m til sjøs til nord-vest for Marina Grande mot 0). Den falske horisonten på +2,6° koster ca. 26 dB troposcatter til kyststasjonene. Skadi-rutene forblir kun som reserve når Copernicus ikke svarer. Copernicus-rammene veier 15–30 MB og utløper én gang bare; de av bare hav eksisterer ikke og er 0.

- Gratis plass: Lfs = 92,44 + 20 log f(GHz) + 20 log d(km) [8].
- Diffraksjon: Bullington-metoden på den virkelige profilen pluss ITU-R P.452-16 § 4.2 [6] delta-Bullington sfæriske landkorreksjon, med ITU-R P.526 [9] sfærisk tap.
- Første Fresnel-sone: radius √(λ·d1·d2/d); fri hvis jorda forlater minst 0,6 av radiusen. [9] knivkant er vist for hver hindring.
- I utformingen av profilen er den direkte radiusen grønn i optisk og rødt syn dersom den passerer under bakken eller under krumningen av jorden; de røde prikker er de hindringer som invaderer det 1. område av Fresnel (tradisjonell prikket linje). På havet er det "røde punktet" i høyde 0 m ikke et fjell; det er havet som stiger for krumningen. Passerer med musen på radiusen eller på et punkt vises en tegneserie med forklaring og verdier.
- Når en lettelse nær antennen lukker retningen (for eksempel en horisont på titalls grader), gir diffraksjon og troposcatter tap på hundrevis av dB: over 300 dB programmet skriver "> 300 dB" og -retning lukket av en nabohindring", signalet "< −230 dB" og S/N-forholdene "−−60 dB". I så fall er det tilrådelig å se på «Recommended Plante» og «Via monte».
- Troposcatter: ITU-R P.452-16 eq. 45 til 50% av [6] -tiden, med vinkelavstand fra horisontene og N0 fra profilene.
- Uten tropo: summen av kreftene til diffraksjon og troposcatter, aldri under det frie rom.

## 8 bis. Troposcatter: 4 modeller og usikkerhet

Ved siden av P.452 beregner programmet troposcatter med tre andre modeller, som TropoLink [16] -programmet, og viser forskjellen som usikkerhet:

- NBS TN101 § 9 [25] (fra 1.3.5), median: L = 30 log f − 20 log d + F(θd) − F0 + H0 + Lgp. F(θd) er dempningsfunksjonen i vedlegg III i dens analytiske former (Ns 301) med rettelse for Ns, H0 frekvensgevinstfunksjonen i § 9,2: ved 144 MHz, med lave antenner i bølgelengder, refleksjonen fra bakken delvis sletter feltet i den nedre delen av det vanlige volum og tapssaltet på 3–10 dB. Ns er det av timen GFS-profiler, de effektive horisonter og høyder kommer fra Copernicus-profilen, Lgp = 0,07·e^(0,055(Gt+GR))) er åpningskoblingstapet. Det er den samme formen som ITM bruker i det indre, men med reaktivitet i dag i stedet for klimaet. Den tester på flate seksjoner ved 144 MHz med antenner på 20 m: innen 2-4 dB fra ITM mellom 150 og 900 km og ca. 2 dB i forenklet form 9,2b TN101, som ikke har H0.

- ITU-R P.617-5 [17] L = F + 22 log f + 35 log θ + 17 log d + Lc, med f i MHz, θ i mrad, d i km, F = 0,18· N0 ·e^(−hs/7,35) − 0,23·ΔN og Lc = 0,07·e^(0,055(Gt+Gr)). Vanligvis N0 og ΔN er tatt fra klimakartene i ITU; her bruker vi hver time GFS-profilene ( N0 ·e^(−hs/7,35) er reaktiviteten til bakken, ΔN nedgangen i første km), så også troposcatter følger tiden.
- RSGB VHF/UHF Handbook Formula, DL2FZN [18]: L = Lfs + 24,44 + 4,283 NOK f + 0,06656 d. Bakken med avstanden er nesten lik PROPBER (0,067 dB/km).

Vanlig volum (fra 1.10.10): Det er punktet hvor strålene til de to stasjonene møtes, hver som er skråstilt til horisontvinkelen, på en jord av ekvivalent radius ae = k·6371 km. Fra TX stiger radiusen som z = hTX + x·θt + x2/(2·ae); utlikner den til RX du får avstanden x = (hRX − hTX + d·θr + d2/(2·ae)) / θ, med θ = d/ae + θt + θr. Med flate horisonter og antenner i samme høyde er basen verdt d2/(8·ae): ca. 1,3 km til 300 km, 3,7 km til 500 km, 9,4 km til 800 km. Jo høyere volumet er, jo mer er luften tørr og sjeldent, og jo mindre sprer den seg. Av denne grunn går troposcatteren ut. I resultatene er andelen og posisjonen til basen, reaktiviteten, gradienten og fuktigheten til GFS i den høyden, og tilsvarende avstand til Bray (QST, november 1961): hver grad av horisont i mer eller mindre er ca. 111 km unna. Disciplinær referanse: presentasjonen "Beyond horisonten i VHF" ved IU3QEZ (GEKO Magazine n. 69).

Troposcatter-linjen, andre modeller viser de to tap og usikkerhet som halvparten forskjellen mellom den mest optimistiske modellen og den mest pessimistiske. De er bare sammenligninger: tapet uten tropo gjenstår som P.452.

## 8 ter. ettermiddag troposcatter over relieffs (fra Spambus)

IK3XTV, fra Thiene ( JN55, med Alpene på 10 km), arbeider om sommeren ettermiddager sør i Tyskland på 400-500 km, uten syn, med sterke signaler, men med rask og dyp evanescens; forfatteren tilskrev dem til " konfektive celler innrettet som et langsom tog". Observasjonen bekreftes; forklaringen i programmet er en annen, fysisk mer solid.

På ettermiddagen rører solen luften over relieffene og grenselaget stiger til 2-3 km. På toppen av den fuktige luften nedenfor møter den tørre luften over: der er turbulensen av brytningsindeksen (størrelsen som styrer troposcatteren) maksimal. Når den toppen når det vanlige volumet av ruten, som på 400–500 km er ca 2–3 km, forsterkes troposcatteren. Dette forklarer ettermiddagstid, høyt trykk (søt himmel, sterk oppvarming) og rask avansement, typisk for diffusjon og ikke av kanalene. De konvektive cellene virker ikke som linser: de produserer turbulens, og det er turbulens på toppen av det utgitte laget som sprer signalet.

Konsekvenser for leseprognoser:

- på jorden den første ettermiddagen er den verste tiden for de lave kanaler og lag, men ikke for troposkatteren utenfor fjellene; de to ting leses separat;
- programmet har allerede de to dataene som tjener, høyden på grenselaget som tilveiebringes av modellen og andelen av rutens felles volum (registrerer " felles volum" i resultatene): når de er i nærheten, kan en ettermiddagsfjellvei gå bedre enn beregningen i normal atmosfære;
- fra fluorid-punktberegningen tar hensyn til: dersom det felles volum er på jorden, langs ruten er det relieff på minst 800 m, solen er over 15° og grenselaget overstiger 800 m, og toppen av lagomformingen (modell jordhastighet + grense laghøyde) er innenfor 500 m fra basen av det felles volum, får troposcatter 3 dB; mellom 500 og 1000 m den lineære gevinsten faller til null. Linjen "Troposcatter ettermiddag". Med snø langs ruten (minst 10 cm på bakken i henhold til modellen, gjelder ikke forsterkningen av snødybdevariabelen Open-Meteo eller SNOD fra NOMADS): på snøen forblir jordsmonnet kaldt og det reformede laget vokser ikke. Verdien på 3 dB er midlertidig og må kalibreres med ekte forbindelser; det slår av med værkorrigeringer.

Kilder: observasjoner fra F. Egano IK3XTV (Radio Rivista e www.qsl.net/ik3xtv, «Propagazion sulle 2 metri», «Celle convettive», «Troposcatter over Alpene»), kilder § 13.

## 9. Grunnleggerlaget langs ruten

Det er hjertet av signalberegning. Langs ruten er GFS profiler tatt hver ca 25 km. For hvert trykklag ser du etter den lengste strekningen der det samme laget er tilstede på påfølgende punkter; tell som kanal bare tykke lag minst 40 m [10]. De måler:

- kontinuitet: fra hvilket km til hvilket km, og fraksjonen av ruten;
- topp og base, og hell i m/km;
- jord inne i laget: km der fjellene stiger over basen;
- dekket land: på havet kanalen er nesten alltid, bestemmer strekningen av land [10]. Hvis arealet overstiger 10 % av ruten, er fraksjonen som brukes det minste mellom kontinuitet og landdekning.

Den trope gevinsten er gevinsten av laget for den brukte fraksjonen. Hvis mer enn halvparten av profilene er underkjølte, er gevinsten negativ.

## 9 bis. Weather korrektions: stabilitet, støtte, streik

Fra 1.3.0 gir profilen også tre meteorologiske opplysninger, som kan ses i registeret (registrer «stabilitet (Misme)»), i Meteo-linjen langs resultatruten og med Segni meteo-boksen på kartet.

- Stabilitet av Misme [5], Kapittel ̊ Misme binder feltet utenfor horisonten til en forbindelsesparameter: M = a(ge − 40 + b·ΔW), med a = 0,5 dB per N/km, ekvivalent gradient ge og termisk stabilitet ΔW, arbeidet med å heve luften på 1 km. Programmet beregner ΔW = g·(θ-θ0)/θ0 dz mellom jord og 1 km over, med θ potensiell temperatur; standardatmosfæren er ca. 56 J/kg. Begrepet som tilsettes i gevinsten, er 0,07 dB for J/kg utover standarden, begrenset mellom −4 og +6 dB, og teller bare der ingen kanalfanger båndet (gradienten er allerede i Bean- og Duttonindeksen). Kalibreringen er midlertidig: den må verifiseres med forholdet (nr. 14).
- Fordeler og oppover luft [19]. Moler og Holden, på ruter på 125-305 km til sjøen ved 1365 og 9380 MHz, fant det høyeste signal på ca. 2,5 dB i gjennomsnitt med luft som kommer ned den med luft stigende, og i et tilfelle en forsterkning på ca. 20 dB i 3 timer i begynnelsen av underlaget, etterfulgt av en reduksjon på 22 dB når luften returnerte til å konvergere. GFS gir vertikal hastighet til 850 og 700 hPa. Hvis luften på begge nivåer faller mer enn 1 cm/s og det er en reversering eller en skarp dråpe i den potensielle brytingsindeks K (N rapportert adiabatisk til 1000 hPa, som fremhever den tørre og varme luft som faller fra topp [5]), tilsettes 1,5 dB; dersom luften stiger mer enn 5 cm/s dersom de tar av 2.
- Scirocco [20]. Varm og tørr luft fra Sahara over friskere havluft gir svært sterke inversjoner fra det østlige Middelhavet til Gibraltar. S-tegnet vises hvor vinden kommer fra 100-200° med minst 7 m/s og temperaturen er minst 16 °C på Middelhavet. Det er bare en indikasjon: gevinsten bestemmer lagene i profilen.

Uten en ledning som fanger båndet, overstiger den totale gevinst ikke 16 dB, enden av det gule: rettelsene gjør mer tydelig de sterke lag, men ikke passerer dem gjennom kanaler (rød og lilla forblir til kanalene).

- Persistens (fra 90°C). De største åpningene kommer etter gode høytrykksdager (VHF/UHF DX-bok; Biancomano og Leyshon 1998, regel på 12 timer; rapporter fra 29/12/2021–2/2022 vokser fra den første til den fjerde dagen). For hver celle teller programmet timene til de foregående 24 med gevinst på minst 13 dB og legger til opptil 2 dB i forhold, kun der gevinsten allerede er minst 10 dB. Signalberegningen bruker gjennomsnittet langs ruten.

Hvordan lese tegnene på kartet (Endre værtegn; fra ICAO er symbolet stort dobbelt og passerer med musen over et tegn vises en tegneserie med forklaring og verdier av cellen):

| Sign | Farge | Hva betyr det? | Effekt på trope |
|---|---|---|---|
|  ↓  | grønn | subsidens: luftdråper (anticyklon), varme for kompresjon og tørr, styrker reversen og holder den fast | gunstig, +1,5 dB |
|  ↑  | rød | uphill luft (front, lavt trykk, konveksjon): blander lave lag og bryter inversjoner og kanaler | ufordelaktig, −2 dB |
|  S  | oransje | Syrup: varm og tørr luft fra Sahara over frisk sjøluft | gunstig spor, ingen rettelse: bestemme lagene |

Et område fullt av grønne ↓ under en antisyklon er det klassiske tegn på en hard åpning; røde ↑ piler langs ruten sier at lagene bryter, selv om fargen på cellen fortsatt er god.

Weather Corrections-boksen slår av disse rettelsene for å se modellen på 1.2.

Validering (nr. 14) på 593 forbindelser til 144 MHz mellom 29. desember 2021 og 2. januar 2022, sammenlignet med de samme ruter og to uker senere, er separasjonsindeksen (0,5 = ingen, 1 = perfekt) 0,79 uten rettelser og 0,91 med rettelser (før taket ved 16 dB). Den samme sammenligningen viser den viktigste grensen: kanalen på havet i lav høyde, som i de dager førte signalene mellom Campania og Liguria, er ikke synlig på nivåene i GFS.

## 9 ter. Nyhet»: 2 estimater, tak, høyt trykk, sjø, stasjoner, rygger

Forsvarlig og aggressiv estimat. Forsterkningen fra gradienten vokser fra 0 dB til normalgrensen opp til 10 dB til terskelen for super-brytning. I det 1000-850 laget er den forsiktige terskelen for Bean og Dutton (100 N/km); den aggressive terskelen er den klassiske superrefraksjonstrskelen på 79 N/km (k 2; P.453 bruker −100 N/km i den første 100 m), som med k50 = 157/(157 − ΔN) er ≈ 2 (k = 2,5 tilsvarer ca. 94 N/km). Punktpunktberegningen viser de to tapene flankert; med en kanal som fanger bandet sammenfaller. Kartet bruker forsiktighet.

Attisk på 2500 m. Veier og kanaler søkes bare opp til 2500 m over bakken: jo høyere antenner av amatørradioer ikke utnytter dem. Med 1500 m mistet valideringen et separasjonspunkt og 4% av tilkoblingene over 16 dB, fordi om vinteren er inversjonene fra subsidensen ofte mellom 1500 og 2500 m.

Høyt trykk utvidet. +1 dB hvor minst 7 av de 9 cellene rundt har redusert trykket til havet på 1020 hPa eller mer og vinden er svak i de lave lag (10 m under 5 m/s, 850 hPa under 8 m/s), bortsett fra stigende bevegelser.

Havvekt. I punktpunktberegning multipliseres gevinsten av lagene med 0,8 + 0,4·μ1, hvor μ1 er faktoren for ITU-R P.452 (eks. 51) på den kontinuerlige strekning av lengre land: 1 på det åpne hav, liten med lange landstrekninger.

stasjoner og utført. Når en kanal som fanger båndet dekker bare en del av linjen, sammenlignes andelen av hver antenne med basen og toppen av kanalen i begynnelsen og slutten av den dekkede seksjon; forsterkningen multipliserer med 0,5 + 0,5 √(-ΔhTX/300)·e^(-ΔhRX/300)), med Δh avstanden i meter ut av kanalen. Med kanalen på nesten all rute er koplingen av § 10.

Lag og rygger. Dersom toppen av grenselaget til GFS (grunnhastigheten til den høyeste grenselagets høydemodell) overstiger fjellryggene på ruten (maksimum lokaler over 300 m, hvis det høyeste overstiger 500 m), passerer laget over fjellene uten å bryte: +1,5 dB for fraksjonen av dekkede rygger. Det er observasjonen av IT9GSF på åpningene fra Sicilia til Tyskland med gunstige Tyrrenske.

Nivåer nær bakken på havet. Med NOMADS-kilden laster programmet også ned overflatetemperaturen (på havet er SST), temperatur og fuktighet på 80 m og i laget 30-0 hPa over bakken. På havpunkt (modellhastighet under 5 m) tilsettes disse nivåene til profilen, under det første trykknivået, for å se kanalen på 100–200 m at trykknivåene ikke løses. På jorden er ikke brukt; natt og dag lag er ennå ikke gyldig. Open-Meteo gir kun overflatetemperatur.

Fordampingsrørledning. Fra SST er fra temperatur og fuktighet til 2 m estimert δ-høyden av fordampningskanalen med den nøytrale logaritmiske profil (som i modellen av Paulus og Jeske, uten å korrigere stabiliteten): luften til håret på vannet er mettet til SST (98% for saltet), derfor

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

begrenset mellom 0 og 40 m. For å fange 144 MHz ville det ta ca. 180 m (Kerr), så ved 144 MHz fordampningskanalen forsterker liten; fra 432 MHz opp, med lave antenner på havet, mye (nr. 11 bis). Angi parabolisk ligning og i linjekorreksjonene [9].

Dagens tid (besøk). Programmet beregner høyden på solen på hvert punkt. Fra dag til dag på jorden, med solen over 15° og begrenser lag over 800 m eller vind over 5 m/s, advarer jordkanalene omformes; om natten, med sol under -3°, vind under 3 m/s og begrenser lag under 300 m, advarer at med rolig himmel kan utføres ved bestråling, som faller etter soloppgang. Ikke på havet. For nå er de oppdaget, ikke tall: December validering har ikke nok sommerdager til å kalibrere dem. Dette er to punkter som forfatteren mener er viktig fra daglig observasjon.

Normal profil CRPL (alternativ). I stedet for 40 N/km fast den normale reduksjon følger den eksponentielle referanseatmosfæren CRPL: N(t) = Ns·e^(−c·t), med −N i det første km = 7,32°e^(0,0005577·Ns) (Bean og Thayer 1959). Med våt luft (Ns høy) er normalen brattere og tjener en sterkere gradient for å gi gevinst; i høyden er det søtere. Det viser seg dårlig til validering sier det hjelper.

## 9 quater. Kontrast luft- og lavhav: Adriaterhavet (fra Portugal)

Radiobølger føler ikke havbunnen: de føler kontrasten mellom luften og overflaten av vannet. Dypet teller fordi det bestemmer hvor raskt sjøtemperaturen følger lufta.

Adriaterhavet er et hav. Gjennomsnittlig dybde er ca. 250 m, men det nordlige bassenget overstiger sjelden 100 m og Triestebukta er under 25 m; bare i sør nedover 1200 m. Et lag av vann så tynnt varmer opp og kjøler i løpet av noen dager, Tyrrenske i uker. Det er tre typiske situasjoner:

1. Vår og tidlig sommer, gunstig. Havet er fortsatt kaldt, selv for ferskvannet i Alpine og Po elvene; det kommer varm og tørr luft fra sletten eller Balkan. Varm luft over kaldt vann danner en reversering på havet (adveksjonsrørledning): det er den klassiske tilstanden for åpningene mellom Italia, Slovenia og Kroatia.
2. Høst og vinter med bora, ufordelaktig. Kald luft over et varmere hav: det lave laget blir ustabilt, blander og kanalen bryter.
3. Etter en bora, sjanse. Bare fordi havet er lavt, en bora kjøler det noen grader på noen dager. Hvis du så går inn i en antisyklon med varm luft, er lufthavskontrasten sterk og kanalen er mer robust enn vanlig.

Adriaterhavet er også en lukket kanal mellom Apenninene og Dynastiet, mindre enn 200 km bredt: sjølaget forblir begrenset, og rutene langs aksen (Apulia–Venice–Trieste, ca 700 km) forblir alle på havet, den beste betingelsen for en lang kanal.

Hva programmet beregner. På havpunktene, med værrettinger på og boksen «Contrasto aria-mare»:

| Tilstand | Korreksjon |
| --- | --- |
| potensiell temperatur ved 925 hPa (eller 950) over SST på 4 K |  |
| Utover SST fra 7 K | +2 dB |
| med luft fuktig ved 925 hPa (over 80%) | −0,5 dB på disse bonusene |
| kjølt sjø på 1,5 °C eller mer i 72 timer før, med gunstig kontrast |  |
| varmere luft sjø ved 2 m 2 ° C (blanding) | −1,5 dB |
| varmere hav på 4 ° C | −3 dB |

Den totale korreksjon forblir mellom -3 og +3 dB og uten kanal forblir forsterkningen under det gule taket. Terskelverdiene er temporære: I standardatmosfæren er den potensielle temperaturen til 925 hPa høyere enn sjøen på ca. 2–3 K, så indikerer 4 K allerede en revers.

Minnet om SST. Modeller holder sjøtemperaturen nesten jevn under forutsigelse. Den nylige reduksjonen er avledet fra analysen av de tre dagene før (Open-Meteo, kun overflatetemperatur, kun havceller): maksimalt 72 timer før minus den aktuelle verdien. Hvis tjenesten ikke svarer, gjelder ikke minnebonusen.

Grenser. SST av modellene under kysten og i det øvre Adriaterhavet er grov; den kalde pennen av Po, for eksempel, løses dårlig. Batimetry går ikke inn i beregningen: kildene gir alltid SST, som allerede utgjør effekten av havbunnen. Luftsjøkontrasten overlapper delvis i slutten av Misme stabilitet (§ 9 bis); av denne grunn er bonusene små. Terskelverdiene vil gå tarat med korridorene på stedet og QSO gjennom Adriaterhavet.

## Ni quinquies. Dybde vær: kald luft på bakken, varmt hav og krok til lagene i høyde (fra 1.6.0)

GFS har celler på ca. 25 km og få nivåer i nærheten av bakken: den ser ikke den kalde luften som dannes i en rolig og rolig natt rundt stasjonen, eller den sanne forskjellen mellom luft og sjø langs kysten. Med den --i-dybde metoden (ICON/AROME, METAR - boksen, ber beregningen av ruten om noe mer.

Data. På de to ytterpunktene og i 2–4 mellompunkt (i henhold til lengden) spør programmet Open-Meteo de fine strikkemønstre, fra den meste til den bredeste: AROME HD di Météo-France (1,3 km, Frankrike og Korsika), ICON-2I di ItaliaMeo-ARPAE (2,2 km, Italia), ICON-EU del DWD (7 km, Europa). Det tar temperaturen til 2, 80, 120 og 180 m, Dugg, vind til 10 m, overflatetemperatur (på havet er SST) og trykk. Den nærmeste flyplassen er METAR (aviationweather.gov, NOAA), hvis det er innen 40 km og med mindre enn 200 m høyde: temperatur og dugg observert, på stasjonens andel (−6,5 K/km og −2 K/km), erstatning for modellen på 2 m. Dataene holdes i 30 minutter; i historiske tilfeller spør de ikke.

Kald luft til bakken ved ekstremene. Med den spesifikke fuktighet på 2 m holdt konstant (prudent hypotese) beregner programmet brytningsgradienten mellom 2 m og det høyeste tilgjengelige nivå (180, 120 eller 80 m) og, hvis M faller, underskuddet og den maksimale fanget bølgelengde (Kerr).

| Betingelse til den ekstreme (antenna inne i laget) | Korreksjon |
| --- | --- |
| inversjon (varm luft minst 1 K) med jordkanal som fanger bandet | +3 |
| inversjon med super-brytning (dN/dh ≤-79 N/km) |  |
| antenne over baksiden eller ingen omvendt |  0  |

Totalt av de to ekstremene er på det meste +4 dB. Ved 144 MHz en reversering på 100–200 m fanger bandet sjelden (det ville tjene et sterkt underskudd): det styrker vanligvis bare brudd. Foreløpige verdier som skal kalibreres med flekker.

Hoteste hav i luften. Om vinteren, på en kyst som Tyrrensk kyst, er havet (16–17 °C) ofte varmere enn luften (10–12 °C). Den kalde luften over varmevannet varmes fra bunnen, blir ustabil og blander: på marine luftveier forsvinner kanalene til bakken og fordamping. Et lag i høyden (f.eks. en subsidens reversering ved 950-925 hPa) gjenstår. Av denne grunn er luftvannsstraffen i § 9 kvadrat (−1,5 og −3 dB) kun gyldig for lagene nær bakken; for et lag med basen mer enn 150 m fra bakken fjernes ingenting, både på kartet og i beregningen av ruten. I beregningen av behandlinger av avfallsluften− hav kommer fra de fine modellene, og resultatet sier det klart: -det varmere havet av luften på 6 ° C: på marinekanalen røres luften, ingenting som bæres til bakken eller fordamping; telles bare laget i høyden".

Jeg fester til et lag i høyden (kritisk vinkel). Et forhøyet lag bringer bare signalet som kan komme inn. En horisontal partiradius fra en antenne når Δ meter høyere med en vinkel på ca. √(2Δ/ae), med ae ≈ 8500 km; kanalen holder den dersom vinkelen ikke overstiger den kritiske vinkel √(2·deficit·10−6). Den maksimale frigjøring mellom antenne og lag:

Δmax = ae · underskudd · 10−6 ≈ 8,5 m for hver M-underskuddsenhet

Med et underskudd på 20 M kommer signalet inn dersom antennen er innenfor ca. 170 m fra lagets basis. Beregningen bruker Δmax i to punkter: i kanalen på hele seksjonen (§ 10) koplingen teller kun avkoplingen utenfor Δmax (3 dB + 1 dB hver 10 m mer); i den delvise kanalen er faktoren på stasjonene 0,3 + 0,7 √(fT·fR), med f = e^(((distacco − Δmax)/200 m). Hvis ingen av de to antennene kommer til laget, signaliserer resultatet det: svak kopling, usannsynlig åpning med mindre laget senker ned mot kysten eller med en antenne i høyde (se "fjellvei", § 10 bis).

Denlocallokale metoden" av resultatet viser modellene som brukes, METAR, reverseringen til de to ytterlighetene, kasteluft-sjøen og koblingen. Boksen kan slås av for å returnere til beregningen av 1,5.

## 10. Oppført på hele ruten

Hvis laget fanger båndet på minst 80% av fraksjonen som brukes og stasjonene ikke er i sikte, beregnes også tapet i kanalen: fri plass, pluss kopling av antennene (3 dB dersom de er inne i kanalen, mer hvis de er over eller under), pluss gjenværende demping γd = 5·10−5·ae·f^(1/3) dB/mrad av ITU-R P452. Hvis det er mindre enn tap uten trope blir forventet tap. [6]

Et bånd forblir i kanalen bare dersom dens bølgelengde ikke overstiger λmax = 2√2·(2/3)·(ΔM·10−6)·d (Kerr, eq. 17 [11]). For dette kan samme lag fange 23 cm og 70 cm, men ikke 2 m. Men grensen er ikke netto: Kerr advarer om at selv bølger flere ganger lenger lider mye av kanalen, og Hepburn og VHF / UHF DX Book snakker om -sfæriske - kanter og -forfalskende - kanaler. Fra Perjeta bruker programmet en myk kanal: hvis λmax er mellom λmax og 3·λmax, går forsterkningen gradvis fra 15 dB (λ = 3·λmax) til den fulle kanalforsterkning (λ = λmax), med faktoren s = (λmax/λ − 1/3)/(2/3). I så fall er kanalfargene tillatt. Loggen og Meteo-linjen langs ruten indikerer punktene med myk kanal.

## 10 bis. Via Monte

Når korrespondenten lukkes bak horisonten, søker programmet den beste retningen for å peke antennene: den belyste skråningen sprer signalet som et radarmål. Den gjør horisontens sirkel hver 5. (unntatt ± 15° rundt korrespondenten) og i hver retning tar det opplyste horisontpunktet, over 100 m og mellom 1 og 60 km. Et raskt estimat (gratis rom, bitaktisk konvertering og 10 dB for hvert nivå i horisonten fra diffuseren til korrespondenten) velger de 4 mest lovende, minst 15° hver fra den andre; for hver:

- behandle 1, stasjon → lettelse, i fri plass;
- behandler 2, relieff → korrespondent, beregnet som om relieff som overføres fra 10 m over toppen, med samme prediksjon (uten parabol likning);
- omdannelse med bistatisk radarligning, med CAS = σ0·A, σ0 = −15 dB (montert samtale i VHF/UHF) og A området belyst av R1 -strålen (opp til 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

Den "anbefalte punktlinjen" indikerer azimuten til den beste ruten, hvis den koster mindre enn direkte. Ved 144 MHz, med en lettelse på 20 km og en 15° yagi, koster fjellveien ca 45 dB mer enn den 2 ruten alene: det skjer bare når direkte er stengt av nabohindringer. Beregningen er brutto (±10 dB), spesielt for σ0.


Uten tap til fjellet (valg, fra Č). Med "Via monte uten tap opp til fjellet" boks fallet mellom stasjonen og diffraksjonspunktet anses som null: det er som å bringe stasjonen til toppen (antenne på 10 m over punktet, samme kraft, antenne og kabel). horisontrunden velger så punktet med den mest frie horisonten mot korrespondenten (i paritet, det høyeste) og resultatet viser ruten fra punkt til korrespondent, med signal og S/N, ved siden av det totale med diffusjonen. Det er en optimistisk grense: det står om retningen åpner når fjellet hever signalet godt, eller hvor å gå i bærbar datamaskin. Hvert punkt er gitt med ti-tegneren.

## 10 ter. Inngang til en fjern kanal

Hvis kanalen som fanger bandet begynner langt utover stasjonens horisont, må signalet komme. Programmet bringer signalet til utgangspunktet, midt i kanalen, for diffraksjon: langs Copernicus-profilen GLO-30 søker kanten med den høyeste Fresnel-parameteren (ITU-R P.526), med hevelsen av det tilsvarende land,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

mer demping på grunn av krumming av toppen (rundet hindring, P.526-16 § 4.2), med R-radius estimert fra Copernicus GLO-30 jord til ±1 km fra kanten,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(for m·n > 4 er formen 34b i anbefalingen). Barsis (NBS, 1963) målt på tre lange ruter utenfor et fjell (Colorado, Alaska, Europa) gjennomsnittlig tap 10-20 dB høyere enn den ideelle kanten til Fresnel-Kirchhoff: avrundingen forklarer mye (Barsis og Kirby, 1961: Pikes Peak med en radius på rundt 11.5 km). Resultatet sammenlignes med diffraksjon på glatt sfærisk jord; det er det verste. Deretter beveger signalet seg i kanalen: fri plass på hele ruten, gjenværende demping av P.452 på seksjonen i kanalen og koblingen av den tilsvarende (3 dB inne, 1 dB hver 10 m utenfor). Hvis dette tapet er lavere enn det forventede tapet, blir det mekanismen (" fører (innført ved diffraksjon)"). Det er forfatterens forutsetning for italiensk geografi: med et nærliggende hinder godt under linjen, er negativ og inngangen koster lite; med en dorsal front koster 15-30 dB.

## 10 kvater. ITM (Longley-Rice) og utgang fra kanalen

I henhold til NTIA/ITS (Longley and Rice, ESSA ERL 79-ITS 67, 1968; Hufford, Longley og Kissick, NTIA 82-100, 1982), oversatt til C# av den offisielle koden til den amerikanske regjeringen, som er fri fra rettigheter. Oversettelsen gir de samme tallene som originalen: Automatisk sammenstilling sammenligner det hver gang med NTIA C++ koden på fem test tilfeller (ned under 0,01 dB).

ITM beregner tapet i normal atmosfære på den virkelige profilen Copernicus GLO-30: sett med refleksjon fra bakken, diffraksjon (spigol og sfærisk land veid på ruiteten av jord Δh, det er forskjellen mellom 10. og 90° percentilen av kvotene rundt rett av minste kvadratene) og troposcatter. Ground reaktivitet reduseres til den gjennomsnittlige delen av ruten, $N_s = N_0\,e^{-h/9460}$, og gir krumningen av det tilsvarende land,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

Programmet bruker radioklimaet på den valgte ruten som i § 10 kjønn (fram til Swiss alltid det tempererte havet, med N0 320 på bakken og 350 på havet), med N0 fra den gjennomsnittlige reaktiviteten til stedet (sol εr 15, σ 0,005 S/m; sjø εr 81, σ 5 S/m), horisontal polarisering og variabilitet over tid uten det sted (profilen er kjent). Det viser tapet overskredet i 50% av tiden og den du har i 10% og 1% av den beste tiden. ITM modellerer ikke kanalene: dens variasjon over tid er statistisk, etter klima. Den tjener som en annen beregning av baseline ved siden av P.452; forskjellen mellom de to gir en ide om usikkerhet.

Den andre bruk er den endelige strekning etter en kanal som slutter før den tilsvarende. Ved utgangspunktet plasseres en virtuell antenne halvveis gjennom kanalen og ITM beregner target opp til det tilsvarende, som overskudd over det frie rom ved 50% av tiden. Totalt tap er

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

hvor en TX er koblingen av antennen (3 dB inne, 1 dB hver 10 m utenfor) hvis kanalen starter i nærheten, ellers inngangsdiffraksjon av § 10 ter. Det er grensen som forfatteren har gitt seg selv: kontinuitet i laget pluss, i det meste restdempelse. Hvis det er lavere enn forventet tap, blir det mekanismen (" leder (eksit og slutttrakt ITM)").

## 10 quinquies. Fordypning: øyer, strairs og jord-havet utsettelse

Et eksempel fra Napolibukta (Anacapri, JN70CN) til det vestlige Middelhavet viser hvor rutene krysser øyene:

| Destinasjon | Azimut | Hvor det krysser øyene | Obstacle |
| --- | --- | --- | --- |
| Barcelona |  279°  | nord for Sardinia (Gallura) til 41,05° N, mellom 420 og 490 km | ca 30 km sør for Bocche di Bonifacio; Limbara (1359 m) rundt 20 km fra linjen |
| Bocce di Bonifacio |  282°  | nær 41,3° N | ca 11 km |
| Marseille |  296°  | Sentral Korsika ved 42,2° N | fjell opp til 2700 m: en kanal under 2 km det avbryter |
| Valencia, Balearikk |  260–265°  | Sardinien | interne lettelser |

For Barcelona er det nok å peke på 282° i stedet for 279° fordi aksen passerer fra munnen: 3., inne i strålen av en normal yagi.

Er munnen en streng? For de lave kanaler, under et par hundre meter, ja: Øyene er muret og over jorden, på dagen bryter oppvarmingen. Striden i seg selv er bred nok: ca. 11 km, mot en første sone Fresnel mindre enn en kilometer til halvparten av en 1000 km rute i 144 MHz. Problemet er været. Munnene er en trakt for vinden: mager og mistral akselererer og fjerner det lave laget. Ofte er passasjen åpen som geometri, men forstyrret som atmosfære. Med en jevn antisyklon og liten vind kan i stedet være den gode passasjen.

Jordvannsforskjell. De teller. En kanal som dannes på den Tyrrenske kyst blir avbrutt: signalet kommer ut fra kanalen (seksjonen etter utgangen, § 10 kvater) og må vende tilbake til en annen kanal på sjøen av Balearene og betale igjen koplingen. Kanalene i høyde, over 1500 m, passerer over Gallura uten å innse det; for det sentrale Korsika gjelder ikke.

I praksis: Hvis ruten krysser en fjellet øy, prøv en viss grad av rettelse mot strekket av fritt hav, men ikke stole på banen med sterk vind i smal.

## 10 sex. TN101 radio klima og tidsvariasjon (fra 1.3.5)

TN101 § 10 [25] beskriver hvordan tapet av en rute utenfor horisonten varierer i løpet av den lange perioden rundt medianen, med forskjellige kurver ved klima: Y(q)-funksjonen sier hvor mange dB tap faller i q% av den beste tiden. ITM inneholder disse kurvene for syv klima. Klimaet teller mye: på havet i det tempererte marine klima, på 144 MHz, i 10% av tiden du tjener mye mer dB enn på land i kontinentalt klima, fordi kanalene er hyppigere.

Programmet løser ikke klimaet lenger: det velger det for hvert mellompunkt, så det fungerer over hele verden og ikke bare i Europa. Last ned fra Open-Meteo [26] tre års daglige verdier av ERA5 reanalyse (temperatur, fuktighet og jordtrykk, regn) for cellen på 0,5° av det gjennomsnittlige punktet, en gang bare; verdier forblir i Data/CLIMA. Restaurering av jorda

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

dag for dag, deretter det årlige gjennomsnittet og utflukt mellom månedlige gjennomsnitt, gjennomsnittlig fuktighet og årlig regn. Reglene følger beskrivelsene av klimaene i TN101 § 10.2; grensene mellom det ene klimaet og det andre er et kriterium for forfatteren:

- over 60° av breddegrad: kontinental herdet ( TN101 har ingen kurver for polar klima);
- mindre enn 250 mm regn per år og gjennomsnittlig fuktighet under 50%: ørken (Ns typisk 280);
- innen 20° fra ekvator, Ns på minst 350 og utflukt opp til 30: ekvatorial (Ns typisk 360);
- innen 32° og utflukt av minst 60: subtropisk kontinentalt, det vil si monsuner (typisk utflukt 60–100);
- mellom 10° og 32° med Ns på minst 340: subtropisk marine (Ns typisk 370);
- begge horisonter på havet, over 20°: marine herdet på havet (det er definisjonen av TN101);
- utflukter opp til 30 nær havet (sjø på ruten eller gjennomsnittlig fuktighet på minst 75 %): temperert hav på jorden;
- ellers temperert kontinental (vanlig utflukt 20-40).

N0 for ITM er gjennomsnittlig redusert til havnivå, N0 = Ns·e^(t/9460). Uten nettverk bruker du en reserveregel med breddegraden alene og sjøfraksjonen, og linjen sier det.

Tester med data ERA5 2023-2025: Capri Ns 339 med utflukt 45 (kontinental herdet på land, hav temperert på havet når begge horisontene er på havet); London 327 og 16 Wien 319 og 24 Abidjan 381 og 11 (kvatorial); Miami 365 og 36 (subtropisk ektemann); Delhi 337 og 82 (subtropisk konkontinental); Riad 278 og 37, 90 mm regn (sertifisert). I Chile: Antofagasta 341 og 19 (subtropisk søm: kysten av Atacama, med nesten fast Stillehavsinversjon), Calama 232 på bakken, 2257 m, 14 mm regn (desert), Valparaíso 331 og 11 (tempert stjerne), Punta Arenas 313 og 5 (tempert søm).

Linjen "Radio-klimaet ( TN101)" viser klimaet, grunnen til Ns med halvparten av utflukten og Y: hvor mange dBs tjener på 10 % og 1% av tiden og hvor mange tap i 90 %. Det er langsiktig statistikk og forblir separert fra prognoser: det forventede tapet følger i dag med GFS-profilene, og summerer de to tingene vil telle to ganger den samme unormale utbredelsen.

## 10 septies. Pålitlighet av prediksjon og verifikasjon med radiosonger (fra 1.4)

Radioson sjekker. GFS ser kanalene mindre bra enn det ser ut til: dens vertikale oppløsning nær bakken er rundt ti meter, og laget i en omvendt er ofte tynnere. For å vite hvor mye å stole på modellen her og i disse dager sammenligner programmet den med de virkelige radiobølgene til nærmeste stasjon, fra arkivet IGRA v2 av NOAA [27] (offentlig domene):

- tar fra listen over stasjoner den nærmeste aktive innenfor 600 km (for Capri, Practice of Mare, ITM00016245);
- laste ned gjeldende årsfil (oppdateringer hver dag) og holder lanseringene av 00 og 12 UTC siste 15 dager;
- For hver lansering stammer reaktivitet N nivå etter nivå (med fuktigheten eller depresjonen av duggpunktet), høydene på nivåene som ikke har dem med ipsometrisk ligning som starter fra stasjonens høyde, gradienten på det første km og den sterkeste kanalen under 3000 m (M som faller med andelen på minst 2 enheter);
- Last ned fra tjenesten av historiske prognoser for Open-Meteo [15] GFS-profilene til samme tidspunkt og analyser dem med samme prognosekode;
- teller de observerte kanaler som GFS har sett, de manglende og falske alarmer, og gjennomsnittlig og firkantet avvik av gradienten.

Verifiseringen kjører i bakgrunnen til den første beregningen av en behandling, i det meste hver 12. time; filene forblir i Data/IGRA og tallene i beregningsregisteret. Radiosondemeldingene som kommer fra verdensværnettverket (TMP) har bare standard og signifikante nivåer: de svært tynne kanalene flykter også til dem, og sammenligningen sier fremfor alt om GFS er veldig feil på en eller annen måte.

Pålitelighet. Linjen " Tilknyttetability gir en høy, middels eller lav vurdering av forventet gevinst. Det er ikke en kalibrert sannsynlighet, som ville kreve års sammenligning med reelle lenker (§ 14), men en sum av poeng på hvordan uavhengige ledetråder (forfatterens kode):

| Adresse | Poeng |
|---|---|
| Avtale mellom modellene: gjennomsnittlig avvik mellom forventet tap og P.452 med kanalene, parabolisk ligning og mellom grunnlinjen og ITM | opp til 3 dB + 1; over 8 dB −1 |
| Forhåndsprognose | innen 24 timer + 1; mer enn 72 timer −1 |
| Fortsatt grunnleggerlaget på behandlingen | minst 70 % +1; under 30 % −1 |
| Beholdenhet av laget i nabotiden | minst 70 % +1 |
| Radiosonde verifisering | GFS bare minst 3 ganger ut av 4 + 1; mindre enn 1 i to −1; feil gradient på mer enn 15 N/km −1 (maksimum −1 i alt) |
| Live bekreftelse langs ruten (cluster, PSKReporter, APRS, FM-DX), bare for tiden | 1–2 par stasjoner +1; 3 eller flere +2; åpninger med forventet gevinst under 2 dB-1 |

Høy fra 3 poeng, gjennomsnittlig fra 0 til 2, lav under null. En levende bekreftelse teller som et par forskjellige stasjoner, i retning innen 20° fra rutens og med gjennomsnittlig punkt innen 150 km fra linjen, i den siste timen og en halv. For arkiver (§ 3 ter) er det ingen radiosonger eller live bekreftelser.

## 11. Sammenligning med ITU-R P.452

P.452-linjen anvender ITU-metoden for kanaler og refleksjon på lag (P.452 § 4.5 [6]) med ΔN-medianen til GFS i stedet for den klimatologiske og p = 20% som kalibreringskonstant, som i CSIRO [10] -studien. Det omfatter tap av empirisk kobling Alf under 0,5 GHz (ca. 28 dB til 144 MHz, 3,532 Det er bare en sammenligning: det forventede tapet forblir punkt 9.

Fra 1.4: P.452-18 komplett og verifisert. Sammenligningen bruker nå all den grunnleggende metoden i P.452-18 [29] (§ 4.1–4.6): fri plass med gass og flerveis, diffraksjon med det sfæriske land og Bullingtons profil på riktig glatt overflate for hindringer, troposcatter, kanaler og refleksjon på lag, og deres kombinasjon. ΔN og N0 kommer fra GFS og fra stedet i stedet for ITU-kartene. Koden er verifisert med de offisielle testtilfellene i ITU-studiegruppen 3 (samlet i prosjektet Py452 [29]): på de 194 tilfeller opptil 2 GHz uten å oppsluke bakken er gjennomsnittsavviket på det totale tap 0,06 dB, den maksimale 0,54 dB; diffraksjon 0,10 dB i gjennomsnitt, troposcatter 0,002 dB. Verifiseringen har korrigert to feil i de tidligere versjoner: koblingstiden for kanalene benyttet frekvensen i MHz i stedet for i GHz (ca. 60 dB for mye, kompensert andre steder), og diffraksjonen gikk fra kvoter av den glatte overflate som allerede er begrenset, med feil opp til 15 dB på visse profiler.

ITM (§ 10 quater) har også blitt sammenlignet med NTIA [30] (punktpunkt): de fem delene av den offisielle filen gir de samme verdiene til dB-cent.

## 11 bis. Parabolisk likning (fra 1. 000)

Den parabolske likningslinjen er en fjerde beregning, bare av sammenligning, laget som profesjonelle programmer for kanalene (PETOOL; bølgepropagasjonsrammen til M. Lytaev, MIT-lisensen): i stedet for å beregne gevinsten fra lagene, forløper den bølgen langs ruten med split-trinn-metoden til Fourier i den modifiserte M-brytningsprofilen til GFS, tatt fra prognosepunktet nærmere hver avstand. GFS-nivåene legger til de estimerte hoppene i de potensielle kanalene (beregnet A, 50 m i det halve laget). Jord Copernicus GLO-30 går inn i trinn (under bakken feltet er null), jorda er leder og antennens stråle er en gaussisk med den estimerte åpning fra gevinsten. Beregningen ser kanalene, de som mister, diffraksjonen og koplingen av antennen; den ser ikke troposcatteren, som tilsettes fra hverandre. Neste er 'profilkamp': det samme med standard atmosfære mindre den med forventet profil.

Fra

- Utbreieren er i bred vinkel, med den nøyaktige fasen av det frie rom:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- bunnen på havet og kystsletten i nullhøyde reflekterer med koeffisienten av Fresnel i horisontal polarisering, εc = εr − j·60·λ·σ (sjø εr = 81 og σ = 5 S/m; land 13 og 0,006 S/m), i den klare vinkel av ruten:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- havets grovhet reduserer den konsekvente refleksjon i henhold til Miller og Brown, med den effektive høyden av bølgene fra vinden til 10 m (σh = 0,0051·U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- På havet omfatter profilen M fordampningskanalen (nr. 9 ter) med den nøytrale logaritmiske profilen:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Den tester med prototypen (10 m antenne på havet, gevinst på standardatmosfæren på 100–300 km): med δ = 10–30 m gir fordampningskanalen 1–3 dB til 144 MHz, 8–37 dB til 432 MHz og 21–66 dB til 1296 MHz. Ved 144 MHz i horisontal polarisering reflekterer havet nesten som et metall (cirka mer enn 0,99 til noen få tiendedeler) og grovhet teller lite: den nye bunnen endrer noen få tiendedeler av dB; den teller mer fra 432 MHz opp.

Grenser: Over jorden forblir den vertikale profilen til GFS-nivåene, så de tynne kanalene forblir usynlige; bakken ved trinnene er omtrent; strålen forblir innen 6.

## 12. antenner, signal og støy

- Yagi DL6WU: gevinst 9,4 + 7,8·log10(boom/λ) dBd (2,35 dB for dobbel boom, DL6WU måler på VHF Communications 3/182), pluss 2,15 for dBi [12].
- EIRP = effekt − kabel + TX gevinst.
- Signal mottatt = EIRP − forventet tap + RX gevinst − RX kabel. S-meter IARU: S9 = −93 dBm, 6 dB per enhet.
- Ekstern støy i henhold til ITU-R P.372 [13]: galaktisk (Fa = 52 − 23 log f) mer kunstig i henhold til miljøet (by, bolig, landlig, rolig landlig) eller en håndskreven antennetemperatur.
- Tsys = Ta + Tpre + [290(Lc − 1) + 290(Fr − 1)·Lc] / Gpre til terminalene til antennen (Friis formel). Fra 1.3.5 har mottakerstasjonen alltid en forforsterker, fast parameter: støyfigur 0,8 dB (Tpre = 59 K) og forsterker 20 dB. Bak det er kabelen (tap Lc) og radio, med grunnleggende Fr-støy nummer 6 dB. Med 1 dB kabel- og radiobidrag faller fra ca. 1160 K til 12 K: støyen bestemmer himmelen, miljøet og preampen. Gevinsten på 20 dB er en typisk verdi valgt av programmet.
- S/N i SSB, CW og FT8 i bandet på hver måte, sammenlignet med terskelsettet.
- Sannsynligheten for perioden (fra ICAO): avans innen timen er en normal fordeling av S/N rundt gjennomsnittlig timeverdi. Bray (QST, november 1961, s. 39, på kurvene i Norton 1959) gir en amplitude på 13,5 dB over ca. 100 miles, dvs. ca 7 dB under og 7 over gjennomsnittet, som faller nesten rett under 100 miles (3,5 dB til 50 miles); for en \"fast\" link tar 7 dB fra budsjettet. Tar ±7 dB som ±2CAS: CAS = 3,4 dB over 160 km, proporsjonal med avstanden nedenfor. Sannsynligheten for at en periode overstiger grensen for veien er

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  med normal distribusjonsfunksjon: margin 0 dB = 50%, +3,4 dB = 84%, +7 dB («fast» margin av Bray) = 98%. Det inkluderer ikke usikkerheten i modellen, som er større.
- Digitale måter: S/N i 2500 Hz sammenlignet med terskelverdiene målt til 50% dekoding, uten tidligere informasjon (AP). FT8 −21 dB og FT4 −17,5 dB på hvit støy; når mekanismen er troposcatter, brukes terskelene med avanescens «medium breddegrad forstyrret», FT8 −18,6 dB og FT4 −15,2 dB [21]. B og C har tone 2 og 4 ganger bredere og med utvidelsen av den lille Doppler i 144 MHz troposfæren, den samme terskel. I flyspread Doppler kan overskride tonene i Q65 -60A (1,7 Hz): det er bedre 30B eller 15C. JT65A -25 dB [22]. AP-dekodingen (navnet på den allerede kjente eller slutten av QSO) gir omtrent 2 dB ekstra for FT8 og 1,5 til 2,6 dB for Q65; går ikke inn i terskelen fordi den ikke er gyldig for alle QSO. \"-24 dB\" -verdier som ofte leses for FT8 er grensen for WSJT-X-forhold eller AP-dekoding, ikke terskelen på 50%. Q65 Q65 Q65 [24]

## 13. Respons- og datatider

Hver beregning måler sin egen tid: GFS-profiler (nettverk, analyse, obligatoriske pauser på 20 s mellom partiene for Open-Meteo-grensen), Copernicus GLO-30-terreng (med nedlasting av rutene, 15–30 MB hver, bare første gang), beregning. Response Time-linjen oppsummerer dem; i registeret starter radene med TEMPI. Når du oppgraderer rutenettet, rapporterer registeret også GFS-løpet som brukes, når det ble tilgjengelig og hvor gamle dataene er.

Du kan også velge ICON-2I, modellen til byrå ItaliaMeteo og Arpae på Italia på ca. 2,2 km, gjennom Open- Meteo (modell italia meteo argae icon 2i, to løp per dag, 3 dager). Den dekker bare Italia og de nærliggende havene og har mindre lave nivåer av GFS (1000, 925, 850, 700, 500 hPa): for kanalene i høyden er ikke bedre enn GFS, men det fine rutenettet beskriver brønnkysten, øyene og havet på 2 m, det vil si fordampningskanalen. Variabler som en modell ikke har (strere grense, temperatur på overflaten...) fjerner seg fra forespørselen. Fra Č bruker den automatiske kilden kun NOMADS; Open- Meteo tjener hvis NOMADS ikke reagerer og i historiske tilfeller. Ved å oppdatere i seg selv - boksen (belyst av feil) er prognosen uklikket: ved åpningen, på hvert nytt GFS-løp på NOMADS (ca. 5 timer etter løpets tid) og når det synlige området kommer ut i mer enn en kvart fra rutenettet; på det meste et forsøk hvert 15. minutt, aldri med et historisk tilfelle.

Forespørsler på Open-Meteo har grenser per minutt, per time og per dag for hver internettadresse. De nedlastede profilene lagres på disken (Dati/cache-gfs) for hvert løp og hver modell: med samme løp, som endrer seg hver 6 timer, spør ikke poengene som allerede er nedlastet igjen. Med den automatiske kilden starter du fra NOMADS og Open-Meteo kun for manglende poeng; med Open-Meteo bare, på det tidspunktet eller daglig grense stopper du umiddelbart og sier når du prøver igjen. Historiske tilfeller er ikke cached.

## 14. Valider modellen

Forventningen bør sammenlignes med reelle forbindelser. Beregningsloggen holder hvert nummer; programarkivet holder annonser og dekodinger. For 432 og 1296 MHz, der punktene er få, trenger de rapporter fra operatørene: som gjorde tilkoblingen, på hvilket tidspunkt, med hvilket signal. Sammenlign i mange timer den forventede gevinsten med det målte signalet sier om terskelverdiene skal flyttes.

Testprogrammer som brukes til P.452 og ITM er i kildekodeverktøymappen; ITU-testtilfeller må lastes ned separat, fordi programmet ikke distribuerer ITU-data.

## Kilder

1. NOAA/NCEP, Global Prognose System (GFS), global modell på 0,25°, fire løp per dag.
2. Open-Meteo, prognoser API (open-meteo. com), gfs sømløs modell, variabler på trykknivå og racing metadata.
3. Copernicus DEM GLO-30 (ESA; WorldDEM © DLR e.V. 2010–2014 e © Airbus Defence and Space GmbH 2014–2018, levert som en del av Copernicus av EU og ESA), 1 andre bue, GeoTIFF-rammer på det åpne registeret over Amazon Web Services. Reserve: NASA/USGS Copernicus GLO-30 i Terrain fliser "skadi" av AWS.
4. ITU-R P.453, Radio brytningsindeks: formel og brytningsdato, med digitale kanalkart (studiegruppe 3, © ITU, personlig og ikke-kommersiell bruk).
5. B. R. Bean, E. J. Dutton, Radio Meteorologi, NBS Monograph 92, 1966: Tabell 6,5 og § 4.4.
6. ITU-R P.452-16, forutsigelsesprosedyrer for evaluering av interferens mellom stasjonene på jordens overflate ved frekvenser over ca. 0,1 GHz: § 4.2 (diffrasjon), eq. 45 (troposcatter), § 4,5 og eq. 49 (ledende).
7. ITU-R P.834, Effekter av troposfærisk brytning på radiobølgeutbredelse.
8. ITU-R P.525, Beregning av fri rom demping.
9. ITU-R P.526, utbreiing ved diffraksjon: ekv. 31 (cutcheon) og § 3 (sfærisk land).
10. B. Indermuehle, H. Suzuki, Tropospheric Ducting Prediksjon basert på GFS-modelldata hos Inyarrimanha Ilgari Bundara, CSIRO Murchison Radio-astronomiske observatorium, Publikasjoner fra Astronomisk Selskap i Australia, 2026 (arXiv 2608.12861).
11. D. E. Kerr, utbredelse av korte radiobølger, MIT Radiation Laboratory Series vol. 13, 1951: eq. 17 og 18.
12. G. Hoch DL6WU, «Ekstremelt Long Yagi Antennas», VHF Communications 3/1982, s. 130 et., fig. 1 (målt 432 og 1296 MHz i henhold til lengden av bommen).
13. ITU-R P.372, Radiostøy: galaktisk og kunstig støy for miljøet.
14. NOAAA/NCEP, NOMADS, GRIB filter av GFS 0,25° tid (nomads.ncep.noa.gov); WMO GRIB2-format, kompleks pakking med romlige forskjeller.
15. Open-Meteo, Historisk prognoser API (modellvarsel arkiv siden ca. 2021).
16. LukiBox, TropoLink, design av troposcatter ruter med P.617, NBS TN101 og ITM flankert (GitHub, Apache 2.0 lisens).
17. ITU-R P.617-5, forutsetningsteknikker og data som kreves for utforming av trans-horizon radio-relay systemer, 2019.
18. RSGB, VHF/UHF Handbook; DL2FZN implementasjon (andi-f/troposcatter på GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Tropopheric scatter utbredelse og atmosfæriske sirkulasjoner", Journal of Research of the NBS 64D, 1960, doi 10.6028/jres.064d.014: signal utover horisonten (1365 og 9380 MHz, på havet) og vertikal bevegelse av luften.
20. ARRL Håndbok 2022 (99a ed.), § 19.4.3–19.4.4: vær og troposeferisk utbreiing.
21. S. Franke, B. Somerville, J. Taylor, FT4 og FT8 kommunikasjonsprotokoller, QEX juli/august 2020.
22. W3SZ, terskelverdier for langsom digital modus ( JT65, JT9, QRA64) og valg av modus i henhold til utbredelse, 2019.
23. QST " Verden over 50 MHz", november 2022: åpning av 14–15. august 2022 mellom Manitoba og Kansas/Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Hurtigstartguide til Q65, 3 april 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss Predictions for Tropospheric Communication Circuits, NBS Teknisk Note 101, 1967 magasinutgaven: § 9 (troposcatter, F(θd), H0), § 10 og vedlegg III (radioklima og variabilitet over tid).
26. Open-Meteo, Historisk vær API (ECMWF ERA5 gjennomgang siden 1940; Copernicus Climate Change Service, CC BY 4.0 lisens).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrert Global Radiosonde Archive (IGRA), versjon 2, NOAA National Centers for Environmental Information, doi 10.7289/ V5X63K0Q (public domain): dataformat igra2-data-format.txt og stasjonliste.
28. FM-DX Webserver (NoobishSVK og samarbeidspartnere, lisens GPL-3.0) og offentlig liste over servere.fmdx. Org.
29. ITU-R P.452-18, Forutsigelsesprosedyrer for vurdering av interferens mellom stasjonene på jordens overflate ved frekvenser over ca. 0,1 GHz, 2023; testtilfeller i studiegruppen 3 (valideringseksempler), som samlet i I. Stevanovic, Py452 (GitHub).
30. NTIA/ITS, Uregelmessig Terrain Model (ITM) 1.2.2, referansekode og punktpunktstestsaker (GitHub NTIA/itm).
31. ITU-R M.1371, tekniske egenskaper for et automatisk identifikasjonssystem ved hjelp av tidsdeling multippel tilgang i VHF maritime mobilfrekvensbånd.
32. Kystverket, AIS-data åpen i sanntid, IEC-strøm 623220-1 på 153.44.253.27:5631, NLOD-lisens.
