# Előrejelző kézikönyv

> Automatikus fordítás olaszul: kétség esetén az olasz útmutató érvényes.

Az előrejelzési lap önmagában számítja ki a troposzfer terjedését: a látható terület indexének térképét, valamint az állomás és egy levelező közötti jelet. Ez a kézikönyv leírja az összes adatot, hogyan számítják ki, és melyik forrásból származik. A négyszögletes zárójelben lévő számok az alján található forrásokra vonatkoznak; a programban minden eredményben van egy komikus (szimbolo i), ugyanazzal a forrással és a bekezdésre való hivatkozással.

## 1. Mit csinál és mit csinál

A GFS [1, 2] modell függőleges hőmérsékletének és páratartalmának előrejelzése a légréteg rétegenkénti reaktivitását eredményezi, és megbecsüli, hogy a normál légkörhöz képest mekkora a jelnyereség. Az ösvény hozzá a valós talaj (Copernicus GLO- 30 [3]), diffrakció, troposzcatter, csatornák és vevőzaj.

Ez nem intézkedés: ez egy becslés egy időjárási modellről, amely több száz méter távolsággal rendelkezik. Arra szolgál, hogy összehasonlítsa a helyzeteket (ma jobb, mint tegnap, 70 cm jobb, mint 2 m, ez a kezelés jobb, mint ez), nem garantálni a kapcsolatot. A 14. bekezdés kifejti, hogy miként lehet bizonyítékot gyűjteni annak érvényesítéséhez.


> "A tilalmat nem lehet általánosítani, hanem a helyi morfológiával kapcsolatban tanulmányozni".
> - Volker Grassmann, DF5AI, jelentése: Flavio Egano, IK3XTV (2 méter)

Ez az elv vezérli a pont-pont számítást: minden egyes útvonalat a földön, a horizontot, a tengert és a könnyítéseket; a térkép megadja az általános képet, kezeli a választ.

## 2. Nyelvi parancsok

- Band: 144, 222, 432, 1296 vagy 2320 MHz (222 és 2320, 1.5.0.). A térkép és a számítás a kiválasztott sávot használja. A 222 MHz csak a 2-es régió (Americs) sávja. A 2320 MHz-en az antennahozam egy yagi, amíg a jelzett boom (képlet DL6WU): egy példabeszéd akkor a boom, hogy megadja ugyanazt a nyereséget.
- Most: a kurzor mozgatja az előrejelzést mostantól 72 órával előre, 3 órán belül.
- Frissítés előrejelzése (látható zóna): töltse le a GFS profilokat egy olyan rácson, amely legfeljebb 240 pontot tartalmaz, és lefedi a látható térképet. A rácsszög (0,5 ° vagy nagyobb) a nagyítástól függ.
- Stop: megszakítani a letöltés vagy számítás.
- Részletek megjelenítése (jobb oldali panel a térképen): három szint, Essential, Normal és Complete, kapcsolja be a dobozok egy csoportját; minden doboz akkor változik kézzel. A dobozok három csoportba tartoznak:
  - A térképen: izolinee del Gain, szintén 3-7 dB (tracting), izobare, termikus inverzió, időjárási jelek S ↓ ↑, korrelációs nyereség / nyomás, közvetlen látótér (4., 5., 7. és 9. bis.). A színek mindig maradnak.
  - A jel kiszámításakor: a számítás, a sík földi profil, a számítási napló és a részletes fájlnapló valamennyi sora.
  - Helyesbítések és élő adatok: időjárás-korrekciók (Misme, subsidence), légi-tengeri kontraszt, belső időjárás (ICON / AROME, METAR), csatornázás valószínűsége nyereség (prova), média foltok (corridoi), APRS 2 m ugrások és LoRa, veszteség nélkül a hegyen túl (4 bis, 9 bis, 9 quater, 9 quinquies, 9 sexies és 10 bis bekezdés).
  - Alapvető birtokol csak izolének, időjárás és média korrekciók foltok; Normál hozzáadott izobare, inverzió, időjárási jelek, közvetlen kilátás, sík föld, légi-tenger és APRS; Teljes bekapcsolja. A szint csak azt változtatja meg, amit látsz és amit a korrekciók megadnak: a számítások ugyanazok maradnak.
- Adatforrás és történelmi eset: onnan, ahonnan a profilok jönnek, és melyik nap néz (3 bis és 3 ter).
- Az állomásom és a hozzá tartozó berendezések: helymeghatározó, antennák, áram, kábelek, zaj (7. és 12. bekezdés).
- Számítsa ki a jelet és a borítás optika: a két számítás a földön (8- 13. bekezdés).
- Számítási napló: minden lépés az alkalmazott számokkal, az Adat- calcoli.log fájlban is.

## 3. A GFS-től a profilig

Minden egyes ponton a rács és minden órában olvasni a nyomást a földön, hőmérséklet és páratartalom 2 m, a szél 10 m, a magassága a határérték réteg, a CAPE és a hőmérséklet és a páratartalom képest 1000, 975, 950, 925, 900, 850, 800, 700, 600 és 500 hPa.

A szinteket az ipszometrikus képlettel és a virtuális hőmérséklettel számítják; a talaj alatti szintek ritkák. Minden szinten:

- N = 77,6 / T · (P + 4810 · e / T), T-vel kelvinben, P-ben és hPa-ban, valamint az ITU- R P.453- 14, eq. 9 telítettségi nyomásával, az EF korrekciós tényezővel (a hivatalos szövegben átvezérelve) [4].
- M = N + 157 · h, h km-ben: a módosított reaktivitás. Ahol M felmegy, ott van egy vezeték.

## 3 bis. Adatforrás

Az adatforrás menü kiválasztja, honnan származnak a profilok:

- Automatikus (ajánlott): GFS először a NOMADS [14], a NOAA szolgáltatás, amely forgalmazza a modellt: minden pillanatban a program kér két vágások a terület GRIB2 formátumban, és olvassa el őket magától; NOMADS nincs napi limit, csak egy percenként, hogy a program tiszteletben tartja. A széles rácsok (0,5 ° -tól felfelé) használja fájlokat 0,5 ° vagy 1. Minden 3 órában, sokkal könnyebb. A NOMADS által nem adott pontok, vagy ha a NOMADS nem válaszol, kérdezze meg az Open- Meteo [2] -t. A két forrás ugyanazt a modellt adja, és ugyanazt a kört, így össze lehet keverni ugyanabban a rácsban.
- GFS az Open- Meteo: csak Open- Meteo, mint az 1.2 (a határérték per perc várható).
- GFS a NOAA NOMADS-tól: csak NOMADS. Lassabban letölthető (két fájl óránként, fél másodperc az egyik kérés és a másik között, hogy ne haladja meg a NOAA határértéket), de nem használja az Open- Meteo határértéket.
- ICON- EU (DWD) és ECMWF IFS 0, 25 ° az Open- Meteo-tól: a teljes hálózatra és az útvonalakra alkalmazandó, a GFS-től eltérő modellek. Ezek nem keverednek a GFS: összehasonlítani két modell egy időben egy egyszerű módja annak, hogy hogyan az előrejelzés bizonytalan. Az ICON-EU csak Európára terjed ki; az ECMWF nem rendelkezik az összes GFS nyomásszinttel (a hiányzó szintek ugrása), és lehet, hogy nem rendelkezik a határérték réteggel.

A felhasznált forrás van írva az állapotsor és az első sor az eredmények (Adatforrás), hány pont jött minden szolgáltatás és hány a gyorsítótár. A lemez gyorsítótárát modell választja el.

## 3 ter. Történelmi esetek

A Historical Case menü az Open- Meteo [15] archívum GFS előrejelzéseivel dokumentált nyitást vizsgál: a térkép az ügy területére mozog, a zenekar beállítja magát, és az idő kurzor távozik az ügy első napjától. A Frissítés előrejelzésének megnyomásával töltse le az adott napok profiljait; a jelszámítás a jelenlegi előrejelzéshez hasonlóan működik. Arra szolgál, hogy összehasonlítsa a modellt a történtekkel.

Az első eset az, hogy a 2022. augusztus 14-15-i QST (November 2022, "The World Above 50 MHz" [23]): a nyitás nagy nyomás alatt Manitoba és Kansas / Missouri, 144-1296 MHz szinte minden FT8, a kanadai rekord 10 GHz 1228,56 km Q65 és jelek 1941 km. A második a Tirrhenianról és a Földközi-tenger nyugati részének 144 MHz-en történő megnyitásáról szóló, 2021. december 29. és 2022. január 2. közötti, az IC8TEM -ról szóló jelentésekből: első nyílások 29-en (737 km-ig), szélesebbek 31-en ( IT9GSF - EB5EA 1217 km), nagy nyitás Olaszország, Szicília és Spanyolország között január 1-jén. A régebbi esetekben (pl. 2000. szeptember) az Open- Meteo archívumban nincsenek adatok. Az archívumban hiányzik a limit réteg magassága: ott nincs korrekció.

## 4. Az index és a színek

Minden réteg között két szint a program hasonlítja össze az N csepp a küszöbértékek a táblázat 6.5 Bean és Dutton [5]: például 1000 és 850 hPa között a csökkenés akár 60 N / km normális, több mint 100 N / km szuperrefrakció. Egy szuperrefraktív réteg 10-15 dB nyereséget ér; egy csatorna, amely a sávot 20-25 dB-ről csapdázza, az M. Strong wind deficite szerint a földön, a magas limit réteg és a magas CAPE csökkenti a nyereséget, mert eltávolítják vagy eltörik a rétegeket [5, 4.4 §].

A szín a dB-ben kifejezett becsült nyereség, a rögzített skála minden témában egyenlő:

| Gain | Szín | Jelentés |
| 7 dB alatt | Senki. | szinte normális légkör |
| 7- 10 dB | kék | gradiens a normális felett |
| 10- 13 dB | zöld | szuperrefraktív réteg |
| 13- 16 dB | sárga | erős réteg, de csatorna nélkül |
| 16- 18,5 dB | narancs | nagyon erős réteg vagy túl vékony csatorna |
| 18,5- 21 dB | piros | Conduit Csapda |
| 21 dB | Lila | Erős és mély csatorna |

A kijelző doboz is 3-7 dB zóna között 3 és 7 dB, ahol valami jön létre, de marad a skála alatt, látható egy világos szürke korlátozó; színek nem változnak. A ponyva elhatárolja a saját előrejelzése által lefedett területet, és a maximális látható nyereséget mutatja: ha 7 dB alatt a térkép színtelen marad, mert a légkör majdnem normális, nem azért, mert az adatok hiányoznak. A letöltése közben egy új kattintás a Frissítés előrejelzés nem szakítja meg; megállítani van Stop.

A színek átláthatatlanok 82% -ra, így a téma háttere csak megváltoztatja őket. A lokátorrácsot és a négyzetneveket a színek fölé tervezték. Ha a jóslat nem ott, de Hepburn vagy F5LEN ad 5 vagy több sakk kártya jelenik meg a színével a forrás.

Csak a térkép ítélkezik. A jel számítása helyett azt ellenőrzi, hogy a réteg folyamatosan halad az útvonal mentén (9. bekezdés): a nagyon sárga kereszteződésű útvonal kevesebbet adhat, mint amit a térkép elgondolkodtat.

## 4 bis. A reklámok átlagos előrejelzése: folyosók (1.3.3-tól)

Author 's Criteria: egy kapcsolat önmagában nem szabad, hogy egy vezetéket. Az elszigetelt és rövid recepció lehet a szórása a tranzit sík (az APRS csomag nagyon rövid), egy nyitás néhány perc vagy hiba, és adna "csepp-magatartás" azok megtévesztés. A program felismer egy folyosót, amikor ugyanabban a bandában:

- legalább 3 pár független állomás (nincs közös állomás) legalább 300 km-es útvonalon;
- az útvonalak párhuzamosak: az azimut ± 15 ° -on belül van, a közös tengelytől 150 km-re lévő átlagos pontok;
- mind az elmúlt 30 percben, a sugár legalább 10 perces távolságban ismétlődik (kitartás);
- az ARS esetében az ugrás csak akkor számít, ha ugyanaz az ugrás ismétlődik;
- 1.3.4-től az 1500 km-t meghaladó útvonalak csak akkor számítanak, ha a sugár legalább két különböző forrásból (például PSKReporter és egy klaszterből) származik: egyetlen forrásból, a 2 m-es távolságokra, az EME-re, a meteor szétszórására vagy a rossz helymeghatározókra, mint a tropóra.
- 1.3.4-től nem számolják az állomásokat "a sugarakig": akiknek az elmúlt órában legalább 5 tudósítója volt 1000 km-nél hosszabb távolságban, legalább 150 ° -os ventilátoron. 2 m-ben a trópus irányított; a vevő, hogy "szabad" együtt Izrael, Portugália, Anglia és Olaszország 2000-3700 km, gyakran pozitív jeleket, szinte biztosan a frekvencia konfigurált rossz. A 17-22 / 11 / 2026 I5MZY archívumban a szállás 72% -a 2 m-nél több mint 1000 km-re érkezett az állomásokról, így az UTC 22 / 11-én 10: 53-kor OH6HLH, OZ1ITS, F4LUK, OM8ABC és SP2JLR volt, és a szűrővel a leghosszabb folyosó 2175 km-ről (regole 1.3.3) 615 km-re ereszkedett.

Forrás: klaszterfoltok (nem az AS / ACS jelöléssel), PSKReporter az MQTT-n keresztül, QSO-kon és WSJT- X / JTDX / MSHV dekódolásokon keresztül, valamint APRS ugrások 2 m-ben és LoRa 433 / 868 MHz-ben.

2 m és LoRa. Az APRS- IS read- only program (rotate. aprs2.net, európai szűrő) és rádióugrások kivonata az ismert helymeghatározó állomások között (sorgente → digitpeater → IGate), mint például a DXView és az APRS PropView VHF térképe (RF- YVY, Apache 2.0). Három sáv ér valamit: 2 m, LoRa 433 MHz (432-es sáv) és LoRa 868 MHz (1296-os Corridoi: egy vezeték, amely a 868 MHz-es frekvenciát is a legmagasabb frekvenciára hozza). A zenekar a LoRa tocall-ból (aprs- devichid list) és a komment frekvenciáiból vagy szavaiból származik; az ugrás csak ugyanazon sáv két állomása között érvényes.

A kényes pont az aktív ismétlések: egy 500 km-es jel két vagy három digitalizáló relével érhető el. Az ugrás tehát csak akkor számít, ha két valós és egymást követő adó között van:

- az útvonalat nyomon kell követni: minden digitalizátor, amely továbbította a nevét, és az ugrás mérik az egyik és a másik; egy álnév nélkül használt nominatív (WIDE1 *, WIDE2 *, regionális alias) megtöri a láncot, és ez a szakasz nem számít;
- rejtett továbbközvetítés: a program emlékeztet arra az útvonalra, amelyet minden forrás általában kér (például WIDE22-). Ha egy csomag kevesebb ugrással érkezik (WIDE2-1), és nem ad rá nominatív magyarázatot, a digitalizátor nyomkövetés nélkül továbbküldte, és a csomagot eldobják; a korábban nem látott források nem számítanak;
- digitalizátor az út közepén: ha a két állomás között, többé-kevésbé az úton, van egy digitalizátor ugyanabból az aktív sávból az elmúlt három órában, az ugrást elvetik, mert az átterjedhetett volna (különösen a digitalis Lora számára, amely az útvonal megváltoztatása nélkül továbbít);
- nem rádiós csomagok (qAC, qAX, TCPIP), amelyek egy IGate (harmadik fél), HF és különböző frekvenciák, állomások több mint 1500 m magasságban (palloni, repülőgép) és ugrik több mint 1500 km.

Hatás a térképre (1.3.4-től). Csak azt a területet húzza meg, ahol a minimum garantált: minden útvonal központi része körül ± 60 km-es sáv (hosszának 15% -85% -a), nem pedig a végállomásokon, ahol a vezeték nem lehet ott. A folyosók szalagjai együtt, semleges színnel (a szöveg) és félig átlátszó: az átfedéseket nem adják hozzá, és a szín nem keveredik össze a skála lila színével (21 dB és azon túl). A címkék (vonások, átlagos távolság, minimális nyereség) egymással vannak szkennelve; az egérrel a címkén megjelennek a folyosó útvonalai.

A területen, és csak az aktuális idő közelében (± 90 perc), az előrejelzés nem esik a minimumra. Az érvelés: ha az állomások valóban átmennek, a terjedés ott van, bármit is mond az időjárás modell.

Mivel a rövid útvonalak keveset érnek (1.3.4-től). 2 m-ben, 300 és 600 km között, két jó állomás (mintegy száz wattos, antenna, FT8 vagy CW) csatlakozik szinte minden nap még a normál légkört, troposzcatter: a jel diffúz a kis szabálytalanságok a levegő a közös köteg. Három vagy négy hely 500 km-en azt mondja, hogy a zenekar a szokásos módon működik, nem mintha lenne egy nyitás: GEKO Magazine n. 69 ( IU3QEZ) becslések a troposcatter körülbelül 440 km SSB QRP, 510 km SSB 50 W, 600 km CW QRP és 640 km SSB 500 W (források, 11 kör). Csak több mint 600- 700 km a troposcatter már nem elég, és egy sor párhuzamos kapcsolatok valóban jelzi a vezetéket vagy réteget. A 450- 600 km-es folyosó legfeljebb 1.3.3-ra növelte az előrejelzést 9- 12 dB-re, és a térkép olyan javulást mutatott, amely nem volt ott.

A kiindulási érték ezután az útvonalak átlagos távolságával egyezik meg:

- 400 km-ig: 3 dB;
- 400 km-től 700 km-ig: só lineáris módon 3-tól 10 dB-ig (500 km → 5,3 dB; 600 km → 7,7 dB);
- 700 km és 900 km között: 10 és 16 dB között; 900 km között marad 16 dB.

A 7 dB alatt, azaz a skála elején a minimum marad, hogy: a folyosót a címkével együtt rajzolják, látható, hogy a sáv működik, de a térkép színei nem változnak (a 3-7 dB mezővel együtt a szürke leválás jelenik meg). A 7 dB felett az értéket a független útvonalak számával (3 útvonal → 0,25; 6 vagy több → 1) és a kapcsolatok középértékével (-20 dB → 0,5; 0 dB vagy több → 1; nem ismert, mint a klaszterek helyén, → 0,75) mérik, 7 dB-től kezdve.

A minimális távolság 300 km marad: 500 km-re emelve az igazi rövidtávú nyílásokat is eltávolította volna (például egy vezetéket a tirrheni 400 km-en, amelyet az időjárás előrejelzése és a nagyon erős jelzések jobban felismernek, mint a távolból). Az I5MZY archívumban, a 22 / 11 / 2026-on 10: 53 UTC-nél, ezzel a szabállyal és a sugárszűrővel a leghosszabb folyosók 615 km (7,7 dB) és 540 km (6,3 dB) voltak; az 1.3.3-as szabályokkal elérte a 2175 km-t és 16 dB-t.

A minimum 1.3.3-ig a folyosó teljes téglalapján érvényes volt, és csak a távolságtól (10 dB-től 300-tól 16 dB-ig és 900 km-ig) függött: sok hosszú folyosóval (például 22 / 11 / 2026-tól, 12 2620 km-ig) majdnem egész Európát 16 dB-re emelte.

A nyereség görbék már nem rajzolnak "gocce": a kisebb szigetek 220 km mind a két irányban színes marad, de zárt görbe nélkül, hacsak egy folyosó nem erősíti meg őket. Kikapcsol a "Preview mediálta a foltok" -al.

## 4 ter. Élő érzékelők: FM- DX webszerver és AIS vevőkészülék (1.4-től)

Két további valódi megfigyelésforrás, amely a 2 m-es sáv folyosóin és a megbízhatóság megítélésén alapul (10 szepszis). Bekapcsolják és kikapcsolják a Details fülben.

Webszerver FM- DX. Sok távoli recepció rajongók FM (88- 108 MHz) tartsa a vevő csatlakozik az internetre az ingyenes FM- DX Webserver program (GPL- 3.0); a nyilvános lista szervers.fmdx.org [28]. Minden szerver azt mondja, az oldalon / api, a hangolt frekvencia, a jel a dBf és, ha dekódolta az RDS, az adó által elismert adatbázis. A program:

- Töltse le a listát 30 percenként, és tartsa a 60 legközelebbi online szervereket a QTH 1500 km-en belül;
- Egyszerre egyenként vallatja őket, 3 perc alatt, maximum 8 másodperccel (3 percenként egy szerver sem kap egynél több kérést);
- megtartja a vételt, ha az adó 150 km vagy annál nagyobb, és a jel legalább 10 dBf; az adó pozíciója a szerver, az azimut és a távolság.

Az FM-sáv 2 méternél alacsonyabb, és az azt szállító csatornák nem mindig hordják a 144 MHz-et; de a 300- 600 km-es távolságon a horizonton kívül szinte mindig tropo (vagy nyáron az E sporadic, hogy 100 MHz több mint 900 km). A térképen a fogadások lila vonalak "FM n km"; az állapotsorban a gróf, a lista a képregény.

AIS a vevőd. A hajók 161,975 MHz-en és 162,025 MHz-en (ITU- R M.1371 [31]) továbbítják helyzetüket, majdnem ugyanolyan frekvencián, mint 2 m. Egy AIS vevő (AIS- catcher, rtl- ais, egy dedikált vevő), amely továbbítja a mondatokat NMEA! Az AIVDM az UDP-ben az 10110-es porton minden hajót csatornaérzékelővé alakít: a program dekódolja a helyzetmeghatározási üzeneteket (1-es, 2-es, 3-as, 4-es, 18-as, 19-es és 21-es típusok, még több szilánkon is) és összehasonlítja a távolságot a normál rádióhorizonttal

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

a hajó antennájának magassága a típusból (20 m a teherhajók esetében, 30 m az utasok esetében, 6 m a halászat és a szórakozás esetében, 10 m a többiek esetében), valamint a vevőkészülék antennájának (alap: 10 m) alapján mérve. A látóhatár több mint 1,5-szeresének és több mint 50 km-nek megfelelő hajó vezetékes vétel: a térképen kék vonalként jelenik meg a QTH-tól az "AIS n km" üvöltéssel. Ez ugyanaz az elképzelés, mint a CSIRO [10] tanulmány, amely 162 MHz-es AIS fogadásokat használt a GFS csővezetékek előrejelzésének ellenőrzésére. Kikapcsolt alap: szolgál egy megfelelő vevő.

AIS a norvég parti állomásokról. Azok, akik nem rendelkeznek vevővel, használhatják a norvég Coastal Administration (Kystverket [32], NLOD engedély, regisztráció nélkül): a nyers kifejezések több mint 50 bázisállomás mentén a part, csak a föld (a műhold zárt része a hálózat). A program visszadobja az ismétlők által továbbított üzeneteket (a nullától eltérő ismétlődő mutató), és megtanulja a bázisállomások helyét a 4-es típusú üzeneteikből. Ha a kifejezés az átvevő állomás személyazonosságát hordozza, a távolságot ettől a távolságtól kell mérni; egyébként a hajóhoz legközelebb eső bázisállomástól, amely egy biztonságos alsó határ: aki a hajót kapta, az legalább ilyen távolság volt. A 300 m-re becsült bázisok antennájával (sokan magasságban vannak) a 150 km-t meghaladó és a horizont 1,5-szeresét meghaladó hajó vezetékes vétel; az alap-hajó párok a folyosókon lépnek be, mint a többi forrás. Fedezze az Északi-tengert és a Norvég-tengert; a Földközi-tenger esetében nincs nyílt forrás az ismert vevővel. Ki van kapcsolva, mert ez egy folyamatos áramlás körülbelül 3 kB / s.

## 5. Opcionális vonalak és összehasonlítás a nyomással és inverzióval

Gain görbék: 7, 10, 13, 16, 18,5 és 21 dB-es vonalak, a skála szélei, a mezőre merítve, a menetszögek módszerével, a címkével dB-ben.

Izofer: nyomás a tenger szintjén minden 4 hPa azonos GFS, az óra előrejelzés, a központok H és L

Termikus inverzió: a 925-nél vagy 850 hPa-nál a levegő mennyisége melegebb a 2 m-nél, + 1, + 3, + 5 és + 8 ° C-nál.

A kezelőszervek alatt egy sor adja meg a nyomásnövelési megállapodást, a látható területen fordított irányban: a Pearson korrelációs együtthatója -1 és + 1 között. A csatornák gyakran születnek az anticiklonok (a levegő, amely leesik, és fordítva), ezért a pozitív megállapodás a nyomás normális; de ugyanazon anticiklon a nyereség változik egy csomó között a tenger, a part és a hegyek. A fordított önmagában nem elég: hajlítsa a hullámok csak akkor, ha a levegő felett is szárító [5]. A vonal arra szolgál, hogy most, melyik a két legjobb magyarázza a színes területek. Ugyanez az összehasonlítás szerepel a nyilvántartásban.

## 6. Potenciális csővezetékek: kettős számítás

A GFS-szintek 200 és 1000 m között mozognak: vékony inverzió terjed, és a modell nem látja a vezetéket. Ha két szint között az N-csökkenés meghaladja a normál értéket (40 N / km), a levegő stabil (3 K / km alatti termikus gradiens) és száraz (0,8 alatti páratartalom), a program egy lehetséges csatornát vizsgál és kétféleképpen számítja ki:

- "A" számítás: 50 m-ben az összes koncentrált felesleges csepp.
- Számítás B: ugyanaz a csökkenés, amelyet az ITU- R P.453 [4] (földi vagy magas) éghajlati térképéről szedtek szét az adott terület csővezetékeinek jellegzetes vastagságán.

A hiány és a legnagyobb beszorult hullámhossz esetében a legalacsonyabb értéket kell tartani: ez egy óvatos becslés.

Az ITU- R P.453 adatok © ITU jellegűek, személyes és nem kereskedelmi célokra is felhasználhatók a forrás megjelölésével, de nem terjeszthetők: ezért nem szerepelnek a programcsomagban. Ha be szeretné kapcsolni a B számítást, csak töltse le a P.453 térképeket az ITU-ból a lapon: a program, miután megmutatta a használati feltételeket, töltse le a csővezetékek archívumát az ITU oldalról (emelt és felületi duct.zip) a felhasználó személyes használatára, vegye ki a fájlokat az Data / P453 -ban és kapcsolja be a számítást újraindítás nélkül. Alternatívaként letöltik az ITU- R Study Group 3 digitális termékoldalról (itu.int, ITU- R Study Group 3, Digital products, P.453, Surface data and Elevated Chine data), és elhelyezik a hét S OCCUR fájlt. TXT, SHICK. XX, S Stren. TXT, E OCCUR. TXT, E bázis. Twitter, E Thick. TXT és E Stren. TXT a program melletti adat- / P453 mappában, majd indítsa újra. A fájlok nélkül a program csak az A számítást használja, és azt a fülbe és a regiszterbe írja. Az "A" hiány és a P.453 jellemző intenzitása közötti arány anomália: a mai csővezeték a normálisnál hányszor erősebb.

## 7. Állomások és helymeghatározók

A főbérlőnek 4, 6, 8 vagy 10 karaktere lehet. 8 vagy 10 karakterrel a pozíció pontos, és a talajrész a Copernicus GLO- 30-ból származik: az antenna magassága elegendő a talajból. A 4 vagy 6 karakter a tér túl nagy: jobb írni a kvóta az antenna a tengeren; ha a program marad 0 a becslés a SRTM talaj közepén a tér plusz a magasság a földről, és jelzi azt az eredményeket. A megfelelő alapmagasság 3 m a talajtól; a 0 tengerszint feletti magassággal az SRTM talaj plusz magasság.

## 8. Föld, diffrakció és troposzcatter

Az útvonal profilját 30 méterenként (több mint 120 km széles) a Copernicus GLO- 30 útvonalon mintavételezik. A Föld sugarának megfelelője k = 157 / (157 + ΔN), ΔN a GFS-profiloktól az [6, 7] útvonal mentén az első km-ben mért N csökkenés.

Az állomások közelében lévő segélyek (1.3.2-től, a szerző kritériuma). P.452 fizet a horizont szögének lineáris, 0.573 dB / mrad: a megkönnyebbülés néhány tíz méter néhány száz méterre az antenna kerül tíz dB, sokkal több, mint amit megfigyelnek. Ezért az egyes állomásoktól számított 20 km-en belüli mentességek akár 6 dB-t is elérhetnek: az ezek miatti látószöget a legtávolabbi mentességek plusz 10,5 mrad tartományára korlátozzák. Az Ön állomására és a tudósítóra érvényes. A "Near Reliefs" sorban az áll, hogy hány DB szállt fel.

Földforrás (1.3.2-től). A kvóták a Copernicus DEM GLO- 30 [3]: 1 második ív, a tenger 0 és a part tiszta. A program 1.3.1-ig az AWS Terrain csempéjét használta. A part közelében ezek a terek összekeverik az SSRTM-et a tengerfenék alacsony felbontású adataival, és a sziget részesedését a tengeren terjesztik: Capri körül egy 80-100 m-es szellemgyűrűt hoznak létre 0,5 és 1 km között. Az IC8TEM 2026. november 21-én Észak-Nyugatnak nem létező horizontról számolt be; a Copernicus-szal való pont- by-point összehasonlítás megerősítette (94 m a Marina Grande-tól északnyugatra). Ez a + 2,6 ° -os hamis horizont körülbelül 26 dB troposzcatterbe került a parti állomásokra. A skadi táblák csak akkor maradnak tartalékként, ha Kopernikusz nem válaszol. A Kopernikusz keret súlya 15- 30 MB és a mentesítés csak egyszer; a csak a tenger nem létezik, és 0.

- Szabadtér: Lfs = 92,44 + 20 log f (GHz) + 20 log d (km) [8].
- Diffraction: Bullington method on the real profile plus ITU- R P.452- 16 § 4.2 [6] delta- Bullington gömbgrafikus földkorrekció, ITU- R P.526 [9] gömb veszteség.
- First Fresnel zone: sugar Ț( λ · d1 · d2 / d); ingyenes, ha a talaj elhagyja legalább 0,6 sugarú. Minden akadálynál látni fogja a v paraméter és veszteség J (ν) a kés éle [9].
- A profil kialakításánál a közvetlen sugár optikai és piros látótávolságban zöld, ha a föld alatt vagy a föld görbülete alatt halad át; a piros pontok azok az akadályok, amelyek a Fresnel első területére (travio vonal) betörnek. A tengeren a 0 m magasságban lévő "vörös pont" nem hegy, hanem a görbület felé tartó tenger. Az egérrel az orsónál vagy a pontnál elhaladva egy képregénynek tűnik, magyarázattal és értékekkel.
- Ha az antenna közelében a nyomáscsökkenés bezárja az irányt (például tíz fokos horizontot), a diffrakció és a troposzcatter több száz dB-t veszít: 300 dB felett a program azt írja, hogy "> 300 dB" és "egy szomszédos akadály által bezárt irány", a jel "< -230 dB" és az S / N arány "-60 dB". Ebben az esetben ajánlatos az "Ajánlott növény" és a "Via monte".
- Troposcatter: ITU- R P.452- 16 eq. 45-50% -a [6] idő, szögtávolsággal a horizontok és N0 a profilok.
- Tropo nélkül: a diffrakció és a troposzcatter erejének összege, soha a szabad tér alatt.

## 8 bis. Troposcatter: négy modell és bizonytalanság

P.452 mellett a program három másik modellel számolja ki a troposzcattert, ahogy a TropoLink [16] program is, és bizonytalanságként mutatja a különbséget:

- NBS TN101 § 9 [25] (1.3.5-től), medián: L = 30 log f -20 log d + F (θd) − F0 + H0 + Lgp. F (θd) a III. melléklet csillapítási funkciója analitikus formáiban (Ns 301) az Ns-re vonatkozó korrekcióval, H0 a 9,2: 144 MHz frekvenciagenerációs funkció, alacsony antennákkal a hullámhosszon, a talajból való visszaverődés részben eltörli a mezőt a közös térfogat alsó részén, és a veszteségsó 3-10 dB. Ns az óra GFS profilok, a hatékony horizontok és magasságok jönnek a Copernicus profil, Lgp = 0.07 · e ^ (0,055 (Gt + II)) a nyitó csatolási veszteség. Ez ugyanaz a forma, mint amit az ITM a belső, de a reaktivitás ma helyett az éghajlat. Az ITM-től 150 és 900 km között 24,4 dB-en belül és körülbelül 2 dB-en belül 144 MHz-en, az TN101 -nak nem megfelelő, egyszerűsített 9.2b. formájában. H0

- ITU- R P.617- 5 [17], medián: L = F + 22 log f + 35 log θ + 17 log d + Lc, f in MHz, θ in mrad, d in km, F = 0,18 · N0 · e ^ (- hs / 7,35) − 0,23 · ΔN és Lc = 0,07 · e ^ (0,055 (Gt + II)). Az N0 és a ΔN általában az ITU éghajlati térképeiből származik; itt minden órában használjuk a GFS profilokat ( N0 · e ^ (-hs / 7,35) a talajra irányuló reaktivitás, ΔN az első km csökkenése), így a troposzcatter is követi az időt.
- RSGB VHF / UHF kézikönyv Forma, DL2FZN [18]: L = Lfs + 24,44 + 4,283 Ln f + 0,06656 d. A meredekség a távolsággal majdnem egyenlő a JAPPER-rel (0,067 dB / km).

Közös térfogat (1.3.1-től): ez az a pont, ahol a két állomás sugarai találkoznak, mindegyik a látószögére hajlik, egy azonos sugarú Földön, ae = k · 6371 km. A TX-től a sugár z = hTX + x · θt + x2 / (2 · ae); egyenlő az RX-től kapott x = (hRX -hTX + d · θr + d2 / (2 · ae)) / θ-vel, a d / ae + θt + θr-rel. A sík horizontokkal és antennákkal azonos magasságban a bázis értéke d2 / (8 · ae): körülbelül 1,3 km 300 km, 3,7 km-től 500 km-ig, 9,4 km-től 800 km-ig. Minél nagyobb a térfogat, annál szárazabb és ritkább a levegő, és annál kisebb a terjedése: ezért több mint 800- 1000 km a troposzcatter elfogy. Az eredmények között szerepel az alap részesedése és helyzete, a reaktivitás, a gradiens és a páratartalom a GFS-ben ezen a magasságon, és az ezzel egyenértékű távolság Bray (QST, 1961 november): minden fok a horizont többé-kevésbé 111 km-re van. Hivatkozás: az IU3QEZ (GEKO Magazine n. 69) "Over the horizont in VHF" prezentációja.

A Troposcatter vonal, más modellek azt mutatják, hogy a két veszteség és bizonytalanság fele a különbség a legoptimistább modell és a legpesszimistább. Ezek csak összehasonlítások: a veszteség tropo nélkül marad P.452.

## 8 ter. délutáni troposzcatter a könnyítések felett (1.3.4.)

IK3XTV, Thiene ( JN55, az Alpok 10 km), működik nyáron délutánonként Dél-Németországban 400- 500 km, vizuálisok nélkül, erős jelek, de gyors és mély evanescence; a szerző tulajdonított őket "konvektív sejtek egy lassú vonat". A megfigyelés megerősítést nyert; a programban elfogadott magyarázat egy másik, fizikailag szilárdabb.

Délután a nap felkavarja a levegőt a mentések felett, és a határréteg 2-3 km-re emelkedik. A tetején a nedves levegő a fenti száraz levegő: ott a turbulencia a törésmutató (a méret, amely szabályozza a troposzcatter) maximális. Amikor ez a felső eléri a közös térfogatát az útvonal, amely 400-500 km körülbelül 2-3 km, a troposcatter erősítik. Ez magyarázza a délutáni időt, a nagy nyomást (néma hengeres, erős fűtés) és a gyors evaneszcenciát, ami a diffúzióra jellemző, nem pedig a csatornákra. A konvektív sejtek nem lencseként működnek: turbulenciát okoznak, és az újrakibocsátott réteg tetején lévő turbulencia terjeszti a jelet.

Következmények olvasási előrejelzések:

- A földön az első délután a legrosszabb az alacsony csatornáknak és rétegeknek, de nem a hegyeken túli troposzcatternek: a két dolgot külön olvassák;
- a program már rendelkezik a két rendelkezésre álló adattal, a modell által biztosított határérték-réteg magasságával és az útvonal közös térfogatának arányával (a "Common Volume" bejegyzés az eredményekben): ha közel vannak, a délutáni hegyi útvonal jobb lehet, mint a normál légkörben történő számítás;
- 1.3.4-től a pontszámítás figyelembe veszi: ha a közös térfogat a földön van, az útvonal mentén legalább 800 m-es szabadalmak vannak, a nap 15 ° -on van, a határréteg meghaladja a 800 m-t, és a réteg teteje (talajszint + határréteg magasság) a közös térfogat alapjától számított 500 m-en belül van, a troposzcatter 3 dB-t nyer; 500 és 1000 m között a lineáris nyereség nullára esik. A "Troposcatter délután". A hó az útvonal mentén (legalább 10 cm a talajon a modell szerint, hómélység változó Open- Meteo vagy SNOD a GFS a NOMADS) a megerősítés nem alkalmazandó: a hó a talaj hideg marad, és az átalakított réteg nem nő. A 3 dB értéke átmeneti, és valós csatlakozásokkal kell kalibrálni; időjárásjavítással kikapcsolja.

Forrás: F. Egano IK3XTV (Radio Rivista e www.qsl.net / ik3xtv, "Propagazione sulle 2 metri", "Celle convettive", "Troposcatter over the Alps"), 13.

## 9. Az alapréteg az útvonal mentén

Ez a jelszámítás lényege. Az útvonal mentén a GFS profilokat 25 km-enként veszik. Minden nyomásréteg esetében a leghosszabb olyan szakasz, amelyben ugyanazon réteg egymást követő pontokon van jelen; a csatorna csak legalább 40 m [10] vastag rétegnek számít. Ezek a következők:

- folytonosság: a km-től a km-ig, és az útvonal töredéke;
- felülre és alapra, és dőlésszögre m / km-ben;
- talaj a rétegen belül: az a km, ahol a hegyek a bázis fölé emelkednek;
- fedett föld: a tengeren a csatorna szinte mindig, dönt a terület hossza [10]. Ha a földterület meghaladja az útvonal 10% -át, a felhasznált részarány a minimális a folytonosság és a földterület lefedése között.

A trope nyereség a nyereség a réteg a használt frakció. Ha a profilok több mint fele szubrefraktív, a nyereség negatív.

## 9 bis. Időjárás-javítások: stabilitás, süllyedés, sztrájk

1.3.0-tól a profil három meteorológiai információt is tartalmaz, amelyek a nyilvántartásban (regave "stability (Misme)"), a Meteo vonalon az eredmények útvonalán és a Segni meteo dobozzal a térképen láthatók.

- A Misme stabilitása [5, 6. fejezet]. A Misme a látóhatáron túli mezőt a következő kompozit paraméterhez köti: M = a · (ge -40 + b · ΔW), a = 0,5 dB / N / km, az egyenértékű gradiens ge és a ΔW termikus stabilitás, a levegő 1 km-es emelésére irányuló munka. A program a ΔW = g · g (θ − θ0) / θ0 dz talajszint és 1 km feletti magasság között számítja ki, a standard atmoszféra körülbelül 56 J / kg. A nyereséghez hozzáadott érték 0,07 dB J / kg a szabványon túl, -4 és + 6 dB között korlátozva, és csak akkor számol, ha a sávot egyetlen csatorna sem fogja be (a gradiens már a Bean és Dutton indexben van). A kalibrálás ideiglenes: az arányokkal kell ellenőrizni (14. szakasz).
- Alsó és felemelő [19]. Moler és Holden az 1365-305 km-es, 13380 MHz-es tengeri útvonalon a legmagasabb, átlagosan 2,5 dB-es jelet találták, a levegő emelkedésével, és egy esetben körülbelül 20 dB-es megerősítést a süllyedés kezdetén 3 órán át, majd 22 dB-es csökkenést, amikor a levegő visszatért a közelítésre. A GFS 850 és 700 hPa-ra adja a függőleges sebességet. Ha mindkét szinten a levegő több mint 1 cm / s, és van egy fordított vagy éles csepp a potenciális refraktív index K (N jelentett adicatikusan 1000 hPa, amely kiemeli a száraz és meleg levegő esett a felső [5]), 1,5 dB hozzá; ha a levegő emelkedik több mint 5 cm / s, akkor felszállnak 2.
- Scirocco [20]. A friss tengeri levegő helyett a szaharai meleg és száraz levegő nagyon erős inverziót ad a Földközi-tenger keleti részéről Gibraltárig. Az S jel akkor jelenik meg, amikor 850 hPa-nál a szél 100-200 ° -ról jön, legalább 7 m / s, és a hőmérséklet legalább 16 ° C a Földközi-tengeren. Ez csak egy jel: a nyereség határozza meg a rétegek a profil.

A teljes nyereség nem haladja meg a 16 dB-t, a sárga végét: a korrekciók nyilvánvalóbbá teszik az erős rétegeket, de nem haladnak át a csatornákon (piros és lila marad a csatornákon).

- Tartósság (1.3.1-től). A legnagyobb nyílások a nagy nyomású napok után jönnek (VHF / UHF DX könyv; Biancomano és Leyshon 1998, szabály 12 óra; a jelentések 29 / 12 / 20212 / 1 / 2022 növekszik az első és a negyedik nap). Minden egyes cellára vonatkozóan a program legalább 13 dB nyereséggel számolja meg az előző 24 óra óráit, és 2 dB arányban összead, csak akkor, ha a nyereség már legalább 10 dB. A jelszámítás az útvonal mentén mért átlagot használja.

Hogyan kell olvasni a jeleket a térképen (Változás Időjárás jelek; 1.3.2 a szimbólum nagy dupla, és halad az egérrel egy jel megjelenik egy képregény a magyarázat és értékek a sejt):

| Aláírás | Szín | Ez mit jelent? | A tropára gyakorolt hatás |
|---|---|---|---|
|  ↓  | zöld | süllyedés: légcseppek (anticiklon), a sűrítéshez és szárításhoz szükséges hőenergia, erősíti a hátramenetet és szilárdan tartja | kedvező, + 1,5 dB |
|  ↑  | piros | felemelő levegő (elől, alacsony nyomás, konvekció): összekeveri az alacsony rétegeket, és megszakítja az inverziók és csatornák | kedvezőtlen, -2 dB |
|  S  | narancs | Szirup: forró és száraz levegő Szaharából a friss tengeri levegő felett | kedvező nyom, nincs korrekció: határozza meg a rétegeket |

A terület tele zöld ↓ alatt egy anticiklon a klasszikus jele egy kemény nyílás; piros ↑ nyilak mentén az útvonal azt mondja, hogy a rétegek törnek, bár a színe a sejt még mindig jó.

Az időjárás-javítók doboza kikapcsolja ezeket a javításokat, hogy lássa az 1.2-es modellt.

Az 593 MHz-es csatlakozáson 2021. december 29. és 2022. január 2. között, ugyanazon útvonalakkal összehasonlítva és két héttel később, az elkülönítési index (0,5 = none, 1 = perfect) 0,79 korrekció nélkül és 0,91 korrekcióval (a tető előtt 16 dB). Ugyanez az összehasonlítás mutatja a fő határértéket: az alacsony magasságban lévő tengeri csatorna, amely azokban az időkben a Campania és Liguria közötti jeleket hozta, nem látható a GFS szintjén.

## 9 ter. 1.3.2 Hírek: két becslés, mennyezet, nagy nyomás, tenger, állomások, gerincek

Óvatos és agresszív becslés. A gradiensből származó nyereség 0 dB-ről 10 dB-ig a normál határig nő a szuperrefrakció küszöbértékéig. Az 1000- 850 réteg esetében az óvatossági küszöb a Bean és a Dutton (100 N / km); az agresszív küszöbérték a klasszikus, 79 N / km-es Super- Reflect küszöb (k 2; P.453 használ - 100 N / km az első 100 m-ben), amely k50 = 157 / (157 − ΔN) -rel egyenlő, 2 (k = 2,5 = 94 N / km). A pont-pont számítás azt mutatja, hogy a két veszteség slanked; egy csatorna, amely csapdába ejti a sáv egybeesik. A térkép óvatos.

A 2500 m-es terület. Az utak és csatornák csak 2500 m-re vannak a föld felett: minél magasabbak az amatőr rádiók antennái, annál nem használják ki őket. A validálás 1500 m-rel megszűnt a leválasztási pont és a 16 dB feletti csatlakozások 4% -a, mivel télen a visszafordulások száma gyakran 1500 és 2500 m között van.

Magas a nyomás. + 1 dB, ha a 9 sejt közül legalább 7 1020 hPa vagy annál nagyobb nyomást gyakorolt a tengerre, és a szél gyenge az alacsony rétegekben (10 m 5 m / s alatt, 850 hPa 8 m / s alatt), kivéve a emelkedő mozgásokat.

Tengeri súly. A pontszámítási pontban a rétegek nyereségét 0,8 + 0,4 · μ1-rel kell megszorozni, ahol a μ1 az ITU- R P.452 (eq. 51) tényezője a hosszabb, folyamatos szárazföldi szakaszon: 1 a nyílt tengeren, amely kicsi, hosszú szárazföldi szakaszokkal.

Állomások és lebonyolítás. Amikor egy olyan csatorna, amely a sávot csak a traktus egy részére fogja fel, az egyes antennák részarányát a beépített szakasz elején és végén lévő csatorna alapjával és tetejével kell összehasonlítani; a nyereség szorzata 0,5 + 0,5 · · · (-ΔhTX / 300) · e ^ (-ΔhRX / 300)), Δh a csatornából való távolsággal. A vezeték szinte minden útvonalon a 10. § kapcsolása.

Réteg és gerenda. Ha a GFS határrétegének teteje (a leghatárosabb réteg talajsűrűsége) meghaladja az útvonal hasadékait (legfeljebb 300 m, ha a legmagasabb meghaladja az 500 m-t), a réteg törés nélkül áthalad a hegyeken: + 1,5 dB a borított gerincek töredéke esetén. Az IT9GSF megfigyelése Szicíliából Németországba kedvező Tyrrheniannal.

A tengerhez közeli szintek. A NOMADS forrás a program is letölti a felszíni hőmérséklet (a tenger az SST), hőmérséklet és a páratartalom 80 m, és a réteg 30- 0 hPa át a talajt. A tengeri pontokon (5 m alatti modellsebesség) ezek a szintek hozzáadódnak a profilhoz, az első nyomásszint alatt, hogy a csatorna 100-200 m-en legyen, amit a nyomásszintek nem oldanak meg. A földön nem használják: az éjszakai és a nappali rétegek még nem érvényesek. Az Open- Meteo csak felszíni hőmérsékletet ad.

Elpárologtató csővezeték. Az SST-től a hőmérséklet és a páratartalom között 2 m-re becsülik a párolgási csatorna becsült magasságát a semleges logaritmikus profillal (mint a Paulus és Jeske modellben, a stabilitás korrekciója nélkül): a víz szőrének levegője telítődik az SST-vel (98% a só esetében),

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

0 és 40 m között korlátozva. A 144 MHz-es hálózat csapdába ejtéséhez körülbelül 180 m (Kerr), majd 144 MHz-en az elpárolgási csatorna keveset erősít; 432 MHz-ről felfelé, alacsony tengeri antennákkal (11 bis bekezdés). Adja meg a parabolikus egyenletet és a sorban helyesbítések 1.3.2.

A nap ideje (látogatás). A program kiszámítja a nap magasságát minden ponton. Napról napra a földön, a nap több mint 15 ° és a határérték réteg több mint 800 m vagy a szél több mint 5 m / s, figyelmeztet, hogy a föld csatornák újra alakúak; éjszaka, a nap alatt -3 °, szél alatt 3 m / s és határérték réteg alatt 300 m, figyelmeztet, hogy a derűs égbolt lehet vezetni besugárzás, amely esik napfelkelte után. Nem a tengeren. Jelenleg nem számok, hanem észlelik őket: a decemberi validálásnak nincs elég nyári napja, hogy kalibrálja őket. Ez két pont, amit a szerző fontosnak tart, a napi megfigyelésből.

normál profil CRPL (alternatív). 40 N / km helyett a normál csökkenés a CRPL: N (h) = Ns · e ^ (-c · h), -ΔN az első km = 7,32 · e ^ (0,005577 · Ns) (Bean és Thayer 1959). A nedves levegő (N magas) a normális meredekebb, és egy erősebb gradiens, hogy nyereség; magasságban ez édesebb. Kiderült, hogy rossz, amíg a validálás azt nem mondja, hogy segít.

## 9-es. Kontraszt lég- és alacsony tengerek: az Adriai-tenger (1.3.3-tól)

A rádióhullámok nem érzik a tengerfenéket: érzik a kontrasztot a levegő és a víz felszíne között. A mélység azért számít, mert eldönti, milyen gyorsan követi a tenger hőmérséklete a levegőét.

Az Adriai-tenger alacsony. Az átlagos mélység körülbelül 250 m, de az északi medence ritkán haladja meg a 100 m-t, és a Trieszti-öböl 25 m alatt marad; csak délre esik 1200 m fölé. Néhány nap alatt egy réteg víz felmelegszik és lehűl, heteken belül a tirreni. Három tipikus helyzet van:

1. Tavasz és nyár elején, kedvezően. A tenger még mindig hideg, még az Alpok és Po folyók édesvize miatt is; forró és száraz levegőt hoz a síkságból vagy a Balkánról. A hideg víz feletti meleg levegő megfordítja a tengert (advection csővezeték): ez az Olaszország, Szlovénia és Horvátország közötti nyílások klasszikus állapota.
2. Ősz és tél borával, kedvezőtlen. Hideg levegő a melegebb tenger felett: az alacsony réteg instabillá válik, keveredik és a vezeték eltörik.
3. Egy bora után, esély. Csak azért, mert a tenger alacsony, egy bora néhány nap alatt lehűti. Ha forró levegővel lép be egy anticiklon, a levegő-tenger kontraszt erős, és a csatorna erősebb, mint általában.

Az Adriai-tenger szintén zárt csatorna az Appenninek és a Dinasztia között, kevesebb mint 200 km széles: a tengerszint továbbra is korlátozott, és a tengely mentén (Apulia-Venice-Trieste, körülbelül 700 km) lévő útvonalak mind a tengeren maradnak, ami a legjobb feltétele egy hosszú csatornának.

Amit a program kiszámít. A tengeri pontok, az időjárás korrekciók és a doboz "Contrasto ária-kanca":

| Feltétel | Korrekció |
| --- | --- |
| potenciális hőmérséklet 925 hPa-on (vagy 950) a 4 K-os SST felett |  |
| 7 K SST-n túl | + 2 dB |
| levegőnedvességgel 925 hPa-nál (80% felett) | -0,5 dB ezekre a bónuszokra |
| legalább 1,5 ° C-os hűtött tenger 72 órával korábban, kedvező kontraszttal |  |
| 2 m-es, 2 ° C-os levegőnél melegebb (keverés) | -1,5 dB |
| 4 ° C-os melegebb tenger | -3 dB |

A teljes korrekció -3 és + 3 dB között marad, és vezeték nélkül a nyereség a sárga tető alatt marad. A küszöbértékek átmenetiek: a standard légkörben a potenciális hőmérséklet 925 hPa-ra meghaladja a tenger mintegy 2-3 K-át, majd a 4 K máris fordított értéket jelez.

Az SST emléke. A modellek szerint a tengerek hőmérséklete majdnem állandó az előrejelzés során. A közelmúltban bekövetkezett csökkenés az előző három nap elemzéséből származik (Open- Meteo, csak felszíni hőmérséklet, csak tengeri sejtek): legfeljebb 72 órával az aktuális érték levonása előtt. Ha a szolgáltatás nem válaszol, a memória bónusz nem érvényes.

Határok. A part alatti és az Adriai-tenger felső részén található modellek SST-je durva; például a Po hideg tolla rosszul oldódik meg. A Batimetria nem adja meg a számítást: a források mindig megadják az SST-t, amely már összegzi a tengerfenék hatását. A légi-tengeri kontraszt részben átfedi egymást a Misme stabilitás végén (9 bis); ezért a bónuszok kicsik. A küszöbértékek a reklámok folyosóin és a QSO-n keresztül az Adrián keresztül maradnak.

## Kilenc váladék. Mélységi időjárás: hideg levegő a földön, meleg tenger és kampó a rétegekhez magasságban (1.6.0-tól)

A GFS sejtjei mintegy 25 km, és néhány szinten a föld közelében: nem látja a hideg levegőt, amely kialakul egy nyugodt éjszaka és nyugodt az állomás körül, sem a valódi különbség a levegő és a tenger mentén a parton. Az "In- deep Method (ICON / AROME, METAR)" mezővel az útvonal számítása többet kér.

Data. A két szélső és a 2-4 közbenső pontokban (hossz szerint) a program az Open- Meteo finom kötési mintáit kéri, a legszélesebbtől a legszélesebbig: AROME HD di Météo- France (1,3 km, Franciaország és Korzika), ICON- 2I di ItaliaMeteo- ARPAE (2,2 km, Olaszország), ICON- EU del DWD (7 km, Európa). A hőmérséklet 2, 80, 120 és 180 m, harmat, szél 10 m, felszíni hőmérséklet (a tengeren SST) és nyomás. A legközelebbi repülőtér a METAR (aviationweather.gov, NOAA), ha 40 km-en belül van, és 200 m-nél kisebb magasságkülönbséggel rendelkezik: hőmérséklet és harmat az állomás részénél (-6,5 K / km és -2 K / km), és a modellt 2 m-en helyettesíti. Az adatokat 30 percig őrzik, történelmi esetekben nem kérdezik.

Hideg levegő a földhöz a szélsőkig. A 2 m állandó (óvatos hipotézis) páratartalmával a program kiszámítja a 2 m és a legmagasabb rendelkezésre álló szint (180, 120 vagy 80 m) közötti törésfokot, és ha M csökken, a hiányt és a maximális beszorult hullámhosszt (Kerr).

| Extrém állapot (antenna a rétegben) | Korrekció |
| --- | --- |
| inverzió (forró levegő legalább 1 K) a föld csatorna, amely csapdába ejti a sáv | + 3 |
| inverzió szuperfénytöréssel (dN / dh ≤ -79 N / km) |  |
| antenna hátramenet felett, vagy nincs hátramenet |  0  |

A két végpont összesen legfeljebb + 4 dB. 144 MHz-nél a 100-200 m-es visszafordulás ritkán fogja be a sávot (erős deficit szükséges): általában csak a fénytörést erősíti. Ideiglenes értékek, pontokkal kell kalibrálni.

A legmelegebb tenger a levegőben. Télen, egy olyan tengerparton, mint a tirreni part, a tenger (16- 17 ° C) gyakran melegebb, mint a levegő (10- 12 ° C). A forró víz fölötti hideg levegő az aljáról felmelegszik, instabilsá válik és elegyül: a tengeri traktuson a csatornák eltűnnek a földre és a párolgásra. Egy magassági réteg (pl. a 950- 925 hPa mélységi fordulat) marad. Ezért, 1.6.0-tól a 9. § -os (-1.5 és -3 dB) légi-tengeri büntetés csak a talajhoz közeli rétegekre érvényes; egy 150 m-nél nagyobb alapú réteg esetében a térképen és az útvonal kiszámításakor sem távolítanak el semmit. Az útvonal kiszámításakor a légi-tengeri hulladék a finom modellekből származik, és az eredmény egyértelműen azt mondja: "A 6 ° C-os levegő melegebb tengere: a tengeri úton a levegő keverve van, nem vezet a talajhoz vagy a párolgáshoz; csak a magasságban számított réteget".

Magas réteghez csatlakozom (kritikus szög). Egy felemelt réteg csak a bejövő jelet hozza. Az antenna vízszintes félsugarának sugara körülbelül a következő szögben éri el a Δmétert: Az antenna és a réteg közötti legnagyobb távolság:

Δmax = ae · deficit · 10 − 6

20 M-os deficit esetén a jel akkor lép be, ha az antenna a réteg alapjától 170 méteren belül van. A számítás a Δmax-ot két pontban használja: az egész szakaszon lévő vezetékben (10. §) a csatlakozó csak a Δmax (3 dB + 1 dB minden további 10 m-nél) fölötti leválást számolja; a részleges vezetékben az állomások tényezője 0,3 + 0,7 · (fT · fR), f = e ^ (- (distraction − Δmax) / 200 m). Ha a két antenna egyike sem érkezik meg a rétegre, az eredmény azt jelzi: gyenge kapcsolás, valószínűtlen nyílás, kivéve, ha a réteg a part felé ereszkedik, vagy magasságban antennával (lásd a "hegyi út" 10 bis.

Az eredmény "helyi módszer" vonala a használt modelleket, a METAR-t, a két szélső fordulatot, a visszadobott légtengert és a horgot mutatja. A doboz ki lehet kapcsolni, hogy visszatérjen a 1,5.

## 9 szex. A rádióárvíz valószínűsége (1.7.0-tól)

A GFS néhány szinten közel a talajhoz (2 m, majd 1000, 975, 950, 925 hPa): egy 30- 100 m-es csatorna gyakran esik két szint közé, és a profil nem oldja meg. Összehasonlítva az archívummal egy éves rádióhullámmal, a GFS-sel, úgy tűnik, hogy a GFS refraktív gradiens a föld és csak 100 m között a csővezetékeket jobban felismeri, mint az eset (AUC 0,58). Sokkal jobb, hogy más méretet, hogy a GFS ad jó.

Oktatási adatok: 13 297 rádióhullám (00 és 12 UTC) 22 mediterrán állomásról (IGRA v2 NOAA archívum, 2021. december - 2022. november): Practice of Sea, Trapani, Decimomannu, Grottaglie, Udine, San Pietro Capofiume, Cuneo, Ajaccio, Nîmes, Madrid, Murcia, Palma de Mallorca, Zadar, Athén, Thessaloniki, Heraklion, Cyprus, Smyrna, Isparta, Algiers, Tunis, Marsa Matruh. Minden egyes felmérés esetében az első 500 m (dN / dh ≤ -157 N / km két szint között) csatornára van szükség: az esetek 34% -ában a földön (50 m alatti alap) 23% -ban, 11% -ban emelkedett. A GFS ugyanazon a ponton és ugyanabban az időben jön Open- Meteo, ugyanazokkal a változókkal, hogy a program letölti.

Változó. A modell a következőképpen néz ki: az N meredeksége 0100, 100- 300 és 300- 500 m-ben (a talajból a program többi részéhez hasonlóan számították ki); hőmérséklet és páratartalom 2 m-en; szél 10 m-en; a levegő és a felszín közötti különbség (a tengeren az SST); fordított és ugrásszerű páratartalom 2 m és az első szint között 975, 950 és 925 hPa között a talajszint felett; A leghasznosabb a páratartalom ugrás, a hőmérséklet 2 m, a melegebb vagy hidegebb levegő a felület és a fordított.

Modell. A sor 200 sekély döntési fák (gradiens fellendítése) mindegyik esetben: végzett, a földön, emelkedett. Fák vannak írva a programban, mint asztalok (nincs külső könyvtár, ez is működik a Windows 7). Ellenőrizd a kimaradt hónapok felét:

| Módszer | AUC | CSI Best |
| --- | --- | --- |
| kizárólag: gradiens GFS 0-100 m (mint korábban) |  0,58  |  0,34  |
| rádióhullám-modell, |  0,78  |  0,45  |
| modell, csak földi csatornák |  0,73  |  —  |
| modell, csak emelt csatornák |  0,83  |  —  |

Az AUC 0,68 és 0,89 között marad, szinte mindenhol: szigetek és partok 0,68- 0,75 (Ajaccio, Ciprus, Heraklion, Palma), Olaszország és az Adria 0,79- 0,85. Nem működik Anatólia belsejében (Smirne, Isparta, 0.5): a Földközi-tenger partvidékén kívül az értéket óvatosan kell figyelembe venni. Egy ERA5 -ra képzett modell a rádióhullámok helyett rosszabb volt (AUC 0,67), és nem használják.

Használata a számításnál. A valószínűséget a rács minden pontján és az útvonal mentén kell kiszámítani. Az eredmény "Conduit probability" vonala az útvonal mentén, a földön és azon túl, valamint a klimatológiai gyakoriság (34%) átlagát mutatja.

A "Process of church in gain (try)" in Details a valószínűség is belép a nyereség, csak akkor, ha a GFS profil még nem rendelkezik egy teljes vagy lágy csatorna, amely csapdába ejti a sávot:

| Valószínűség | Korrekció |
| --- | --- |
| 34% felett | 0 és + 4 dB között (100% → + 4 dB) |
| 34% alatt | 0-tól -2 dB-ig (0% → -2 dB) |

Csatorna nélkül azonban a nyereség a sárga tető alatt marad (16 dB).

Mert a doboz ki van kapcsolva. A 2022. április FT8 dekódoláson (14. §) sem a valószínűség, sem a korrekció nem választja el a nyitvatartási időt az összehasonlítástól. Az átlagos valószínűség a kapott útvonalak mentén alacsonyabb volt a nyitó napokon, mint két héttel később: az AUC 0,38 bármely csatorna esetében, a fentiek esetében 0,36. A nyereséghez hozzáadva a szétválasztás minden vizsgált változatban 0,53-ról 0,50- 0,52-re csökken (+ 4 / − 2 dB, + 6 / − 3 dB, csak extra, csak emelkedett). A modell felismeri a radionok által mért csatornákat, szinte mindig alacsonyan és gyakran a föld felett, nem pedig a 144 MHz-es nyílásokat több száz kilométernyi tengeren. Az ügy 2021. december végén történő vizsgálata még folyamatban van. Addig is az adatok csak információk.

A tanulmány és a forgatókönyv, amely fákat generál eszközök / hálózatok (study. py).

## 10. A teljes útvonalon

Ha a réteg a használt frakció legalább 80% -án csapdába ejti a sávot, és az állomások nem láthatóak, akkor kiszámítják a vezeték veszteségét is: szabad tér, plusz az antennák csatlakoztatása (3 dB, ha a vezetéken belül vannak, több vagy kevesebb), plusz a maradék xd = 5 · 10 − 5 · ae · f ^ (1 / 3) dB / mrad IQTU- R P452. Ha kevesebb, mint veszteség nélkül trope válik a várt veszteség. [6]

Egy sáv csak akkor marad a vezetékben, ha hullámhossza nem haladja meg az λmax = 2 × 2 / 3 értéket (ΔM · 10 − 6) · d értéket (Kerr, eq. 17 [11]). Ehhez a réteghez a 23 és 70 cm, de a 2 m nem. A limit azonban nem nettó: Kerr figyelmeztet, hogy még hullámok több alkalommal is szenved sok a csatorna, és Hepburn és a VHF / UHF DX könyv beszél "sphered" szélek és "elveszett" csatornák. A program 1.3.1-től puha vezetéket használ: ha az λmax az λmax és 3 · λmax között van, a nyereség fokozatosan 15 dB-ről (λ = 3 · λmax) a teljes csatornanyerésre (λ = λmax) jut, s = (λmax / λ − 1 / 3) / (2 / 3). Ebben az esetben a csatorna színe megengedett. A napló és a Meteo vonal az útvonal mentén jelzi a pontokat puha csatorna.

## 10 bis. Via Monte

Amikor a tudósító bezárul a horizont mögött, a program a legjobb irányra törekszik, hogy az antennák felé mutasson: a megvilágított lejtő radar célként terjed. Ötödször fut a horizonton (kivéve a levelező körül ± 15 ° -ot), és minden irányban a megvilágított horizontpontot veszi át, 100 m felett, 1 és 60 km között. A gyors becslés (szabad tér, bitaktikus konverzió és 10 dB minden egyes horizontszintnél a diffúzortól a levelezőig) a 4 legígéretesebb, legalább 15 ° -os távolságot választja a másiktól;

- kezelés 1, állomás → megkönnyebbülés, a szabad térben;
- Kezeli a 2, megkönnyebbülés → levelező, kiszámítva, mintha a megkönnyebbülés továbbított 10 m felett a tetején, azonos előrejelzés (nélkül parabolikus egyenlet);
- bistatic radar egyenlet konverziója a következő képlettel: R1

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

Az "Ajánlott pont" vonal jelzi a legjobb útvonal azimutját, ha a közvetlen útnál kevesebbe kerül. 144 MHz-en, 20 km-en és 15 ° yagi-n a hegyi út mintegy 45 dB-vel többe kerül, mint csak a 2-es útvonal: csak akkor történik meg, ha a közvetlen a szomszédos akadályok által le van zárva. A becslés bruttó (± 10 dB), különösen a σ0 esetében.


Anélkül, hogy veszteség a hegy (lehetőség, 1.3.2). A "Via monte veszteség nélkül egészen a hegy" a esés között az állomás és a diffrakció pont tekinthető null: ez olyan, mint az állomás a tetején (antenna felett 10 m a pont, ugyanaz a teljesítmény, antenna és kábel). A horizont ezt követően a legszabadabb látószögű pontot választja a levelező felé (paritással, a legmagasabbal), és az eredmény az útvonalat mutatja a ponttól a levelezőig, a jel és az S / N mellett, a teljes szórással. Ez egy optimista határ: azt mondja, ha az irány nyílik, amikor a hegy emel a jel jól, vagy hova megy a laptop. Minden pont a tíz karakter.

## 10 ter. Belépés egy távoli csatornába

Ha a csatorna, ami csapdába ejti a sávot, az állomás horizontján túl kezdődik, a jelnek meg kell érkeznie. A program a kiindulóponthoz hozza a jelet, a vezeték közepén, a diffrakció: mentén a Copernicus profil GLO- 30 kutat a szélén a legmagasabb fresnel paraméter (ITU- R P.526), a duzzanat az egyenértékű föld,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

a felső görbületnek (lekerekített akadály, P.526- 16 § 4.2) tulajdonítható csillapodás, a Kopernikusz GLO- 30 talajtól ± 1 km-re mért R sugara mellett,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(m · n > 4 esetében az ajánlás 34b formája). Barsis (NBS, 1963) három hosszú útvonalon mérve egy hegyen (Colorado, Alaszka, Európa) átlagosan 10-20 dB-rel magasabb, mint a Fresnel- Kirchhoff ideális széle: a kerekítés sok mindent megmagyaráz (Barsis és Kirby, 1961: Pikes Csúcs körülbelül 11,5 km sugarú). Az eredmény a sima gömbös talajon végzett diffrakció; ez a legrosszabb. Ezután a jel a vezetékben halad: szabad tér a teljes útvonalon, a P452 maradék csillapítása a vezetékben lévő szakaszon, és a megfelelő csatlakozása (3 dB belül, 1 dB 10 méterenként). Ha ez a veszteség alacsonyabb, mint a várt veszteség, akkor a mechanizmus ("magatartás (bemenet diffrakció)"). Ez a feltevés a szerző az olasz földrajz: egy akadály közel van a vonal alatt, v negatív, és a bejárat kerül kevés; a háti elülső költségek 15- 30 dB.

## 10 quater. ITM (Longley- Rice) és kimeneti csatorna

A program 1.3.2-től az NTIA / ITS (Longley and Rice, ESSA ERL 79- ITS 67, 1968; Hufford, Longley és Kissick, NTIA 82-100, 1982) 1.2.2-es szabálytalan terep modelljét tartalmazza, az amerikai kormány hivatalos törvénykönyvével lefordítva C # -ra, amely jogoktól mentes. A fordítás ugyanazokat a számokat adja meg, mint az eredeti: az automatikus összeállítás minden alkalommal összehasonlítja az NTIA C + + kóddal öt vizsgálati esetben (0,01 dB alatt).

Az ITM a Copernicus GLO- 30 valódi profilján a normál atmoszféra elvesztését számítja ki: a talajból történő visszaverődéssel, a diffrakcióval (a talajban a Δh egyenetlenséget mérlegelve, azaz a legkisebb négyzetek vonala körül a kvóták 10-90% -ának különbsége) és a troposzcatterrel. A talaj reaktivitása az útvonal ( $N_s = N_0\,e^{-h/9460}$) átlagos részére csökken, és az egyenértékű terület görbületét adja,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

A program a kiválasztott útvonal rádiós éghajlatát használja, mint a 10. § -ban (1.3.4-ig mindig a mérsékelt tenger, N0 320 a szárazföldön és 350 a tengeren), az N0 a hely átlagos reaktivitásából (talaj εr 15, a 0,005 S / m; tenger εr 81, az 5 S / m), a horizontális polarizáció és a változékonyság idővel anélkül, hogy ez a hely (a profil ismert). Azt mutatja, hogy a veszteség meghaladta 50% -ban az idő, és az egyik, hogy van 10% -ban és 1% -ban a legjobb időben. Az ITM nem modellezi a csatornákat: az időbeli változékonysága az éghajlat alapján statisztikai. A P452 melletti alapérték második számítása; a kettő közötti különbség bizonytalanságot ad.

A második használat az utolsó szakasz után egy vezeték, hogy vége előtt a megfelelő. A kilépési pontnál egy virtuális antennát helyeznek el a vezeték felénél, és az ITM kiszámítja a traktust a megfelelő ponthoz, mint a szabad tér fölötti többletet az idő 50% -ában. Teljes veszteség

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

ahol A TX az antenna csatlakozója (3 dB belül, 1 dB 10 méterenként kívül), ha a csatorna a közelben kezdődik, ellenkező esetben a 10 ter. Ez az a határ, amit a szerző megadott magának: a réteg folytonossága és legfeljebb a maradék csillapítás. Ha ez alacsonyabb, mint a várt veszteség, akkor a mechanizmus ("magatartás (kilépési és utolsó szakasz ITM)").

## 10 kérdés. Mélyedés: szigetek, szorosak és a Föld-tenger folytonossága

A Nápolyi-öböl (Anacapri, JN70CN) és a Földközi-tenger nyugati része között található példák azt mutatják, hogy az útvonalak a szigeteken keresztezik egymást:

| Rendeltetési hely | Azimut | Ahol átkel a szigeteken | Akadály |
| --- | --- | --- | --- |
| Barcelona |  279°  | Szardíniától északra (Gallura) az é. sz. 41,05 ° -ig 420 és 490 km között | 30 km-re délre a Bocche di Bonifacio; a Limbara (1359 m) mintegy 20 km-re a vonaltól |
| Bocche di Bonifacio |  282°  | é. sz. 41,3 ° -ig keskeny | körülbelül 11 km |
| Marseille |  296°  | Közép-Korzika, é. sz. 42,2 ° | hegyek 2700 m-ig: egy vezeték 2 km alatt megáll |
| Valencia, Balearics |  260–265°  | Közép-Szardínia | Belső mentességek |

Barcelona elég, hogy mutasson 282 ° 279 ° helyett, mert a tengely halad a szájból: 3., belsejében gerenda egy normál yagi.

A száj szoros? Az alacsony csatornák néhány száz méter alatt igen: a szigetek falaztak, és a föld felett nappal a fűtés megtöri a fordulatot. A szoros maga is elég széles: körülbelül 11 km, szemben az első zóna Fresnel kevesebb, mint egy kilométer fél 1000 km útvonal 144 MHz. A probléma az időjárás. A Mouths egy tölcsér a szél: sovány és mistral sebesség, és távolítsa el az alacsony réteg. Az átjáró gyakran nyitva, mint a geometria, de zavart, mint a légkör. A stabil anticiklon és a kis szél helyett lehet a jó átjáró.

Földi-tengeri egyenlőtlenség. Számítanak. A tirreni parton kialakult csatorna megszakad: a jel a csatornából jön ki (a kilépés utáni szakasz, 10. Az 1500 m feletti magasságban lévő csatornák anélkül haladnak át a Gallura felett, hogy észrevennék; Korzika középső része nem érvényes.

A gyakorlatban: ha az útvonal áthalad egy hegyvidéki szigeten, próbáljon meg némi korrekciót a szabad tenger felé, de ne számítson az áthaladásra erős széllel.

## 10 szex. TN101 rádiós klíma és időingadozás (1.3.5-től)

Az TN101 § 10 [25] azt írja le, hogy a horizonton túlnyúló útvonal elvesztése hogyan változik a középérték körüli hosszú időszakban, az éghajlat különböző görbéjével: az Y (q) függvény azt mondja, hogy hány dB veszteség esik a legjobb idő q% -ában. Az ITM ezeket a görbéket tartalmazza hét éghajlatra. Az éghajlat sokat számít: a tengeren a mérsékelt tengeri éghajlat, 144 MHz, 10% -ban az idő kapsz sokkal több dB, mint a szárazföldi éghajlat, mert a csatornák gyakrabban.

A program már nem javítja az éghajlatot: azt választja minden középpontban, így működik az egész világon, és nem csak Európában. Letöltés Open- Meteo [26] három éves napi értékek ERA5 reanalízis (hőmérséklet, páratartalom és talajnyomás, eső) a sejt 0,5 ° az átlagos pont, csak egyszer; értékek maradnak Data / CLIMA. A talaj helyreállítása

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

nap mint nap, majd az éves átlag és kirándulás között havi átlagok, átlagos páratartalom és éves eső. A szabályok az TN101 10.2. § szerinti éghajlatra vonatkozó leírásokat követik; az egyik klíma és a másik közötti határok a szerző kritériumai:

- a szélesség 60 ° -a felett: kontinentális temperamentum (az TN101 -nak nincs görbéje a sarki éghajlatra);
- évi 250 mm-nél kisebb eső és 50% alatti átlagos páratartalom: sivatag (N jellemző 280);
- az egyenlítőtől 20 ° -on belül legalább 350 N és legfeljebb 30: egyenlítői (N jellemző 360);
- 32 ° és legalább 60 ° -os kirándulás: szubtrópusi kontinentális, azaz monszun (tipikus kirándulás 60- 100);
- 10 ° és 32 ° között legalább 340 Ns: szubtrópusi tengeri (N jellemző 370);
- mindkét vízkör a tengeren, több mint 20 °: mérsékelt tenger a tengeren (ez az TN101 meghatározása);
- kirándulás a tenger közelében (a tenger az útvonalon vagy az átlagos páratartalom legalább 75%): mérsékelt tenger a földön;
- egyéb mérsékelt kontinentális (tipikus kirándulás 20- 40).

N0 az ITM az átlagos csökkent tengerszint, N0 = Ns · e ^ (h / 9460). Hálózat nélkül tartalékszabályt alkalmaznak, csak a szélességi fokot és a tengeri törtet, és a vonal ezt mondja.

ERA5 2023- 2025: Capri Ns 339, 45-ös kirándulás (kontinentális temperáció a földön, tengeri temperáció mindkét horizonton a tengeren); London 327 és 16 (temperált csillag); Bécs 319 és 24 Abidjan 381 és 11 (egyenlítő); Miami 365 és 36 (szubtrópusi férj); Delhi 337 és 82 (szubtrópusi kontinentális); Riad 278 és 37, 90 mm eső (sivatag). Chilében: Antofagasta 341 és 19 (szubtrópusi varrás: Atacama partja, a majdnem rögzített csendes-óceáni hátoldal), Calama 232 a földön, 2257 m, 14 mm eső (sivatag), Valparaíso 331 és 11 (temperált varrás), Punta Arenas 313 és 5 (temperált varrás).

A "Radio Climate ( TN101)" vonal mutatja az éghajlatot, az okot, az N-eket a kirándulás felével és Y-t: hány dB-t keres az idő 10% -ában és 1% -ában, és hány veszít 90% -ban. Hosszú távú statisztikáról van szó, és az előrejelzéstől elkülönítve marad: a várható veszteség a GFS-profilokkal együtt következik be, és a két dolgot kétszer ugyanannak a kóros terjedésnek számítanák.

## 10 szepszis. Az előrejelzés és az ellenőrzés megbízhatósága rádiózonokkal (1.4-től)

Radioszon ellenőrzés. A GFS kevésbé látja jól a csatornákat, mint amilyennek látszik: függőleges felbontás a talaj közelében mintegy 10 méter, és a réteg egy fordított gyakran vékonyabb. Hogy tudjam, mennyire bízhatunk a modellben itt és manapság, a program összehasonlítja a legközelebbi állomás valódi rádióhullámaival, a NOAA [27] IGRA v2 archívumából (nyilvános domain):

- 600 km-en belül (Capri, Mare Practice, ITM00016245) a legközelebbi aktív állomás listájáról veszi át;
- Töltse le a folyó évi fájlt (néhány naponta frissíti), és tartsa a kilövések 00 és 12 UTC elmúlt 15 nap;
- az egyes kilövések esetében az N reaktivitási szintet szintenként (a harmatpont nedvessége vagy lehangoltsága miatt), azon szintek kvótáit, amelyek nem rendelkeznek az állomás magasságától, az első km gradiensétől és a 3000 m alatti legerősebb vezetéktől kezdve (M, amely legalább 2 egységnyi kvótával csökken);
- töltse le az Open- Meteo [15] történelmi előrejelzéseinek szolgáltatásából ugyanazon pont GFS profilját ugyanabban az órában, és elemezze azokat azonos előrejelzési kóddal;
- Számolja a megfigyelt csatornákat, hogy a GFS látott, a hiányzó és hamis riasztások, és az átlagos és négyzet visszadobása a gradiens.

Az ellenőrzés a kezelés első számításának hátterében zajlik, legfeljebb 12 óránként; a fájlok az Adatban / IGRA-ban, a számok pedig a számítási naplóban maradnak. A világidőjárási hálózatból (TEMP) érkező rádiózonde üzeneteknek csak a szabványos és jelentős szintjeik vannak: a nagyon vékony csatornák is elszöknek előlük, és az összehasonlítás mindenekelőtt azt mondja, ha a GFS valamilyen módon nagyon rossz.

Megbízhatóság. A "Kapcsolhatóság" vonal magas, közepes vagy alacsony megítélést ad a várt nyereség. Ez nem egy kalibrált valószínűség, amely megköveteli éves összehasonlítás valós linkek (§ 14), hanem egy pont, hogyan független nyomokat (szerző kódja):

| Cím | Pontok |
|---|---|
| Megállapodás a modellek között: átlagos eltérés a várható veszteség és a P452 a csatornák, a parabolikus egyenlet, és a kiindulási és ITM | legfeljebb 3 dB + 1; 8 dB -1 felett |
| Előzetes előrejelzés | 24 órán belül + 1; 72 órán belül − 1 |
| A kezelés alaprétegének folytonossága | legalább 70% + 1; 30% alatti |
| A réteg állandósága a szomszédos órákban | legalább 70% + 1 |
| Radiosonde hitelesítése | GFS csak legalább 3 alkalommal a 4 + 1-ből; kevesebb mint egy a kettőből − 1; rossz gradiens több mint 15 N / km − 1 (maximum -1 összesen) |
| Élő megerősítés az útvonal mentén (klaszter, PSKReporter, APRS, FM- DX), csak a jelenlegi időben | 1102 pár állomás + 1; 3 vagy több + 2; nyílások 2 dB -1 alatti várható növekedéssel |

Magas 3 ponttól, átlagos 0 és 2 között, alacsony nulla alatt. Az élő megerősítés két különböző állomásnak számít, az útvonal irányától 20 ° -on belül, a vonalától számított 150 km-en belül, az elmúlt másfél órában. Az archívumok esetében (3 ter) nincsenek rádiók vagy élő megerősítések.

## 11. Összehasonlítás ITU- R P.452-vel

A P452-es összehasonlítási vonal az ITU módszert alkalmazza a rétegeken lévő csatornákra és tükörképekre (P.452 § 4.5 [6]), a GFS ΔN középértékével a klimatológiai egyenérték helyett, és p = 20% kalibrációs állandóként, mint a CSIRO [10] vizsgálatban. Magában foglalja a 0,5 GHz alatti (körülbelül 28 dB-től 144 MHz-ig, 3.5-ig terjedő) empirikus csatlakozó Alf elvesztését. Ez csak egy összehasonlítás: a várható veszteség a (9) bekezdésben foglaltak szerint marad.

1.4: P.452- 18 teljes és ellenőrzött. Az összehasonlítás most a P.452-18 [29] (4.11-4.6.) összes alapmódszerét alkalmazza: szabad tér gázzal és multipath-tal, diffrakció a gömb alakú földdel, és Bullington profilja a megfelelő sima felületen az akadályok, troposcatter, csatornák és visszaverődés rétegeken, és ezek kombinációja. A ΔN és az N0 a GFS-ből és az ITU térképek helyett a helyről származik. A kódot ellenőrizték a 3. számú ITU-vizsgálati csoport (a Py452 [29] projektben gyűjtött) hivatalos vizsgálati eseteivel: a 194 esetben legfeljebb 2 GHz a talajba merítés nélkül az átlagos eltérés a teljes veszteségben 0,06 dB, a maximum 0,54 dB; a diffrakció 0,10 dB átlagosan, a troposzcatter 0,002 dB. Az ellenőrzés kijavította az előző verziók két hibáját: a csövek csatlakozásának időtartama a frekvenciát a MHz-ben, nem pedig a GHz-ben használta (körülbelül 60 dB a túl sok, másutt kiegyenlített), és a diffrakció már korlátozott mértékben tért el a sima felület kvótáitól, egyes profilokon 15 dB-ig terjedő hibákkal.

Az ITM-et (10% -os kveter) is összehasonlították az NTIA [30] kód vizsgálati eseteivel (pont-pont): a hivatalos fájl öt szakasza azonos dB százalékát adja.

## 11 bis. Parabolikus egyenlet (1.3.1-től)

A Parabolikus Egyenlet vonal egy negyedik számítás, csak összehasonlítás, készült, mint szakmai programok a csatornák (PETOOL; a hullámterjedési keret M. Lytaev, MIT licenc): ahelyett, hogy a nyereség a rétegek, a hullám halad az útvonal mentén a split-step módszer Fourier a módosított M refraktív profil GFS, vett a pont előrejelzés közelebb minden távolság. A GFS-szinteket hozzá kell adni a lehetséges csatornák becsült ugrásaihoz (A számtan, 50 m félrétegben). A talaj Copernicus GLO- 30 belép lépéseket (a föld alatt a mező nulla), a talaj vezető és a sugár az antenna egy Gaussian a becsült nyílás a nyereség. A számítás a vezetékeket, a veszteseket, a diffrakciót és az antennák csatolását látja; nem látja a troposzcattert, amelyet külön adnak hozzá. A következő a 'profilmérkőzés': ugyanaz a standard légkör kevesebb, mint a várt profilt.

1.3.2-től:

- a szaporító széles szögben van, a szabad tér pontos fázisával:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- a tenger és a part menti síkság zéró magasságban mért alja a fresnel vízszintes polarizációs együtthatójával, a εc = εr -j · 60 · λ · (a tenger εr = 81 és az 5 S / m; az ország 13 és 0,006 S / m), az útvonal tiszta szögében:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- a tenger egyenetlensége csökkenti a Miller és Brown szerinti következetes visszaverődést, a hullámok tényleges magasságával a széltől 10 m-re (σh = 0,0051 · U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- a tengeren az M profil magában foglalja a párolgási csatornát (9. szakasz ter) a semleges logaritmikus profillal:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Teszt a prototípussal (10 m-es antenna a tengeren, 100-300 km-es standard légkörben): az elpárolgási csatorna 144 MHz, 8- 37 dB és 432 MHz és 21- 66 dB és 1296 MHz között van. A 144 MHz-es vízszintes polarizáció mellett a tenger szinte fémként tükröződik (a 124; a 124; az 124; a több mint 0,99-től néhány tized fokig), és a durvaság alig számít: az új alsó rész néhány tized dB-t változtat; a 432 MHz-ről többet számít felfelé.

Határok: a föld felett a függőleges profil a GFS szintjeinél marad, így a vékony csatornák láthatatlanok maradnak; a talaj a lépcsőknél megközelíthető; a gerenda 6-on belül marad.

## 12. antennák, jelzés és zaj

- Yagi DL6WU: 9,4 + 7,8 · log10 (boom / λ) dBd (2,35 dB kettős bumm, DL6WU intézkedések VHF kommunikáció 3 / 1982), plusz 2.15 dBi [12].
- EIRP = teljesítmény - kábel + TX nyereség.
- Jelzett = EIRP - várható veszteség + RX nyereség - RX kábel. S- méter IARU: S9 = -93 dBm, 6 dB egységenként.
- Külső zaj szerint ITU- R P.372 [13]: galaktikus (Fa = 52 − 23 log f) több mesterséges szerint a környezet (város, lakóhely, vidéki, csendes vidéki) vagy kézzel írt antenna hőmérséklet.
- Tsys = Ta + Tpre+ [290 (Lc -1) + 290 (Fr -1) · Lc] / Gpres az antenna termináljaira (Friis formula). 1.3.5-től a fogadó állomásnak mindig van egy antenna preamp, rögzített paramétere: 0,8 dB (Tpre = 59 K) zajérték, és 20 dB-t nyer. Mögötte a kábel (Lc veszteség) és a rádió, az alapvető Fr zaj száma 6 dB. 1 dB kábellel a kábel és a rádió hozzájárulása 1160 K-ról 12 K-ra csökken: a zaj határozza meg az eget, a környezetet és a preamp-et. A 20 dB nyereség a program által választott jellemző érték.
- S / N az SSB-ben, a CW-ben és az FT8 -ban minden irányban, a küszöbértékhez képest.
- Valószínűségi időszak (1.3.2.): az egy órán belüli evaneszcencia az S / N normál eloszlása az átlagos óránkénti érték körül. Bray (QST, 1961. november, 39. o., Norton 1959 görbéjén) 13,5 dB amplitúdót ad körülbelül 100 mérföldön keresztül, azaz körülbelül 7 dB-rel az átlag alatt és 7-tel az alatt, ami majdnem 100 mérföld alá esik (3,5 dB-től 50 mérföldig); egy "szilárd" kapcsolathoz 7 dB-t vesz igénybe a költségvetésből. A ± 7 dB értéket 160 km-en belül kell megadni: Annak valószínűsége, hogy egy időszak meghaladja az út küszöbét,

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  normál eloszlási funkcióval: határértéke 0 dB = 50%, + 3,4 dB = 84%, + 7 dB (Bray "szilárd" határértéke) = 98%. Nem foglalja magában a modell nagyobb bizonytalanságát.
- Digitális módszerek: S / N 2500 Hz-ben az 50% -os dekódolásnál mért értékekhez képest, előzetes információ nélkül (AP). FT8 -21 dB és FT4 -17,5 dB a fehér zajra; amikor a mechanizmus troposzcatter, a küszöbértékeket "media szélesség zavarral", FT8 -18,6 dB és FT4 -15,2 dB [21] esetén alkalmazzák. B és C tónusok 2-4-szer szélesebb, és a kis Doppler bővítés a 144 MHz troposzféra, ugyanaz a küszöb. A repülőgép szórása a Doppler meghaladhatja a hangok Q65 -60A (1,7 Hz): vannak jobb 30B vagy 15C. JT65A -25 dB [22]. Az AP dekódolás (a már ismert QSO neve vagy vége) 2 dB extra FT8 -ra és 1,5-2,6 dB Q65 -ra; nem adja meg a küszöbértéket, mert nem érvényes minden QSO-ra. A FT8 -ra gyakran olvasható "-24 dB" értékek a WSJT- X kapcsolatok vagy az AP dekódolás határa, nem pedig az 50% -os küszöbérték. Q65 Q65 Q65 [24]

## 13. Válaszidő és adatidők

Minden számítás a saját idejét méri: GFS profilok (hálózat, elemzés, kötelező szünetek között a tételek az Open- Meteo limit), Copernicus GLO- 30 terep (a letöltés a táblák, 15- 30 MB minden, csak az első alkalommal), számítás. A válaszidő sor összefoglalja őket; a regiszterben a sorok TEMPI-vel kezdődnek. A hálózat korszerűsítésekor a nyilvántartás az alkalmazott GFS versenyt is jelenti, amikor az elérhetővé vált, és az adatok hány évesek.

1.3.2-től az ICON- 2I, az ItaliaMeteo és az Arpae Ügynökség modelljét is választhatja az olaszországi Open- Meteo (modell italia meteo arpae ikon 2i, naponta két verseny, 3 nap) segítségével. Csak Olaszországra és a közeli tengerekre terjed ki, és a GFS (1000, 925, 850, 700, 500 hPa) alacsonyabb szinttel rendelkezik: a magasságban lévő csatornák esetében nem jobb, mint a GFS, de a finomrács a 2 m-es tengerpartokat, szigeteket és tengert írja le, azaz a párolgási csatornát. Azok a változók, amelyekkel a modell nem rendelkezik (korróziós határérték, a felület hőmérséklete...) eltávolodnak a kéréstől. 1.3.2-től az automatikus forrás csak NOMADS-t használ; az Open- Meteo akkor szolgál, ha a NOMADS nem reagál, és történelmi esetekben. A "Frissítés önmagában" mezővel (hibásan megvilágítva) az előrejelzés nem érhető el: a nyitáskor, minden új GFS versenyen a NOMADS-on (kb. 5 órával a verseny kezdete után), és amikor a látható terület több mint negyede jön ki a rácsról; legfeljebb 15 percenként, soha egy történelmi esettel.

Az Open- Meteo kérések percenkénti, óránkénti és napi határértékei minden internetes címre vonatkoznak. A letöltött profilok a lemezen (Dati / cache- gfs) vannak elmentve minden egyes versenyre és modellre: ugyanazzal a versennyel, amely 6 óránként változik, a már letöltött pontok nem kérnek többet. Az automatikus forrás indul a NOMADS és Open- Meteo csak a hiányzó pontokat; az Open- Meteo csak, az időben vagy a napi limit azonnal megáll, és azt mondja, ha újra megpróbálja. Történelmi ügyek nem kerülnek zárolásra.

## 14. A modell jóváhagyása

Az előrejelzést össze kell hasonlítani a valós kapcsolatokkal. A számolónapló minden számot megtart; a program archívuma hirdetéseket és dekódolást tart. A 432-es és az 1296-os MHz-es frekvencián, ahol kevés a hely, az üzemeltetőktől kell jelentést kérniük: akik a kapcsolatot létesítették, mikor, milyen jellel. Hasonlítsa össze sok órán át a várt nyereség a mért jel azt mondja, ha a küszöbértékeket kell mozgatni.

A P.452 és ITM tesztprogramok a forráskód-eszközök mappájában vannak; az ITU teszteseteket külön kell letölteni, mert a program nem osztja újra az ITU-adatokat.

## Forrás

1. NOAA / NCEP, globális előrejelzési rendszer (GFS), globális modell 0,25 °, négy verseny naponta.
2. Open- Meteo, előrejelzés API (open- meteo. com), gfs zökkenőmentes modell, változók nyomás szinten és versenymetaadatok.
3. Copernicus DEM GLO- 30 (ESA; WorldDEM © DLR e.V. 2010- 2014 e © Airbus Defense and Space GmbH 2014- 2018, amelyet az Európai Unió és az ESA a Copernicus részeként szállít), 1 második ív, GeotifF keret az Amazon Web Services nyílt nyilvántartásán. Reserve: NASA / USGS Copernicus GLO- 30 in Terrain Tiles "skadi" of AWS.
4. ITU- R P.453, The radio refractive index: its formula and refractivity date, with digital channel maps (Study Group 3, © ITU, personal and non-commercial use).
5. B. R. Bean, E. J. Dutton, Radio Meteorology, NBS Monograph 92, 1966: Table 6.5 and § 4.4.
6. ITU- R P.452- 16, Prodication procedures for the assessment of interferencia between the stations on the surface of the Earth at accordance about 0.1 GHz: § 4.2 (diffúzió), eq. 45 (troposcatter), § 4.5 and eq. 49 (végrehajtott).
7. ITU- R P.834, A troposzferikus fénytörések hatása a rádióhullámok terjedésére.
8. ITU- R P.525, A szabad tér csillapításának kiszámítása.
9. ITU- R P.526, Szaporítás diffrakció: eq. 31 (cutcheon) és § 3 (gömb alakú föld).
10. B. Indermuehle, H. Suzuki, Tropospheric Dutting Prediction based on GFS Model Data at Inyarimanha Ilgari Bundara, the CSIRO Murchison Radio-astronomy Observatory, Publications of the Astronomical Society of Australia, 2026 (arXiv 2608.12861).
11. D. E. Kerr, Prepagation of Short Radio Waves, MIT Radiation Laboratory Series Vol. 13, 1951: eq. 17 and 18.
12. G. Hoch DL6WU, "Extremely Long Yagi Antennas", VHF Communications 3 / 1982, pp. 130 et seq., fig. 1 (a boom hossza szerint 432 és 1296 MHz).
13. ITU- R P.372, Rádiózaj: galaktikus és mesterséges zaj a környezet számára.
14. NOAA / NCEP, NOMADS, GFS 0,25 ° -os idő (nomads.ncep.noa.gov) GRIB szűrő; WMO GRIB2 formátum, komplex csomagolás térbeli eltérésekkel.
15. Open- Meteo, Történelmi előrejelzés API (modell előrejelzés archívum körülbelül 2021).
16. LukiBox, TropoLink, design troposcatter útvonalak P.617, NBS TN101 és ITM flanked (GitHub, Apache 2.0 licenc).
17. ITU- R P.617- 5, Szaporítási előrejelzési technikák és adatok szükségesek a transzhorizon rádiórelé rendszerek tervezéséhez, 2019.
18. RSGB, VHF / UHF kézikönyv; DL2FZN implementáció (andi-f / troposcatter on GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Tropospheric scatter propagation and atmoszféra circations", Journal of Research of the NBS 64D, 1960, doi 10.6028 / jres.064d.014: signal without the horizont (1365 and 9380 MHz, on the sea) and vertikal move of the air.
20. ARRL Handbook 2022 (99a ed.), § 19.4.3-19.4.4: Troposzferikus időjárás és terjedés.
21. S. Franke, B. Somerville, J. Taylor, The FT4 and FT8 Communication Protocol, QEX July / August 2020.
22. W3SZ, digitális lassú üzemmód küszöbértékek ( JT65, JT9, QRA64) és üzemmód választás a terjedés szerint, 2019.
23. QST, "The World Above 50 MHz", November 2022: opening of 14- 15 August 2022 between Manitoba and Kansas / Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Quick- Start Guide to Q65, 3 April 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss Predictions for Tropospheric Communication Circuits, NBS Technical Note 101, 1967 magazine edition: § 9 (troposcatter, F (θd), H0), § 10 and Annex III (radio climates and variability idore).
26. Open- Meteo, Történelmi Időjárás API (ECMWF ERA5 felülvizsgálat óta 1940; Copernicus Climate Change Service, CC BY 4.0 licence).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), version 2, NOAA National Centers for Environmental Information, doi 10.7289 / V5X63K0Q (public domain): data format igra2- data- format.txt and station list.
28. FM- DX Webszerver (NoobishSVK és munkatársak, licence GPL- 3.0) és a szerver nyilvános listája szervers.fmdx. Org.
29. ITU- R P.452- 18, Prodication procedures for the assessment of interferencia between the stations on the surface of the Earth at condition about 0.1 GHz, 2023; test cases of the study group (validation examps), as collected in I. Stevanovic, Py452 (GitHub).
30. NTIA / ITS, szabálytalan terep modell (ITM) 1.2.2, referenciakód és pontpont vizsgálati esetek (GitHub NTIA / itm).
31. ITU- R M.1371, a VHF tengeri mobil frekvenciasávban időosztásos többszörös hozzáférést alkalmazó automatikus azonosító rendszer műszaki jellemzői.
32. Kystverket (Norvég Parti Igazgatóság), AIS adatok valós időben, IEC flow 623201 153.44.253.27: 5631, NLOD licence.
