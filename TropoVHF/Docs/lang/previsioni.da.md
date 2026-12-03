# Prognosevejledning

> Automatisk oversættelse af italiensk: i tvivlstilfælde er den italienske guide gyldig.

Fanebladet Prognose beregner i sig selv troposferformationen: et kort over indekset på det synlige område og signalet mellem sin station og en korrespondent. Denne håndbog beskriver alle data, hvordan de beregnes, og hvilken kilde de kommer fra. Tallene i firkantede parenteser refererer til kilderne i bunden; i programmet hver data af resultaterne har en tegneserie (simbolo i) med samme kilde og henvisningen til afsnittet.

## 1. Hvad han gør og hvad han gør

Forudsigelsen af GFS [1, 2] -modellens lodrette temperatur- og fugtighedsprofiler udleder luftlagets reaktivitet efter lag og anslår, hvor meget signalet vinder i forhold til en normal atmosfære. På ruten det tilføjer den virkelige jord (Copernicus GLO- 30 [3]), diffraktion, troposcatter, kanaler og modtager støj.

Det er ikke en foranstaltning. Det er et skøn over en vejrmodel med fjerne niveauer hundredvis af meter. Det tjener til at sammenligne situationer (i dag bedre end i går, 70 cm bedre end 2 m, dette behandler bedre end det), ikke at garantere en forbindelse. Punkt 14 forklarer, hvordan der skal indsamles dokumentation for at validere den.


> "Forformeringen kan ikke generaliseres, men undersøges i forhold til lokal morfologi".
> - Volker Grassmann, DF5AI, rapporteret af Flavio Egano, IK3XTV (Formering på 2 meter)

Det er princippet, der styrer pointpunktsberegningen: Hver rute beregnes på sin jord med sin horisont, sit hav og sine relieffer; kortet giver det generelle billede, behandler svaret.

## 2. Sprogkommandoer

- Band: 144, 222, 432, 1296 eller 2320 MHz (222 og 2320 fra 1.5.0). Kort og beregning bruger det valgte bånd. De 222 MHz er et bånd på kun region 2 (Americs). På 2320 MHz er antennegevinsten en yagi, så længe den angivne boom (formel DL6WU): for en lignelse du sætte boom, der giver den samme gevinst.
- Nu: markøren flytter prognosen fra nu til 72 timer foran, inden for 3 timer.
- Opdateringsprognose (synligt område): download GFS-profiler på et gitter på højst 240 punkter, der dækker det synlige kort. Gitterpitch (0,5 ° eller mere) afhænger af forstørrelse.
- Stop: Afbryd download eller beregning.
- Detaljer at vise (højre billede af kortet): tre niveauer, Essential, Normal og Complete, tænde en gruppe af kasser; hver boks kan derefter ændre sig i hånden. Kasserne er i tre grupper:
  - På kortet: isolinee del gain, også 3-7 dB (tracking), isobare, termisk inversion, vejr tegn S ↓ ↑, korrelationsgain / pression, zone med direkte visning (punkt 4, 5, 7 og 9 bis). Farverne bliver altid.
  - Ved beregning af signalet: alle linjer i beregningen, flad jordprofil, beregningslog og detaljeret fillog.
  - Korrektioner og levende data: vejrkorrektion (Misme, subsidence), luft-hav kontrast, inDybde vejr (ICON / AROME, METAR), sandsynlighed for ledning i gevinst (prova), medier med pletter (corridoi), APRS 2 m hopper og LoRa, ud over bjerget uden tab (punkt 4 bis, 9 bis, 9 quater, 9 quinquies, 9 sexies og 10 bis).
  - Essentiel holder kun isolines, vejr og medierettelser med pletter; Normal tilføjer isobare, inversion, vejr tegn, direkte visning, flad jord, luft-hav og APRS; Komplet tænder det. Niveauet ændrer kun, hvad du ser, og hvilke rettelser der indtastes: beregningerne forbliver de samme.
- Kilde til data og historiske tilfælde: hvorfra profilerne kommer, og hvilken dag du ser (punkt 3 bis og 3 ter).
- Min station og den tilsvarende: lokalisator, antenner, kraft, kabler, støj (punkt 7 og 12).
- Beregn signalet og dækslet i optik: de to beregninger på jorden (afsnit 8-13).
- Beregning log: hvert trin med de tal, der anvendes, også i Data / proguast- calcoli.log fil.

## 3. Fra GFS-data til profil

For hvert punkt på gitteret og hver time læser vi trykket på jorden, temperaturen og fugtigheden ved 2 m, vinden ved 10 m, højden af grænselaget, CAPE og temperatur og fugtighed i forhold til 1000, 975, 950, 925, 900, 850, 800, 700, 600 og 500 hPa. Fra 1.3.0 kan du også læse vinden til 850 hPa og den lodrette hastighed til 850 og 700 hPa (afsnit 9 bis).

Niveauerne beregnes med den ipsometriske formel og den virtuelle temperatur; niveauerne under jorden kasseres. For hvert niveau:

- N = 77,6 / T · (P + 4810 · e / T), med T i kelvin, P og hPa, og med mætningstryk af ITU-R P.453-14, eq. 9, med korrektionsfaktoren EF (omkontrolleret på den officielle tekst) [4].
- M = N + 157 · h, med h i km: den modificerede reaktivitet. Hvor M går derop er en ledning.

## 3 bis. Datakilde

Menuen Datakilde vælger hvor profilerne kommer fra:

- Automatisk (anbefales): GFS først fra NOMADIS [14], NOAA service, der distribuerer modellen: for hvert øjeblik programmet beder to udskæringer af området i GIB2 format og læser dem af sig selv; NOMADIS har ingen daglig grænse, kun én per minut, at programmet respekterer. Med brede net (fra 0,5 ° til over) det bruger 0,5 ° eller 1st filer hver 3. time, meget lettere. De punkter, som NOMADS ikke giver, eller alle, hvis NOMADS ikke reagerer, spørge Open- Meteo [2]. De to fjedre giver samme model og samme løb, så du kan blande i samme gitter.
- GFS fra Open- Meteo: Kun Open- Meteo, som i 1.2 (ved grænsen pr. minut forventes).
- GFS fra NOAA NOMADS: kun NOMADS. Langsommere at downloade (to filer i timen, et halvt sekund mellem den ene anmodning og den anden ikke at overskride NOAA grænse), men ikke forbruge Open- Meteo grænse.
- ICON- EU (DWD) og ECMWF IFS 0,25 ° fra Open- Meteo: andre modeller end GFS, som gælder i hele nettet og for ruterne. De ikke blande med GFS: sammenligne to modeller på samme tid er en enkel måde at se, hvordan prognosen er usikker. ICON- EU dækker kun Europa; ECMWF har ikke alle GFS-trykniveauer (de manglende niveauer hoppe) og kan ikke have grænsen lag.

Den anvendte kilde er skrevet i statuslinjen og i den første række af resultater (Datakilde), med hvor mange point der er kommet fra hver tjeneste, og hvor mange fra cachen. Diskcachen er adskilt af model.

## 3 ter. Historiske sager

Den Historiske Case menu gennemgår en dokumenteret åbning med Open- Meteo [15] arkiv GFS prognoser: kortet flytter til det område af sagen, bandet sætter sig selv og tidsmarkøren forlader fra den første dag i sagen. Ved at trykke på Opdatering prognose du downloade profiler af disse dage; signalet beregning fungerer som for den aktuelle prognose. Det tjener til at sammenligne modellen med, hvad der virkelig skete.

Det første tilfælde er den 14- 15 August 2022 fortalte i QST (November 2022, "The World Over 50 MHz" [23]): en åbning under et højt tryk mellem Manitoba og Kansas / Missouri, fra 144 til 1296 MHz næsten alle i FT8, med den canadiske rekord på 10 GHz på 1228,56 km i Q65 og signaler op til 1941 km. Det andet er åbningen mellem den 29. december 2021 og den 2. januar 2022 på Tyrrhenian og det vestlige Middelhav ved 144 MHz fra IC8TEM: første åbninger den 29 (op til 737 km), bredere 31 ( IT9GSF - EB5EA 1217 km), stor åbning den 1. januar mellem Italien, Sicilien og Spanien. For ældre sager (f.eks. september 2000) har Open- Meteo-arkivet ingen data. I arkivet er der ingen grænse lag højde: der er dens korrektion ikke finder anvendelse.

## 4. Indeks og farver

For hvert lag mellem to niveauer sammenligner programmet N drop med tærskelværdierne i tabel 6.5 i Bean og Dutton [5]: for eksempel mellem 1000 og 850 hPa et fald op til 60 N / km er normalt, over 100 N / km er super- refraktion. Et super- refraktionslag er 10-15 dB gevinst værd; en ledning, der fanger båndet fra 20 til 25 dB, ifølge underskuddet på M. Stærk vind på jorden, høj grænse lag og høj CAPE reducere gevinst, fordi de fjerner eller bryder lagene [5, § 4.4].

Farven er den anslåede gevinst i dB, med en fast skala lige i alle temaer:

| Gain | Farve | Betydning |
| 7 dB | Ingen | næsten normal atmosfære |
| 7-10 dB | blå | gradient over normal |
| 10- 13 dB | Grønne | super- brydningslag |
| 13- 16 dB | gul | stærkt lag, men uden kanal til bånd |
| 16- 18,5 dB | orange | meget stærkt lag eller for tynd kanal |
| 18,5-21 dB | rød | Conduit Trapping Band |
| fra 21 dB | Lilla | Stærk og dyb kanal |

Med displayboksen også 3-7 dB zoner mellem 3 og 7 dB, hvor noget bliver dannet, men forbliver under skalaen, kan du se med en lys grå aftapning; farver ændrer sig ikke. En punkteret rude afgrænser det område, der er dækket af sin egen prognose, og viser den maksimale synlige gevinst: hvis under 7 dB kortet forbliver uden farver, fordi atmosfæren er næsten normal, ikke fordi dataene mangler. Under download af et nyt klik på Opdatering prognose ikke afbryde det; at stoppe det der er Stop.

Farverne er uigennemsigtige til 82%, så baggrunden for temaet ændrer dem bare. Locator gitter og firkantede navne er designet over farverne. Hvor din forudsigelse ikke er der, men Hepburn eller F5LEN give 5 eller flere skak kort vises med farven på denne kilde.

Kortet dømmer alle punkter alene. Beregningen af signalet kontrollerer i stedet, at laget er kontinuerligt langs ruten (afsnit 9): En rute, der krydser meget gul, kan give mindre end kortet får dig til at tænke.

## 4 bis. Spot- mediad- prognose: korridorer (fra 1.3.3)

Forfatterens kriterier: Et link alene må aldrig tegne en kanal. En isoleret og kort modtagelse kan være spredningen af et transiterende plan (APRS-pakken er meget kort), en åbning af et par minutter eller en fejl, og det ville give "drop pipelines" de bedrage. Programmet genkender en korridor, når i samme band:

- mindst 3 par uafhængige stationer (ingen fælles stationer) arbejder på ruter på mindst 300 km
- ruterne er parallelle: azimut inden for ± 15 °, gennemsnitlige punkter inden for 150 km fra den fælles akse
- alle inden for de sidste 30 minutter, idet strålen gentages i mindst 10 minutter (vedholdenhed)
- for ARS tæller et spring kun, hvis det samme spring gentages
- Fra 1.3.4 tæller ruterne over 1500 km kun, hvis strålen kommer fra mindst to forskellige kilder (f.eks. PSKReporter og en klynge): fra én enkelt kilde til disse afstande på 2 m er EME, spredte meteorer eller forkerte lokatorer end tropo.
- Fra 1.3.4 tæller de ikke stationer "til stråler": som i den sidste time har mindst 5 korrespondenter over 1000 km fordelt over en ventilator på mindst 150 °. I 2 m er tropen retningsbestemt; en modtager, der "gratis" sammen Israel, Portugal, England og Italien fra 2000- 3700 km, ofte med positive signaler, har næsten helt sikkert frekvensen konfigureret dårligt. I 17- 22 / 11 / 2026 I5MZY arkivet 72% af indkvarteringen i 2 m over 1000 km kom fra stationer, så på 22 / 11 ved 10: 53 UTC var OH6HLH, OZ1ITS, F4LUK, OM8ABC og SP2JLR, og med filter den længste korridor falder fra 2175 km (bibliotek 1.3.3) til 615 km.

Kilder: klyngespot (ikke AS / ACS), PSKReporter via MQTT, dets QSO og WSJT- X / JTDX / MSHV dekodninger, og APRS hopper i 2 m og LoRa 433 / 868 MHz.

APRS: 2 m og LoRa. APRS-IS read- only program (rotate. aprs2.net, filter på Europa) og udtrækker radiospring mellem kendte placering stationer (kilde → digipeater → IGate), såsom VHF kort over DXView og APRS PropView (RF- YVY, Apache 2.0). Tre bånd er værd: 2 m, LoRa 433 MHz (båndgange 432) og LoRa 868 MHz (corridoi, der tæller for 1296: en ledning, der bringer 868 MHz også de højeste frekvenser). Bandet kommer fra LoRa tocall (aprs- deviceid liste) og fra frekvenserne eller ord i kommentaren; et spring er kun gyldig mellem to stationer af samme band.

Det delikate punkt er aktive repeterere: et signal modtaget på 500 km kan nås med to eller tre digitale retransmissioner. Et spring tæller derfor kun, hvis det er mellem to reelle og på hinanden følgende sendere:

- stien skal spores: Hver digipeater, der har gentransmitteret, har sat sit navn, og springet måles mellem den ene og den næste; et alias, der anvendes uden nominativ (WIDE1 *, WIDE2 *, regionalt alias), bryder kæden, og denne strækning tæller ikke
- skjulte transmissioner: programmet minder den sti, som hver kilde normalt beder om (for eksempel WIDE2-2). Hvis en pakke kommer med et spring i mindre (WIDE2-1) og ingen nominativ forklarer det, en digipeater retransmitteret det uden sporing og pakken er kasseret; kilderne aldrig set før tæller ikke;
- digipeater i midten af vejen: Hvis der mellem de to stationer, mere eller mindre på gaden, er en digipeater af samme aktive band i de sidste tre timer, springet er kasseret, fordi det kunne have retransmitteret (det er især for digipeater LoRa, der retransmitterer uden at ændre stien);
- de ikke-radiopakker (qAC, qAX, TCPIP), dem, der er rettet fra internettet på radioen fra en IGate (tredje dele), HF og forskellige frekvenser, stationer i højde over 1500 m (palloner, fly) og hopper over 1500 km.

Virkning på kortet (fra 1.3.4). Den trækker kun det område, hvor minimumsgrænsen er garanteret: et bånd på ± 60 km omkring den centrale del af hver rute (fra 15% til 85% af dens længde), ikke på stationerne i enderne, hvor ledningen ikke kan være der. Båndene i alle korridorer er samlet, i en neutral farve (teksten) og semitransparent: overlapningerne ikke tilføje op, og farven ikke forveksles med lilla af skalaen (21 dB og derover). Etiketterne (træk, gennemsnitlig afstand, mindste gevinst) scannes sammen med hinanden; med musen på en etiket vises sektioner af gangen.

I området og kun i nærheden af den aktuelle tid (± 90 minutter) falder prognosen ikke under et minimum. Begrundelsen er: Hvis stationerne virkelig passerer, er formeringen der, uanset hvad vejrmodellen siger.

Fordi korte ruter ikke er meget værd (fra 1.3.4). I 2 m, mellem 300 og 600 km, to gode stationer (ca. 100 watt, antenner, FT8 eller CW) forbinder næsten hver dag selv med den normale atmosfære, for troposcatter: signalet diffuse af de små uregelmæssigheder i luften i den fælles volumen af de to bundter. Tre eller fire pletter på 500 km siger, at bandet fungerer som sædvanligt, ikke at der er en åbning: GEKO Magazine n. 69 ( IU3QEZ) skøn for troposcatter med 2 × 10 strømførende elementer på omkring 440 km i SSB QRP, 510 km i SSB med 50 W, 600 km i CW QRP og 640 km i SSB med 500 W (kilder, elleve omgang). Kun over 600- 700 km troposcatter er ikke længere nok og en række parallelle forbindelser virkelig angiver en ledning eller lag. Indtil 1.3.3 hævede en korridor på 450- 600 km prognosen til 9- 12 dB, og kortet viste en forbedring, der ikke var der.

Startværdien er derfor den gennemsnitlige afstand mellem ruterne:

- op til 400 km: 3 dB
- fra 400 til 700 km: salt i lineær retning fra 3 til 10 dB (500 km → 5,3 dB; 600 km → 7,7 dB)
- fra 700 til 900 km: fra 10 til 16 dB; over 900 km er stadig 16 dB.

Under 7 dB, dvs. under begyndelsen af skalaen, er der det mindste tilbage, at: korridoren er tegnet med sin etiket, det ses, at bandet virker, men farverne på kortet ændrer sig ikke (med Show også 3-7 dB boks den grå adskillelse vises). Over 7 dB vejes værdien, halvdelen og halvdelen, med antallet af uafhængige ruter (3 slag → 0,25; 6 eller flere → 1) og med medianen S / N af forholdene (− 20 dB → 0,5; 0 dB eller mere → 1; ikke kendt, som i pletter af klynger, → 0,75), startende fra 7 dB.

Den mindste afstand er stadig 300 km: en stigning til 500 km ville også have fjernet de reelle kortdistanceradsåbninger (f.eks. en kanal på Tyrrhenian ved 400 km, som er anerkendt af vejrudsigten og meget stærke signaler mere end fra afstanden alene). I I5MZY -arkivet, 22 / 11 / 2026 kl. 10: 53 UTC, med denne regel og strålefilteret var de længste korridorer 615 km (7,7 dB) og 540 km (6,3 dB); med reglerne i 1.3.3 nåede det 2175 km og 16 dB.

Indtil 1.3.3 var det minimum, der var gældende på hele korridorens rektangel og afhang kun af afstanden (fra 10 dB til 300 km til 16 dB til 900 km): med mange lange korridorer samlet (f.eks. 22 / 11 / 2026, 12 korridorer op til 2620 km), løftede næsten hele Europa til 16 dB.

Gevinstkurverne trækker ikke længere "gocce": De mindre øer på 220 km i alle to retninger forbliver farvede, men uden lukket kurve, medmindre en korridor bekræfter dem. Den slukkes med "Prevision medieret af pletterne".

## 4 ter. Live sensorer: FM- DX webserver og AIS-modtager (fra 1.4)

Yderligere to kilder til reelle observationer, der går ind i korridorerne i båndet på 2 m og vurderingen af pålidelighed (§ 10 septies). De tænder og slukker i fanebladet Detaljer.

Webserver FM-DX. Mange eksterne modtagelsesentusiaster i FM (88- 108 MHz) holde på en internet- forbundet modtager med FM-DX Webserver gratis program (GPL- 3.0); den offentlige liste er servers.fmdx.org [28]. Hver server siger, på siden / api, den tunede frekvens, signalet i dBf og, hvis det dekodede RDS, senderen og senderen genkendt fra sin database. Programmet:

- downloade listen hver 30. minut og holde de 60 nærmeste online servere inden for 1500 km af QTH
- afhører dem en ad gangen, fordelt over 3 minutter, med en maksimal tid på 8 sekunder (ingen server modtager mere end én anmodning hvert 3. minut)
- holder en modtagelse, når senderen er 150 km eller mere, og signalet er mindst 10 dBf; senderens position er afledt af serverens, azimutens og afstanden.

FM-båndet er under 2 m, og de kanaler, der bærer det, bærer ikke altid 144 MHz; men en FM-modtagelse på 300-600 km uden for horisonten er næsten altid tropo (eller, om sommeren, E sporadisk, at 100 MHz når ud over 900 km: for dette ud over 1500 km reglen af korridorer beder to forskellige kilder, § 4 bis). På kortet er receptionerne lilla linjer "FM n km"; i statuslinjen tællingen, med listen i tegneserien.

AIS fra din modtager. Skibe sender deres position på 161,975 og 162,025 MHz (ITU-R M.1371 [31]), næsten samme frekvens som 2 m. En AIS-modtager (AIS- catcher, rtl- ais, en dedikeret modtager), der videresender sætningerne NMEA! AIVDM i UDP på port 10110 forvandler hvert skib væk til en kanal sensor: programmet afkoder positionsmeldinger (type 1, 2, 3, 4, 18, 19 og 21, selv på flere fragmenter) og sammenligner afstanden med den normale radiobølge

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

med højden af skibets antenne beregnet ud fra typen (20 m for fragtskibe, 30 m for passagerer, 6 m for fiskeri og fornøjelse, 10 m for de andre) og antennen for modtagersættet (grundlæggende 10 m). Et skib mere end 1,5 gange horisonten og mere end 50 km er en modtagelse ved ledning: det vises på kortet som en blå linje fra QTH med et brøl "AIS n km". Det er den samme idé som CSIRO [10] -undersøgelsen, der brugte 162 MHz AIS-receptioner til at kontrollere forudsigelsen af GFS-rørledninger. Det er slukket grundlæggende: det har brug for en ordentlig modtager.

AIS fra norske kyststationer. De, der ikke har en modtager, kan bruge den åbne strøm af den norske kystadministration (Kystverket [32], NLOD licens, uden registrering): de rå sætninger på over 50 basisstationer langs kysten, kun modtagelse fra jorden (satellitten er i den lukkede del af netværket). Programmet kasserer de meddelelser, som retransmitteres af repetererne (gentagelsesindikator forskellig fra nul) og lærer placeringen af basisstationerne fra deres type 4-beskeder. Hvis sætningen bærer modtagelsesstationens identitet, måles afstanden fra denne; ellers måles afstanden fra den base, der er tættest på skibet, hvilket er en sikker nedre grænse: hvem der modtog skibet, var mindst denne afstand. Med antennen af baser anslået til 300 m (mange er på højder), et skib over 150 km og mere end 1,5 gange horisonten er en modtagelse ved ledning; base- skib par ind i korridorerne som de andre kilder. Dæk Nordsøen og Norges Hav; for Middelhavet er der ingen open source med den kendte modtager. Det slukkes, fordi det er en kontinuerlig strøm på ca. 3 kB / s.

## 5. Valgfrie linjer og sammenligning med tryk og inversion

Optag kurver: linjer ved 7, 10, 13, 16, 18,5 og 21 dB, kanterne af skalaen, trukket på feltet glattet med metoden til marchkvadrater, med etiketten i dB.

Isobare: tryk ved havoverfladen hver 4 hPa fra samme GFS, til den time af prognoser, med center H og L.

Termisk inversion: kurver dækket med hvor meget luft ved 925 eller 850 hPa er varmere end ved 2 m, ved + 1, + 3, + 5 og + 8 ° C.

Under kontrollerne en linje giver gevinst aftale med trykket og med det modsatte på det synlige område: korrelationskoefficienten Pearson, fra − 1 til + 1. De kanaler er ofte født i anticykloner (luften, der falder opvarmer og danner den inversion), derfor en positiv aftale med presset er normal; men inden for samme anticyklon gevinst ændrer sig meget mellem havet, kysten og bjergene. Det modsatte alene er ikke nok: bøje bølgerne kun, hvis over luften er endda tørretumbler [5]. Linjen tjener til at se, nu for nu, hvilke af de to bedste forklarer de farvede områder. Den samme sammenligning er skrevet i registret.

## 6. Potentielle rørledninger: dobbelt beregning

GFS niveauer spænder fra 200 til 1000 m: en tynd inversion er spredt, og modellen ikke se kanalen. Hvis N-reduktionen mellem to niveauer overstiger normalt (40 N / km), er luften stabil (termisk gradient under 3 K / km) og over tør (specifik fugtighedsgrad under 0,8), overvejer programmet en potentiel kanal og beregner den på to måder:

- Beregning A: alle de koncentrerede overskydende fald i 50 m.
- Beregning B: samme fald fordelt på den typiske tykkelse af rørledninger i dette område, taget fra klimatiske kort af ITU-R P.453 [4] (jorden eller høj).

For underskuddet og for den maksimale indfangede bølgelængde holdes den laveste værdi: det er et forsigtigt skøn.

ITU-R P.453 data er © ITU og kan bruges til personlige og ikke-kommercielle formål ved at citere kilden, men kan ikke gendistribueres: af denne grund er de ikke i programpakken. For at tænde B beregning, skal du blot hente P.453 kort fra ITU i fanen: programmet, efter at have vist betingelserne for brug, hente arkivet af rørledninger fra ITU site (forhøjet og overflade duct.zip) til brugerens personlige brug, udtrække filerne i Data / P453 og tænde for beregningen uden genstart. Alternativt, de downloader fra ITU- R Study Group 3 digital produkt side (itosh, ITU- R Study Group 3, Digitale produkter, P.453, Surface data og Elevated kanal data) og sætte de syv S OCCUR filer. TXT, S THICK. TXT, S STREN. TXT, E OCCUR. TXT, E base. TXT, tak. TXT og E STREN. TXT i mappen Data / P453 ved siden af programmet, og genstart så. Uden filerne programmet bruger kun beregning A og skriver det i fanen og i registreringsdatabasen. Forholdet mellem underskud A og den typiske intensitet P.453 er anomali: hvor mange gange dagens rørledning er stærkere end normalt.

## 7. Stationer og lokatorer

Udlejeren kan have 4, 6, 8 eller 10 tegn. Med 8 eller 10 tegn er positionen nøjagtig, og jordandelen kommer fra Copernicus GLO- 30: højden af antennen er nok fra jorden. Med 4 eller 6 tegn pladsen er for stor: det er bedre at skrive kvoten af antennen på havet; hvis programmet forbliver 0 estimatet med SRTM jord i midten af pladsen plus højden fra jorden og signalerer det i resultaterne. For tilsvarende standardhøjden er 3 m fra jorden; med højde på havet 0 anvendes SRTM-jorden plus højde.

## 8. Jord, diffraktion og troposcatter

Profilen af ruten udtages på Copernicus GLO- 30 hver 30. m (mere end 120 km bred). Den tilsvarende Jordens radius er k = 157 / (157 + ΔN), med ΔN faldet af N i de første km fra GFS-profiler langs [6, 7] rute.

Relieffer tæt på stationer (fra 1.3.2, forfatterens kriterium). P.452 betaler horisonten vinkel lineært, 0,573 dB per mrad: en lettelse på et par tiere meter et par hundrede meter fra antennen koster tiere af dB, meget mere end der er observeret. Derfor kan reliefferne inden for 20 km fra hver station tilføje op til 6 dB: horisonten vinkel på grund af dem er begrænset til den af de mest fjerne relieffer plus 10,5 mrad. Den gælder for din station og for korrespondenten. Linjen "Nær relieffer" siger, hvor mange dBs er taget af.

Landkilde (fra 1.3.2). Kvoterne kommer fra Copernicus DEM GLO- 30 [3]: 1 anden bue, havet er 0 og kysten er klar. Indtil 1.3.1 brugte programmet Terrain Tiles 'skadi' kasser med AWS. Tæt på kysten, disse pladser blande SSRTM med lav opløsning havbunden data og sprede øens andel på havet: omkring Capri skabe en spøgelsesring på 80- 100 m mellem 0,5 og 1 km fra kysten. Den 21. november 2026 IC8TEM rapporterede en ueksisterende horisont mod nord-vest; point- by-point sammenligning med Copernicus bekræftede det (94 m på havet mod nord-vest for Marina Grande mod 0). Denne falske horisont på + 2,6 ° kostede kyststationerne ca. 26 dB troposcatter. Skadipanelerne forbliver kun som reserve, når Copernicus ikke reagerer. De Copernicus rammer vejer 15-30 MB og udledning kun én gang; de af kun havet eksisterer ikke og er 0.

- Fri plads: Lfs = 92,44 + 20 log f (GHz) + 20 log d (km) [8].
- Diffraktion: Bullington metode på den virkelige profil plus ITU-R P.452-16 § 4.2 [6] delta-Bullington sfærisk jord korrektion, med ITU-R P.526 [9] sfærisk tab.
- Første Fresnel zone: radius ≠ (λ · d1 · d2 / d); fri, hvis jorden efterlader mindst 0,6 af radius. [9] -knivkanten vises for hver forhindring.
- I udformningen af profilen er den direkte radius grøn i optisk og rød visning, hvis den passerer under jorden eller under krumning af jorden; de røde prikker er de forhindringer, der invaderer det første område af Fresnel (traditionelle punkterede linje). På havet det "røde punkt" i højden 0 m er ikke et bjerg: det er havet stiger for krumning. Passage med musen på radius eller på et punkt vises en tegneserie med forklaring og værdier.
- Når en relief nær antennen lukker retningen (f.eks. en horisont på ti grader), giver diffraktion og troposcatter tab på hundredvis af dB: over 300 dB skriver programmet "> 300 dB" og "retning lukket af en nabohindring", signalet "< 230 dB" og S / N-forholdet "− 60 dB". I så fald er det tilrådeligt at se på "Anbefalet plante" og "Via monte".
- Troposcatter: ITU-R P.452-16 eq. 45 til 50% af [6] tid, med vinkelafstand fra horisonterne og N0 fra profilerne.
- Uden tropo: summen af beføjelser diffraktion og troposcatter, aldrig under det frie rum.

## 8 bis. Troposcatter: fire modeller og usikkerhed

Ved siden af P.452 programmet beregner troposcatter med tre andre modeller, som det gør TropoLink [16] program, og viser deres forskel som usikkerhed:

- NBS TN101 § 9 [25] (fra 1.3.5), median: L = 30 log f − 20 log d + F (θd) − F0 + H0 + Lgp. F (θd) er dæmpningsfunktionen i bilag III i sine analytiske former (Ns 301) med korrektion for Ns, H0 frekvensgevinstfunktionen i § 9.2: ved 144 MHz med lave antenner i bølgelængder, refleksion fra jorden delvis sletter feltet i den nederste del af det fælles volumen og tabssalt på 3-10 dB. Ns er den af timen GFS profiler, de effektive horisonter og højder kommer fra Copernicus profil, Lgp = 0,07 · e ^ (0,055 (Gt + Gr)) er åbningen kobling tab. Det er den samme form, som ITM bruger i sit indre, men med den reaktivitet i dag i stedet for klimaet. Det afprøves på flade sektioner ved 144 MHz med antenner ved 20 m: inden for 234 dB fra ITM mellem 150 og 900 km og omkring 2 dB i forenklet form 9.2b af TN101, som ikke har H0.

- ITU- R P.617- 5 [17] L = F + 22 log f + 35 log θ + 17 log d + Lc, med f i MHz, θ i mrad, d i km, F = 0,18 · N0 · e ^ (− hs / 7,35) − 0,23 · ΔN og Lc = 0,07 · e ^ (0,055 (Gt + Gr)). Normalt er N0 og ΔN taget fra klimakortene på ITU; her bruger vi hver time GFS-profiler ( N0 · e ^ (− hs / 7,35) er reaktivitet til jorden, ΔN faldet i den første km), så også troposcatter følger tiden.
- RSGB VHF / UHF Handbook Formel, DL2FZN [18]: L = Lfs + 24,44 + 4,283 ln f + 0,06656 d. Hældningen med afstanden er næsten lig med PROPBER (0,067 dB / km).

Fælles rumfang (fra 1.3.1): Det er det punkt, hvor strålerne fra de to stationer krydses, hver på sin horisont, på en Jord med tilsvarende radius ae = k · 6371 km. Fra TX radius stiger som z = hTX + x · θt + x2 / (2 · ae); udligner det til den af RX du får afstanden x = (hRX − hTX + d · θr + d2 / (2 · ae)) / θ, med θ = d / ae + θt + θr. Med flade horisonter og antenner i samme højde basen er værd d2 / (8 · ae): omkring 1,3 km til 300 km, 3,7 km til 500 km, 9,4 km til 800 km. Jo højere volumen, jo mere luft er tør og hærdet, og jo mindre spredes den: Derfor løber troposcatter mere end 800- 1000 km ud. I resultaterne er andelen og placeringen af basen, reaktiviteten, gradienten og fugtigheden af GFS i den højde, og den tilsvarende afstand af Bray (QST, november 1961): hver grad af horisont i mere eller mindre er omkring 111 km vak. Reference: præsentationen "Over horisonten i VHF" af IU3QEZ (GEKO Magazine nr. 69).

Troposcatter linjen, andre modeller viser de to tab og usikkerhed som halvdelen af forskellen mellem den mest optimistiske model og den mest pessimistiske. De er kun sammenligninger: Tabet uden tropo forbliver det i P.452.

## 8 ter. Eftermiddag troposcatter over reliefferne (fra 1.3.4)

IK3XTV, fra Thiene ( JN55, med Alperne på 10 km), arbejder om sommeren eftermiddage Sydtyskland på 400- 500 km, uden at se, med stærke signaler, men med hurtig og dyb evakuering; forfatteren tilskrives dem til "konvektive celler justeret som et langsomt tog". Observationen bekræftes; forklaringen i programmet er en anden, fysisk mere solid.

Om eftermiddagen sætter solen luft over reliefferne og loftet stiger til 233 km. På toppen af den fugtige luft nedenfor opfylder den tørre luft ovenfor: der turbulensen af brydningsindekset (den størrelse, der styrer troposcatter) er maksimal. Når denne top når den fælles rumfang af ruten, som på 400- 500 km er omkring 233 km, er troposcatter forstærket. Dette forklarer eftermiddagens tid, højt tryk (stille himmel, stærk opvarmning) og hurtig evakuering, typisk for diffusion og ikke for kanaler. De konvektive celler fungerer ikke som linser: de producerer turbulens, og det er turbulens i toppen af det genudstedte lag, der spreder signalet.

Konsekvenser for læseprognoser:

- på Jorden er den første eftermiddag den værste tid for de lave kanaler og lag, men ikke for troposcatter hinsides bjergene: de to ting læses separat;
- Programmet har allerede de to data, der tjener, højden af grænsen lag leveres af modellen og andelen af den fælles volumen af ruten (registrere "fælles volumen" i resultaterne): når de er tæt, et bjerg del af eftermiddagen kan gå bedre end beregningen i normal atmosfære;
- fra 1.3.4 er der taget højde for pointpunktsberegningen: hvis det fælles rumfang er på jorden, langs ruten er der relieffer på mindst 800 m, solen er over 15 °, og grænsen lag overstiger 800 m, og toppen af laget omformning (model jordhastighed + grænse lag højde) er inden for 500 m fra bunden af det fælles rumfang, troposcatter vinder 3 dB; mellem 500 og 1000 m den lineære gevinst falder til nul. Linjen "Troposcatter eftermiddag". Med sne langs ruten (mindst 10 cm på jorden efter modellen, sne dybde variabel af Open- Meteo eller SNOD af GFS fra NOMADS) forstærkningen ikke gælder: på sneen jorden forbliver kold og omformet lag ikke vokser. Værdien på 3 dB er midlertidig og skal kalibreres med rigtige forbindelser; den slukkes med vejrkorrektion.

Kilder: observationer af F. Egano IK3XTV (Radio Rivista e www.qsl.net / ik3xtv, "Formering på 2 meter", "Konvektive celler", "Troposcatter over Alperne"), kilder § 13.

## 9. Grundlaget langs ruten

Det er kernen i signalberegningen. GFS-profilerne tages langs ruten hver 25 km. For hvert lag af tryk du leder efter den længste strækning, hvor det samme lag er til stede på fortløbende punkter; tælle som kanal kun tykke lag mindst 40 m [10]. De måler:

- kontinuitet: fra hvilken km til hvilken km og fraktionen af ruten
- top og base og hældning i m / km
- jord inde i laget: den km, hvor bjergene stiger op over basen
- overdækket jord: på havet kanalen er næsten altid, bestemmer strækket af land [10]. Hvis jorden overstiger 10% af ruten, er den anvendte fraktion det mindste mellem kontinuitet og dækning af jorden.

Trope gevinst er gevinsten af laget for den anvendte fraktion. Hvis mere end halvdelen af profilerne er sub- refraktive gevinst er negativ.

## 9 bis. Vejrkorrektion: stabilitet, stilstandsevne, strejke

Fra 1.3.0 giver profilen også tre meteorologiske oplysninger, som kan ses i registret (regave "stabilitet (Misme)"), i Meteo linje langs ruten af resultaterne og med Segni meteo boks, på kortet.

- Misme-stabilitet [5, kapitel 6]. Misme binder feltet ud over horisonten til en sammensat parameter: M = a · (ge − 40 + b · ΔW), med a = 0,5 dB pr N / km, den tilsvarende gradient ge og den termiske stabilitet ΔW, arbejdet med at hæve luften på 1 km. Programmet beregner ΔW = g · · (θ − θ0) / θ0 dz mellem jord og 1 km over, med θ potentielle temperatur; standardatmosfæren er omkring 56 J / kg. Udtrykket tilføjet til gevinsten er 0,07 dB for J / kg ud over standarden, begrænset mellem − 4 og + 6 dB, og tæller kun, hvor ingen ledning fanger båndet (gradienten er allerede i Bean og Dutton indeks). Kalibreringen er midlertidig: Den skal kontrolleres med nøgletallene (punkt 14).
- Subsidence og op ad luft [19]. Moler og Holden, på ruter på 125-305 km til havet ved 1365 og 9380 MHz, fandt det højeste signal på omkring 2,5 dB i gennemsnit med luft kommer ned, at med luft stiger, og i et tilfælde en forstærkning på omkring 20 dB i 3 timer i begyndelsen af subsidence, efterfulgt af et fald på 22 dB, når luften vendte tilbage til konvergere. GFS giver den lodrette hastighed til 850 og 700 hPa. Hvis luften på begge niveauer falder mere end 1 cm / s, og der er en omvendt eller en skarp fald i det potentielle brydningsindeks K (N rapporteret adiabatisk til 1000 hPa, som fremhæver den tørre og varme luft faldt fra toppen [5]), 1,5 dB tilføjes; hvis luften stiger med mere end 5 cm / s, hvis de tager 2.
- Scirocco [20]. Varm og tør luft fra Sahara over friskere havluft giver meget stærke inversioner fra det østlige Middelhav til Gibraltar. S skiltet vises hvor ved 850 hPa vinden kommer fra 100- 200 ° med mindst 7 m / s og temperaturen er mindst 16 ° C, på Middelhavet. Det er kun en indikation: gevinsten afgør lag af profilen.

Uden en ledning, der fanger båndet den samlede gevinst ikke overstiger 16 dB, slutningen af den gule: korrektionerne gør mere tydeligt de stærke lag, men ikke passerer dem gennem kanaler (rød og lilla forbliver til kanalerne).

- Persistens (fra 1.3.1). De største åbninger kommer efter højtryks dage allerede god (VHF / UHF DX Book; Biancomano og Leyshon 1998, regel på 12 timer; rapporterne af 29 / 12 / 202-2 / 1 / 2022 vokser fra den første til den fjerde dag). For hver celle tæller programmet timerne af de foregående 24 med en gevinst på mindst 13 dB og tilføjer op til 2 dB i forhold, kun hvis gevinsten allerede er mindst 10 dB. Signalberegningen anvender gennemsnittet langs ruten.

Hvordan man læser tegnene på kortet (Skift vejrudsigt; fra 1.3.2 symbolet er stor dobbelt og passerer med musen over et tegn vises en tegneserie med forklaring og værdier af cellen):

| Signér | Farve | Hvad betyder det? | Virkninger på tropen |
|---|---|---|---|
|  ↓  | Grønne | subsidence: luftdråber (anticyclon), varmer op til komprimering og tør, styrker inversion og holder det fast | favorable, + 1,5 dB |
|  ↑  | rød | luft op ad bakke (front, lavt tryk, konvektion): blander lave lag og bryder inversioner og kanaler | ugunstige, − 2 dB |
|  S  | orange | Syrup: varm og tør luft fra Sahara over frisk havluft | positivt spor, ingen korrektion: Beslut lagene |

Et område fuld af grøn ↓ under en anticyklon er det klassiske tegn på en hård åbning; røde ↑ pile langs ruten siger, at lagene er ved at bryde, selv om farven på cellen er stadig god.

Boksen Vejrkorrektion slukker disse rettelser for at se modellen af 1.2.

Validering (punkt 14): På 593 tilslutninger til 144 MHz mellem den 29. december 2021 og den 2. januar 2022 sammenlignet med de samme ruter og to uger senere er udskillelsesindekset (0,5 = nul, 1 = perfekt) 0,79 uden rettelser og 0,91 med rettelser (før taget ved 16 dB). Den samme sammenligning viser den vigtigste grænse: den ledning på havet i lav højde, som i disse dage bragte signaler mellem Campania og Liguria, er ikke synlig på niveauer af GFS.

## 9 ter. Nyheder 1.3.2: To skøn, loft, højt tryk, hav, stationer, kamre

Forsigtigt og aggressivt skøn. Gevinsten fra gradienten vokser fra 0 dB til normalgrænsen op til 10 dB til overbrydning. I 1000- 850-laget er den forsigtige tærskelværdi Bean og Dutton (100 N / km); den aggressive tærskelværdi er den klassiske Super- Refraktion tærskelværdi på 79 N / km (k · 2; P.453 bruger − 100 N / km i de første 100 m), som med k50 = 157 / (157 − ΔN) er valgfri 2 (k = 2,5 svarer til omkring 94 N / km). Den pointpunkt beregning viser de to tab flankeret; med en kanal, der fælder båndet falder sammen. Kortet bruger forsigtighed.

Attic på 2500 m. Veje og kanaler kun gennemsøges op til 2500 m over jorden: jo højere antenner af amatør radioer ikke udnytte dem. Med 1500 m mistede valideringen et adskillelsespunkt, og 4% af tilslutningerne over 16 dB, fordi tilbageførslerne om vinteren ofte ligger mellem 1500 og 2500 m.

Højtryk forlænget. + 1 dB, hvor mindst 7 af de 9 celler omkring har reduceret trykket til havet på 1020 hPa eller mere, og vinden er svag i de lave lag (10 m under 5 m / s, 850 hPa under 8 m / s), bortset fra opstigende bevægelser.

Havvægt. I pointpunktsberegningen ganges gevinsten af lagene med 0,8 + 0,4 · μ1, hvor μ1 er faktoren for ITU-R P.452 (eq. 51) på den kontinuerlige strækning af længere land: 1 på åbent hav, lille med lange strækninger af jord.

Stationer og udført. Når en kanal, der fanger båndet dækker kun en del af linjen, andelen af hver antenne sammenlignes med base og top af kanalen i begyndelsen og slutningen af den dækkede sektion; gevinst multipla med 0,5 + 0,5 · Ω (− ΔhTX / 300) · e ^ (− ΔhRX / 300)), med Δh afstanden i meter ud af kanalen. Med kanalen på næsten hele ruten er koblingen af § 10.

Lag og kamme. Hvis toppen af GFS 's grænselag (jordhastighed for den mest grænselag højdemodel) overstiger rutens kanter (maksimal areal over 300 m, hvis den højeste er over 500 m), passerer laget over bjergene uden at bryde: + 1,5 dB for fraktionen af dækkede kamre. Det er observation af IT9GSF på åbningerne fra Sicilien til Tyskland med gunstige tyrrhenian.

Niveauer tæt på jorden på havet. Med NOMADIS kilde programmet også downloads overfladetemperatur (på havet er SST), temperatur og fugtighed ved 80 m og i laget 30- 0 hPa over jorden. På havpunkter (modelhastighed under 5 m) tilføjes disse niveauer til profilen under det første tryk for at se kanalen på 100-200 m, som trykniveauerne ikke løser. På jorden er ikke brugt: nat og dag lag er endnu ikke gyldige. Open- Meteo giver kun overfladetemperaturen.

Fordampningsrørledning. Fra SST, fra temperatur og fugtighed til 2 m er estimeret den δ højde af fordampningskanalen med neutral logaritmisk profil (som i modellen af Paulus og Jeske, uden korrektion af stabilitet): luften til håret i vandet er mættet til SST (98% for salt), derfor

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

begrænset mellem 0 og 40 m. For at fange 144 MHz ville det tage omkring 180 m (Kerr), derefter ved 144 MHz fordampningskanalen styrker lidt; fra 432 MHz op, med lave antenner på havet, meget (afsnit 11 bis). Indtast parabolsk ligning og i linjen Rettelser 1.3.2.

Dagens tidspunkt (besøg). Programmet beregner højden af solen på hvert punkt. Fra dag til dag på jorden, med solen over 15 ° og grænse lag over 800 m eller vind over 5 m / s, advarer om, at jorden kanaler er reformede; om natten, med sol under − 3 °, vind under 3 m / s og grænse lag under 300 m, advarer, at med rolig himmel kan udføres ved bestråling, som falder efter solopgang. Ikke på havet. For nu bliver de set, ikke numre: December validering ikke har nok sommerdage til at kalibrere dem. Det er to punkter, som forfatteren finder vigtige, fra daglig observation.

Normal profil CRPL (alternativ). I stedet for 40 N / km fast følger den eksponentielle referenceatmosfære CRPL: N (h) = Ns · e ^ (− c · h), med − ΔN i den første km = 7,32 · e ^ (0,005577 · Ns) (Bean og Thayer 1959). Med våd luft (Ns høj) den normale er stejlere og tjener en stærkere gradient til at give gevinst; i højden er det sødere. Det er slemt, indtil valideringen siger, det hjælper.

## 9 quater. Kontrast-luft- og lavhavsområdet: Adriaterhavet (fra 1.3.3)

Radiobølger mærker ikke havbunden: de mærker kontrasten mellem luften og overfladen af vandet. Dybden tæller, fordi den beslutter, hvor hurtigt havets temperatur følger luftens temperatur.

Adriaterhavet er et lavt hav. Den gennemsnitlige dybde er omkring 250 m, men det nordlige bassin sjældent overstiger 100 m og Trieste bugten forbliver under 25 m; kun mod syd nedstiger over 1200 m. Et lag af vand så tynd varmer op og køler i et par dage, Tyrrhenian i uger. Der er tre typiske situationer:

1. Forår og tidlig sommer, gunstig. Havet er stadig koldt, selv for ferskvandet i Alperne og Po floderne; det ankommer varm og tør luft fra sletten eller Balkan. Varm luft over koldt vand danner en vending på havet (advection pipeline): Det er den klassiske tilstand af åbningerne mellem Italien, Slovenien og Kroatien.
2. Efterår og vinter med Bora, ugunstige. Kold luft over et varmere hav: det lave lag bliver ustabilt, blander og rørledningen bryder sammen.
3. Efter en bora, chance. Bare fordi havet er lavt, en bora køler det nogle grader i et par dage. Hvis du går ind i en anticyklon med varm luft, er luft-hav kontrast stærk og kanalen er mere robust end normalt.

Adriaterhavet er også en lukket kanal mellem Apennines og Dynasty, mindre end 200 km bred: havlaget forbliver begrænset, og ruterne langs aksen (Apulia-Venice- Trieste, omkring 700 km) forbliver alle på havet, den bedste tilstand for en lang ledning.

Hvad programmet beregner. På havet punkter, med vejrkorrektion på og boksen "Contrasto aria- mare":

| Betingelse | Korrektion |
| --- | --- |
| potentiel temperatur ved 925 hPa (eller 950) over SST på 4 K |  |
| ud over SST på 7 K | + 2 dB |
| med luftfugtighed ved 925 hPa (over 80%) | − 0,5 dB for disse bonusser |
| Afkølet hav på 1,5 ° C eller mere i 72 timer før, med gunstig kontrast |  |
| varmere luft hav ved 2 m 2 ° C (blanding) | − 1, 5 dB |
| varmere hav på 4 ° C | − 3 dB |

Den samlede korrektion forbliver mellem − 3 og + 3 dB, og uden ledning forbliver gevinsten under det gule tag. Tærsklerne er midlertidige: I standardatmosfæren er den potentielle temperatur på 925 hPa større end havets på ca. 233- K, hvorefter 4 K allerede indikerer en omvendt temperatur.

Mindet om SST. Modeller holde havtemperaturen næsten stabil under forudsigelse. Den seneste nedgang er afledt af analysen af de tre dage før (Open- Meteo, kun overfladetemperatur, kun havceller): højst 72 timer før minus den aktuelle værdi. Hvis tjenesten ikke reagerer, gælder hukommelsesbonussen ikke.

Grænser. SST modeller under kysten og i den øvre Adriaterhavet er grove; den kolde pen af Po, for eksempel, er løst dårligt. Batimetri indgår ikke i beregningen: Kilderne giver altid SST, som allerede opsummerer virkningen af havbunden. Luft- hav kontrast overlapper delvis i slutningen af Misme stabilitet (§ 9 bis); derfor bonusser er små. Tærsklerne vil gå tarate med korridorerne på stedet og QSO gennem Adriaterhavet.

## Ni quinquies. Dybdevejr: kold luft på jorden, varmt hav og krog til lagene i højden (fra 1.6.0)

Den GFS har celler på omkring 25 km og få niveauer tæt på jorden: det ser ikke den kolde luft, der dannes i en rolig og rolig nat omkring stationen, eller den sande forskel mellem luft og hav langs kysten. Med boksen "In- Dybdemetode (ICON / AROME, METAR)" beder beregningen af ruten om noget mere.

Data. Ved de to yderpunkter og i 234 mellempunkter (alt efter længden) spørger programmet Open- Meteo de finstrikkede mønstre, fra det meste til det bredeste: AROME HD di Météo-Frankrig (1,3 km, Frankrig og Korsika), ICON- 2I di ItaliaMeteo-ARPAE (2,2 km, Italien), ICON- EU del DWD (7 km, Europa). Det tager temperaturen til 2, 80, 120 og 180 m, dug, vind til 10 m, overfladetemperatur (på havet er SST) og tryk. Den nærmeste lufthavn er METAR (Aviationweather.gov, NOAA), hvis den er inden for 40 km og med mindre end 200 m højde: temperatur og dug observeret, ved stationens andel (− 6,5 K / km og − 2 K / km), erstatning for modellen på 2 m. Dataene opbevares i 30 minutter; i historiske tilfælde spørger de ikke.

Kold luft til jorden i yderpunkterne. Med den specifikke fugtighed af 2 m holdt konstant (forsigtig hypotese), programmet beregner brydningsgradienten mellem 2 m og det højeste tilgængelige niveau (180, 120 eller 80 m) og, hvis M dråber, underskuddet og den maksimale fanget bølgelængde (Kerr).

| Betingelse til det ekstreme (antenne inde i laget) | Korrektion |
| --- | --- |
| Inversion (varm luft mindst 1 K) med jordkanal, der fanger båndet | + 3 |
| inversion med super- refraktion (dN / dh ≤ − 79 N / km) |  |
| antenne over bagsiden, eller ingen omvendt |  0  |

I alt er de to yderpunkter højst + 4 dB. Ved 144 MHz fanger en vending på 100- 200 m sjældent båndet (det ville tjene et stærkt underskud): det normalt styrker kun brydning. Foreløbige værdier, der skal kalibreres med pletter.

Det hotteste hav i luften. Om vinteren, på en kyst som den tyrrhenske kyst, havet (16-17 ° C) er ofte varmere end luften (10-12 ° C). Den kolde luft over det varme vand opvarmer fra bunden, bliver ustabil og blander: på den marine kanal kanalerne forsvinder til jorden og de fordampning. Et lag i højden (f.eks. en subsidence vending ved 950- 925 hPa) er tilbage. Derfor gælder fra 1.6.0 air- sea straight af § 9 quater (− 1,5 og − 3 dB) kun for lag tæt på jorden; for et lag med basen mere end 150 m fra jorden fjernes intet, både på kortet og i beregningen af ruten. I beregningen af behandlinger den kasserede luft − havet kommer fra de fine modeller, og resultatet siger det klart: "det varmere hav af luften på 6 ° C: på marine kanal luften er omrøret, intet transporteres til jorden eller fordampning; tæller kun laget i højden".

Jeg fastgør til et lag i højden (kritisk vinkel). Et forhøjet lag bringer kun det signal, der kan komme ind. En vandret part radius fra en antenne når Δ meter højere med en vinkel på ca. ≠ (2Δ / ae), med ac • 8500 km; kanalen holder den, hvis vinklen ikke overstiger den kritiske vinkel ≠ (2 · underskud · 10 − 6). Den maksimale adskillelse mellem antenne og lag:

Δmax = ae · underskud · 10 − 6 · 8,5 m for hver M-underskudsenhed

Med et underskud på 20 M går signalet ind, hvis antennen er inden for ca. 170 m fra bunden af laget. Beregningen anvender Δmax i to punkter: i kanalen på hele afsnittet (§ 10) tæller koblingen kun aftagningen ud over Δmax (3 dB + 1 dB hver 10 m mere); i den delvise kanal er faktoren på stationerne 0,3 + 0,7 · Ω (fT · fR) med f = e ^ (− (distacco − Δmax) / 200 m). Hvis ingen af de to antenner ankommer til laget, signalerer resultatet det: svag kobling, usandsynlig åbning, medmindre laget falder ned mod kysten eller med en antenne i højden (se "bjergvejen", § 10 bis).

Den "lokale metode" for resultatet viser de anvendte modeller, METAR, vending til de to yderpunkter, kassér luft-hav og krog. Boksen kan slukkes for at vende tilbage til beregningen af 1,5.

## Ni sexede. Sandsynlighed for radiooversvømmelser (fra 1.7.0)

GFS har få niveauer tæt på jorden (2 m, derefter 1000, 975, 950, 925 hPa): en 30- 100 m ledning ofte falder mellem to niveauer og profilen ikke løse det. Sammenlignet med et års radiobølge med GFS arkivet ses det, at gradienten for reaktivitet af GFS mellem jorden og 100 m alene anerkender rørledningerne lige bedre end tilfældet (AUC 0,58). Meget bedre de gør andre størrelser, som GFS giver god.

Træningsdata. 13 297 radiobølger (00 og 12 UTC) af 22 stationer i Middelhavet (IGRA v2 arkiv af NOAA, december 2021 - november 2022): Practice of Sea, Trapani, Decimomannu, Grottaglie, Udine, San Pietro Capofiume, Cuneo, Ajaccio, Nîmes, Madrid, Murcia, Palma de Mallorca, Zadar, Athen, Thessaloniki, Heraklion, Cypern, Isparta, Algiers, Tunis, Marsa Matruh. For hver undersøgelse søges en kanal i de første 500 m (dN / dh ≤ − 157 N / km mellem to niveauer): Der er i 34% af tilfældene, på jorden (base under 50 m) i 23%, forhøjet i 11%. GFS af samme punkt og af samme tid kommer fra Open- Meteo, med de samme variabler, som programmet downloader.

Variabel. Modellen ser: gradienter af N i 0- 100, 100- 300 og 300- 500 m (citat beregnet fra jorden som i resten af programmet); temperatur og fugtighed på 2 m; vind på 10 m; forskel mellem luften på 2 m og overfladen (på havet SST); omvendt og spring af fugtighed mellem 2 m og det første niveau over jorden mellem 975, 950 og 925 hPa, og højden af dette niveau; Den mest nyttige er luftfugtigheden hoppe, temperaturen på 2 m, varmere eller koldere luft af overfladen og omvendt.

Model. Et sæt på 200 lavvandede beslutningstræer (gradient boosting) for hvert af de tre tilfælde: udført nogen, på jorden, forhøjet. Træer er skrevet i programmet som tabeller (ingen eksterne bibliotek, det virker også på Windows 7). Undersøg halvdelen af de måneder, der er gået uden for uddannelsen:

| Metode | AUC | CSI Best |
| --- | --- | --- |
| Kun til gradient GFS 0- 100 m (som før) |  0,58  |  0,34  |
| radiobølgemodel |  0,78  |  0,45  |
| model, kun jordkanaler |  0,73  |  —  |
| model, kun forhøjede kanaler |  0,83  |  —  |

Fra en hel station på et tidspunkt (hvor der er tale om et sted uden radioer) ligger AUC næsten overalt mellem 0,68 og 0,89: øer og kyster 0,68- 0,75 (Ajaccio, Cypern, Heraklion, Palma), Italien og Adriaterhavet 0,79- 0,85. Det virker ikke i det indre af Anatolien (Smirne, Isparta, 0.5): uden for Middelhavet klima bør værdien tages med forsigtighed. En model trænet på ERA5 i stedet for radiobølgen var værre (AUC 0,67) og anvendes ikke.

Anvendelse ved beregning. Sandsynligheden beregnes på hvert punkt i nettet og langs ruten. Den "Conduit Probability" linje af resultatet viser gennemsnittet langs ruten, på jorden og over, og den klimatologiske frekvens (34%).

Med "Sandsynligheden for kanal i gevinst (prøve)" i Detaljer sandsynligheden også ind i gevinsten, kun når profilen af GFS ikke allerede har en fuld eller blød kanal, som fanger bandet:

| Sandsynlighed | Korrektion |
| --- | --- |
| over 34% | fra 0 til + 4 dB (100% → + 4 dB) |
| under 34% | fra 0 til − 2 dB (0% → − 2 dB) |

Uden ledning løst gevinst forbliver dog under taget af gul (16 dB).

Fordi kassen er slukket. På dekodings FT8 i april 2022 (§ 14) hverken sandsynligheden alene eller korrektionen adskiller åbningsdage fra dem, sammenligning. Den gennemsnitlige sandsynlighed langs de modtagne ruter var lavere på åbningsdage end to uger senere: AUC 0,38 for enhver kanal, 0,36 for ovennævnte. I tillæg til gevinsten faldt adskillelsen fra 0,53 til 0,50- 0,52 i alle testede varianter (+ 4 / − 2 dB, + 6 / − 3 dB, kun ekstra, kun forhøjet). Modellen anerkender kanalerne målt med radiosonder, næsten altid lave og ofte over jorden, ikke åbninger ved 144 MHz på hundredvis af kilometer af havet. Der skal stadig foretages en test af sagen i slutningen af december 2021. Indtil da er dataene kun en information.

Undersøgelsen og manuskriptet, der genererer træer, findes i værktøjer / netværk (studie).

## 10. Leveres på hele ruten

Hvis laget fanger båndet på mindst 80% af den anvendte fraktion, og stationerne ikke er i syne, beregnes også tabet i kanalen: fri plads, plus kobling af antennerne (3 dB, hvis de er inde i kanalen, mere, hvis de er over eller under), plus resterende dæmpning γd = 5 · 10 − 5 · ae · f ^ (1 / 3) dB / mrad af ITU-R P452. Hvis det er mindre end tab uden trope bliver det forventede tab. [6]

Et bånd forbliver kun i kanalen, hvis dets bølgelængde ikke overstiger λmax = 2 · 2 · (2 / 3) · ≠ (ΔM · 10 − 6) · d (Kerr, eq. 17 [11]). Til dette kan det samme lag fælde 23 cm og 70 cm, men ikke 2 m. Men grænsen er ikke netto: Kerr advarer om, at selv bølger flere gange længere lider en masse af ledningen, og Hepburn og VHF / UHF DX Book taler om "spfered" kanter og "tilgivende" kanaler. Fra 1.3.1 bruger programmet en blød ledning: Hvis λmax er mellem λmax og 3 · λmax, går gevinsten gradvist fra 15 dB (λ = 3 · λmax) til den fulde ledningsgevinst (λ = λmax), med faktoren s = (λmax / λ − 1 / 3) / (2 / 3). I så fald tillades kanalfarverne. Log og Meteo linje langs ruten angiver punkterne med blød kanal.

## 10 bis. Via Monte

Når korrespondent er lukket bag horisonten, programmet søger den bedste retning til at pege antennerne: den oplyste hældning spreder signalet som et radarmål. Det gør cirklen af horisonten hver 5. (undtagen ± 15 ° omkring korrespondenten) og i hver retning tager den belyste horisont punkt, over 100 m og mellem 1 og 60 km. Et hurtigt skøn (frit rum, bitaktisk konvertering og 10 dB for hvert horisontniveau fra diffusoren til korrespondenten) vælger de 4 mest lovende, mindst 15 ° fra hinanden; for hver:

- behandle 1, station → relief, i det frie rum;
- behandler 2, relief → korrespondent, beregnet som om relief overføres fra 10 m over toppen, med samme forudsigelse (uden parabolsk ligning);
- konvertering med bistatisk radarligning, med ≠ = σ0 · A, σ0 = − 15 dB (bjergsamtale i VHF / UHF) og A området belyst af R1 -strålen (op til 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

Linjen "Anbefalet punkt" angiver azimuten af den bedste rute, hvis den koster mindre end den direkte. Ved 144 MHz med en aflastning på 20 km og en 15 ° yagi koster bjergvejen omkring 45 dB mere end de 2 ruter alene: det sker kun, når den direkte er lukket af naboforhindringer. Skønnet er brutto (± 10 dB), især for σ0.


Uden tab til bjerget (mulighed, fra 1.3.2). Med "Via monte uden tab op til bjerget" boks falder mellem stationen og diffraktionspunktet anses nul: det er som at bringe stationen til toppen (antenne på 10 m over punktet, samme magt, antenne og kabel). Skærmen vælger derefter det punkt med den mest frie horisont mod korrespondenten (ved paritet, den højeste) og resultatet viser ruten fra punktet til korrespondenten, med signal og S / N, ved siden af det samlede med diffusion. Det er en optimistisk grænse: Der står, at hvis retningen åbner, når bjerget rejser signalet godt, eller hvor man skal gå i laptop. Hvert punkt er givet med ten- karakter.

## 10 ter. Indgang til en fjern kanal

Hvis den ledning, der fanger bandet, begynder langt ud over stationens horisont, skal signalet ankomme. Programmet bringer signalet til udgangspunktet, i midten af kanalen, for diffraktion: langs Copernicus profil GLO- 30 søger kanten med den højeste Fresnel parameter (ITU-R P.526), med hævelse af det tilsvarende land,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

mere dæmpning på grund af krumning af toppen (afrundet hindring, P.526- 16 § 4.2), med R radius estimeret fra Copernicus GLO- 30 jord til ± 1 km fra kanten,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(for m · n > 4 er formen 34b i henstillingen). Barsis (NBS, 1963) målt på tre lange ruter ud over et bjerg (Colorado, Alaska, Europa) gennemsnitlige tab 10- 20 dB højere end den ideelle kant af Fresnel- Kirchhoff: afrundingen forklarer en masse (Barsis og Kirby, 1961: Pikes Peak med en radius på ca. 11,5 km). Resultatet sammenlignes med diffraktion på glat sfærisk jord; det er det værste. Derefter bevæger signalet sig i kanalen: ledig plads på hele ruten, resterende dæmpning af P.452 på afsnittet i kanalen og kobling af tilsvarende (3 dB indenfor, 1 dB hver 10 m udenfor). Hvis dette tab er lavere end det forventede tab, bliver det mekanismen ("adfærd (input by diffraction)"). Det er forfatterens præmis om italiensk geografi: med en nærliggende hindring langt under linjen, er negativ og indgangen koster lidt; med en dorsal front koster 15- 30 dB.

## 10 quater. ITM (Longley- Rice) og output fra kanalen

Fra 1.3.2 programmet indeholder Uregelmæssig Terrain Model 1.2.2 af NTIA / ITS (Longley og Rice, ESSA ERL 79- ITS 67, 1968; Hufford, Longley og Kispy, NTIA 82100, 1982), oversat til C # af den officielle kode for den amerikanske regering, som er fri for rettigheder. Oversættelsen giver de samme tal som originalen: automatisk samling sammenligner den hver gang med NTIA C + + -koden på fem testtilfælde (ned under 0,01 dB).

ITM beregner tabet i normal atmosfære på den virkelige profil Copernicus GLO- 30: ses med refleksion fra jorden, diffraktion (spigol og sfæriske jord vejet på grovheden af jorden Δh, det er forskellen mellem 10 og 90 ° percentil af kvoterne omkring ret af de mindste kvadrater) og troposcatter. Jordreaktivitet reduceres til den gennemsnitlige del af ruten, $N_s = N_0\,e^{-h/9460}$, og giver krumningen af den tilsvarende jord,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

Programmet bruger radioklimaet af den valgte rute som i § 10 sexies (indtil 1.3.4 altid tempereret hav, med N0 320 på jorden og 350 på havet), med N0 fra den gennemsnitlige reaktivitet af stedet (jord εr 15, ≠ 0,005 S / m; hav εr 81, ≠ 5 S / m), horisontal polarisering og variation over tid uden at placere (profilen er kendt). Det viser tabet overskredet i 50% af tiden og den, du har i 10% og 1% af den bedste tid. ITM modellerer ikke kanalerne: Variationen over tid er statistisk efter klima. Det tjener som den anden beregning af baseline ved siden af P.452; forskellen mellem de to giver en idé om usikkerhed.

Den anden anvendelse er den sidste strækning efter en ledning, der slutter før den tilsvarende. Ved udgangspunktet placeres en virtuel antenne halvvejs gennem kanalen, og ITM beregner kanalen til den tilsvarende, som overskridelse over det frie rum på 50% af tiden. Samlet tab

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

hvor A TX er koblingen af antennen (3 dB indvendigt, 1 dB hver 10 m udenfor), hvis ledningen starter tæt på, ellers er indgangen diffraktion af § 10 ter. Det er den grænse, forfatteren har givet sig selv: kontinuitet i laget plus højst resterende dæmpning. Hvis det er lavere end det forventede tab bliver det mekanismen ("adfærd (exit og sidste strækning ITM)").

## 10 quinquies. Øer, stræder og jordbundsforstyrrelser

Et eksempel fra Napolibugten (Anacapri, JN70CN) til det vestlige Middelhav viser, hvor ruterne krydser øerne:

| Bestemmelsessted | Azimut | Hvor det krydser øerne | Hindringer |
| --- | --- | --- | --- |
| Barcelona |  279°  | nord for Sardinien (Gallura) til 41,05 ° N, mellem 420 og 490 km | ca. 30 km syd for Boche di Bonifacio; Limbara (1359 m) ca. 20 km fra linjen |
| Boche di Bonifacio |  282°  | tæt på 41,3 ° N | ca. 11 km |
| Marseille |  296°  | Centralkorsika ved 42,2 ° N | bjerge op til 2700 m: en ledning under 2 km der afbryder |
| Valencia, Balearerne |  260–265°  | CentralSardinien | interne relieffer |

For Barcelona er det nok at pege til 282 ° i stedet for 279 ° fordi aksen passerer fra munden: 3., inde i strålen på en normal yagi.

Er munden en spændetrøje? For de lave kanaler, under et par hundrede meter, ja: øerne er vægtet og over jorden, om dagen, varmen bryder den omvendte. Selve strædet er bredt nok: omkring 11 km mod en første zone af Fresnel mindre end en kilometer til halvdelen af en 1000 km rute i 144 MHz. Problemet er vejret. The Mouths er en tragt for vinden: magert og mistro hastighed op og fjerne det lave lag. Ofte passagen er åben som geometri, men forstyrret som atmosfære. Med en stabil anticyklon og lidt vind kan i stedet være den gode passage.

Jord- havforskellen. De tæller. En kanal dannet på den tyrrhenske kyst afbrydes: signalet kommer ud fra kanalen (afsnittet efter udgangen, § 10 quater) og skal vende tilbage til en anden kanal på havet af Balearics, betaler igen koblingen. Kanalerne i højden, over 1500 m, passerer over Gallura uden at indse det; for det centrale Korsika gælder ikke.

I praksis: Hvis ruten krydser en bjergø, prøv en vis grad af korrektion mod strækket af frit hav, men ikke regne med stien med stærk vind i det smalle.

## Ti sexede. TN101 radioklima og tidsvariation (fra 1.3.5)

TN101 § 10 [25] beskriver, hvordan tabet af en rute ud over horisonten varierer i den lange periode omkring medianen, med forskellige kurver efter klima: Y (q) funktion siger, hvor mange dB tabet falder i q% af den bedste tid. ITM indeholder kurverne for syv klimaer. Klimaet tæller meget: på havet i det tempererede marine klima, på 144 MHz, i 10% af den tid, du tjener mange flere dB end på jorden i kontinentalt klima, fordi kanalerne er hyppigere.

Programmet løser ikke længere klimaet: det vælger det for hvert mellempunkt, så det virker over hele verden og ikke kun i Europa. Download fra Open- Meteo [26] tre års daglige værdier af ERA5 reanalyse (temperatur, fugtighed og jordtryk, regn) for cellen på 0,5 ° af det gennemsnitlige punkt, kun én gang; værdier forbliver i Data / CLIMA. Genoprettelse af jord

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

dag for dag, derefter det årlige gennemsnit og udflugt mellem månedlige gennemsnit, gennemsnitlig fugtighed og årlig regn. Reglerne følger beskrivelsen af klimaerne i TN101 § 10.2; grænserne mellem det ene klima og det andet er et kriterium for forfatteren:

- over 60 ° breddegrad: kontinental hærdet ( TN101 har ingen kurver for polært klima)
- mindre end 250 mm regn om året og gennemsnitlig fugtighed under 50%: ørken (Ns typisk 280)
- inden for 20 ° fra ækvator, Ns på mindst 350 og udflugt op til 30: ækvator (Ns typisk 360)
- inden for 32 ° og udflugt på mindst 60: subtropisk kontinentalt, dvs. monsooner (typisk udflugt 60- 100)
- mellem 10 ° og 32 ° med Ns på mindst 340: subtropisk marine (Ns typisk 370)
- begge horisonter på havet, over 20 °: marine hærdet på havet (det er definitionen af TN101);
- udflugt op til 30 i nærheden af havet (hav på ruten eller gennemsnitlig fugtighed på mindst 75%): tempereret hav på jorden
- ellers kontinental hærdet (typisk udflugt 20-40).

N0 for ITM er gennemsnittet reduceret til havniveau, N0 = Ns · e ^ (h / 9460). Uden netværk bruger du en reserve regel med breddegrad alene og havet fraktion, og linjen siger det.

Test med data ERA5 2023- 2025: Capri Ns 339 med udflugt 45 (kontinental hærdet på land, hav tempereret på havet, når begge horisonter er på havet); London 327 og 16 Wien 319 og 24 Abidjan 381 og 11 (equatory); Miami 365 og 36 (subtropisk mand); Delhi 337 og 82 (subtropisk continental); Riad 278 og 37, 90 mm regn (ørken). I Chile: Antopagasta 341 og 19 (subtropisk søm: kysten af Atacama, med den næsten faste Stillehavs inversion), Calama 232 på jorden, 2257 m, 14 mm regn (ørken), Valparaíso 331 og 11 (hærdet stjerne), Punta Arenas 313 og 5 (hærdet søm).

Linjen "Radioklima ( TN101)" viser klimaet, årsagen, Ns med halvdelen af udflugten og Y: hvor mange dBs tjener i 10% og 1% af tiden og hvor mange taber i 90%. Det er langsigtede statistikker og forbliver adskilt fra prognoser: det forventede tab følger tidspunktet for i dag med GFS-profiler, og summen af de to ting ville tælle dobbelt så unormal spredning.

## 10 septies. Pålideligheden af forudsigelse og verifikation med radiosonder (fra 1.4)

Radiosontjek. GFS ser kanalerne mindre godt, end det ser ud til: Dens vertikale opløsning nær jorden er omkring ti meter, og laget af en omvendt er ofte tyndere. At vide, hvor meget man kan stole på modellen her og i disse dage, programmet sammenligner det med de reelle radiobølger af den nærmeste station, fra arkivet IGRA v2 af NOAA [27] (offentligt domæne):

- tager fra listen over stationer den nærmeste aktive inden for 600 km (for Capri, Practice of Mare, ITM00016245)
- downloade den aktuelle år fil (opdateringer hver par dage) og holder lanceringen af 00 og 12 UTC sidste 15 dage;
- for hver lancering stammer reaktivitet N-niveauet pr. niveau (med luftfugtighed eller depression af dugpunktet), kvoterne af de niveauer, der ikke har dem med ipsometric ligning startende fra stationens andel, gradienten af den første km og den stærkeste ledning under 3000 m (M, der falder med andelen af mindst 2 enheder);
- fra tjenesten af historiske prognoser for Open- Meteo [15] GFS profiler af samme punkt på samme timer og analysere dem med samme kode for prognose;
- tæller de observerede kanaler, som GFS har set, de manglende og falske alarmer, og den gennemsnitlige og firkantede afvigelse af gradienten.

Verifikationen foregår i baggrunden for den første beregning af en behandling, højst hver 12. time; filerne forbliver i Data / IGRA og tallene i beregningsloggen. De radiosonde meddelelser, der kommer fra verdens vejrnetværk (TEMP) har kun standard og betydelige niveauer: de meget tynde kanaler flygte også til dem, og sammenligningen siger frem for alt, hvis GFS er meget forkert på en eller anden måde.

Pålidelighed. Linjen "Affidability" giver en høj, mellemlang eller lav vurdering af den forventede gevinst. Det er ikke en kalibreret sandsynlighed, som ville kræve års sammenligning med reelle links (§ 14), men en sum af punkter om, hvordan uafhængige spor (forfatterens kode):

| Adresse | Point |
|---|---|
| Aftale mellem modellerne: gennemsnitlig afvigelse mellem det forventede tab og P.452 med kanalerne, den parabolske ligning, og mellem baseline og ITM | op til 3 dB + 1; over 8 dB − 1 |
| Forhåndsprognose | inden for 24 timer + 1; over 72 timer − 1 |
| Kontinuiteten af det grundlæggende lag om behandlingen | mindst 70% + 1; under 30% − 1 |
| Lagets holdbarhed i de tilstødende timer | mindst 70% + 1 |
| Radiosondeverifikation | GFS blot mindst 3 gange ud af 4 + 1; mindre end en ud af to − 1; forkert gradient på mere end 15 N / km − 1 (maksimalt − 1 i alt) |
| Live bekræftelse langs ruten (klynge, PSKReporter, APRS, FM-DX), kun for nuværende tid | 1-2 par stationer + 1; 3 eller mere + 2; åbninger med en forventet gevinst under 2 dB − 1 |

Højt fra 3 point, gennemsnit fra 0 til 2, lavt under nul. En levende bekræftelse tæller som et par forskellige stationer, i retning inden for 20 ° fra ruten og med det gennemsnitlige punkt inden for 150 km fra sin linje, i den sidste time og en halv. I forbindelse med arkiver (§ 3 ter) er der ingen radiosoner eller live bekræftelser.

## 11. Sammenligning med ITU- R P.452

P452-linjen anvender ITU-metoden for kanaler og refleksion på lag (P.452 § 4.5 [6]) med ΔN-medianen GFS i stedet for den klimatologiske og p = 20% som kalibreringskonstant, som i CSIRO [10] -undersøgelsen. Det omfatter tab af empirisk kobling Alf under 0,5 GHz (ca. 28 dB til 144 MHz, 3,5 Det er kun en sammenligning. Det forventede tab forbliver det, der er anført i punkt 9.

Fra 1.4: P.452-18 komplet og verificeret. Sammenligningen bruger nu alle de grundlæggende metoder i P.452-18 [29] (§ 4.1-4.6): ledig plads med gas og multipath, diffraktion med det sfæriske land og Bullington profil på den korrekte glatte overflade for forhindringer, troposcatter, kanaler og refleksion på lag, og deres kombination. ΔN og N0 kommer fra GFS og fra stedet i stedet for ITU kort. Koden er blevet verificeret med de officielle testtilfælde i ITU-studiegruppen 3 (indsamlet i projektet Py452 [29]): på 194 tilfælde op til 2 GHz uden optankning af jorden den gennemsnitlige afvigelse på det samlede tab er 0,06 dB, det maksimale 0,54 dB; diffraktion 0,10 dB i gennemsnit, troposcatter 0,002 dB. Verifikationen har korrigeret to fejl i de tidligere versioner: perioden for sammenkobling af kanalerne brugte frekvensen i MHz i stedet for i GHz (ca. 60 dB for meget, forskudt andetsteds), og diffraktionen afveg fra kvoter af den glatte overflade allerede begrænset, med fejl op til 15 dB på visse profiler.

ITM (§ 10 quater) er også blevet sammenlignet med NTIA [30] (pointpunkt): De fem dele af den officielle fil giver de samme værdier procent af dB.

## 11 bis. Parabolsk ligning (fra 1.3.1)

Parabolic Equation Line er en fjerde beregning, kun af sammenligning, lavet som professionelle programmer for kanalerne (PETOOL; kurveformering ramme af M. Lytaev, MIT licens): i stedet for at estimere gevinsten fra lagene, det skrider bølgen langs ruten med split- step metode Fourier inden for den modificerede M refraktiv profil af GFS, taget fra det punkt af prognosen tættere på hver afstand. GFS niveauet tilføjer de anslåede spring i de potentielle kanaler (beregning A, 50 m i halve lag). Jorden Copernicus GLO- 30 går i trin (under jorden er feltet null), jorden er dirigent og strålen af antennen er en Gaussian med den anslåede åbning fra gevinst. Beregningen ser kredsløbene, dem, der taber, diffraktionen og koblingen af antennen; den ser ikke troposcatter, som tilføjes fra hinanden. Næste er 'profilmatch': det samme med standard atmosfære mindre den med den forventede profil.

Fra 1.3.2:

- Formulatoren er i bred vinkel med den nøjagtige fase af det frie rum:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- bunden på havet og kystsletten ved nul højde afspejler med koefficienten af Fresnel i horisontal polarisering, εc = εr − j · 60 · λ (hav εr = 81 og ≠ = 5 S / m; land 13 og 0.006 S / m), i den klare vinkel af ruten:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- Havets hårdhed reducerer den konsekvente refleksion ifølge Miller og Brown, med den effektive højde af bølgerne fra vinden til 10 m (σh = 0,0051 · U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- på havet omfatter profilen M fordampningskanalen (punkt 9 ter) med den neutrale logaritmiske profil:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Den tester med prototypen (10 m antenne på havet, gevinst på standardatmosfæren ved 100- 300 km): Med δ = 10- 30 m giver fordampningskanalen 1-3 dB til 144 MHz, 8- 37 dB til 432 MHz og 21- 66 dB til 1296 MHz. Ved 144 MHz i horisontal polarisering havet afspejler næsten som et metal (= 124; η Note 124; mere end 0,99 til et par tiendedele grad) og ruhed tæller lidt: den nye bund ændrer et par tiendedele af dB; det tæller mere fra 432 MHz op.

Grænser: over jorden forbliver den lodrette profil GFS-niveauet, så de tynde kanaler forbliver usynlige; jorden i trin er tilnærmelsesvis; strålen forbliver inden for 6th.

## 12. antenner, signaler og støj

- Yagi DL6WU: Δ9,4 + 7,8 · log10 (boom / λ) dBd (2,35 dB for dobbelt boom, DL6WU foranstaltninger på VHF Communications 3 / 1982), plus 2,15 for dBi [12].
- EIRP = strøm − kabel + TX gevinst.
- Signaler modtaget = EIRP − forventet tab + RX gevinst − RX kabel. S- meter IARU: S9 = − 93 dBm, 6 dB pr. enhed.
- Ekstern støj ifølge ITU-R P.372 [13]: galaktisk (Fa = 52-23 log f) mere kunstig i henhold til miljøet (by, bolig, landdistrikter, stille landdistrikter) eller en håndskrevet antenne temperatur.
- Tsys = Ta + Tpre + [290 (Lc − 1) + 290 (Fr − 1) · Lc] / Gpre til antennens terminaler (Friis formel). Fra 1.3.5 har modtagestationen altid antennepræamp, fast parameter: støjtal 0,8 dB (Tpre = 59 K) og 20 dB. Bag der er kabel (tab Lc) og radio, med grundlæggende Fr støj nummer 6 dB. Med 1 dB kabel falder kabel og radio bidrag fra omkring 1160 K til 12 K: støjen bestemmer himlen, miljøet og preamp. Gevinsten på 20 dB er en typisk værdi valgt af programmet.
- S / N i SSB, CW og FT8 i båndet på hver vej i forhold til den fastsatte tærskel.
- Sandsynligheden for perioden (fra 1.3.2): Forandring inden for timen er en normal fordeling af S / N omkring den gennemsnitlige timesats. Bray (QST, november 1961, s. 39, på kurverne i Norton 1959) giver en amplitude på 13,5 dB over ca. 100 miles, dvs. omkring 7 dB under og 7 over gennemsnittet, som falder næsten lige under 100 miles (3,5 dB til 50 miles); for en 'solid' link tager 7 dB fra budgettet. Taget ± 7 dB som ± 2‡: ≠ = 3,4 dB over 160 km, proportionalt med afstanden nedenfor. Sandsynligheden for, at en periode overskrider tærsklen på vejen er

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  med Φ normal distributionsfunktion: margin 0 dB = 50%, + 3,4 dB = 84%, + 7 dB (Brays "faste" margen) = 98%. Det omfatter ikke usikkerheden ved modellen, som er større.
- Digitale måder: S / N i 2500 Hz sammenlignet med tærskelværdierne målt ved 50% afkodning, uden forudgående information (AP). FT8 − 21 dB og FT4 − 17,5 dB for hvid støj; når mekanismen er troposcatter, anvendes tærskelværdierne med udvindelse "medium breddegrad forstyrret", FT8 − 18,6 dB og FT4 − 15,2 dB [21]. B og C har toner 2 og 4 gange større og med udvidelsen af den lille Doppler på 144 MHz troposfæren den samme tærskel. I fly scatter Doppler kan overstige tonerne af Q65 -60A (1,7 Hz): der er bedre 30B eller 15C. JT65A − 25 dB [22]. AP afkodningen (navnet på den allerede kendte eller slutningen af QSO) giver omkring 2 dB ekstra for FT8 og 1,5 til 2,6 dB for Q65; indtaster ikke tærsklen, fordi den ikke gælder for alle QSO. De "-24 dB" værdier, der ofte læses for FT8 er grænsen for WSJT- X forhold eller AP dekodning, ikke tærsklen på 50%. Q65 Q65 Q65 [24]

## 13. Response og datatider

Hver beregning måler sin egen tid: GFS-profiler (netværk, analyse, obligatoriske pauser på 20 s mellem partierne for Open- Meteo grænse), Copernicus GLO- 30 terræn (med download af ruder, 15- 30 MB hver, kun første gang), beregning. Den Response Time linje opsummerer dem; i registret rækkerne begynder med simpelt. Ved opgradering af nettet, registret også rapporterer GFS race anvendes, når det blev tilgængelige, og hvor gamle data er.

Fra 1.3.2 kan du også vælge ICON- 2I, modellen af agenturet ItaliaMeteo og Arpae på Italien på omkring 2,2 km, gennem Open- Meteo (model italia meteo arpae ikon 2i, to løb om dagen, 3 dage). Det dækker kun Italien og de nærliggende have og har mindre lave niveauer af GFS (1000, 925, 850, 700, 500 hPa): for kanalerne i højden er ikke bedre end GFS, men den fine gitter beskriver godt kyster, øer og hav på 2 m, det er fordampningskanalen. De variabler, som en model ikke har (strate grænse, temperatur af overfladen...) fjerne sig fra anmodningen. Fra 1.3.2 bruger den automatiske kilde kun NOMADS; Open- Meteo tjener, hvis NOMADS ikke reagerer, og i historiske tilfælde. Med "Opdatering af sig selv" feltet (tændte som standard) prognosen er uklikket: ved åbningen, ved hver ny GFS race på NOMADS (ca. 5 timer efter tidspunktet for løbet) og når det synlige område kommer ud for mere end en fjerdedel fra nettet; på højst et forsøg hvert 15 minutter, aldrig med en historisk sag.

Anmodninger på Open- Meteo har grænser pr. minut, pr. time og pr. dag for hver internetadresse. De downloadede profiler gemmes på disken (Dati / cache- gfs) for hvert løb og hver model: med samme løb, som ændres hver 6. time, spørger de allerede downloadede punkter ikke igen. Med den automatiske kilde starter du fra NOMADS og Open- Meteo tjener kun for manglende punkter; med Open- Meteo kun, på det tidspunkt eller den daglige grænse stopper du med det samme og siger, når du prøver igen. Historiske sager behandles ikke.

## 14. Validér modellen

Prognosen bør sammenlignes med reelle forbindelser. Beregningsloggen holder hvert nummer; programmet arkiv holder annoncer og dekodninger. For 432 og 1296 MHz, hvor pletterne er få, har de brug for rapporter fra operatørerne: hvem lavede forbindelsen, på hvilket tidspunkt, med hvilket signal. Sammenlign i mange timer den forventede gevinst med det målte signal siger, hvis tærskelværdierne skal flyttes.

Test programmer, der anvendes til P.452 og ITM er i mappen kildekode værktøjer; ITU testsager skal downloades separat, fordi programmet ikke omdistribuere ITU data.

## Kilder

1. NOAA / NCEP, Global Prognose System (GFS), global model ved 0,25 °, fire løb om dagen.
2. Open- Meteo, prognose API (open- meteo. com), gfs sømløs model, variabler på tryk niveauer og racing metadata.
3. Copernicus DEM GLO-30 (ESA; WorldDEM © DLR e.V. 2010- 2014 e © Airbus Defence and Space GmbH 2014- 2018, leveret som en del af Copernicus af Den Europæiske Union og ESA), 1 anden bue, GeoTIFF rammer på det åbne register over Amazon Web Services. Reserve: NASA / USGS Copernicus GLO- 30 i Terrain Tiles "skadi" af AWS.
4. ITU-R P.453, Radiobrydningsindekset: dens formel og brydningsdato, med digitale kanalkort (Study Group 3, © ITU, personlig og ikke-kommerciel brug).
5. B. R. Bean, E. J. Dutton, Radio Meteorology, NBS Monograph 92, 1966: Tabel 6.5 og § 4.4.
6. ITU-R P.45216, Prognose procedurer for vurdering af interferens mellem stationer på jordens overflade ved frekvenser over ca. 0,1 GHz: § 4.2 (diffration), eq. 45 (troposcatter), § 4.5 og eq. 49 (udført).
7. ITU-R P.834, Effects of troposfæric refraction on radiowave formering.
8. ITU-R P.525, Beregning af free-space dæmpning.
9. ITU-R P.526, Formering ved diffraktion: eq. 31 (cutcheon) og § 3 (sfærisk jord).
10. B. Indermuehle, H. Suzuki, Troposfærisk Ducting forudsigelse baseret på GFS Model Data på Inyarrimanha Ilgari Bundara, CSIRO Murchison Radioastronomi Observatory, Publikationer fra Astronomisk Society of Australia, 2026 (arxiv 2608.12861).
11. D. E. Kerr, Propagation of Short Radio Waves, MIT Radiation Laboratory Series vol. 13, 1951: eq. 17 og 18.
12. G. Hoch DL6WU, "Extremely Long Yagi Antennas", VHF Communications 3 / 1982, s. 130 ff., fig. 1 (målt til 432 og 1296 MHz i henhold til boomets længde).
13. ITU-R P.372, Radiostøj: galaktisk og kunstig støj for miljøet.
14. NOAA / NCEP, NOMADS, GRIB-filteret af GFS 0,25 ° tid (nomads.ncep.noa.gov); WMO GRIB2-format, kompleks pakning med rumlige forskelle.
15. Open- Meteo, Historisk prognose API (model prognose arkiv siden omkring 2021).
16. LukiBox, TropoLink, design af troposcatter ruter med P.617, NBS TN101 og ITM flanked (GitHub, Apache 2.0 licens).
17. ITU-R P.617- 5, Formeringsforudsigelsesteknikker og data, der er nødvendige for udformningen af radiorelæsystemer over horisonten, 2019.
18. RSGB, VHF / UHF Handbook; DL2FZN implementering (andi- f / troposcatter on GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Troposfærisk spredning og atmosfærisk cirkulation", Journal of Research of the NBS 64D, 1960, doi 10.6028 / jres.064d.014: signal uden for horisonten (1365 og 9380 MHz, på havet) og lodret bevægelse af luften.
20. ARRL Handbook 2022 (99a ed.), § 19.4.3-19.4.4: vejr og troposferisk formering.
21. S. Franke, B. Somerville, J. Taylor, FT4 og FT8 kommunikationsprotokoller, QEX juli / august 2020.
22. W3SZ, tærskelværdier for langsomme digitale tilstande ( JT65, JT9, QRA64) og valg af tilstand i henhold til formering, 2019.
23. QST, "Verden over 50 MHz", november 2022: åbning af 14-15 august 2022 mellem Manitoba og Kansas / Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Quick- Start Guide til Q65, 3. april 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss Predictions for Tropospheric Communication Circuits, NBS Technical Note 101, 1967 magasin edition: § 9 (troposcatter, F (θd), H0), § 10 og bilag III (radioklima og variation over tid).
26. Open- Meteo, Historical Weather API (ECMWF ERA5 gennemgang siden 1940; Copernicus Climate Change Service, CC BY 4.0 licens).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), version 2, NOAA National Centers for Environmental Information, doi 10.7289 / V5X63K0Q (public domæne): dataformat igra2- dataformat.txt og stationsliste.
28. FM-DX Webserver (NoobishSVK og samarbejdspartnere, licens GPL- 3.0) og offentlig liste over servers.fmdx. Org.
29. ITU-R P.452-18, Prognose procedurer for vurdering af interferens mellem stationer på jordens overflade ved frekvenser over ca. 0,1 GHz, 2023; testtilfælde af studiegruppe 3 (valideringseksempler), som indsamlet i I. Stevanovic, Py452 (GitHub).
30. NTIA / ITS, Uregelmæssig Terrain Model (ITM) 1.2.2, referencekode og punkt-punkt test tilfælde (GitHub NTIA / itm).
31. ITU-R M.1371, Tekniske egenskaber for et automatisk identifikationssystem, der anvender tidssikring med flere adgangsmuligheder i det maritime mobilfrekvensbånd VHF.
32. Kystverket (Norwegian Coastal Administration), AIS data åbne i realtid, IEC flow 62320-1 på 153.44.253.27: 5631, NLOD licens.
