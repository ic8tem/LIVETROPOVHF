# Príručka predpovedí

> Automatický preklad do taliančiny: v prípade pochybností platí taliansky sprievodca.

Záložka Prognózy sama vypočíta šírenie troposfera: mapa indexu na viditeľnej ploche a signál poskytnutý medzi jej stanicou a korešpondentom. Táto príručka opisuje všetky údaje, ako sa vypočíta a z ktorého zdroja pochádza. Čísla v hranatých zátvorkách sa vzťahujú na zdroje v dolnej časti; v programe majú všetky údaje o výsledkoch komiksu (simbolo i) s rovnakým zdrojom a odkazom na odsek.

## 1. Čo robí a čo robí

Predpoveď vertikálnych teplotných a vlhkých profilov modelu GFS [1, 2] odvodzuje reaktivitu vrstvy vzduchu vrstvou a odhaduje, do akej miery sa signál v porovnaní s normálnou atmosférou zvyšuje. Na trase dodáva skutočnú zem (Copernicus GLO-30 [3]), difrakciu, troposcatter, kanály a zvuk prijímača.

Nie je to opatrenie: je to odhad na modeli počasia so vzdialenými úrovňami stoviek metrov. Slúži na porovnanie situácií (dnes lepšie ako včera, o 70 cm lepšie ako 2 m, to je lepšie ako to), nie je zaručiť pripojenie. V odseku 14 sa vysvetľuje, ako zbierať dôkazy na jeho potvrdenie.


> "Šírenie nemožno zovšeobecniť, ale študovať vo vzťahu k miestnej morfológii.
> DF5AI IK3XTV

Je to zásada, ktorou sa riadi výpočet bodového bodu: každá trasa sa vypočíta na jej zemi, s obzormi, morom a jeho reliéfmi; mapa poskytuje všeobecný obraz, rieši odpoveď.

## 2. Jazykové príkazy

- Pásmo: 144, 222, 432, 1296 alebo 2320 MHz (222 a 2320 od 1.5.0). Mapa a výpočet použite vybrané pásmo. 222 MHz je pásmo len regiónu 2 (Američania). Na 2320 MHz anténa zisk je to Yagi tak dlho, ako je uvedené boom (formula DL6WU): pre podobenstvo dáte boom, ktorý dáva rovnaký zisk.
- Teraz: kurzor pohybuje predpoveď odteraz až do 72 hodín dopredu, do 3 hodín.
- Aktualizovať prognózu (viditeľnú oblasť): stiahnuť GFS profily na mriežke najviac 240 bodov pokrývajúcich viditeľnú mapu. Rozstup mriežky (0,5° alebo viac) závisí od zväčšenia.
- Stop: prerušiť sťahovanie alebo výpočet.
- Detaily na zobrazenie (pravý obrázok mapy): tri úrovne, Essential, Normal and Complete, zapnite skupinu políčok; každé políčko sa potom môže meniť ručne. Rámčeky sú v troch skupinách:
  - Na mape: izolinee del Gain, tiež 3 Farby vždy zostanú.
  - Vo výpočte signálu: všetky riadky výpočtu, plochý profil Zeme, výpočtový denník a podrobný protokol súborov.
  - Opravy a živé údaje: korekcia počasia (Mizme, subsidence), protipovrch vzduchu, hĺbkové počasie (ICON/AROME, METAR), pravdepodobnosť vedenia v ziskoch (prova), médiá s škvrnami (corridoi), APRS 2 m skoky a Lora, za horou bez strát (odseky 4 bis, 9 bis, 9 quater, 9 quinquies, 9 sexies a 10 bis).
  - Esenciálne drží len izolíny, počasie a médiá korekcie s škvrnami; Normálne pridáva isobare, inverzie, počasie značky, priamy výhľad, rovná zem, vzduch-more a APRS; Kompletné zapne. Úroveň iba mení to, čo vidíte a aké opravy zadať: výpočty zostávajú rovnaké.
- Zdroj údajov a historický prípad: odkiaľ pochádzajú profily a ktorý deň sa pozriete (odseky 3 bis a 3 ter).
- Moja stanica a korešpondent: lokátor, antény, napájanie, káble, hluk (odseky 7 a 12).
- Vypočítajte signál a kryt v optike: dve výpočty na zemi (odseky 8 a 13).
- Log výpočtu: každý krok s použitými číslami, tiež v súbore Data/ prognózy-calcoli.log.

## 3. Od údajov GFS k profilu

Pre každý bod mriežky a každú hodinu sme si prečítať tlak na zemi, teplota a vlhkosť vo vzdialenosti 2 m, vietor vo výške 10 m, výška hraničnej vrstvy, CAPE a teplota a vlhkosť vzhľadom k 1000, 975, 950, 925, 900, 850, 800, 700, 600 a 500 hPa. Od 1.3.0 môžete tiež prečítať vietor do 850 hPa a vertikálnu rýchlosť do 850 a 700 hPa (odsek 9 bis).

Úrovne sa vypočítajú pomocou ipsometrického vzorca a virtuálnej teploty; hodnoty pod zemou sa vyradia. Pre každú úroveň:

- N = 77,6/T · (P + 4810·e/T), s T v kelvine, P a v hPa, a saturačným tlakom ITU-R P.453-14, eq. 9, s korekčným faktorom EF (rekontrolovaným v úradnom texte) [4].
- M = N + 157, h, h v km: modifikovaná reaktivita. Tam, kde M padá hore, je potrubie.

## 3a. Zdroj údajov

Menu Zdroj dát vyberá, odkiaľ pochádzajú profily:

- Automatické (odporúčané): GFS najprv z NOMADS [14], NOAA služba, ktorá distribuuje model: pre každú chvíľu program žiada dva výrezy z oblasti vo formáte GRIB2 a číta ich sám; NOMADS nemá denný limit, len jeden za minútu, že program rešpektuje. So širokými mriežkami (od 0,5° po vyššie) využíva 0,5° alebo 1. súbory každé 3 hodiny, oveľa ľahšie. Body, ktoré NOMADS nedáva, alebo všetko, ak NOMADS neodpovedá, spýtajte sa Open-Meteo [2]. Tieto dva zdroje poskytujú rovnaký model a rovnaký beh, takže môžete miešať v rovnakej sieti.
- GFS z Open-Meteo: iba Open-Meteo, ako v 1,2 (na hranici za minútu sa očakáva).
- GFS z NOAA NOMADS: iba NOMADS. Pomalšie k stiahnutiu (dve súbory za hodinu, pol sekundy medzi jednou žiadosťou a druhou, aby sa neprekročil limit NOAA), ale nespotrebuje limit Open-Meteo.
- ICON-EU (DWD) a ECMWF IFS 0,25°, z Open-Meteo: modely iné ako GFS, ktoré sa uplatňujú v celej sieti a na trasy. Nemiešajú sa s GFS: porovnať dva modely súčasne je jednoduchý spôsob, ako zistiť, ako je predpoveď neistá. ICON-EÚ sa vzťahuje len na Európu; ECMWF nemá všetky úrovne tlaku GFS (neprítomné úrovne skoku) a nemusí mať limitnú vrstvu.

Použitý zdroj je napísaný v stavovom riadku a v prvom riadku výsledkov (zdroj údajov), s koľkými bodmi pochádzal z každej služby a koľko z vyrovnávacej pamäte. Disk cache je oddelený modelom.

## 3b. Historické prípady

Historické menu prípadov hodnotí zdokumentované otvorenie archívu Open-Meteo [15] predpovede GFS: mapa sa presúva do oblasti prípadu, kapela sa nastaví sama a čas kurzora odchádza od prvého dňa prípadu. Stlačením aktualizácie predpovede stiahnete profily týchto dní; výpočet signálu funguje ako pre aktuálnu predpoveď. Slúži na porovnanie modelu s tým, čo sa naozaj stalo.

Prvý prípad je ten, že zo 14. a 15. augusta 2022 povedal v QST (november 2022, "svet nad 50 MHz" [23]): otvor pod vysokým tlakom medzi Manitoba a Kansas/Missouri, od 144 do 1296 MHz takmer všetko v FT8, s kanadským záznamom 10 GHz 1228,56 km v Q65 a signály až do 1941 km. Druhým je otvorenie medzi 29. decembrom 2021 a 2. januárom 2022 o Tyrrhenian a západnej Stredomoria na 144 MHz, zo správ IC8TEM: prvé otvory na 29 (až do 737 km), širšie na 31 ( IT9GSF Pre staršie prípady (napr. september 2000) archív Open-Meteo nemá žiadne údaje. V archíve nie je žiadna limitná výška vrstvy: tam sa neuplatňuje jej korekcia. EB5EA

## 4. Index a farby

Pre každú vrstvu medzi dvoma úrovňami program porovnáva pokles N s prahmi tabuľky 6.5 Bean a Dutton [5]: napríklad medzi 1000 a 850 hPa pokles až 60 N/km je normálne, viac ako 100 N/km je super-refrakcia. Super-refrakčná vrstva má hodnotu 10 až 15 dB zisku; spojka, ktorá zachytáva pásmo od 20 do 25 dB podľa deficitu M. Silný vietor na zemi, vysoká medzná vrstva a vysoká CAPE znižujú zisk, pretože odstránia alebo zlomia vrstvy [5, § 4.4].

Farba je odhadovaný prírastok v dB s pevnou stupnicou rovnou vo všetkých témach:

| Zisk | Farba | Význam |
| Menej ako 7 dB | Nikto. | takmer normálna atmosféra |
| 710 dB | modrá | gradient nad normálom |
| 1013 dB | zelená | super-refrakčná vrstva |
| 1316 dB | žltá | Pevná vrstva, ale bez potrubia pre pásy |
| 1618,5 dB | oranžová | veľmi silná vrstva alebo príliš tenký kanál |
| 18,521 dB | červená | Pásmo na chytanie konduitu |
| od 21 dB | Fialová | Silné a hlboké potrubie |

S zobrazovacím boxom aj 3-7 dB zóny medzi 3 a 7 dB, kde sa niečo vytvára, ale zostáva pod mierkou, môžete vidieť so svetlo šedou odlúčením; farby sa nemenia. Bodkovaná tabuľa vymedzuje oblasť pokrytú vlastnou predpoveďou a ukazuje maximálny viditeľný zisk: ak pod 7 dB mapa zostáva bez farieb, pretože atmosféra je takmer normálna, nie preto, že chýbajú údaje. Počas sťahovania nového kliknite na Aktualizovať predpovede neprerušuje; zastaviť je Stop.

Farby sú nepriehľadné na 82%, takže pozadie témy ich jednoducho zmení. Lokátory mriežka a názvy štvorcov sú navrhnuté cez farby. Kde vaša predpoveď nie je tam, ale Hepburn alebo F5LEN dať 5 alebo viac šachových kariet sa objaví s farbou tohto zdroja.

Mapa posudzuje každý bod sám. Výpočet signálu namiesto toho riadi, že vrstva je súvislá pozdĺž trasy (odsek 9): trasa, ktorá prechádza veľmi žltej môže dať menej, než mapa vás prinúti myslieť.

## 4a. Spot-medied predpoveď: koridory (od 1.3.3)

Autorské kritériá: samotný odkaz nesmie nikdy nakresliť spojku. Izolovaným a krátkym príjmom môže byť rozptýlenie prechádzajúceho lietadla (balík APRS je veľmi krátky), otvorenie niekoľkých minút alebo chyba, a dal "drop-vod" by klame. Program rozpozná koridor, keď v rovnakom pásme:

- najmenej 3 páry nezávislých staníc (žiadna spoločná stanica) pracujú na trasách s dĺžkou najmenej 300 km;
- trate sú rovnobežné: azimut v rozmedzí ±15°, priemerné body v rozmedzí 150 km od spoločnej osi;
- všetky za posledných 30 minút, pričom lúč sa opakuje vo vzdialenosti najmenej 10 minút (trvalosť);
- pre ARS sa skoky počítajú len vtedy, ak sa rovnaký skok zopakuje;
- od 1.3.4 sa trasy s dĺžkou nad 1500 km počítajú len vtedy, ak lúč pochádza z najmenej dvoch rôznych zdrojov (napríklad PSKReporter a klaster): z jedného zdroja na tieto vzdialenosti v 2 m sú častejšie EME, rozptyl meteor alebo nesprávne lokalizátory ako tropo.
- od 1.3.4 nepočítajú stanice "na lúče": ktorí v poslednej hodine majú najmenej 5 korešpondentov nad 1000 km rozložených na ventilátor najmenej 150°. V 2 m je trope smerová; prijímač, ktorý "voľný" spoločne Izrael, Portugalsko, Anglicko a Taliansko od roku 20003700 km, často s pozitívnymi signálmi, má takmer určite frekvencia konfigurovaná zle. V archíve 17 I5MZY OH6HLH OZ1ITS F4LUK OM8ABC SP2JLR

Zdroje: cluster spot (nie AS/ACS), PSKReporter prostredníctvom MQTT, jeho QSO a WSJT-X/JTDX/MSHV dekódovanie a APRS skoky v 2 m a LoRa 433/868 MHz.

2 m a LoRa. Program APRS-IS len na čítanie (rotovať. aprs2.net, filter v Európe) a extrahuje rádiové skoky medzi známymi stanicami polohy (sorgente → digipeater → IGate), ako je VHF mapa DXView a APRS PropView (RF-YVY, Apache 2.0). Hodnotia sa tri pásma: 2 m, LoRa 433 MHz (pásmové koridory 432) a LoRa 868 MHz (korridoi, ktoré sa počíta za 1296: vedenie, ktoré prináša 868 MHz aj najvyššie frekvencie). Kapela pochádza z LoRa tocall (apris-deviceid zoznamu) a z frekvencií alebo slov v komentári; skok je platný len medzi dvoma stanicami rovnakej kapely.

Delikátny bod je aktívny opakovač: signál prijatý na 500 km môže byť dorazil s dvoma alebo tromi digipeater retransmisie. Skok sa preto počíta len vtedy, ak je medzi dvoma skutočnými a po sebe nasledujúcimi vysielačmi:

- trasa musí byť vystopovaná: každý digipeater, ktorý znovu preniesol svoj názov, a skok sa meria medzi jedným a druhým; alias používaný bez nominatívneho (WIDE1*, WIDE2*, regionálna prezývka) zlomí reťaz a tento úsek sa nepočíta;
- skryté retransmisie: program pripomína cestu, ktorú si každý zdroj zvyčajne pýta (napríklad WIDE2-2). Ak balík obsahuje skok v menšom množstve (WIDE2-1) a žiadne nové vysvetlenie, digipeater ho znovu odoslal bez sledovania a balík bol vyradený; zdroje, ktoré sa predtým nevideli, sa nepočítajú;
- digipeater v strede cesty: ak medzi dvoma stanicami, viac-menej na ceste, tam je digipeater rovnakej aktívnej kapely v posledných troch hodinách, skokom je vyradený, pretože by to mohlo byť znovu prenosný (to je najmä pre digipeater LoRa, že retransmit bez zmeny cesty);
- nerádiové balíky (qAC, qAX, TCPIP), tie, ktoré sa prevádzkujú prostredníctvom internetu prostredníctvom rádia z IGate (tretie strany), HF a rôzne frekvencie, stanice vo výške nad 1500 m (palloni, lietadlo) a skoky nad 1500 km.

Účinok na mapu (od 1.3.4). Vyťahuje len oblasť, kde je zaručené minimum: pásmo ±60 km okolo strednej časti každej trasy (z 15% na 85% jej dĺžky), nie na staniciach na koncoch, kde nie je kanál. Pásma všetkých chodieb sú zostavené dohromady, v neutrálnej farbe (text) a semi-transparentné: prekrývanie nespájajú, a farba sa nezamieňa s fialovou stupnice (21 dB a ďalej). Štítky (položky, priemerná vzdialenosť, minimálny zisk) sú skenované navzájom; prechádzanie s myšou na štítku sa objavujú trasy koridoru.

V oblasti, a len v blízkosti aktuálneho času (±90 minút), predpoveď neklesne pod minimum. Zdôvodnenie je: ak stanice naozaj prejsť, šírenie je tam, bez ohľadu na model počasia hovorí.

Pretože krátke trasy stoja málo (od 1.3.4). V 2 m, medzi 300 a 600 km, dve dobré stanice (asi sto wattov, antény, FT8 alebo CW) pripojiť takmer každý deň aj s normálnou atmosférou, pre troposcatter: signál rozptýlený malými nepravidelnosti vzduchu v spoločnom objeme dvoch zväzkov. Tri alebo štyri miesta na 500 km hovoria, že kapela funguje ako obvykle, nie že tam je otvor: GEKO Magazine n. 69 ( IU3QEZ) odhady pre troposcatter s 2×10 tečúcich prvkov asi 440 km v SSB QRP, 510 km v SSB s 50 W, 600 km v CW QRP a 640 km v SSB s 500 W (zdroje, jedenásť kôl). Len viac ako 600700 km troposcatter už nestačí a rad paralelných spojení naozaj naznačuje vedenie alebo vrstvu. Do 1.3.3 koridor 450600 km zvýšil prognózu na 912 dB a mapa ukázala zlepšenie, ktoré tam nebolo.

Východisková hodnota preto zodpovedá priemernej vzdialenosti trás:

- do 400 km: 3 dB;
- od 400 do 700 km: soľ lineárne od 3 do 10 dB (500 km → 5,3 dB; 600 km → 7,7 dB);
- od 700 do 900 km: od 10 do 16 dB; nad 900 km zostáva na 16 dB.

Pod 7 dB, to znamená, že pod začiatkom stupnice, minimálne zostáva, že: koridor je kreslený s jeho štítkom, je vidieť, že pásmo funguje, ale farby mapy sa nemenia (s Show tiež 3 Hodnota nad 7 dB sa váži, polovica a polovica, s počtom nezávislých trás (3 ťahy → 0,25; 6 alebo viac → 1) a s mediánom S/N vzťahov (−20 dB → 0,5; 0 dB alebo viac → 1; neznáme, ako v miestach klastrov, → 0,75), od 7 dB.

Minimálna vzdialenosť zostáva 300 km: zvýšenie na 500 km by tiež odstránilo skutočné otvory krátkeho dosahu (napríklad vedenie na Tyrrhenian na 400 km, ktoré je uznávané predpoveďou počasia a veľmi silnými signálmi viac ako len zo samotnej vzdialenosti). V archíve I5MZY, 22/11/2026 pri 10:53 UTC, s týmto pravidlom a röntgenovým filtrom boli dlhšie koridory 615 km (7,7 dB) a 540 km (6,3 dB); s pravidlami 1.3.3 dosiahol 2175 km a 16 dB.

Až do 1.3.3 platilo minimum na všetkých obdĺžnikoch koridoru a záviselo len od vzdialenosti (od 10 dB do 300 km do 16 dB do 900 km): mnohé dlhé koridory spolu (napríklad 22/11/2026, dvanásť koridorov do 2620 km) vytiahli takmer celú Európu na 16 dB.

Víťazné krivky už nekresliť To vypne s "Prevision sprostredkované škvrnami."

## 4b. Živé senzory: FM-DX webserver a AIS prijímač (od 1.4)

Dva ďalšie zdroje skutočných pozorovaní, ktoré vstupujú do koridorov pásma 2 m a posúdenie spoľahlivosti (§ 10 septies). Zapnú a vypnú v záložke Detaily.

Webserver FM-DX. Mnohí nadšenci vzdialenej recepcie v FM (88 Každý server hovorí, na stránke /api, naladená frekvencia, signál v dBf a, ak dekódoval RDS, vysielač a rozpoznal z jeho databázy. Program: [28]

- stiahnuť zoznam každých 30 minút a udržať 60 najbližších online serverov do 1500 km od QTH;
- vypočúva ich jeden po druhom, rozprestiera sa na 3 minúty, s maximálnym časom 8 sekúnd (žiadny server nedostane viac ako jednu požiadavku každé 3 minúty);
- udržiava príjem, keď je vysielač 150 km alebo viac a signál je najmenej 10 dBf; poloha vysielača je odvodená od polohy servera, azimutu a vzdialenosti.

FM pásmo je nižšie ako 2 m, a kanály, ktoré ho nesú nie vždy nesú 144 MHz; ale FM recepcia na 300 / 600 km mimo horizontu je takmer vždy tropo (alebo, v lete, E sporadický, že pri 100 MHz prichádza cez 900 km: pre to viac ako 1500 km pravidlo koridorov vyžaduje dva rôzne zdroje, § 4 bis). Na mape sú recepcie fialové čiary "FM n km"; v stavovom riadku počet, so zoznamom v komikse.

AIS z vášho prijímača. Lode prenášajú svoju polohu na 161,975 a 162,025 MHz (ITU-R M.1371 [31]), takmer rovnakú frekvenciu ako 2 m. Prijímač AIS (AIS-catcher, rtl-ais, dedikovaný prijímač), ktorý posúva frázy NMEA! AIVDM v UDP na porte 10110 transformuje každú loď do snímača vedenia: program dekóduje správy o polohe (typy 1, 2, 3, 4, 18, 19 a 21, dokonca aj na viacerých fragmentoch) a porovnáva vzdialenosť s normálnym rádiovým horizontom

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

s výškou antény lode odhadovanou z typu (20 m pre nákladné lode, 30 m pre cestujúcich, 6 m pre rybolov a potešenie, 10 m pre ostatných) a anténou prijímača (základná 10 m). Loď viac ako 1,5 krát horizont a viac ako 50 km je príjem potrubím: sa objaví na mape ako modrá čiara z QTH s revom Je to tá istá myšlienka ako štúdia CSIRO [10], ktorá využívala 162 MHz prijímače AIS na overenie predpovede plynovodov GFS. Je vypnutá základná: slúži správnemu prijímaču.

AIS z nórskych pobrežných staníc. Tí, ktorí nemajú prijímača, môžu použiť otvorený tok nórskej pobrežnej správy (Kystverket [32], licencia NLOD, bez registrácie): surové frázy viac ako 50 základných staníc pozdĺž pobrežia, iba príjem zo zeme (satelit je v uzavretej časti siete). Program vyhadzuje správy retransmitované opakovačmi (opakovací ukazovateľ sa líši od nuly) a naučí sa umiestnenie základných staníc z ich správ typu 4. Ak táto veta obsahuje totožnosť prijímacej stanice, vzdialenosť sa meria od nej; inak zo základnej stanice najbližšej k lodi, ktorá je bezpečným dolným limitom: kto prijal loď, bola aspoň táto vzdialenosť. S anténou základní odhadovaných na 300 m (mnohé sú vo výškach), loď nad 150 km a viac ako 1,5 krát horizont je príjem potrubím; základná loď páry vstúpiť do koridorov, ako sú ostatné zdroje. Pokrytie Severného mora a Nórskeho mora; pre Stredozemné more neexistuje žiadny otvorený zdroj so známym prijímačom. Je vypnutý, pretože je to nepretržitý prietok cca 3 kB/s.

## 5. Voliteľné čiary a porovnanie s tlakom a inverziou

Ziskové krivky: čiary na 7, 10, 13, 16, 18,5 a 21 dB, okraje mierky, nakreslené na poli vyhladené metódou pochodových štvorcov, s označením v dB.

Isobare: tlak na úrovni mora každých 4 hPa z rovnakého GFS, do hodiny predpovedania, s centrami H a L.

Tepelná inverzia: krivky pokryté množstvom vzduchu pri 925 alebo 850 hPa je teplejšie ako pri 2 m pri +1, +3, +5 a +8 °C.

Pod ovládačmi čiara umožňuje dosiahnuť dohodu s tlakom a naopak na viditeľnej ploche: korelačný koeficient Pearson, od -1 do +1. Spojky sa často rodia v anticyklonoch (vzduch, ktorý padá teplo a tvorí inverziu), preto je pozitívna dohoda s tlakom normálna; ale v rámci rovnakej anticyklopédie sa zisk mení veľa medzi morom, pobrežím a horami. Reverz sám o sebe nestačí: ohýbať vlny len v prípade, že nad vzduchom je tiež sušič [5]. Linka slúži vidieť, teraz, ktorý z dvoch najlepších vysvetľuje farebné oblasti. Rovnaké porovnanie je napísané v registri.

## 6. Potenciálne potrubia: dvojitý výpočet

Úroveň GFS sa pohybuje od 200 do 1000 m: tenká inverzia sa šíri a model nevidí spojku. Ak medzi dvoma úrovňami pokles N prekročí normálne (40 N/km), vzduch je stabilný (tepelný gradient pod 3 K/km) a vyššie je suchý (špecifický pomer vlhkosti pod 0,8), program považuje potenciálny kanál a vypočíta ho dvoma spôsobmi:

- Výpočet A: všetok koncentrovaný prepad v 50 m.
- Výpočet B: rovnaké zníženie rozložené na typickú hrúbku potrubí tejto oblasti, prevzaté z klimatických máp ITU-R P.453 [4] (zem alebo vysoká).

Pre deficit a pre maximálnu zachytenú vlnovú dĺžku sa drží najnižšia hodnota: je to obozretný odhad.

ITU-R P.453 údaje sú © ITU a môžu byť použité na osobné a nekomerčné účely uvedením zdroja, ale nemôžu byť prerozdelené: z tohto dôvodu nie sú v programovom balíku. Ak chcete zapnúť výpočet B, stačí stiahnuť mapy P.453 z ITU v karte: program, po zobrazení podmienok použitia, stiahnuť archív potrubí zo stránky ITU (výška a povrchový kanál.zip) pre osobné použitie užívateľa, extrahovať súbory v Data/ P453 a zapnúť výpočet bez reštartovania. Alternatívne si sťahujú digitálnu produktovú stránku ITU-R Study Group 3 (itu.int, ITU-R Study Group 3, Digital Products, P.453, Povrchové údaje a vyvýšené káblovodové údaje) a uvádzajú sedem súborov S OCCUR. TXT, S THICK. TXT, S Stren. TXT, E OCCUR. TXT, E základňa. TXT, E THICK. TXT a E StrEN. TXT v priečinku Data/ P453 vedľa programu a potom reštartovať. Bez súborov program používa iba výpočet A a zapíše ho do karty a registra. Pomer medzi deficitom A a typickou intenzitou P.453 je anomália: koľkokrát je dnešný plynovod silnejší ako normálne.

## 7. Stanice a lokalizátory

Majiteľ môže mať 4, 6, 8 alebo 10 znakov. S 8 alebo 10 znakov je pozícia presná a pôdny podiel pochádza z programu Copernicus GLO-30: výška antény stačí zo zeme. So 4 alebo 6 znakmi je námestie príliš veľké: je lepšie zapísať kvótu antény na mori; ak program zostáva 0 odhad s SRTM pôdy v strede námestia plus výška od zeme a signalizuje ju vo výsledkoch. Pre zodpovedajúcu štandardnú výšku je 3 m od zeme; s nadmorskou výškou na mori 0 sa použije pôda SRTM plus výška.

## 8. Pozemok, difrakcia a troposcatter

Profil trasy sa odoberá z programu Copernicus GLO-30 každých 30 m (šírka viac ako 120 km). Ekvivalent polomeru Zeme je k = 157 ((157 + ΔN), pričom ΔN pokles N v prvom km od profilov GFS pozdĺž trasy [6, 7].

Úľavy v blízkosti staníc (od 1.3.2, autorské kritérium). P.452 platí uhol horizontu lineárne, 0,573 dB za mrad: úľava niekoľkých desiatok metrov na niekoľko sto metrov od antény stojí desiatky dB, oveľa viac, ako sa pozoruje. Z tohto dôvodu môžu reliéfy do 20 km od každej stanice pridať až 6 dB: uhol horizontu vďaka nim je obmedzený na uhol najvzdialenejších reliéfov plus 10,5 mrad. Platí pre vašu stanicu a pre korešpondenta. Linka

Zdroj pozemku (od 1.3.2). Kvóty pochádzajú z programu Copernicus DEM GLO-30 [3]: 1 druhý oblúk, more je 0 a pobrežie je čisté. Do 1.3.1 program používal Terrain Tiles 'skadi' boxy AWS. V blízkosti pobrežia tieto námestia zmiešajú SSRTM s údajmi o morskom dne s nízkym rozlíšením a rozšíria podiel ostrova na mori: okolo Capri vytvorí krúžok duchov 80 a 100 m medzi 0,5 a 1 km od pobrežia. Dňa 21. novembra 2026 IC8TEM nahlásila na severozápad neexistujúci horizont; porovnanie podľa bodu a bodu s Copernicusom ho potvrdilo (94 m na mori severozápadne od Marina Grande proti 0). Tento falošný horizont +2,6° stojí asi 26 dB troposcatteru na pobrežné stanice. Skadi tares zostávajú len ako rezerva, keď Copernicus nereaguje. Rámy programu Copernicus vážia 1530 MB a vypúšťanie len raz; Rámy len mora neexistujú a sú 0.

- Voľný priestor: Lfs = 92,44 + 20 log f(GHz) + 20 log d(km) [8].
- Difrakcia: Bulingtonova metóda v reálnom profile plus ITU-R P.452-16 § 4.2 [6] delta-Bullingtonova guľová korekcia krajiny s ITU-R P.526 [9] sférická strata.
- Prvá Fresnelová zóna: polomer √(λ·d1·d2/d); voľná, ak pôda opúšťa aspoň 0,6 polomeru. Okraj noža [9] je zobrazený pre každú prekážku.
- Pri konštrukcii profilu je priamy polomer zelený v optickom a červenom pohľade, ak prechádza pod zemou alebo pod zakrivením zeme; červené bodky sú prekážky, ktoré napadajú 1. oblasť Fresnelu (tradičná bodkovaná čiara). Na mori "červený bod" v nadmorskej výške 0 m nie je hora: je to more stúpanie pre zakrivenie. Prechod s myšou na polomere alebo v bode sa objaví komik s vysvetlením a hodnotami.
- Keď úľava v blízkosti antény uzatvára smer (napríklad horizont desiatok stupňov), difrakcia a troposcatter spôsobujú straty stoviek dB: nad 300 dB program píše "> 300 dB" a "smer uzavretý susednou prekážkou," signál "< −230 dB" a pomery S/N " -60 dB." V tom prípade je vhodné pozrieť sa na
- Troposcatter: ITU-R P.452-16 eq. 45 až 50% času [6] s uhlovou vzdialenosťou od horizontov a N0 od profilov.
- Bez tropa: súčet právomocí difrakcie a troposcatter, nikdy pod voľným priestorom.

## 8 bis. Troposcatter: štyri modely a neistota

Vedľa P.452 program počíta troposcatter s tromi ďalšími modelmi, rovnako ako TropoLink [16] program, a ukazuje ich rozdiel ako neistotu:

- NBS TN101 § 9 [25] (od 1.3.5), medián: L = 30 log f − 20 log d + F(θd) − F0 + H0 + Lgp. F(θd) je útlmová funkcia prílohy III vo svojej analytickej forme (Ns 301) s korekciou pre Ns, H0 funkcia zvýšenia frekvencie § 9.2. pri 144 MHz, s nízkymi anténami v vlnových dĺžkach, odraz zo zeme čiastočne vymaže pole v dolnej časti spoločného objemu a strata soli 3 Ns je to v hodinových profiloch GFS, účinné horizonty a výšky pochádzajú z profilu Copernicus, Lgp = 0,07·e^(0,055(Gt+Gr))))) je strata otváracieho spojenia. Je to rovnaká forma, akú ITM používa vo svojom interiéri, ale s reaktivitou dneška namiesto reaktivity podnebia. Testuje na plochých úsekoch pri 144 MHz s anténami pri 20 m: v rámci 2 a 4 dB od ITM medzi 150 a 900 km a približne 2 dB v zjednodušenej forme 9,2b TN101, ktorá nemá H0.

- ITU-R P.617-5 [17] L = F + 22 log f + 35 log θ + 17 log d + Lc, s f v MHz, θ v mrad, d v km, F = 0,18· N0 ·e^(-hs/7,35) − 0,23·ΔN a Lc = 0,07·e^ (0,055(Gt+Gr)). Zvyčajne N0 a ΔN sú prevzaté z klimatických máp ITU; tu používame každú hodinu GFS profily ( N0 ·e^( - hs/7,35) je reaktivita na zem, ΔN pokles v prvom km), takže tiež troposcatter nasleduje čas.
- RSGB VHF/UHF Handbook Formule, DL2FZN [18]: L = Lfs + 24,44 + 4,283 ln f + 0,06656 d. Sklon so vzdialenosťou je takmer rovnaký ako sklon PROPBER (0,067 dB/km).

Spoločný objem (od 1.3.1): je to bod, kde sa stretávajú lúče oboch staníc, každá naklonená svojmu uhlu horizontu, na Zemi s ekvivalentným polomerom ae = k·6371 km. Z TX polomer stúpa ako z = hTX + x·θt + x2/(2·ae); rovná sa RX vzdialenosti x = (hRX − hTX + d·θr + d2/(2·ae))) / θ, s θ = d/ae + θt + θr. S plochými horizontmi a anténami v rovnakej nadmorskej výške má základňa hodnotu d2/ (8·ae): približne 1,3 km až 300 km, 3,7 km až 500 km, 9,4 km až 800 km. Čím väčší je objem, tým viac je vzduch suchý a vzácnejší a čím menej sa šíri: z tohto dôvodu viac ako 800 a 1000 km troposcatter vyčerpá. Výsledky sú podiel a poloha základne, reaktivita, gradient a vlhkosť GFS v danej nadmorskej výške a ekvivalentná vzdialenosť Bray (QST, november 1961): každý stupeň horizontu vo vzdialenosti viac či menej 111 km. Disciplinárna referencia: prezentácia "Za horizontom vo VHF" od IU3QEZ (GEKO Magazine n. 69).

Línia Troposcatter, ostatné modely ukazujú dve straty a neistotu ako polovicu rozdielu medzi najoptimistickejším a najpesimistickejším modelom. Sú to len porovnania: strata bez tropa zostáva stratou P.452.

## 8 ter. popoludní troposcatter nad reliéfmi (od 1.3.4)

IK3XTV, z Thiene ( JN55, s Alpy na 10 km), pracuje v letných popoludniach južné Nemecko na 400 Pozorovanie je potvrdené; vysvetlenie prijaté v programe je ďalšie, fyzicky pevnejšie.

V popoludňajších hodinách slnko roznecuje vzduch nad reliéfmi a limitná vrstva stúpa na 2 a3 km. Na vrchole vlhkého vzduchu, ktorý je dole, sa nachádza suchý vzduch: tu je turbulencia indexu lomu (veľkosť, ktorá riadi troposcatter) maximálna. Keď tento vrchol dosiahne spoločný objem trasy, ktorá na 400 a 500 km je asi 2 a3 km, troposcatter je posilnený. To vysvetľuje popoludňajší čas, vysoký tlak (strieborná obloha, silné vykurovanie) a rýchlu evanescenciu, typické pre difúziu a nie pre kanály. Konvektívne bunky nepôsobia ako objektívy: vytvárajú turbulencie a je to turbulencia v hornej časti znovu vydanej vrstvy, ktorá šíri signál.

Dôsledky pre predpovede čítania:

- na zemi prvé popoludnie je najhorší čas pre nízke kanály a vrstvy, ale nie pre troposcatter za horami: dve veci sú čítané samostatne;
- program už má dva údaje, ktoré slúžia, výšku limitnej vrstvy poskytovanej modelom a podiel spoločného objemu trasy (registrujte "spoločný objem" vo výsledkoch): keď sú blízko, popoludňajšia horská trasa môže ísť lepšie ako výpočet v normálnej atmosfére;
- z 1.3.4 výpočet bodu berie do úvahy: ak je spoločný objem na zemi, pozdĺž trasy sú reliéfy najmenej 800 m, Slnko je nad 15° a limitná vrstva presahuje 800 m, a vrchol vrstvy pretváranie (model pôdna rýchlosť + limitná výška vrstvy) je do 500 m od základne spoločného objemu, troposcatter získa 3 dB; medzi 500 a 1000 m lineárny prírastok klesne na nulu. Linka "Troposcatter popoludní." So snehom pozdĺž trasy (aspoň 10 cm na zemi podľa modelu, snehová hĺbka premennej Open-Meteo alebo SNOD GFS od NOMADS) výstuž neplatí: na snehu zostáva pôda studená a opätovne tvarovaná vrstva nerastie. Hodnota 3 dB je dočasná a musí sa kalibrovať so skutočnými pripojeniami; vypne sa s úpravou počasia.

Zdroje: pozorovania F. Egano IK3XTV (Radio Rivista e www.qsl.net/ik3xtv,

## 9. Zakladacia vrstva pozdĺž trasy

Je jadrom výpočtu signálu. Na trase sa profily GFS nachádzajú každých približne 25 km. Pre každú vrstvu tlaku hľadáte najdlhší úsek, v ktorom je rovnaká vrstva prítomná na po sebe idúcich bodoch; rátajte ako kanál len hrubé vrstvy aspoň 40 m [10]. Merajú:

- kontinuita: od ktorého km do akého km a zlomok trasy;
- horná a základná a sklon v m/km;
- pôda vnútri vrstvy: km, kde hory stúpajú nad základňou;
- pokrytý pozemok: na mori je kanál takmer vždy, rozhodne o úseku pozemku [10]. Ak pozemok presahuje 10% trasy, použitý zlomok je minimálny medzi kontinuitou a krajinnou pokrývkou.

Prírastok trope je prírastok vrstvy pre použitú frakciu. Ak je viac ako polovica profilov subrefraktívna, zisk je negatívny.

## 9 bis. Korekcie počasia: stabilita, úbytok, štrajk

Od 1.3.0 profil tiež poskytuje tri meteorologické informácie, ktoré môžu byť videné v registri (Regave Mistability (Misme)

- Stabilita misu [5, kapitola 6]. Misme viaže pole za horizontom na zložený parameter: M = a· (ge - 40 + b·ΔW), s a = 0,5 dB na N/km, ekvivalentný gradient ge a tepelná stabilita ΔW, práca na zvýšení vzduchu o 1 km. Program počíta ΔW = g∫(θ − θ0/θ0 dz medzi pôdou a 1 km nad, s θ potenciálnou teplotou; štandardná atmosféra je okolo 56 J/kg. Termín pridaný k zisku je 0,07 dB pre J/kg nad rámec normy, limitovaný medzi −4 a +6 dB, a počíta sa len tam, kde nie je kanál zachytáva pásmo (spád je už v Bean a Dutton index). Kalibrácia je dočasná: musí sa overiť pomermi (odsek 14).
- Subsidence a hore kopcom [19]. Moler a Holden, na trasách 125 305 km k moru v rokoch 1365 a 9380 MHz, našiel najvyšší signál asi 2,5 dB v priemere s vzduchom prichádzajúce dole, že so vzduchom stúpa, a v prípade, že posilnenie asi 20 dB na 3 hodiny na začiatku subsidence, nasleduje pokles o 22 dB, keď sa vzduch vrátil do konvergencie. GFS zabezpečuje vertikálnu rýchlosť 850 a 700 hPa. Ak na oboch úrovniach klesne vzduch viac ako 1 cm/s a dôjde k zvratu alebo prudkému poklesu potenciálneho indexu lomu K (N hlásil adiabaticky na 1000 hPa, ktorý zdôrazňuje pokles suchého a teplého vzduchu z hornej časti [5]), pridá sa 1,5 dB; ak vzduch stúpne viac ako 5 cm/s, ak vzlietne 2.
- Scirocco [20]. Horúci a suchý vzduch zo Sahary nad osviežujúcim morským vzduchom dáva veľmi silné inverzie z východného Stredozemia do Gibraltáru. Značka S sa objavuje tam, kde pri 850 hPa vietor pochádza zo 100 a 200° s najmenej 7 m/s a teplota je najmenej 16 °C, v Stredozemnom mori. Je to len indikácia: zisk rozhoduje o vrstvách profilu.

Bez vedenia, ktoré zachytáva pásmo, celkový prírastok nepresahuje 16 dB, koniec žltej: opravy zviditeľňujú silné vrstvy, ale neprechádzajú cez kanály (červené a fialové zostávajú na kanáloch).

- Perzistencia (od 1.3.1). Najväčšie otvory prichádzajú po dobrých vysokotlakových dňoch (VHF/UHF DX Book; Biancomano a Leyshon 1998, pravidlo 12 hodín; správy z 29/12/21/2/2022 rastú od prvého do štvrtého dňa). Pre každú bunku program počíta hodiny predchádzajúcich 24 so ziskom najmenej 13 dB a v pomere až 2 dB, len ak je prírastok už najmenej 10 dB. Výpočet signálu používa priemer pozdĺž trasy.

Ako čítať znaky na mape (Zmeniť počasie Znaky; od 1.3.2 symbol je veľký dvojitý a prechádza s myšou cez znamenie sa objaví komik s vysvetlením a hodnotami bunky):

| Značka | Farba | Čo to znamená? | Účinok na matricu |
|---|---|---|---|
|  ↓  | zelená | subsidence: kvapôčky vzduchu (anticyklon), teplo pre kompresiu a suchosť, posilňuje spätný chod a udržuje ho pevný | priaznivé, +1,5 dB |
|  ↑  | červená | horský vzduch (predné, nízkotlakové, konvekčné): mieša nízke vrstvy a prerušuje inverzie a kanály | nepriaznivé, -2 dB |
|  S  | oranžová | Sirup: horúci a suchý vzduch zo Sahary nad čerstvým morským vzduchom | Priaznivá stopa, žiadna korekcia: rozhodnúť vrstvy |

Oblasť plná zelenej ↓ pod anticyklónom je klasickým znakom tvrdého otvoru; červené ↑ šípky pozdĺž trasy hovoria, že vrstvy sa lámu, aj keď farba bunky je stále dobrá.

Box na opravu počasia vypne tieto opravy, aby sa pozrel na model 1.2.

Validácia (odsek 14): na 593 spojeniach so 144 MHz medzi 29. decembrom 2021 a 2. januárom 2022 v porovnaní s tými istými trasami a o dva týždne neskôr je koeficient oddelenia (0,5 = žiadny, 1 = dokonalý) 0,79 bez opráv a 0,91 s opravami (pred strechou pri 16 dB). Rovnaké porovnanie ukazuje hlavný limit: kanál na mori v nízkej nadmorskej výške, ktorý v tých dňoch priniesol signály medzi Kampániou a Liguriou, nie je viditeľný na úrovniach GFS.

## 9b. Správy 1.3.2: dva odhady, strop, vysoký tlak, more, stanice, hrebene

opatrný a agresívny odhad. Prírastok zo gradientu narastá z 0 dB na limit normálu do 10 dB na prah superrefrakcie. Vo vrstve s rozlíšením 1000 a 850 je prezieravá prahová hodnota Bean a Dutton (100 N/km); agresívna prahová hodnota je klasická super-refrakčná prahová hodnota 79 N/km (k Bodový výpočet znázorňuje dve straty na boku; s priechodom, ktorý zachytáva pásmo sa zhoduje. Mapa používa opatrnosť.

Podkrovie 2500 m. Cesty a kanály sú vyhľadávané len do 2500 m nad zemou: čím vyššie antény amatérskych rádií nevyužívajú. S 1500 m validácia stratila separačný bod a 4% spojení nad 16 dB, pretože v zime sú inverzie zo subsidence často medzi 1500 a 2500 m.

Vysoký tlak. +1 dB, ak aspoň 7 z 9 buniek v okolí znížilo tlak na more o 1020 hPa alebo viac a vietor je slabý v nízkych vrstvách (10 m pod 5 m/s, 850 hPa pod 8 m/s), s výnimkou vzostupných pohybov.

Morská hmotnosť. Pri výpočte bodu sa zisk vrstiev vynásobí 0,8 + 0,4·μ1, pričom μ1 je faktor ITU-R P.452 (eq. 51) na nepretržitom úseku dlhšej pôdy: 1 na otvorenom mori, malé s dlhými úsekmi pôdy.

Stanice a vedené. Ak spojka, ktorá zachytáva pásmo, pokrýva len časť čiary, podiel každej antény sa porovná so základnou a hornou časťou spojnice na začiatku a na konci krytej časti; zisk sa násobí 0,5 + 0,5·√ (−ΔhTX/300) ·e^ (−ΔhRX/300)) a Δh vzdialenosť v metroch mimo vedenia. S spojkou na takmer všetkých trasách je spojenie § 10.

Vrstva a hrebene. Ak horná časť hraničnej vrstvy GFS (prízemná rýchlosť modelu výšky najväčšej hraničnej vrstvy) presahuje hrebene trasy (maximálne priestory nad 300 m, ak je najvyšší nad 500 m), vrstva prechádza cez hory bez rozbitia: +1,5 dB pre zlomok pokrytých hrebení. Je to pozorovanie IT9GSF na otvoroch zo Sicílie do Nemecka s priaznivé Tyrrhenian.

Úrovne blízko zeme na mori. S zdrojom NOMADS program tiež sťahuje povrchovú teplotu (na mori je SST), teplotu a vlhkosť pri 80 m a vo vrstve 30 a0 hPa nad zemou. V morských bodoch (model sadzby pod 5 m) sa tieto úrovne pridávajú k profilu, pod prvou úrovňou tlaku, vidieť potrubie na 100 a 200 m, že tlak úrovne nerieši. Na zemi nie sú použité: nočné a denné vrstvy ešte nie sú platné. Open-Meteo vytvára len povrchovú teplotu.

Odparovacie potrubie. Od SST sa od teploty a vlhkosti do 2 m odhaduje výška odparovacieho kanála s neutrálnym logaritmickým profilom (ako v modeli Paulus a Jeske, bez korekcie stability): vzduch do vlasov vo vode je nasýtený do SST (98% pre soľ), a preto sa z neho nasýti vzduch.

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

obmedzená medzi 0 a 40 m. Na zachytenie 144 MHz by to trvalo asi 180 m (Kerr), potom 144 MHz odparovací kanál posilňuje málo; od 432 MHz hore, s nízkymi anténami na mori, veľa (odsek 11 bis). Zadajte parabolickú rovnicu a v riadku Opravy 1.3.2.

Čas dňa (návšteva). Program počíta výšku slnka na každom bode. Zo dňa na deň na zemi, so slnkom nad 15° a medznou vrstvou nad 800 m alebo s vetrom nad 5 m/s, varuje, že pozemné kanály sú pretvorené; v noci, so slnkom pod -3°, vietor pod 3 m/s a medznou vrstvou pod 300 m, varuje, že s pokojnou oblohou je možné vykonávať ožarovanie, ktoré padá po východe slnka. Nie na mori. Nateraz sú spozorované, nie čísla: decembrová validácia nemá dostatok letných dní na ich kalibráciu. Toto sú dva body, ktoré autor považuje za dôležité z každodenného pozorovania.

Normálny profil CRPL (alternatívny). Namiesto 40 N/km bolo normálne zníženie stanovené na základe exponenciálnej referenčnej atmosféry CRPL: N(h) = Ns·e^ (−c·h), s −ΔN v prvom km = 7,32·e^ (0,0055777·Ns) (Bean and Thayer 1959). S mokrým vzduchom (s vysokými Ns) je normálne strmšie a slúži silnejšie gradient dať zisk; v nadmorskej výške je sladší. Ukázalo sa, že je to zlé, kým potvrdenie nepovie, že to pomáha.

## 9 quaterov. Kontrastné more a riedke more: Jadranské more (od 1.3.3)

Rádiové vlny necítia morské dno: cítia kontrast medzi vzduchom a povrchom vody. Hĺbka sa počíta, pretože rozhoduje, ako rýchlo sa teplota mora riadi teplotou vzduchu.

Jadranské more je nízke more. Priemerná hĺbka je cca 250 m, ale severná povodie zriedka presahuje 100 m a Terstský záliv zostáva pod 25 m; len na juhu zostupuje viac ako 1200 m. Vrstva tak tenkej vody sa za pár dní zahreje a ochladí, Tyrrhenian v týždňoch. Existujú tri typické situácie:

1. Jar a skoré leto, priaznivé. More je stále studené, dokonca aj pre sladkú vodu riek Alpských a Po; prichádza horúci a suchý vzduch z planiny alebo Balkánu. Horúci vzduch nad studenou vodou vytvára zvrat na mori (privádzač): je to klasický stav otvorov medzi Talianskom, Slovinskom a Chorvátskom.
2. Jeseň a zima s borou, nepriaznivé. Studený vzduch nad teplejším morom: nízka vrstva sa stáva nestabilnou, mieša sa a potrubie sa rozbije.
3. Po bore, šanca. Len preto, že more je nízke, Bora ochladzuje o niekoľko dní. Ak potom vstúpite do anticyklónu s horúcim vzduchom, je vzdušný kontrast silný a kanál je robustnejší ako zvyčajne.

Jadranské more je tiež uzavretým kanálom medzi Apenínmi a Dynastiou, ktorý je široký menej ako 200 km: morská vrstva zostáva obmedzovaná a trasy pozdĺž osi (Apúlia-Venice-Treste, cca 700 km) zostávajú na mori, čo je najlepšia podmienka pre dlhé vedenie.

Čo program počíta. Na morských miestach, s počasím korekcií na a poľa

| Podmienka | Oprava |
| --- | --- |
| potenciálna teplota 925 hPa (alebo 950) nad SST 4 K |  |
| mimo SST 7 K | +2 dB |
| s vlhkým vzduchom pri 925 hPa (nad 80%) | −0,5 dB na týchto bonusoch |
| chladené more 1,5 °C alebo viac za 72 hodín pred, s priaznivým kontrastom |  |
| teplejšie more pri 2 m 2 °C (zmiešavanie) | −1,5 dB |
| teplejšie more 4 °C | -3 dB |

Celková korekcia zostáva medzi −3 a +3 dB a bez vedenia zostáva zisk pod žltou strechou. Prahová hodnota je dočasná: v štandardnej atmosfére potenciálna teplota 925 hPa presahuje teplotu mora okolo 2 a3 K, potom 4 K už naznačuje opak.

Pamäť SST. Modely udržujú teplotu mora takmer konštantnú počas predpovede. Nedávny pokles je odvodený z analýzy troch dní pred (Open-Meteo, len povrchová teplota, len morské bunky): maximálne 72 hodín pred mínus aktuálna hodnota. Ak služba neodpovedá, pamäťový bonus sa neuplatňuje.

Limity. SST modelov pod pobrežím a na hornom Jadrane je hrubý; napríklad studené pero Po je zle riešené. Batimetria nezahŕňa výpočet: zdroje vždy poskytujú SST, ktorý už zhŕňa účinok morského dna. Kontrast vzduch-more sa čiastočne prekrýva na konci stability misu (§ 9 bis); z tohto dôvodu sú bonusy malé. Prahové hodnoty budú tarátovať s koridormi miesta a QSO cez Jadranské more.

## Deväť chinquies. Hĺbkové počasie: studený vzduch na zemi, teplé more a hák do vrstiev v nadmorskej výške (od 1.6.0)

GFS má bunky asi 25 km a niekoľko úrovní blízko zeme: nevidí studený vzduch, ktorý sa tvorí v pokojnej a pokojnej noci okolo stanice, ani skutočný rozdiel medzi vzduchom a morom pozdĺž pobrežia. S rámčekom "Hĺbková metóda (ICON/AROME, METAR) " výpočet trasy vyžaduje niečo viac.

Dáta. Na dvoch extrémoch a v 2 a 4 medzibodoch (podľa dĺžky) sa program pýta Open-Meteo jemné pletené vzory, od najväčšieho konca až po najširšie: AROME HD di Météo-France (1.3 km, Francúzsko a Korzika), ICON-2I di ItaliaMeteo-ARPAE (2.2 km, Taliansko), ICON-EU del DWD (7 km, Európa). Zaberá teplotu 2, 80, 120 a 180 m, rosu, vietor do 10 m, povrchovú teplotu (na mori je SST) a tlak. Najbližšie letisko je METAR (aviationweather.gov, NOAA), ak je v okruhu 40 km a s nadmorskou výškou menej ako 200 m: teplota a rosa pozorovaná, na podiele stanice (-6,5 K/km a -2 K/km), nahradiť model 2 m. Údaje sa uchovávajú 30 minút; v historických prípadoch sa nepýtajú.

Studený vzduch na zem v extrémoch. Pri špecifickej vlhkosti 2 m držanej konštanty (prudentná hypotéza) program vypočíta sklon lomu medzi 2 m a najvyššou dostupnou úrovňou (180, 120 alebo 80 m) a ak M klesne, deficit a maximálnu zachytenú vlnovú dĺžku (Kerr).

| Stav do extrému (anténa vnútri vrstvy) | Oprava |
| --- | --- |
| inverzia (teplý aspoň 1 K) pozemným kanálom, ktorý zachytáva pásmo | +3 |
| inverzia so superrefrakciou (dN/dh ≤ −79 N/km) |  |
| anténa cez spätný, alebo žiadny spätný |  0  |

Celková hodnota týchto dvoch extrémov je najviac +4 dB. Pri 144 MHz zvrat 100 a 200 m zriedka zachytáva pásmo (to by slúžilo silný deficit): to zvyčajne posilňuje len lomu. Predbežné hodnoty sa kalibrujú škvrnami.

Najhorúcejšie more vo vzduchu. V zime, na pobreží, ako je tyrrhenské pobrežie, je more (1617 °C) je často teplejšie ako vzduch (10-12 °C). Studený vzduch nad horúcou vodou sa zospodu ohrieva, stáva sa nestabilným a mieša sa: v morskom trakte sa kanály vyparujú do zeme a odparujú sa. Vrchná vrstva v nadmorskej výške (napr. zvrat podpozemku na 950 950 925 hPa) zostáva. Z tohto dôvodu sa od 1.6.0 trest za letecko-morské pristátie § 9 quater (-1.5 a -3 dB) vzťahuje len na vrstvy blízko zeme; za vrstvu so základňou väčšou ako 150 m od zeme sa na mape a pri výpočte trasy nič neodstráni. Pri výpočte ošetrenie odvrhnutého vzduchu-more pochádza z jemných modelov, a výsledok jasne hovorí: "teplejšie more vzduchu 6 °C: v morskom trakte sa vzduch mieša, nič neprenáša na zem, ani odparovanie; počíta sa len vrstva vo výške."

Pripojím sa k vrstve vo výške (kritický uhol). Zvýšená vrstva prináša iba signál, ktorý môže vstúpiť. Horizontálny polomer strán od antény dosahuje Δ metrov vyššie s uhlom približne √(2Δ/ae), s ae Maximálna vzdialenosť medzi anténou a vrstvou:

Δmax = ae · deficit · 10-6

S deficitom 20 M vstupuje signál, ak je anténa v rozmedzí 170 m od základne vrstvy. Výpočet používa Δmax v dvoch bodoch: v potrubí na celom úseku (§ 10) spojovacie zariadenie počíta iba odpojenie za Δmax (3 dB + 1 dB každých 10 m viac); v čiastočnom vedení je faktor na staniciach 0,3 + 0,7·√ (fT·fR), s f = e^( - (distacco − Δmax) /200 m). Ak ani jedna z dvoch antén neprichádza do vrstvy, výsledok to signalizuje: slabé spojenie, nepravdepodobné otvorenie, pokiaľ vrstva nezostúpi k pobrežiu alebo s anténou vo výške (pozri "horskú cestu," § 10 bis).

"Miestna metóda" výsledku ukazuje použité modely, METAR, obrat do dvoch extrémov, odhodené more a spojenie. Krabica môže byť vypnutá, aby sa vrátila k výpočtu 1.5.

## 9 sexies. Pravdepodobnosť rádiových záplav (od 1.7.0)

GFS má len málo úrovní v blízkosti zeme (2 m, potom 1000, 975, 950, 925 hPa): 30 V porovnaní s rokom rádiovej vlny s archívom GFS je zrejmé, že gradient reaktivity GFS medzi zemou a 100 m sám o sebe rozpozná potrubia o niečo lepšie ako prípad (AUC 0.58). Oveľa lepšie robia iné veľkosti, ktoré GFS dáva dobré.

13 297 rádiových vĺn (00 a 12 UTC) z 22 staníc Stredomoria (IGRA v2 archív NOAA, december 2021 Pri každom prieskume sa v prvých 500 m (dN/dh ≤ −157 N/km medzi dvoma úrovňami) hľadá spojka: v 34% prípadov je na zemi (základ pod 50 m) 23%, zvýšená o 11%. GFS rovnakého bodu a súčasne pochádza z Open-Meteo, s rovnakými premennými, ktoré program sťahuje.

Meniteľná. Model vyzerá: gradienty N v 0.100, 100300 a 300500 m (quote vypočítané zo zeme ako vo zvyšku programu); teplota a vlhkosť na 2 m; vietor na 10 m; rozdiel medzi vzduchom na 2 m a povrchom (na mori SST); inverzia a preskakovanie vlhkosti medzi 2 m a prvou úrovňou nad zemou medzi 975, 950 a 925 hPa, a nadmorská výška tejto úrovne; Najužitočnejšie sú vlhkosť skok, teplota na 2 m, teplejší alebo chladnejší vzduch na povrchu a naopak.

Model. Sada 200 plytkých stromov s rozhodovacou schopnosťou (gradient adjustment) pre každý z týchto troch prípadov: vedený akýkoľvek, na zemi, zvýšený. Stromy sú v programe napísané ako tabuľky (žiadna externá knižnica, funguje aj na Windows 7). Kontrola polovice mesiacov, ktoré zostali mimo výcviku:

| Metóda | AUC | CSI Best |
| --- | --- | --- |
| iba gradient GFS 0 a 100 m (ako predtým) |  0,58  |  0,34  |
| model rádiových vĺn, ktorý sa vykonáva |  0,78  |  0,45  |
| model, iba pozemné kanály |  0,73  |  —  |
| model, len zvýšené kanály |  0,83  |  —  |

Vynechanie celej stanice naraz (prípad miesta bez rádiosonov) AUC zostáva medzi 0,68 a 0,89 takmer všade: ostrovy a pobrežia 0,68 a 0,75 (Ajaccio, Cyprus, Heraklion, Palma), Taliansko a Jadranské 0,79 a 0,85. Nefunguje v interiéri Anatólie (Smirne, Isparta, 0.5): mimo pobrežných stredomorských podnebí by sa hodnota mala brať opatrne. Model vyškolený na ERA5 namiesto rádiovej vlny bol horší (AUC 0,67) a nepoužíva sa.

Použitie pri výpočte. Pravdepodobnosť je vypočítaná v každom bode siete a pozdĺž trasy. Línia "Konduit Pravdepodobnosť" výsledku ukazuje priemer pozdĺž trasy, na zemi a nad, a klimatologická frekvencia (34%).

S

| Pravdepodobnosť | Oprava |
| --- | --- |
| nad 34% | od 0 do +4 dB (100% → +4 dB) |
| menej ako 34% | od 0 do 2 dB (0% → -2 dB) |

Bez vedenia sa zisk vyriešil, avšak pod strechou žltej (16 dB).

Pretože krabica je vypnutá. Na dekódovanie FT8 z apríla 2022 (§ 14) ani samotná pravdepodobnosť, ani oprava neoddeľujú dni otvorenia od dní porovnania. Priemerná pravdepodobnosť na prijatých trasách bola nižšia v dňoch otvorenia ako o dva týždne neskôr: AUC 0,38 pre akýkoľvek kanál, 0,36 pre vyššie uvedené. Okrem toho sa separácia zníži z 0,53 na 0,50;0,52 vo všetkých testovaných variantoch (+4/-2 dB, +6/-3 dB, len extra, len zvýšené). Model rozpozná kanály merané rádiozónami, takmer vždy nízke a často nad zemou, nie otvory pri 144 MHz na stovkách kilometrov mora. Skúška prípadu na konci decembra 2021 sa ešte musí vykonať. Dovtedy sú údaje len informáciami.

Štúdia a scenár, ktorý vytvára stromy sú v nástrojoch / sieťach (štúdia. py).

## 10. Vykonávané na celej trase

Ak vrstva zachytáva pásmo aspoň na 80% použitej frakcie a stanice nie sú na dohľad, vypočíta sa aj strata v potrubí: voľný priestor plus spojenie antén (3 dB, ak sú vo vnútri vedenia, viac, ak sú nad alebo pod ním) plus zvyškový útlm γd = 5,10-5,ae·f^ (1/3) dB/mrad ITU-R P452. Ak je to menej ako strata bez trope sa stáva očakávanou stratou. [6]

Pásmo zostáva v spojke len vtedy, ak jeho vlnová dĺžka nepresahuje λmax = 2√2·(2/3)·√(ΔM·10-6)·d (Kerr, eq. 17 [11]). Pre to môže rovnaká vrstva zachytiť 23 cm a 70 cm, ale nie 2 m. Limit však nie je čistý: Kerr varuje, že aj vlny niekoľkokrát dlhšie trpia veľa potrubia, a Hepburn a VHF / UHF DX Book hovorí o "sférových" hrán a "odpustiť" potrubia. Od 1.3.1 program používa mäkkú spojku: ak je λmax medzi λmax a 3·λmax, zisk postupne prechádza z 15 dB (λ = 3·λmax) na plný prírastok spojnice (λ = λmax), s faktorom s = (λmax/λ − 1/3)/(2/3). V takom prípade sú povolené farby kanálika. Log a čiara Meteo pozdĺž trasy označujú body mäkkým kanálom.

## 10 bis. Via Monte

Keď sa korešpondent uzavrie za horizontom, program hľadá najlepší smer, ktorým sa ukazujú antény: osvetlený sklon šíri signál ako radarový cieľ. To robí kruh horizontu každý piaty (okrem ±15° okolo korešpondenta) a v každom smere sa osvetlený horizont bod, cez 100 m a medzi 1 a 60 km. Rýchly odhad (voľný priestor, bitaktická konverzia a 10 dB pre každú úroveň horizontu z difuzéra na korešpondenta) vyberá 4 najsľubnejšie, najmenej 15° od seba; pre každý z nich:

- liečiť 1, stanica → úľava, vo voľnom priestore;
- zaobchádza s 2, reliéfom → korešpondentom, vypočítaným ako v prípade úľavy vysielanej z 10 m nad vrcholom, s rovnakou predpoveďou (bez parabolickej rovnice);
- prepočet s bistatickou radarovou rovnicou, s σ = σ0·A, σ0 = −15 dB (horská konverzácia vo VHF/UHF) a A plocha osvetlená lúčom R1 (až do 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

Riadok "Odporúčaný bod" označuje azimut najlepšej trasy, ak stojí menej ako priame. V 144 MHz, s úľavou na 20 km a 15° Yagi, horská cesta stojí asi 45 dB viac ako len 2 trasy: to sa stane len vtedy, keď je priame je uzavretý susedné prekážky. Odhad je hrubý (±10 dB), najmä pre σ0.


Bez straty na horách (možnosť od 1.3.2). S "Via monte bez straty až do hory" box pád medzi stanicou a bod difrakcie sa považuje za null: je to ako uvedenie stanice na vrchol ( anténa v 10 m nad bodom, rovnaký výkon, anténa a kábel). Obzorové kolo potom vyberie bod s najvoľnejším horizontom smerom k korešpondentovi (pri parite a najvyššej) a výsledok ukazuje trasu z bodu do korešpondenta, so signálom a S/N, vedľa súčtu s difúziou. Je to optimistický limit: hovorí, že ak sa otvorí smer, keď hora dvíha signál dobre, alebo kam ísť v notebooku. Každý bod je daný desiatimi znakmi.

## 10b. Vstup do vzdialeného vedenia

Ak spojka, ktorá zachytáva kapelu, začne ďaleko, za horizont stanice, signál musí doraziť. Program prináša signál do východiskového bodu, uprostred vedenia, pre difrakciu: pozdĺž profilu programu Copernicus GLO-30 hľadá okraj s najvyšším Fresnelom parametrom (ITU-R P.526), s opuchom ekvivalentnej pôdy,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

skôr útlm v dôsledku zakrivenia vrcholu (zaokrúhlená prekážka, P.526-16 § 4.2), s polomerom R odhadovaným z pôdy programu Copernicus GLO-30 na ±1 km od okraja,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(pre m·n > 4 je formulár 34b odporúčania). Barsis (NBS, 1963) meraných na troch dlhých trasách za horou (Colorado, Aljaška, Európa) priemerné straty o 1020 dB vyššie ako ideálny okraj Fresnel-Kirchhoff: zaokrúhľovanie vysvetľuje veľa (Barsis a Kirby, 1961: Pikes Peak s polomerom približne 11,5 km). Výsledok sa porovnáva s difrakciou na hladkej sférickej pôde; je najhorší. Signál sa potom pohybuje v potrubí: voľný priestor na celej trase, zvyškový útlm P.452 na úseku v spojke a spojenie zodpovedajúceho (3 dB vnútri, 1 dB každých 10 m zvonku). Ak je táto strata nižšia ako očakávaná strata, stáva sa mechanizmom ("vykonanie (zavedenie difrakciou) "). Je to autorova predpoveď o talianskej geografii: s blízkou prekážkou hlboko pod čiarou, je negatívna a vstup stojí málo; s dorz predné náklady 15 a 30 dB.

## 10 quaterov. ITM (Longley-Rice) a výstup z potrubia

Od 1.3.2 program obsahuje nepravidelný model terénu 1.2.2 NTIA/ITS (Longley a ryža, ESSA ERL 79-ITS 67, 1968; Hufford, Longley a Kissick, NTIA 82-100, 1982), preložený do C# oficiálnym kódom vlády USA, ktorý je bez práv. Preklad udáva rovnaké čísla ako originál: automatická kompilácia ho porovnáva zakaždým s kódom NTIA C++ na piatich skúšobných prípadoch (dole pod 0,01 dB).

ITM vypočíta stratu v normálnej atmosfére na skutočnom profile Copernicus GLO-30: videný s odrazom zo zeme, difrakciou (spigol a sférická pôda odvážená na drsnosť pôdy Δh, to je rozdiel medzi 10. a 90. percentilom kvót okolo rovno minimálnych štvorcov) a troposcatter. Pozemná reaktivita sa znižuje na priemernú časť trasy $N_s = N_0\,e^{-h/9460}$ a umožňuje zakrivenie ekvivalentnej pôdy,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

Program využíva rádiové podnebie zvolenej trasy ako v § 10 pohlavia (do 1.3.4 vždy mierne more, s N0 320 na zemi a 350 na mori), s N0 z priemernej reaktivity miesta (pole εr 15, σ 0,005 S/m; more εr 81, σ 5 S/m), horizontálne polarizáciu a variabilitu v priebehu času bez miesta (profil je známy). Ukazuje stratu prekročenú v 50% času a ten, ktorý máte v 10% a 1% najlepšieho času. ITM ne modeluje kanály: jeho variabilita v priebehu času je štatistická podľa klímy. Slúži ako druhý výpočet základnej hodnoty vedľa P.452; rozdiel medzi týmito dvoma hodnotami dáva predstavu o neistote.

Druhé použitie je posledný úsek po potrubí, ktoré končí pred príslušným úsekom. Vo výstupnom bode je virtuálna anténa umiestnená v polovici vedenia a ITM vypočíta traktát až po zodpovedajúci traktát ako nadbytok voľného priestoru na 50% času. Celková strata

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

kde TX je spojenie antény (3 dB vnútri, 1 dB každých 10 m mimo), ak sa spojka začína blízko, inak vstupná difrakcia § 10 ter. Je to limit, ktorý si autor sám dal: kontinuita vrstvy plus nanajvýš zvyškový útlm. Ak je nižšia ako očakávaná strata, stáva sa mechanizmom ("vodivosť (výstup a koncový trakt ITM) ").

## 10 chinquies. Prehlbovanie: ostrovy, úžiny a zemsko-morská diskontinuita

Príklad z Neapolského zálivu (Anacapri, JN70CN) po západné Stredozemné more ukazuje, kde trasy cez ostrovy:

| Krajina určenia | Azimut | Kde prechádza cez ostrovy | Prekážka |
| --- | --- | --- | --- |
| Barcelona |  279°  | severne od Sardínie (Gallura) do 41,05° s. š., medzi 420 a 490 km | asi 30 km južne od Bocche di Bonifacio; Limbara (1359 m) asi 20 km od trate |
| Bocche di Bonifacio |  282°  | blízko 41,3° s. š. | asi 11 km |
| Marseille |  296°  | Stredná Korzika pri 42,2° s. š. | hory až do 2700 m: vedenie pod 2 km tam prerušenie |
| Valencia, Baleárska oblasť |  260–265°  | Stredná Sardínia | vnútorné reliéfy |

Pre Barcelona stačí bod 282° namiesto 279°, pretože os prechádza z úst: 3., vnútri lúča normálneho Yagi.

Sú ústa tiesnivé? Pre nízke kanály, pod niekoľko sto metrov, áno; ostrovy sú murované a nad zemou, v deň, teplo pretrhne inverziu. Priepasť je sama o sebe dostatočne široká: asi 11 km, proti prvej zóne Fresnel menej ako jeden kilometer až pol z 1000 km trasy v 144 MHz. Problémom je počasie. Ústa sú lievikom pre vietor: štíhly a mistral urýchliť a odstrániť nízku vrstvu. Často je priechod otvorený ako geometria, ale narušený ako atmosféra. S stabilným anticyklónom a malým vetrom môže byť namiesto toho dobrý priechod.

Pozemské rozdiely. Počítajú. Spojka vytvorená na tyrrhenskom pobreží je prerušená: signál vychádza z kanála (časť po výstupe, § 10 quater) a musí sa vrátiť do iného kanála na mori Balearics, platí opäť spojenie. Spojky vo výške nad 1500 m prejdú cez Galluru bez toho, aby si to uvedomili; pre strednú Korziku neplatí.

V praxi: ak cesta prechádza cez hornatý ostrov, skúste určitý stupeň korekcie smerom k úseku voľného mora, ale nepočítajte na cestu so silným vetrom v úzkych.

## 10 sexies. TN101 rádiová klíma a časová variabilita (od 1.3.5)

TN101 § 10 [25] opisuje, ako sa strata trasy za horizontom mení počas dlhého obdobia okolo mediánu, s rôznymi krivkami podľa klímy: funkcia Y(q) hovorí, koľko dB strata klesá v q% najlepšieho času. ITM obsahuje tieto krivky pre sedem klimatických podmienok. Klíma sa počíta veľa: na mori v miernom morskom podnebí, na 144 MHz, v 10% času zarobíte oveľa viac dB ako na zemi v kontinentálnom podnebí, pretože kanály sú častejšie.

Program už neopravuje klímu: vyberá ju pre každý stredný bod, takže funguje po celom svete a nielen v Európe. Stiahnite si z Open-Meteo [26] 3-ročné denné hodnoty ERA5 reanalýzy (teplota, vlhkosť a pôdny tlak, dážď) pre bunku s hodnotou 0,5° priemerného bodu len raz; hodnoty zostávajú v Data/CLIMA. Obnovenie pôdy

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

deň za dňom, potom ročný priemer a exkurzie medzi mesačnými priemermi, priemernou vlhkosťou a ročným dažďom. Pravidlá sa riadia opismi klimatických podmienok TN101 § 10.2; hranice medzi jednou a druhou klímou sú kritériom autora:

- viac ako 60° zemepisnej šírky: kontinentálne mierne ( TN101 nemá žiadne krivky polárneho podnebia);
- menej ako 250 mm dážď ročne a priemerná vlhkosť pod 50%: púšť (Ns typických 280);
- v rozmedzí 20° od rovníka, ns najmenej 350 a vychýlenie do 30: rovník (Ns typický 360);
- v rámci 32° a exkurzia najmenej 60: subtropické kontinentálne, t. j. monzúny (typická exkurzia 60
- od 10° do 32° s Ns najmenej 340: subtropické morské (Ns typické 370);
- oba horizonty na mori, viac ako 20°: morská mierna na mori (je to definícia TN101);
- výlet do 30 v blízkosti mora (more na trase alebo priemerná vlhkosť aspoň 75%): mierne more na zemi;
- inak mierna kontinentálne (typická exkurzia 20

N0 pre ITM je priemer znížený na úroveň mora, N0 = Ns·e^ (h/9460). Bez siete používate rezervné pravidlo so zemepisnou šírkou a morskou časťou, a linka hovorí.

Testy s údajmi ERA5 2023-2025: Capri Ns 339 s exkurziou 45 (kontinentálne mierne na súši, morská mierna na mori, keď sú oba obzory na mori); Londýn 327 a 16 Viedeň 319 a 24 Abidjan 381 a 11 (rovnica); Miami 365 a 36 (subtropický manžel); Delhi 337 a 82 (subtropický concontinental); Riad 278 a 37, 90 mm dážď (desert). V Čile: Antofagasta 341 a 19 (subtropický šev: pobrežie Atacamy, s takmer pevnou tichomorskou inverziou), Calama 232 na zemi, 2257 m, 14 mm dažďa (desert), Valparaíso 331 a 11 (temperovaná hviezda), Punta Arenas 313 a 5 (temperovaný šev).

Riadok "Rádiové podnebie ( TN101) " ukazuje klímu, dôvod, Ns s polovicou exkurzie a Y: koľko dB zarobiť v 10% a 1% času a koľko stratiť v 90%. Je to dlhodobá štatistika a zostáva oddelená od prognózovania: očakávaná strata nasleduje v dnešnej dobe s GFS profily, a súčet dve veci by počítať dvakrát rovnaké abnormálne šírenie.

## 10 septov. Spoľahlivosť predpovedania a overovania s rádiozónami (od 1.4)

Radioson Check. GFS vidí kanály menej dobre, ako sa zdá: jeho vertikálne rozlíšenie v blízkosti zeme je asi desať metrov, a vrstva zadnej je často tenšia. Ak chcete vedieť, koľko veriť modelu tu a v týchto dňoch, program ho porovnáva so skutočnými rádiovými vlnami najbližšej stanice, z archívu IGRA v2 NOAA [27] (verejná doména):

- berie zo zoznamu staníc najbližšiu aktívnu do 600 km (pre Capri, Practice of Mare, ITM00016245);
- stiahne súbor aktuálneho roka (aktualizuje každých niekoľko dní) a nechá štart 00 a 12 UTC trvať 15 dní;
- pre každé vypustenie odvodzuje úroveň reaktivity N podľa úrovne (s vlhkosťou alebo poklesom rosného bodu), nadmorské výšky úrovní, ktoré ich nemajú s ipsometrickou rovnicou začínajúcou z nadmorskej výšky stanice, gradientom prvého km a najsilnejšou spojnicou pod 3000 m (M, ktorá padá s podielom najmenej 2 jednotky);
- stiahnuť zo služby historických predpovedí Open-Meteo [15] GFS profily toho istého bodu v rovnakých hodinách a analyzovať ich s rovnakým kódom predpovede;
- počíta pozorované kanály, ktoré GFS videl, chýbajúce a falošné poplachy a priemernú a štvorcovú odchýlku gradientu.

Overovanie prebieha v pozadí prvého výpočtu liečby, a to maximálne každých 12 hodín; súbory zostávajú v databáze údajov/IGRA a čísla vo výpočtovom registri. Rádiosonde správy prichádzajúce zo svetovej siete počasia (TEMP) majú len štandardné a významné úrovne: veľmi tenké kanály k nim tiež unikli, a porovnanie hovorí predovšetkým, ak GFS je veľmi zlý v tak či onak.

Spoľahlivosť. Riadok "Dostupnosť" poskytuje vysoký, stredný alebo nízky úsudok o očakávanom zisku. Nie je to kalibrovaná pravdepodobnosť, ktorá by vyžadovala roky porovnania so skutočnými odkazmi (§ 14), ale súčet bodov o tom, ako nezávislé stopy (autorský kód):

| Adresa | Body |
|---|---|
| Dohoda medzi modelmi: priemerná odchýlka medzi očakávanou stratou a P.452 s kanálmi, parabolickou rovnicou a medzi základňou a ITM | do 3 dB + 1; nad 8 dB - 1 |
| Predbežná prognóza | počas 24 hodín +1; viac ako 72 hodín -1 |
| Kontinuita základnej vrstvy na liečbe | aspoň 70% + 1; menej ako 30% - 1 |
| Pretrvávanie vrstvy v susedných hodinách | aspoň 70% + 1 |
| Overenie Radiosonde | GFS len minimálne 3-krát zo 4 +1; menej ako jeden z dvoch -1; nesprávny gradient viac ako 15 N/km -1 (celkovo maximálne -1) |
| Živé potvrdenie po trase (cluster, PSKReporter, APRS, FM-DX), len v aktuálnom čase | 2 páry staníc +1; 3 alebo viac +2; otvory s očakávaným nárastom pod 2 dB - 1 |

Vysoká z 3 bodov, priemerná z 0 na 2, nízka pod nulou. Živé potvrdenie sa počíta ako dvojica rôznych staníc v smere 20° od trate a s priemerným bodom do 150 km od jej trate za poslednú hodinu a pol. V prípade archívov (§ 3 ter) neexistujú žiadne rádiosony ani živé potvrdenia.

## 11. Porovnanie s ITU-R P.452

Priamka P.452 používa metódu ITU pre kanály a reflexiu na vrstvách (P.452 § 4.5 [6]) s mediánom ΔN GFS namiesto klimatologickej a p = 20% ako kalibračnú konštantu, ako v štúdii CSIRO [10]. Zahŕňa stratu empirického spojenia Alfa pod 0,5 GHz (asi 28 dB až 144 MHz, 3,532 MHz). Ide len o porovnanie: očakávaná strata zostáva v odseku 9.

Od 1.4: P.452-18 kompletné a overené. Porovnanie teraz využíva všetky základné metódy P.452-18 [29] (§ 4.1.11-4.6): voľný priestor s plynom a multipatom, difrakcia so sférickým pozemkom a Bullingtonovým profilom na správnom hladkom povrchu pre prekážky, troposcatter, kanály a odrazy na vrstvách a ich kombinácia. ΔN a N0 pochádzajú z GFS a z miesta namiesto máp ITU. Kód bol overený s oficiálnymi skúšobnými prípadmi študijnej skupiny ITU 3 (zozbieraný v projekte Py452 [29]): na 194 prípadoch do 2 GHz bez toho, aby sa pohltila pôda, priemerná odchýlka celkovej straty je 0,06 dB, maximálne 0,54 dB; difrakcia 0,10 dB v priemere, troposcatter 0,002 dB. Overením sa opravili dve chyby v predchádzajúcich verziách: termín spojenia káblovodov používal frekvenciu v MHz namiesto v GHz (asi 60 dB priveľa, kompenzované inde) a difrakcia sa odchýlila od kvót hladkého povrchu, ktoré sú už obmedzené, s chybami do 15 dB na určitých profiloch.

ITM (§ 10 quater) sa tiež porovnával s NTIA [30] (bod): päť častí úradného súboru udáva rovnaké hodnoty ako dB cent.

## 11 bis. Parabolická rovnica (od 1.3.1)

Parabolická rovnica Line je štvrtý výpočet, len porovnanie, vykonané ako profesionálne programy pre kanály (PETOOL; wave-propagation framework of M. Lytaev, MIT licencie): namiesto odhadu zisku z vrstiev, postupuje vlny pozdĺž trasy s deliacou-krokom metódy Fourier v rámci modifikovaného M refrakčný profil GFS, prevzaté z bodu prognózy bližšie ku každej vzdialenosti. Úrovne GFS pridávajú odhadované skoky potenciálnych kanálov (výpočet A, 50 m v polovici vrstvy). Pôda Copernicus GLO-30 vstupuje do krokov (pod zemou pole je null), pôda je vodič a lúč antény je Gaussian s odhadovaným otvorom z zisku. Výpočet vidí vedenia, tie, ktoré strácajú, difrakciu a spojenie antény; nevidí troposcatter, ktorý sa pridáva oddelene. Nasleduje "profilová zhoda": rovnaká s bežnou atmosférou menej ako tá s očakávaným profilom.

Od 1.3.2:

- propagátor je v širokom uhle s presnou fázou voľného priestoru:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- dno na mori a pobrežná rovina v nulovej nadmorskej výške odráža koeficient Fresnelu v horizontálnej polarizácii, εc = εr − j·60·λ·σ (morská εr = 81 a σ = 5 S/m; krajina 13 a 0,006 S/m), v jasnom uhle trasy:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- drsnosť mora znižuje konzistentný odraz podľa Millera a Browna, s účinnou výškou vĺn z vetra na 10 m (σh = 0,0051·U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- na mori profil M zahŕňa odparovací kanál (odsek 9 ter) s neutrálnym logaritmickým profilom:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Testuje s prototypom (10 m antény na mori, zisk na štandardnej atmosfére pri 100 Pri 144 MHz v horizontálnej polarizácii sa more odráža takmer ako kov (o viac ako 0,99 až niekoľko desiatok stupňa) a drsnosť sa počíta málo: nové dno sa mení niekoľko desiatok dB; počíta viac od 432 MHz.

Limity: nad zemou zostáva vertikálny profil úrovne GFS, takže tenké kanály zostávajú neviditeľné; zem pri schodoch je približná; nosník zostáva v rámci 6.

## 12. antény, signál a hluk

- Yagi DL6WU: zisk 9,4 + 7,8·log10 (boom/λ) dBd (2,35 dB pre dvojitý boom, DL6WU opatrenia pre VHF komunikácie 3/1982) plus 2,15 pre dBi [12].
- EIRP = výkon - kábel + TX zisk.
- Prijatý signál = EIRP − očakávaná strata + RX zisk − RX kábel. S-meter IARU: S9 = −93 dBm, 6 dB na jednotku.
- Vonkajší hluk podľa ITU-R P.372 [13]: galaktický (Fa = 52 - 23 log f) umelejší podľa prostredia (mesto, obytné, vidiecke, tiché vidiecke) alebo ručne písaných teploty antény.
- Tsys = Ta + Tpre + [290 (Lc - 1) + 290 (Fr - 1) ·Lc] / Gpre do terminálov antény (Friis vzorec). Od 1.3.5 má prijímacia stanica vždy anténový predlisok, pevný parameter: hluk 0.8 dB (Tpre = 59 K) a získava 20 dB. Za ním je kábel (strata Lc) a rádio, so základným Fr hlukom číslo 6 dB. S 1 dB káblom kábel a rádiopríspevok klesá z približne 1160 K na 12 K: hluk rozhoduje o oblohe, životnom prostredí a preamp. Zisk 20 dB je typická hodnota zvolená programom.
- S/N v SSB, CW a FT8 v pásme každého smeru v porovnaní so stanoveným prahom.
- Pravdepodobnosť za obdobie (od 1.3.2): evanjelizácia v priebehu hodiny je normálne rozdelenie S/N okolo priemernej hodinovej hodnoty. Bray (QST, november 1961, s. 39, na krivkách Nortonu 1959) poskytuje amplitúdu 13,5 dB cez asi 100 míľ, t. j. asi 7 dB pod a 7 nad priemerom, ktorý padá takmer rovno pod 100 míľ (3,5 dB až 50 míľ); pre "pevné" spojenie trvá 7 dB z rozpočtu. Zber ±7 dB ako ±2σ: σ = 3,4 dB nad 160 km, úmerná ďalej uvedenej vzdialenosti. Pravdepodobnosť, že obdobie prekročí prah cesty je

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  s normálnou distribučnou funkciou Φ: rozpätie 0 dB = 50%, +3,4 dB = 84%, +7 dB (ďalej len "pevný" rozsah Bray) = 98%. Nezahŕňa neistotu modelu, ktorá je väčšia.
- Digitálne spôsoby: S/N v 2500 Hz v porovnaní s prahovými hodnotami meranými pri 50% dekódovaní bez predchádzajúcich informácií (AP). FT8 −21 dB a FT4 −17,5 dB na bielom hluku; keď je mechanizmus troposcatter, prahové hodnoty sa používajú s evanjelizáciou B a C majú tóny 2 a 4 krát väčšie a s rozšírením malého Dopplera na troposfére 144 MHz rovnaký prah. V lietadle rozptyl Doppler môže prekročiť tóny Q65 -60A (1,7 Hz): tam sú lepšie 30B alebo 15C. JT65A −25 dB [22]. AP dekódovanie (názov už známeho alebo konca QSO) dáva asi 2 dB navyše pre FT8 a 1,5 až 2,6 dB pre Q65; nezadáva prah, pretože nie je platný pre všetky QSO. Hodnoty FT8 FT4 [21] Q65 Q65 Q65 [24] FT8

## 13. Časy odpovede a údajov

Každý výpočet meria svoj vlastný čas: GFS profily (sieť, analýza, povinné prestávky 20 s medzi šaržami pre Open-Meteo limit), Copernicus GLO-30 terén (stiahnutím tabúľ, 15 a 30 MB každý, len prvýkrát), výpočet. Časová línia odpovede ich sumarizuje; v registri riadky začínajú TEMPI. Pri aktualizácii siete register hlási aj použité preteky GFS, keď boli k dispozícii a koľko sú dát staré.

Od 1.3.2 si môžete tiež vybrať ICON-2I, model agentúry ItaliaMeteo a Arpae na Taliansko na približne 2,2 km, cez Open-Meteo (model Italia meteo arpae icon 2i, dve preteky za deň, 3 dni). Pokrýva len Taliansko a okolité moria a má menej nízke úrovne GFS (1000, 925, 850, 700, 500 hPa): pre kanály v nadmorskej výške nie je lepší ako GFS, ale jemná mriežka opisuje dobre pobrežia, ostrovy a more v 2 m, to je odparovací kanál. Premenné, ktoré model nemá (limit vrstvy, teplota povrchu...) sa odstránia zo žiadosti. Od 1.3.2 automatický zdroj používa len NOMADS; Open-Meteo slúži, ak NOMADS nereaguje a pre historické prípady. S "Update by o sebe" box (osvetlený chyba) predpoveď je unclicked: pri otvorení, na každom novom GFS závode na NOMATS (cca 5 hodín po pretekoch) a keď viditeľná plocha vyjde na viac ako štvrtinu zo siete; najviac pokus každých 15 minút, nikdy s historickým prípadom.

Žiadosti v Open-Meteo majú limity za minútu, za hodinu a za deň pre každú internetovú adresu. Stiahnuté profily sú uložené na disku (Dati/cache-gfs) pre každý závod a každý model: s rovnakými pretekami, ktoré sa menia každých 6 hodín, body, ktoré už boli stiahnuté, sa už nepýtajú. Vďaka automatickému zdroju začnete od NOMADS a Open-Meteo slúži len pre chýbajúce body; iba s Open-Meteo, v čase alebo denný limit okamžite zastaviť a povie, kedy skúste znova. Historické prípady nie sú vyrovnávané.

## 14. Overiť model

Prognóza by sa mala porovnať so skutočnými prepojeniami. Záznam výpočtu drží každé číslo; archív programu uchováva reklamy a dekódovanie. V prípade 432 a 1296 MHz, kde je málo miest, potrebujú správy od operátorov: ktorí vytvorili pripojenie, kedy, s akým signálom. Porovnajte mnoho hodín očakávaný zisk s nameraným signálom, ak sa prahy majú presunúť.

Skúšobné programy používané pre P.452 a ITM sú v zložke zdrojových kódov; skúšobné prípady ITU sa musia stiahnuť samostatne, pretože program nedistribuuje údaje ITU.

## Zdroje

1. NOAA/NCEP, Global Forecast System (GFS), globálny model na 0,25°, štyri preteky za deň.
2. Open-Meteo, predpoveď API (open-meteo. com), gfs bezproblémový model, premenné na úrovni tlaku a pretekárske metaúdaje.
3. Kopernik DEM GLO-30 (ESA; WorldDEM © DLR e.V. 2010 Rezerva: NASA/USGS Copernicus GLO-30 v Terrain Tiles "skadi" AWS.
4. ITU-R P.453, Rádiový index lomu: jeho vzorec a dátum lomu, s digitálnymi mapami kanálov (Study Group 3, © ITU, osobné a nekomerčné použitie).
5. B. R. Bean, E. J. Dutton, Radio Meteorology, NBS Monograph 92, 1966: Tabuľka 6.5 a § 4.4.
6. ITU-R P.452-16, Predikcia postupov hodnotenia rušenia medzi stanicami na povrchu Zeme pri frekvenciách nad 0,1 GHz: § 4.2 (difrácia), eq. 45 (troposcatter), § 4.5 a eq. 49 (vodené).
7. ITU-R P.834, Účinky troposférického lomu na šírenie rádiových vĺn.
8. ITU-R P.525, Výpočet útlmu voľného priestoru.
9. ITU-R P.526, Propagácia difrakciou: eq. 31 (cutcheon) a § 3 (sférická pôda).
10. B. Indermuehle, H. Suzuki, Troposferic Ducting Prediktion based on GFS Model Data at Inyarrimanha Ilgari Bundara, the CSIRO Murchison Radio-astronomy Observatory, Publications of the Astronomical Society of Australia, 2026 (arXiv 2608.1261).
11. D. E. Kerr, Propagation of Short Radio Waves, MIT Radiation Laboratory Series vol. 13, 1951: eq. 17 and 18.
12. G. Hoch DL6WU,
13. ITU-R P.372, Rádiový hluk: galaktický a umelý hluk pre životné prostredie.
14. NOAA/NCEP, NOMADS, GRIB filter GFS 0,25° času (nomads.ncep.noa.gov); formát WMO GRIB2, komplexné balenie s priestorovými rozdielmi.
15. Open-Meteo, Historical Forecast API (model prognostický archív od roku 2021).
16. LukiBox, TropoLink, dizajn trás troposcatter s P.617, NBS TN101 a ITM na boku (licencia GitHub, Apache 2.0).
17. IMO MSC.1/obež.
18. RSGB, príručka VHF/UHF; implementácia DL2FZN (andi-f/troposcatter na GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Troposférické šírenie rozptylu a atmosférické cirkulácie," Journal of Research of the NBS 64D, 1960, doi 10.6028/jres.064d.014: signál za horizontom (1365 a 9380 MHz, na mori) a vertikálny pohyb vzduchu.
20. Príručka ARRL 2022 (99a ed.), § 19.4.319.4.4: počasie a troposferické šírenie.
21. S. Franke, B. Somerville, J. Taylor, The FT4 and FT8 Communication Protocols, QEX júl/august 2020.
22. W3SZ, prahy pomalých digitálnych režimov ( JT65, JT9, QRA64) a výber režimu podľa šírenia, 2019.
23. QST, "The World Over 50 MHz," November 2022: Otvorenie 14. a 15. augusta 2022 medzi Manitobou a Kansas/Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Quick-Start Guide to Q65, 3. apríla 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss Predictions for Troposféric Communication Circuits, NBS Technical Note 101, 1967 magazín vydania: § 9 (troposcatter, F(θd), H0), § 10 a príloha III (rádiové podnebie a variabilita v čase).
26. Open-Meteo, Historické počasie API (ECMWF ERA5 recenzia od roku 1940; Copernicus Climate Change Service, CC BY 4.0 licencia).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), version 2, NOAA National Centers for Environmental Information, doi 10.7289/ V5X63K0Q (public domain): data format igra2-data-format.txt and station list.
28. FM-DX Webserver (NoobishSVK a kolaborátori, licencia GPL-3.0) a verejný zoznam serverov.fmdx. Org.
29. ITU-R P.452-18, Prediction procedure for the evaluation of interference between stations on the surface of the Earth at frences about 0,1 GHz, 2023; test cases of the study group 3 (exempláre platnosti), as collected in I. Stevanovic, Py452 (GitHub).
30. NTIA/ITS, Irregular Terrain Model (ITM) 1.2.2, referenčný kód a bodové skúšobné prípady (GitHub NTIA/itm).
31. ITU-R M.1371, technické vlastnosti automatického identifikačného systému využívajúceho viacnásobný prístup k časovému deleniu v námornom mobilnom frekvenčnom pásme VHF.
32. Kystverket (Norwegian Coastal Administration), AIS dáta otvorené v reálnom čase, IEC prietok 62320-1 na 153.44.253.27:563, NLOD licencia.
