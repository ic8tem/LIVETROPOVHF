# Předpověď

> Automatický překlad italsky: v případě pochybností platí italská příručka.

Záložka Předpověď sama počítá šíření troposferů: mapa indexu na viditelné ploše a signál mezi jeho stanicí a korespondentem. Tato příručka popisuje všechna data, jak se vypočítávají a odkud pocházejí. Čísla v hranatých závorkách odkazují na zdroje v dolní části; v programu mají každá data výsledků komiks (simbolo i) se stejným zdrojem a odkazem na odstavec.

## 1. Co dělá a co dělá

Předpověď svislých teplotních a vlhkých profilů modelu GFS [1, 2] odvozuje reaktivitu vzduchové vrstvy po vrstvě a odhaduje, kolik signálu v porovnání s normální atmosférou získá. Na trase se přidává reálná půda (Copernicus GLO-30 [3]), difrakce, troposcatter, kanály a přijímací hluk.

Není to opatření: je to odhad na modelu počasí se vzdálenými úrovněmi stovek metrů. Slouží k porovnání situací (dnes lepší než včera, o 70 cm lepší než 2 m, tato péče lepší než to), nezaručuje připojení. Odstavec 14 vysvětluje, jak shromáždit důkazy, které by je potvrdily.


> "Promnožení nelze zobecnit, ale studovat ve vztahu k místní morfologii."
> - Volker Grassmann, DF5AI, reported by Flavio Egano, IK3XTV (propagace na 2 metry)

Je to princip, který řídí výpočet bodu: každá trasa je vypočtena na své zemi, s horizonty, jeho moře a jeho reliéfy; mapa dává obecný obraz, zachází s odpovědí.

## 2. Jazykové příkazy

- Pásmo: 144, 222, 432, 1296 nebo 2320 MHz (222 a 2320 od 1.5.0). Mapa a výpočet použijte zvolené pásmo. 222 MHz je pásmo pouze regionu 2 (Americs). Na 2320 MHz je zisk antény yagi tak dlouho, jak je uvedeno boom (vzorec DL6WU): pro podobenství dáte boom, který dává stejný zisk.
- Kurzor posune předpověď od teď do 72 hodin dopředu, do 3 hodin.
- Aktualizace předpovědi (viditelná plocha): stáhnout profily GFS na mřížce maximálně 240 bodů pokrývající viditelnou mapu. Rozteč mřížky (0,5 ° nebo více) závisí na zvětšení.
- Stop: přerušení stahování nebo výpočtu.
- Podrobnosti pro zobrazení (pravý obrázek mapy): tři úrovně, Essential, Normal a Complete, zapněte skupinu krabic; každý box se pak může ručně změnit. Krabice jsou ve třech skupinách:
  - Na mapě: isolinee del Gain, také 3-7 dB (odtahování), isobare, tepelná inverze, povětrnostní známky S ↓ ↑, korelace zisk / tlak, zóna přímého pohledu (odstavce 4, 5, 7 a 9 bis). Barvy vždycky zůstanou.
  - Při výpočtu signálu: všechny řádky výpočtu, plochý zemský profil, záznam výpočtu a podrobný záznam souboru.
  - Opravy a živá data: opravy počasí (Misme, subsidence), kontrast vzduchu-moře, hloubkové počasí (ICON / AROME, METAR), pravděpodobnost spojení v zisku (prova), média s místy (corridoi), APRS 2 m skoky a LoRa, za horou bez ztrát (odstavce 4 bis, 9 bis, 9 kvater, 9 quinquies, 9 pohlaví a 10 bis).
  - Základní drží pouze izolanty, počasí a opravy médií s místy; Normal dodává isobare, inverze, povětrnostní značky, přímý pohled, ploché země, air- sea a APRS; Kompletní zapne. Úroveň mění pouze to, co vidíte a co opravy zadávat: výpočty zůstávají stejné.
- Zdroj dat a historické případy: odkud pocházejí profily a který den hledáte (odstavce 3 a 3 ter).
- Moje stanice a korespondent: lokátor, antény, napájení, kabely, hluk (odstavce 7 a 12).
- Vypočítejte signál a kryt v optice: dva výpočty na zemi (odstavce 8-13).
- Záznam výpočtu: každý krok s použitými čísly, také v souboru Data / contast- calkoli.log.

## 3. Od GFS dat k profilu

Pro každý bod mřížky a každou hodinu čteme tlak na zem, teplotu a vlhkost na 2 m, vítr na 10 m, výšku mezní vrstvy, CAPE a teplotu a vlhkost v poměru k 1000, 975, 950, 925, 900, 850, 800, 700, 600 a 500 hPa. Od 1.3.0 můžete také číst vítr na 850 hPa a vertikální rychlost na 850 a 700 hPa (odstavec 9 bis).

Úrovně se počítají s ipsometrickým vzorcem a virtuální teplotou; hladiny pod zemí jsou vyřazeny. Pro každou úroveň:

- N = 77,6 / T · (P + 4810 · e / T), s T v kelvinu, P a hPa a saturačním tlakem ITU-R P.453-14, eq. 9, s korekčním faktorem EF (recontrolováno na úředním textu) [4].
- M = N + 157 · h, s h v km: modifikovaná reaktivita. Tam, kde M padá, je vedení.

## 3 bis. Zdroj dat

Menu Data Source si vybere, odkud profily pocházejí:

- Automatické (doporučuje): GFS první z NOMADS [14], NOAA služba, která distribuuje model: za každý okamžik program žádá dva výřezy oblasti ve formátu GRIB2 a čte je sám; NOMADS nemá denní limit, pouze jeden za minutu, že program respektuje. Se širokými mřížkami (od 0,5 ° nahoru) používá 0,5 ° nebo 1st souborů každé 3 hodiny, mnohem lehčí. Body, které NOMADS nedává, nebo všechny, pokud NOMADS neodpovídá, zeptejte se Open- Meteo [2]. Tyto dva zdroje dávají stejný model a stejný běh, takže můžete míchat ve stejné síti.
- GFS od Open- Meteo: pouze Open- Meteo, jako v 1.2 (na limit za minutu se očekává).
- GFS od NOAA NOMADS: pouze NOMADS. Pomaleji ke stažení (dva soubory za hodinu, půl sekundy mezi jedním požadavkem a druhým ne překročit limit NOAA), ale nespotřebovává limit Open- Meteo.
- ICON- EU (DWD) a ECMWF IFS 0,25 °, od Open- Meteo: modely jiné než GFS, které platí po celé síti a pro trasy. Nemíchají se s GFS: srovnání dvou modelů ve stejnou dobu je jednoduchý způsob, jak zjistit, jak je předpověď nejistá. ICON- EU pokrývá pouze Evropu; ECMWF nemá všechny tlakové úrovně GFS (chybějící úrovně skoku) a nemusí mít mezní vrstvu.

Použitý zdroj je napsán ve stavové řádce a v první řádce výsledků (Zdroj dat), s tím, kolik bodů přišlo z každé služby a kolik z cache. Schránka disku je oddělena modelem.

## 3 ter. Historie případů

Menu Historical Case hodnotí zdokumentované otevření s archívem Open- Meteo [15] GFS prognózy: mapa se přesune do oblasti případu, kapela se nastaví a čas kurzor odejde od prvního dne případu. Stisknutím aktualizace prognózy si stáhnete profily těchto dnů; výpočet signálu funguje jako pro aktuální předpověď. Slouží k porovnání modelu s tím, co se opravdu stalo.

První případ je případ 14-15 srpna 2022 uvedený v QST (listopad 2022, "Svět nad 50 MHz" [23]): otevření pod vysokým tlakem mezi Manitoba a Kansas / Missouri, od 144 do 1296 MHz téměř vše v FT8, s kanadským záznamu na 10 GHz 1228,56 km v Q65 a signály až 1941 km. Druhým je otevření mezi 29. prosincem 2021 a 2. lednem 2022 na Tyrhenian a západní Středomoří na 144 MHz, ze zpráv IC8TEM: první otevření na 29 (až 737 km), širší na 31 ( IT9GSF - EB5EA 1217 km), velký otevření dne 1. ledna mezi Itálií, Sicílií a Španělskem. Pro starší případy (např. září 2000) nemá archív Open- Meteo žádná data. V archivu není žádná limitní výška vrstvy: jeho korekce neplatí.

## 4. Index a barvy

Pro každou vrstvu mezi dvěma úrovněmi program srovnává N pokles s prahy tabulky 6.5 Bean a Dutton [5]: například mezi 1000 a 850 hPa pokles až 60 N / km je normální, přes 100 N / km je superrefraction. Podle deficitu M. Silný vítr na zemi, vysoká mezní vrstva a vysoký CAPE snižují zisk, protože odstraňují nebo lámou vrstvy [5, § 4.4].

Barva je odhadovaný zisk v dB, s pevnou stupnicí rovnající se ve všech tématech:

| Zisk | Barva | Význam |
| Pod 7 dB | Nikdo. | téměř normální atmosféra |
| 7- 10 dB | modrá | gradient nad normální |
| 10- 13 dB | zelený | superrefrakční vrstva |
| 13- 16 dB | žlutá | silná vrstva, ale bez pásů |
| 16- 18,5 dB | oranžová | velmi silná vrstva nebo příliš tenké potrubí |
| 18,5- 21 dB | červená | Conduit Trapping Band |
| od 21 dB | Fialová | Silné a hluboké potrubí |

S displejem také 3-7 dB zóny mezi 3 a 7 dB, kde se něco tvoří, ale zůstává pod měřítkem, můžete vidět s světle šedé oddělení; barvy se nemění. Teklá tabule vymezuje oblast pokrytou vlastní prognózou a ukazuje maximální viditelný zisk: pokud pod 7 dB mapa zůstává bez barev, protože atmosféra je téměř normální, ne proto, že údaje chybí. Při stahování nového kliknutí na Aktualizační předpověď ji nepřerušuje; pro zastavení je zde Stop.

Barvy jsou neprůhledné na 82%, takže pozadí tématu je jen mění. Lokátory mřížky a čtvercové názvy jsou navrženy přes barvy. Kde vaše předpověď není tam, ale Hepburn nebo F5LEN dát 5 nebo více šachových karet objeví s barvou tohoto zdroje.

Mapa soudí každý bod sám. Výpočet signálu místo toho řídí, že vrstva je kontinuální podél trasy (odstavec 9): trasa, která prochází velmi žlutou může dát méně, než si myslíte na mapě.

## 4 bis. Spotmead předpověď: chodby (od 1.3.3)

Kritéria pro autory: samotný odkaz nesmí nikdy nakreslit vedení. Izolovaný a krátký příjem může být rozptyl průchozí roviny (balíček APRS je velmi krátký), otevření několika minut nebo chybu, a by dát "drop- chování" klamou. Program rozpozná chodbu, když ve stejné skupině:

- nejméně 3 páry nezávislých stanic (bez společné stanice) pracují na trasách o délce nejméně 300 km;
- tratě jsou rovnoběžné: azimut v rozmezí ± 15 °, průměrné body v rozmezí 150 km od společné osy;
- všechny za posledních 30 minut, přičemž se paprsek opakuje ve vzdálenosti nejméně 10 minut (perzistence);
- pro ARS se skok počítá pouze v případě, že se stejný skok opakuje;
- od 1.3.4 se trasy nad 1500 km počítají pouze tehdy, pokud paprsek pochází z nejméně dvou různých zdrojů (např. PSKReporter a cluster): z jednoho zdroje, na tyto vzdálenosti 2 m, jsou častěji EME, rozptyl meteor nebo špatné lokátory než tropo.
- od 1.3.4, nepočítají stanice "na paprsky": kdo v poslední hodině má alespoň 5 korespondentů přes 1000 km rozptýlené na ventilátoru nejméně 150 °. Ve 2 m je trope směrový; přijímač, který "volný" společně Izrael, Portugalsko, Anglie a Itálie od 2000-3700 km, často s pozitivní signály, má téměř jistě špatně nastavenou frekvenci. V archivu 17-22 / 11 / 2026 I5MZY 72% ubytování ve 2 m nad 1000 km pocházelo ze stanic, takže 22 / 11 v 10: 53 UTC byly OH6HLH, OZ1ITS, F4LUK, OM8ABC a SP2JLR, a s filtrem nejdelší koridor klesá z 2175 km (regole 1.3.3) na 615 km.

Zdroje: cluster spot (not AS / ACS), PSKReporter via MQTT, its QSO and WSJT-X / JTDX / MSHV decodings, and APRS jumps in 2 m and LoRa 433 / 868 MHz.

2 m a LoRa. Program APRS-IS read- only (rotate. aprs2.net, filtr na Evropě) a extrahuje rádiové skoky mezi známými polohovými stanicemi (sorgente → digipeater → Igate), jako je VHF mapa DXView a APRS PropView (RF-YVY, Apache 2.0). Tři pásma mají hodnotu: 2 m, LoRa 433 MHz (koridory pásma 432) a LoRa 868 MHz (corridoi, které se počítají pro 1296: vedení, které přináší 868 MHz také nejvyšší frekvence). Kapela pochází z LoRa tocall (aprs- deviceid list) a z frekvencí nebo slov v komentáři; skok platí pouze mezi dvěma stanicemi stejné kapely.

Jemný bod je aktivní opakovače: signál přijímaný na 500 km může být doručen s dvěma nebo třemi přenosy digipeater. Skok se tedy počítá pouze v případě, že je mezi dvěma skutečnými a po sobě jdoucími vysílači:

- cesta musí být vysledována: každý digipeater, který byl předán, dal své jméno, a skok se měří mezi jedním a druhým; alias použitý bez nominativní (WIDE1 *, WIDE2 *, regionální alias) přerušuje řetězec a tento úsek se nepočítá;
- skryté přenosy: program připomíná cestu, kterou každý zdroj obvykle požaduje (např. WIDE2-2). Pokud je balíček dodáván se skokem do menší (WIDE2-1) a žádný nominovaný to vysvětluje, digipeater ji znovu přenášel bez sledování a balení je vyřazen; zdroje nikdy neviděl předtím se nepočítají;
- digipeater uprostřed silnice: pokud mezi dvěma stanicemi, více či méně na silnici, je digipeater stejného aktivního pásma v posledních třech hodinách, skok je vyřazen, protože by mohl být znovu přenášen (to je zejména pro digipeater LoRa, který předává bez změny cesty);
- non-radio balíčky (qAC, qAX, TCPIP), ty provozované na internetu na rádiu (třetí strany), HF a různé frekvence, stanice ve výšce nad 1500 m (palloni, letadlo) a skoky nad 1500 km.

Účinek na mapu (od 1.3.4). Vytahuje pouze oblast, kde je zaručeno minimum: pásmo ± 60 km kolem střední části každé trasy (od 15% do 85% její délky), nikoli na stanicích na koncích, kde potrubí nemusí být. Pásy všech koridorů jsou taženy dohromady, v neutrální barvě (text) a poloprůhledné: překrývání nesedí, a barva neplete s fialovou stupnice (21 dB a dále). Štítky (rysy, průměrná vzdálenost, minimální zisk) se navzájem skenují, s myší na štítku se objevují cesty chodby.

V oblasti a pouze v blízkosti aktuálního času (± 90 minut), předpověď nespadá pod minimum. Důvodem je, že pokud stanice opravdu projdou, je tam propagace, ať už říká model počasí cokoliv.

Protože krátké trasy jsou za málo (od 1.3.4). V 2 m, mezi 300 a 600 km, dvě dobré stanice (asi sto wattů, antény, FT8 nebo CW) připojit téměř každý den i s normální atmosférou, pro troposcatter: signál rozptýlený malými nesrovnalostmi vzduchu ve společném objemu obou svazků. Tři nebo čtyři místa na 500 km říkají, že kapela funguje jako obvykle, ne že by tam byl otvor: GEKO Magazine n. 69 ( IU3QEZ) odhady pro troposcatter s 2 × 10 proudící prvky cca 440 km v SSB QRP, 510 km v SSB s 50 W, 600 km v CW QRP a 640 km v SSB s 500 W (zdroje, jedenáct kolo). Pouze přes 600- 700 km troposcatter již nestačí a řada paralelních spojů skutečně naznačuje vedení nebo vrstvu. Až 1.3.3 koridor 450- 600 km zvýšil předpověď na 9-12 dB a mapa ukázala zlepšení, které tam nebylo.

Počáteční hodnota tedy odpovídá průměrné vzdálenosti tras:

- až 400 km: 3 dB;
- od 400 do 700 km: sůl lineárně od 3 do 10 dB (500 km → 5,3 dB; 600 km → 7,7 dB);
- od 700 do 900 km: od 10 do 16 dB; přes 900 km zbývá do 16 dB.

Pod 7 dB, tedy pod počátkem stupnice, zůstává minimální, že: koridor je nakreslen s jeho štítkem, je vidět, že páska funguje, ale barvy mapy se nemění (s displejem také 3-7 dB box šedé oddělení se objeví). Hodnota nad 7 dB se zváží, polovina a polovina, s počtem nezávislých tras (3 tahy → 0,25; 6 nebo více → 1) a s mediánem S / N vztahů (− 20 dB → 0,5; 0 dB nebo více → 1; není známo, jako v místech klastrů, → 0,75), počínaje 7 dB.

Minimální vzdálenost zůstává 300 km: zvýšení na 500 km by také odstranilo skutečné krátké otvory (například vedení na Tyrhenian na 400 km, který je uznán předpovědí počasí a velmi silné signály více než jen ze vzdálenosti). V archívu I5MZY, 22 / 11 / 2026 v 10: 53 UTC, s tímto pravidlem a paprskovým filtrem byly delší koridory 615 km (7,7 dB) a 540 km (6,3 dB); s pravidly 1.3.3 dosáhla 2175 km a 16 dB.

Do 1.3.3 platilo minimum na všech obdélnících koridoru a záviselo pouze na vzdálenosti (od 10 dB do 300 km do 16 dB do 900 km): s mnoha dlouhými koridory dohromady (například 22 / 11 / 2026, dvanáct koridorů až do 2620 km) zvedlo téměř celou Evropu na 16 dB.

Výtěžnost křivky již kreslit "gocce": menší ostrovy 220 km ve všech dvou směrech zůstávají barevné, ale bez uzavřené křivky, pokud koridor potvrzuje. Vypíná se s "Předpovědí zprostředkovanou skvrnami".

## 4 ter. Živé senzory: FM-DX webserver a AIS přijímač (od 1.4)

Další dva zdroje skutečných pozorování, které vstupují do koridorů pásma 2 m a do rozsudku o spolehlivosti (§ 10 šedesátých let). Zapnou a vypnou v záložce Detaily.

Webserver FM-DX. Mnoho vzdálených přijímačů nadšenců ve FM (88-108 MHz) udržuje na internetu připojený přijímač s FM-DX Webserver zdarma program (GPL-3.0); veřejný seznam je servers.fmdx.org [28]. Každý server říká, na stránce / api, laděná frekvence, signál v dBf a, pokud to dekódoval RDS, vysílač a rozpoznán z jeho databáze. Program:

- stáhnout seznam každých 30 minut a mít 60 nejbližších online serverů v rozmezí 1500 km od QTH;
- vyslýchá je postupně po třech minutách s maximální dobou 8 sekund (žádný server neobdrží více než jednu žádost každé 3 minuty);
- udržuje příjem, je-li vysílač 150 km nebo více a signál je nejméně 10 dBf; poloha vysílače je odvozena od polohy serveru, azimutu a vzdálenosti.

FM pásmo je nižší než 2 m, a kanály, které jej nesou, ne vždy nesou 144 MHz; ale FM recepce na 300-600 km mimo horizont je téměř vždy tropo (nebo, v létě, E sporadic, že na 100 MHz přichází přes 900 km: pro to více než 1500 km pravidlo koridorů žádá dva různé zdroje, § 4 bis). Na mapě jsou recepce fialové linky "FM n km"; v stavové liště se počítá, se seznamem v komiksu.

AIS z vašeho přijímače. Lodě vysílají svou pozici na 161,975 a 162,025 MHz (ITU-R M.1371 [31]), téměř stejnou frekvenci jako 2 m. AIS přijímač (AIS- catcher, rtl- ais, dedikovaný přijímač), který předává fráze NMEA! AIVDM v UDP na portu 10110 transformuje každou loď do čidla vedení: program dekóduje zprávy o poloze (typy 1, 2, 3, 4, 18, 19 a 21, dokonce i na několika fragmentech) a porovnává vzdálenost s normálním rádiovým horizontem

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

s výškou antény lodi odhadnutou z typu (20 m pro nákladní lodě, 30 m pro cestující, 6 m pro rybolov a zábavu, 10 m pro ostatní) a anténou přijímače (základní 10 m). Loď více než 1,5 krát horizont a více než 50 km je příjem potrubím: objeví se na mapě jako modrá čára z QTH s řevem "AIS n km". Je to stejná myšlenka jako studie CSIRO [10], která k ověření predikce plynovodů GFS použila recepcí AIS 162 MHz. Je vypnut základní: slouží správnému přijímači.

AIS z norských pobřežních stanic. Ti, kteří nemají přijímače, mohou používat otevřený tok norské pobřežní správy (Kystverket [32], NLOD licence, bez registrace): surové fráze více než 50 základních stanic podél pobřeží, pouze příjem ze země (satelit je v uzavřené části sítě). Program vyřazuje zprávy převysílané opakovači (opakovatelný ukazatel se liší od nuly) a učí se umístění základních stanic od zpráv typu 4. Pokud fráze nese totožnost přijímací stanice, vzdálenost se měří od této; jinak od základní stanice nejblíže k lodi, což je bezpečný dolní limit: kdo obdržel loď byla alespoň tato vzdálenost. S anténou základen odhadnuta na 300 m (mnoho z nich je na výškách), loď nad 150 km a více než 1,5 krát horizont je příjem prostřednictvím vedení; base- ship páry vstupují do chodeb jako ostatní zdroje. Pokryjte Severní moře a Norské moře; pro Středomoří není žádný open source se známým přijímačem. Je vypnutý, protože je průtokem přibližně 3 kB / s.

## 5. Volitelné čáry a srovnání s tlakem a inverzí

Křivky zisku: čáry na 7, 10, 13, 16, 18,5 a 21 dB, hrany stupnice, tažené na poli hladké s metodou pochodových čtverců, s štítkem v dB.

Isobare: tlak na hladině moře každé 4 hPa od stejné GFS, až po hodinu předpovědi, s centry H a L.

Tepelná inverze: křivky pokryté tím, kolik vzduchu je při 925 nebo 850 hPa teplejší než při 2 m, při + 1, + 3, + 5 a + 8 ° C.

Pod kontrolami se linie shoduje s tlakem a s opakem na viditelné ploše: korelační koeficient Pearson, od -1 do + 1. Proudy se často rodí v anticyklonech (vzduch, který klesá ohřívá a vytváří inverzi), proto je pozitivní dohoda s tlakem normální, ale ve stejném anticyklonu se zisk mění hodně mezi mořem, pobřežím a horami. Samotný opak nestačí: ohýbat vlny pouze v případě, že nad vzduchem je také sušička [5]. Linie slouží k tomu, aby nyní, který ze dvou nejlepších vysvětluje barevné oblasti. Stejné srovnání je uvedeno v rejstříku.

## 6. Potenciální potrubí: dvojí výpočet

Úroveň GFS se pohybuje od 200 do 1000 m: tenká inverze se šíří a model nevidí potrubí. Pokud mezi dvěma úrovněmi překročí pokles N normální (40 N / km), vzduch je stabilní (teplotní gradient pod 3 K / km) a výše je suchý (specifický poměr vlhkosti pod 0,8), program zvažuje potenciální potrubí a počítá jej dvěma způsoby:

- Výpočet A: všechen koncentrovaný přebytek v 50 m.
- Výpočet B: stejný pokles distribuovaný na typické tloušťce potrubí této oblasti, převzatý z klimatických map ITU-R P.453 [4] (pozemní nebo vysoká).

Pro deficit a pro maximální zachycenou vlnovou délku platí nejnižší hodnota: je to obezřetný odhad.

Data ITU-R P.453 jsou © ITU a mohou být použita pro osobní i nekomerční účely citací zdroje, ale nelze je přerozdělit: z tohoto důvodu nejsou v balíčku programů. Pro zapnutí výpočtu B stačí stáhnout v záložce mapy P453 z ITU: program po zobrazení podmínek použití, stáhnout archiv potrubí z ITU stránky (zvýšený a povrch duct.zip) pro osobní použití uživatele, extrahovat soubory v Data / P453 a zapnout výpočet bez restartování. Alternativně si stáhnou z digitální produktové stránky Studijní skupiny ITU-R 3 (itu.int, ITU-R Studijní skupina 3, Digitální produkty, P.453, Povrchová data a zvýšená data kanálů) a vloží sedm S OCCUR souborů. TXT, S THICK. TXT, S STREN. TXT, E OKUR. TXT, E základna. TXT, E THICK. TXT a E STREN. TXT ve složce Data / P453 vedle programu, pak restartovat. Bez souborů program používá pouze výpočet A a zapisuje jej do karty a do registru. Poměr mezi deficitem A a typickou intenzitou P.453 je anomálií: kolikrát je dnešní ropovod silnější než obvykle.

## 7. Stanice a lokátory

Domácí může mít 4, 6, 8 nebo 10 znaků. S 8 nebo 10 znaky pozice je přesná a podíl půdy pochází z Copernicus GLO-30: výška antény je dost ze země. Se 4 nebo 6 znaky náměstí je příliš velký: je lepší napsat kvótu antény na moři; pokud program zůstává 0, odhad s půdou SRTM ve středu náměstí plus výška ze země a signalizuje to ve výsledcích. Pro odpovídající je výchozí výška 3 m od země; s nadmořskou výškou na moři 0 se používá půda SRTM plus výška.

## 8. Půda, difrakce a troposcatter

Profil trasy je vzorkován na Copernicus GLO-30 každých 30 m (více než 120 km). Ekvivalent poloměru Země je k = 157 / (157 + ΔN), s ΔN pokles N v prvním km od profilů GFS podél trasy [6, 7].

Reliéfy v blízkosti stanic (od 1.3.2, autor kritérium). P.452 platí horizont úhel lineárně, 0,573 dB na mrad: reliéf o několik desítek metrů na několik set metrů od antény stojí desítky dB, mnohem více, než je pozorováno. Z tohoto důvodu mohou reliéfy v okruhu 20 km od každé stanice sčítat až 6 dB: úhel horizontu je omezen na úhel nejvzdálenějších reliéfů plus 10,5 mrad. Platí pro vaši stanici a pro korespondenta. Řádek "Blízko reliéfů" říká, kolik DB vzlétlo.

Zdroj půdy (od 1.3.2). Kvóty pocházejí od společnosti Copernicus DEM GLO-30 [3]:1 druhý oblouk, moře je0 a pobřeží je jasné. Až do 1.3.1, program používal krabičky "Skadi" Terrain Tiles AWS. V blízkosti pobřeží, tyto čtverce mix SSRTM s nízkou rozlišení mořského dna dat a rozšířit podíl ostrova na moři: kolem Capri vytvořit ducha prsten 80-100 m mezi 0,5 až1 km od pobřeží. Dne 21. listopadu2026 IC8TEM oznámil neexistující horizont na severozápad; bodové srovnání s Copernicus to potvrdil (94 m na moři na severozápad od Marina Grande proti0). Tento falešný horizont + 2,6 ° stojí asi26 dB troposcatteru pobřežních stanic. Skadi tabule zůstávají jen jako rezerva, pokud Copernicus nereaguje. Rámy Copernicus váží 15-30 MB a výboj je pouze jednou; ty pouze moře neexistují a jsou0.

- Volný prostor: Lfs = 92,44 + 20 log f (GHz) + 20 log d (km) [8].
- Difraction: Bullington metoda na reálném profilu plus ITU-R P.452-16 § 4.2 [6] delta-Bullington sférická korekce, s ITU-R P.526 [9] sférická ztráta.
- První Fresnelova zóna: poloměr λ · d1 · d2 / d; volná, pokud půda opustí nejméně 0,6 poloměru. Okraj nože [9] je zobrazen pro každou překážku.
- Při návrhu profilu je přímý poloměr zelený v optickém a červeném pohledu, pokud prochází pod zemí nebo pod křivkou země; červené tečky jsou překážky, které napadají první oblast Fresnelu (tradiční tečkovaná čára). Na moři "červený bod" ve výšce 0 m není hora: je to moře stoupající pro zakřivení. Procházení s myší na poloměru nebo na místě se objeví komiks s vysvětlením a hodnotami.
- Když reliéf v blízkosti antény zavře směr (např. horizont desítek stupňů), difrakce a troposcatter způsobí ztráty stovek dB: nad 300 dB program zapíše "> 300 dB" a "směr uzavřen sousední překážkou", signál "< − 230 dB" a poměry S / N "− 60 dB". V takovém případě je vhodné se podívat na "Doporučené rostliny" a "Via monte".
- Troposcatter: ITU-R P.452-16 eq. 45 až 50% času [6], s úhlovou vzdáleností od horizontů a N0 od profilů.
- Bez tropa: součet pravomocí difrakce a troposcatteru, nikdy pod svobodným prostorem.

## 8 bis. Troposcatter: čtyři modely a nejistota

Vedle P.452 program počítá troposcatter se třemi dalšími modely, stejně jako program TropoLink [16], a ukazuje jejich rozdíl jako nejistotu:

- NBS TN101 § 9 [25] (od 1.3.5), medián: L = 30 log f − 20 log d + F (θd) − F0 + H0 + Lgp. F (θd) je útlumová funkce přílohy III v jejích analytických formách (Ns 301) s korekcí na Ns, H0 na funkci přírůstku kmitočtu § 9.2: při 144 MHz, s nízkými anténami v vlnových délkách, reflexe ze země částečně vymazává pole v dolní části společného objemu a ztráty soli 3-10 dB. Ns je ten z hodin GFS profily, efektivní horizonty a výšky pocházejí z profilu Copernicus, Lgp = 0,07 · e ^ (0,055 (Gt + Gr)) je otevírací ztráta spoje. Je to stejná forma, jakou ITM používá ve svém interiéru, ale s reaktivitou dneška místo klimatu. Zkouší ploché úseky při 144 MHz s anténami ve vzdálenosti 20 m: do 2-4 dB od ITM mezi 150 a 900 km a asi 2 dB ve zjednodušené formě 9.2b TN101, která nemá H0.

- ITU- R P.617-5 [17] L = F + 22 log f + 35 log θ + 17 log d + Lc, s f in MHz, θ in mrad, d in km, F = 0,18 · N0 · e ^ (− hs / 7,35) − 0,23 · ΔN a Lc = 0,07 · e ^ (0,055 (Gt + Gr)). Obvykle jsou N0 a ΔN převzaty z klimatických map ITU; zde používáme každou hodinu profily GFS ( N0 · e ^ (− hs / 7,35) je reaktivita k zemi, ΔN pokles v prvním km), takže také troposcatter následuje čas.
- RSGB VHF / UHF Handbook Formule, DL2FZN [18]: L = Lfs + 24,44 + 4,283 ln f + 0,06656 d. Sklon se vzdáleností je téměř roven sklonu PROPBER (0,067 dB / km).

Společný objem (od 1.3.1): je to bod, kde se paprsky obou stanic setkávají, každý nakloněný k jeho horizontálnímu úhlu, na Zemi s rovnocenným poloměrem ae = k · 6371 km. Z TX poloměr roste jako z = hTX + x · θt + x2 / (2 · ae); vyrovnávání je na vzdálenost x = (hRX − hTX + d · θr + d2 / (2 · ae)) / θ, s θ = d / ae + θt + θr. S plochými horizonty a anténami ve stejné nadmořské výšce základna má hodnotu d2 / (8 · ae): asi 1,3 km až 300 km, 3,7 km až 500 km, 9,4 km až 800 km. Čím větší je objem, tím více je vzduch suchý a regenerovaný a tím méně se šíří: z tohoto důvodu více než 800- 1000 km troposcatter vyčerpá. Výsledky jsou podíl a poloha základny, reaktivita, gradient a vlhkost GFS v této nadmořské výšce, a ekvivalentní vzdálenost Bray (QST, listopad 1961): každý stupeň horizontu ve více či méně je asi 111 km daleko. Disciplinární reference: prezentace "Za horizontem VHF" od IU3QEZ (GEKO Magazine n. 69).

Přímka Troposcatter, další modely ukazují dvě ztráty a nejistotu jako polovinu rozdílu mezi nejoptimističtějším modelem a nejpesimističtějším. Jsou to pouze srovnání: ztráta bez tropa zůstává ztráta P.452.

## 8 ter. odpolední troposkok nad reliéfy (od 1.3.4)

IK3XTV, z Thiene ( JN55, s Alpy na 10 km), pracuje v létě odpoledne jižní Německo na 400- 500 km, bez dohledu, se silnými signály, ale s rychlým a hlubokým evanescence; autor je přiřadil k "konvekční buňky seřazené jako pomalý vlak". Pozorování je potvrzeno; vysvětlení přijaté v programu je další, fyzicky pevnější.

Odpoledne se nad reliéfy vznáší slunce a mezní vrstva se zvyšuje na 2-3 km. Na jeho vrcholu vlhký vzduch níže splňuje suchý vzduch výše: tam turbulence indexu lomu (velikost, která řídí troposcatter) je maximální. Když tento vrchol dosáhne společného objemu trasy, který na 400- 500 km je asi 2-3 km, troposcatter je posílen. To vysvětluje odpolední čas, vysoký tlak (tichá obloha, silné topení) a rychlé vyhřívání, typické pro difuzi, a ne pro kanály. Konvekční buňky nepůsobí jako čočky: produkují turbulenci, a to je turbulence na vrcholu znovu emitované vrstvy, která šíří signál.

Důsledky pro předpovědi čtení:

- na zemi je první odpoledne nejhorší pro nížinu a vrstvu, ale ne pro troposkoka za horami; tyto dvě věci se čtou odděleně;
- program již má dvě údaje, které slouží, výšku mezní vrstvy poskytované modelem a podíl společného objemu trasy (zaregistrujte "společný objem" ve výsledcích): když jsou blízko, odpolední horská trasa může jít lépe než výpočet v normální atmosféře;
- od 1.3.4 se bere v úvahu výpočet bodového bodu: je-li společný objem na zemi, podél trasy jsou reliéfy nejméně 800 m, slunce je nad 15 ° a mezní vrstva přesahuje 800 m, a horní část vrstvy přetváření (model rychlost půdy + mezní výška vrstvy) je do 500 m od základu společného objemu, troposcatter zvyšuje 3 dB; mezi 500 a 1000 m lineární zisk klesá na nulu. "Odpoledne Troposcattera." Se sněhem podél trasy (alespoň 10 cm na zemi podle modelu, s proměnnou hloubky sněhu Open- Meteo nebo SNOD GFS od NOMADS) se nepoužívá výztuž: na sněhu zůstává půda studená a přetvarovaná vrstva neroste. Hodnota 3 dB je dočasná a musí být kalibrována s reálnými spoji; vypne se s korekcí počasí.

Zdroje: připomínky F. Egano IK3XTV (Radio Rivista e www.qsl.net / ik3xtv ", Propagazione sulle2 metri", "Celle convettive", "Troposcatter over the Alps"), zdroje §13.

## 9. Zakládací vrstva podél trasy

Je to srdce výpočtu signálu. Podél trasy, GFS profily jsou pořízeny každých asi 25 km. Pro každou vrstvu tlaku hledáte nejdelší úsek, ve kterém je stejná vrstva přítomna v následujících bodech; počítejte jako duté pouze tlusté vrstvy nejméně 40 m [10]. Měří:

- kontinuita: od jaké km do jaké km a zlomek trasy;
- horní a spodní část a sklon v m / km;
- půda uvnitř vrstvy: km, kde se hory zvedají nad základnou;
- pokrytá půda: na moři je vedení téměř vždy, rozhoduje o úseku půdy [10]. Pokud pozemek překročí 10% trasy, použije se minimální zlomek mezi souvislostí a pokrytím pozemku.

Zisk tropu je zisk vrstvy pro použitý zlomek. Pokud je více než polovina profilů subrefrakterní, zisk je negativní.

## 9 bis. Opravy počasí: stabilita, poddanost, stávka

Od 1.3.0 profil také dává tři meteorologické informace, které lze vidět v registru (regave "stabilita (Misme)"), v Meteo řádku podél trasy výsledků a, s Segni meteo box, na mapě.

- Stabilita Misme [5, kapitola 6]. Misme váže pole za horizontem na složený parametr: M = a · (ge − 40 + b · ΔW), a = 0,5 dB na N / km, odpovídající gradient ge a tepelnou stabilitu ΔW, práci na zvýšení vzduchu o 1 km. Program počítá ΔW = g · ∞ (θ − θ0) / θ0 dz mezi půdou a 1 km nad ní, s potenciální teplotou θ; standardní atmosféra je asi 56 J / kg. Výraz přidaný k zisku je 0,07 dB pro J / kg nad rámec normy, omezený mezi − 4 a + 6 dB, a počítá se pouze v případě, že žádný vodič zachytí pásmo (gradient je již v Bean a Dutton indexu). Kalibrace je dočasná: musí být ověřena poměry (odstavec 14).
- Dolní a horní vzduch [19]. Moler a Holden, na trasách 125-305 km k moři na1365 a9380 MHz, našli nejvyšší signál asi 2,5 dB v průměru se vzduchu stoupání, a v případě posílení asi20 dB po dobu3 hodin na začátku ponoru, následuje pokles o22 dB, když se vzduch vrátil ke konvergenci. GFS dává vertikální rychlost850 a700 hPa. Pokud na obou úrovních klesne vzduch o více než1 cm / s a v potenciálním indexu lomu K dojde ke zpětnému nebo prudkému poklesu (N se hlásilo agregativně na1000 hPa, což zvýrazňuje suchý a teplý vzduch klesl z horní části [5]), přidá se 1,5 dB; pokud se vzduch zvýší o více než5 cm / s, pokud vzlétne2.
- Scirocco [20]. Horký a suchý vzduch ze Sahary nad čerstvějším mořským vzduchem dává velmi silné inverze od východního Středomoří po Gibraltar. Značka S se objevuje tam, kde při 850 hPa vítr pochází ze 100- 200 ° s nejméně 7 m / s a teplota je nejméně 16 ° C, na Středozemním moři. Je to pouze indikace: zisk rozhoduje o vrstvách profilu.

Bez vedení, které zachytí pásmo celkový zisk nepřesahuje 16 dB, konec žlutého: korekce ukazují silnější vrstvy, ale neprojdou je kanály (červená a fialová zůstávají na potrubí).

- Perzistence (od 1.3.1). Největší otvory přicházejí po dobrých vysokotlakých dnech (VKV / UHF DX Book; Biancomano a Leyshon 1998, pravidlo 12 hodin; zprávy 29 / 12 / 2021-2 / 1 / 2022 rostou od prvního do čtvrtého dne). Pro každou buňku program počítá hodiny předchozích 24 s přírůstkem nejméně 13 dB a přidává se do poměru 2 dB, pouze pokud je zisk již nejméně 10 dB. Výpočet signálu používá průměr podél trasy.

Jak číst značky na mapě (Změnit povětrnostní znaky; od 1.3.2 symbol je velký double a prochází s myší přes značku se objeví komiks s vysvětlením a hodnotami buňky):

| Podpis | Barva | Co to znamená? | Vliv na tropu |
|---|---|---|---|
|  ↓  | zelený | podsidence: vzduchové kapky (anticyclon), ohřívá pro kompresi a sucho, posiluje zadní a udržuje pevné | příznivý, + 1,5 dB |
|  ↑  | červená | do kopce vzduch (přední, nízký tlak, konvekce): míchá nízké vrstvy a přestávky a kanály | nepříznivé, − 2 dB |
|  S  | oranžová | Sirup: horký a suchý vzduch ze Sahary nad čerstvým mořským vzduchem | příznivé vodítko, žádná korekce: rozhodnout vrstvy |

Oblast plná zeleného ↓ pod anticyclone je klasické znamení tvrdého otevření; červené ↑ šipky podél trasy říkají, že vrstvy se lámou, i když barva buňky je stále dobrá.

Počasí Opravy vypne tyto opravy vidět model 1.2.

Validace (odstavec 14): na spojích 593 na 144 MHz mezi 29. prosincem 2021 a 2. lednem 2022 ve srovnání se stejnými trasami a o dva týdny později je index oddělování (0,5 = žádný, 1 = perfektní) 0,79 bez oprav a 0,91 s opravami (před střechou při 16 dB). Stejné srovnání ukazuje hlavní limit: vedení na moři v nízké nadmořské výšce, které v těchto dnech přinesl signály mezi Kampánie a Ligurie, není vidět na úrovni GFS.

## 9 ter. Novinky 1.3.2: dva odhady, strop, vysoký tlak, moře, stanice, hřebeny

Rozumný a agresivní odhad. Přínos z gradientu roste z 0 dB na limit normálu až na 10 dB na práh lomu. Ve vrstvě 1000- 850 je obezřetným prahem Bean a Dutton (100 N / km); agresivním prahem je klasická prahová hodnota pro lom 79 N / km (k ³ 2; P.453 používá − 100 N / km v prvních 100 m), která s k50 = 157 / (157 − ΔN) je Dva (k = 2,5 odpovídá asi 94 N / km). Výpočet bodu bodu ukazuje, že obě ztráty se rovnají, s vodičem, který zachycuje pásmo shoduje. Mapa používá opatrnost.

Podkroví 2500 m. Silnice a kanály jsou prohledávány pouze do 2500 m nad zemí: čím vyšší antény amatérských rádií je nevyužívají. S 1500 m došlo ke ztrátě validace bodu oddělení a 4% spojů nad 16 dB, protože v zimě se inverze z podsidence často pohybuje mezi 1500 a 2500 m.

Vysoký tlak se zvýšil. + 1 dB, kde alespoň 7 z 9 buněk v okolí snížilo tlak na moře o 1020 hPa nebo více a vítr je slabý v nízkých vrstvách (10 m pod 5 m / s, 850 hPa pod 8 m / s), s výjimkou vzestupných pohybů.

Mořská váha. V point-point výpočtu se zisk vrstev násobí 0,8 + 0,4 · μ1, kde μ1 je faktorem ITU-R P.452 (eq. 51) na kontinuálním úseku delší půdy: 1 na otevřeném moři, malé s dlouhými úseky půdy.

Stanice a vedení. Pokud vedení, které zachycuje pásmo, pokrývá pouze část vedení, je podíl každé antény srovnáván se základnou a horní částí vedení na začátku a na konci krytého úseku; zisk se násobí o 0,5 + 0,5 · ↑ (− ΔhTX /300) · e ^ (− ΔhRX /300), s Δh vzdálenost v metrech mimo vedení. S potrubím na téměř celé trase je spojení §10.

Layer a Ridges. Překročí-li horní část okrajové vrstvy GFS (pozemní rychlost modelu s nejvyššími hraničními vrstvami) hřebeny trasy (maximální prostory nad 300 m, je-li nejvyšší nad 500 m), přechází vrstva přes hory bez přerušení: + 1,5 dB pro zlomek krytých hřebenů. Je to pozorování IT9GSF na otvory ze Sicílie do Německa s příznivým Tyrhenian.

Úrovně blízko k zemi na moři. Se zdrojem NOMADS program také stahuje teplotu povrchu (na moři je SST), teplotu a vlhkost na 80 m a ve vrstvě 30-0 hPa nad zemí. Na mořích bodů (modelová rychlost pod 5 m) jsou tyto úrovně přidány do profilu, pod prvním tlakem, vidět potrubí na 100- 200 m, že tlakové úrovně neřeší. Na zemi se nepoužívají vrstvy noci a dne. Open- Meteo dává jen teplotu povrchu.

Odpařovací potrubí. Od SST, od teploty a vlhkosti do 2 m je odhadnuta δ výška odpařovacího potrubí s neutrálním logaritmickým profilem (jako v modelu Paulus a Jeske, bez korekce stability): vzduch do vlasů vody je nasycen do SST (98% pro sůl), proto

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

omezené mezi 0 a 40 m. K zachycení 144 MHz by to trvalo asi 180 m (Kerr), pak na 144 MHz odpařovací potrubí posiluje málo; od 432 MHz nahoru, s nízkými anténami na moři, hodně (odstavec 11 bis). Zadejte parabolickou rovnici a v řádku Opravy 1.3.2.

Čas dne (návštěva). Program počítá výšku slunce na každém bodě. Ze dne na den na zemi, se sluncem nad 15 ° a mezní vrstvou nad 800 m nebo větrem nad 5 m / s, varuje, že pozemní kanály jsou přetvarovány; v noci, se sluncem pod − 3 °, vítr pod 3 m / s a mezní vrstva pod 300 m, varuje, že s klidovou oblohou je možné provádět ozařování, které padá po východu slunce. Ne na moři. Pro tuto chvíli jsou vidět, ne čísla: Prosinec validace nemá dostatek letních dnů kalibrovat. To jsou dva body, které autor považuje za důležité, z každodenní pozorování.

Normální profil CRPL (alternativa). Místo 40 N / km stanovil normální pokles následuje exponenciální referenční atmosféra CRPL: N (h) = Ns · e ^ (− c · h), s − ΔN v prvním km = 7.32 · e ^ (0,005577 · Ns) (Bean a Thayer 1959). S vlhkým vzduchem (Ns high) je normál strmější a slouží silnějšímu gradientu, aby získal; ve výšce je sladší. Ukázalo se, že špatné, dokud potvrzení říká, že to pomáhá.

## 9 kvater. kontrastní vzduch-moře a nízké moře: Jadran (od 1.3.3)

Rádiové vlny necítí mořské dno: cítí kontrast mezi vzduchem a hladinou vody. Hloubka se počítá, protože rozhoduje, jak rychle teplota moře následuje po teplotě vzduchu.

Jadran je nízké moře. Průměrná hloubka je asi 250 m, ale severní povodí málokdy přesáhne 100 m a záliv Trieste zůstává pod 25 m; pouze na jih klesá přes 1200 m. Vrstva vody tak tenká, že se za pár dní zahřeje a ochladí, Tyrhéňan za týdny. Existují tři typické situace:

1. Jaro a časné léto, příznivé. Moře je stále studené, dokonce i pro sladkou vodu řek Alpine a Po; to přichází horký a suchý vzduch z pláně nebo Balkánu. Horký vzduch nad studenou vodou vytváří zvrat na moři (poradenské potrubí): je to klasický stav otvorů mezi Itálií, Slovinskem a Chorvatskem.
2. Podzim a zima s Bora, nepříznivé. Studený vzduch nad teplejším mořem: nízká vrstva se stává nestabilní, mísí a potrubí se rozbije.
3. Po Bora, šance. Jen proto, že je moře nízko, Bora ochladí za pár dní. Pokud pak zadáte anticyclone s horkým vzduchem, vzduch-moře kontrast je silný a potrubí je robustnější než obvykle.

Jadran je také uzavřený kanál mezi Apeniny a dynastie, méně než 200 km široký: mořská vrstva zůstává omezena, a trasy podél osy (Apulia- Venice- Trieste, asi 700 km) zůstávají na moři, nejlepší podmínkou pro dlouhé potrubí.

Co program počítá. Na mořích, s povětrnostními úpravami a krabičkou "Contrasto aria- mare":

| Stav | Oprava |
| --- | --- |
| potenciální teplota 925 hPa (nebo 950) nad SST 4 K |  |
| nad SST 7 K | + 2 dB |
| s vlhkostí vzduchu na 925 hPa (nad 80%) | − 0,5 dB u těchto bonusů |
| chlazené moře 1,5 ° C nebo více během 72 hodin před, s příznivým kontrastem |  |
| teplejší vzduchové moře při 2 m 2 ° C (míchání) | − 1, 5 dB |
| teplejší moře 4 ° C | − 3 dB |

Celková korekce zůstává mezi − 3 a + 3 dB a bez vedení zůstává zisk pod žlutou střechou. Prahové hodnoty jsou dočasné: ve standardní atmosféře potenciální teplota 925 hPa převyšuje teplotu moře asi 2-3 K, pak 4 K již indikuje opak.

Vzpomínka na SST. Modelky udržují teplotu moře během předpovědi téměř stálou. Nedávný pokles je odvozen z analýzy tří dnů před (Open- Meteo, pouze povrchová teplota, pouze mořské buňky): maximálně 72 hodin před minus aktuální hodnotu. Pokud služba nereaguje, bonus za paměť se nepoužije.

Meze. SST modelů pod pobřežím a v horním Jadranu je hrubá; například studené pero Po je špatně řešeno. Batimetrie nezadává výpočet: zdroje vždy dávají SST, který již shrnuje účinek mořského dna. Kontrast vzducholodi se částečně překrývá na konci stability Misme (§ 9 bis); z tohoto důvodu jsou bonusy malé. Prahové hodnoty půjdou s chodbami místa a QSO přes Jadran.

## Devět quinquies. Hloubka počasí: studený vzduch na zemi, teplé moře a hák na vrstvy v nadmořské výšce (od 1.6.0)

GFS má buňky asi 25 km a málo úrovní v blízkosti země: nevidí studený vzduch, který je tvořen v klidné a klidné noci kolem stanice, ani skutečný rozdíl mezi vzduchem a mořem podél pobřeží. S políčkem "Inside Method (ICON / AROME, METAR)" vyžaduje výpočet trasy něco dalšího.

Date. Na dvou extrémech a v 2-4 mezibody (podle délky) program žádá Open- Meteo jemné pleteniny vzory, od největšího konce do nejširšího: AROME HD di Météo-France (1.3 km, Francie a Korsika), ICON-2I di ItaliaMeteo- ARPAE (2.2 km, Itálie), ICON- EU del DWD (7 km, Evropa). To trvá teplotu na 2, 80, 120 a 180 m, rosa, vítr na 10 m, povrchová teplota (na moři je SST) a tlak. Nejbližší letiště je METAR (aviationweather.gov, NOAA), je-li v rozmezí 40 km a s méně než 200 m nadmořské výšky: teplota a rosa pozorovány, na podílu stanice (− 6,5 K / km a − 2 K / km), nahradit model na 2 m. Údaje jsou uchovávány po dobu 30 minut, v historických případech se neptají.

Studený vzduch v extrémech. Se specifickou vlhkostí 2 m drží konstantní (obezřetná hypotéza), program počítá refrakční gradient mezi 2 m a nejvyšší dostupné úrovni (180, 120 nebo 80 m) a, pokud M klesne, deficit a maximální zachycená vlnová délka (Kerr).

| Stav na extrém (anténa uvnitř vrstvy) | Oprava |
| --- | --- |
| inverze (teplý vzduch nejméně 1 K) se zemním kanálem, které zachycuje pásmo | + 3 |
| inverze se superrefrakcí (dN / dh ≤ − 79 N / km) |  |
| anténa přes zpátečku, nebo bez zpátečky |  0  |

Celkem obou extrémů je maximálně + 4 dB. Při 144 MHz převrat 100- 200 m málokdy zachytí pásmo (to by sloužilo silnému deficitu): to obvykle posiluje pouze lomu. Prozatímní hodnoty, které se kalibrují spoty.

Nejlepší moře ve vzduchu. V zimě, na pobřeží, jako je tyrhénské pobřeží, je moře (16-17 ° C) často teplejší než vzduch (10-12 ° C). Studený vzduch nad teplou vodou se ohřívá ze dna, stává se nestabilní a mísí: na mořském traktu se kanalizace vytratí na zem a odpařování. Zůstává vrstva v nadmořské výšce (např. změna sklonu při 950-925 hPa). Z tohoto důvodu, od 1.6.0, je trest za vzducholoď § 9 kvater (− 1.5 a − 3 dB) platný pouze pro vrstvy blízké zemi; pro vrstvu se základnou více než 150 m od země není odstraněno nic, jak na mapě, tak při výpočtu trasy. Při výpočtu ošetření odpadní vzduch − moře pochází z jemných modelů, a výsledek říká, že jasně: "teplejší moře vzduchu 6 ° C: na mořském traktoru je vzduch míchán, nic nesnese na zem ani odpařování; počítá pouze vrstvu ve výšce."

Připojuji se k vrstvě ve výšce (kritický úhel). Zvýšená vrstva přináší pouze signál, který může vstoupit. Vodorovný poloměr strany z antény je vyšší s úhlem cca Dva metry, s úhlem asi Dva metry, s úhlem asi 8500 km; potrubí ji drží, pokud úhel nepřekračuje kritický úhel ∞ (2 · deficit · 10 − 6). Maximální oddělení mezi anténou a vrstvou:

Δmax = ae · deficit · 10 − 6 ∞ 8,5 m pro každou jednotku deficitu M

S deficitem 20 M vstupuje signál, pokud je anténa v rozmezí přibližně 170 m od spodní části vrstvy. Výpočet používá Δmax ve dvou bodech: v potrubí na celém úseku (§ 10) se spojení počítá pouze po Δmax (3 dB + 1 dB na každých 10 m); v dílčím potrubí je faktor na stanicích 0,3 + 0,7 · (fT · fR), s f = e ^ (− (distacco − Δmax) / 200 m). Pokud žádná z těchto dvou antén nedorazí k vrstvě, výsledek ji signalizuje: slabé spojení, nepravděpodobné otevření, pokud vrstva nespadne směrem k pobřeží nebo s anténou ve výšce (viz "horská cesta", § 10 bis).

"Lokální metoda" výsledku ukazuje použité modely, METAR, zvrat k oběma extrémům, výmět air- sea a spojení. Rámeček lze vypnout, aby se vrátil k výpočtu 1,5.

## 9 pohlaví. Pravděpodobnost radiových záplav (od 1.7.0)

GFS má jen málo úrovní v blízkosti země (2 m, pak 1000, 975, 950, 925 hPa): 30-100 m potrubí často spadá mezi dvě úrovně a profil to neřeší. Ve srovnání s rokem radiové vlny s archivem GFS je zřejmé, že gradient reaktivity GFS mezi zemí a 100 m sám rozpoznává potrubí jen lépe než případ (AUC 0,58). Mnohem lepší, že dělat jiné velikosti, které GFS dává dobré.

13 297 radiových vln (00 a 12 UTC) z 22 stanic Středozemního moře (archiv IGRA v2 NOAA, prosinec 2021 - listopad 2022): Practice of Sea, Trapani, Decimannu, Grottaglie, Udine, San Pietro Capofiume, Cuneo, Ajaccio, Nîmes, Madrid, Murcia, Palma de Mallorca, Zadar, Athens, Thessaloniki, Heraklion, Cyprus, Isparta, Algiers, Tunis, Marsa Matruh. Pro každý průzkum se hledá vedení v prvních 500 m (dN / dh ≤ − 157 N / km mezi dvěma úrovněmi): v zemi je 34% případů (základna pod 50 m) ve 23%, zvýšené v 11%. GFS stejného bodu a stejné doby pochází z Open- Meteo, se stejnými proměnnými, které program stahuje.

Proměnná. Model vypadá: sklony N v 0-100, 100-300 a 300-500 m (citace vypočtená ze země jako ve zbytku programu); teplota a vlhkost ve 2 m; vítr ve vzdálenosti 10 m; rozdíl mezi vzduchem ve vzdálenosti 2 m a povrchem (na moři SST); inverze a skok vlhkosti mezi 2 m a první úrovní nad zemí mezi 975, 950 a 925 hPa a nadmořská výška této úrovně; Nejužitečnější je skok vlhkosti, teplota 2 m, teplejší nebo chladnější vzduch na povrchu a naopak.

Model. Sada 200 mělkých rozhodovacích stromů (zvyšování gradientu) pro každý ze tří případů: prováděl jakékoli, na zemi, zvýšené. Stromy jsou zapsány v programu jako tabulky (žádná externí knihovna, funguje také na Windows 7). Zkontrolujte, zda polovina měsíců, které zbývají mimo výcvik:

| Metoda | AUC | CSI Best |
| --- | --- | --- |
| pouze gradient GFS 0-100 m (jako dříve) |  0,58  |  0,34  |
| model radiové vlny, prováděný |  0,78  |  0,45  |
| model, pouze pozemní kanály |  0,73  |  —  |
| model, pouze zvýšené kanály |  0,83  |  —  |

Vynechání celé stanice v době (případ místa bez radiosond) AUC zůstává mezi 0,68 a 0,89 téměř všude: ostrovy a pobřeží 0,68-0,75 (Ajaccio, Kypr, Heraklion, Palma), Itálie a Jadran 0,79-0,85. Nefunguje v interiéru Anatolie (Smirne, Isparta, 0.5): mimo pobřežní středomořské klima by se hodnota měla brát s opatrností. Model vyškolený na ERA5 místo radiové vlny byl horší (AUC 0,67) a není používán.

Používejte při výpočtu. Pravděpodobnost se počítá v každém bodě mřížky a podél trasy. Přímka "Konduit pravděpodobnost" výsledku ukazuje průměr na trase, na zemi a výše, a klimatologické frekvence (34%).

S "Pravděpodobnost vedení v zisku (zkuste)" v detailech pravděpodobnost vstupuje do zisku, pouze pokud profil GFS nemá již plný nebo měkký kanál, který zachytí pásmo:

| Pravděpodobnost | Oprava |
| --- | --- |
| nad 34% | od 0 do + 4 dB (100% → + 4 dB) |
| méně než 34% | od 0 do − 2 dB (0% → − 2 dB) |

Bez potrubí řešen zisk zůstává však pod střechou žluté (16 dB).

Protože krabice je vypnutá. Na dekódování FT8 z dubna 2022 (§ 14) ani samotná pravděpodobnost, ani oprava neoddělují otevírací dny od srovnávacích dnů. Průměrná pravděpodobnost na přijatých trasách byla nižší v den otevření než o dva týdny později: AUC 0,38 pro každý kanál, 0, 36 pro výše uvedené. Kromě zisku se oddělení snižuje z 0,53 na 0,50-0,52 ve všech zkoušených variantách (+ 4 / − 2 dB, + 6 / − 3 dB, pouze extra, pouze zvýšené). Model rozpoznává kanály měřené radiozony, téměř vždy nízko a často nad zemí, nikoli otvory na 144 MHz na stovkách kilometrů moře. Zkouška případu na konci prosince 2021 je třeba provést. Do té doby jsou data pouze informace.

Studie a skript, který generuje stromy jsou v nástrojích / sítích (study. py).

## 10. Vedení na celé trase

Pokud vrstva zachytí pásmo na nejméně 80% použitého zlomku a stanice nejsou v dohledu, vypočítá se také ztráta v potrubí: volný prostor, plus spojení antén (3 dB, pokud jsou uvnitř vedení, více pokud jsou nad nebo pod), plus zbytková útlum γd = 5 · 10 − 5 · ae · f ^ (1 / 3) dB / mrad ITU- R P452. Pokud je nižší než ztráta bez tropu, stává se očekávanou ztrátou. [6]

Pásmo zůstává v potrubí pouze v případě, že jeho vlnová délka nepřevyšuje λmax = 2 ▼ 2 · (2 / 3) · ↑ (ΔM · 10 − 6) · d (Kerr, eq. 17 [11]). K tomu může stejná vrstva lapit 23 cm a 70 cm, ale ne 2 m. Nicméně, limit není net: Kerr varuje, že i vlny několikrát déle trpí hodně vedení, a Hepburn a VHF / UHF DX Book mluví o "špičaté" hrany a "odpuštění" kanály. Od 1.3.1 program používá měkké vedení: je-li λmax mezi λmax a 3 · λmax, zisk postupně přechází z 15 dB (λ = 3 · λmax) na plné vedení zisk (λ = λmax), s faktorem s = (λmax / λ − 1 / 3) / (2 / 3). V tom případě jsou barvy potrubí povoleny. Logaritmus a Meteo podél trasy ukazují body s měkkým kanálem.

## 10 bis. Via Monte

Když je korespondent za obzorem uzavřen, program hledá nejlepší směr, jak zaměřit antény: osvětlený svah šíří signál jako radarový cíl. To dělá kruh horizontu každé 5. (s výjimkou ± 15 ° kolem korespondenta) a v každém směru se osvětlený horizont bod, přes 100 m a mezi 1 až 60 km. Rychlý odhad (volný prostor, bitaktická konverze a 10 dB pro každou úroveň horizontu z difuzoru na korespondenta) vybere 4 nejslibnější, alespoň 15 ° od sebe; pro každého:

- treat 1, stanice → reliéf, ve volném prostoru;
- zachází s 2, reliéf → korespondent, vypočtený jako kdyby reliéf přenášený z 10 m nad vrcholem, se stejnou předpovědí (bez parabolické rovnice);
- konverzi pomocí bistatické radarové rovnice, s ∞ = σ0 · A, σ0 = − 15 dB (horská konverzace v VKV / UHF) a A oblast osvětlená paprskem R1 (až 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

"Doporučený bod" linka označuje azimut nejlepší trasy, pokud to stojí méně než přímé. Při 144 MHz, s úlevou na 20 km a 15 ° yagi, stojí horská silnice asi o 45 dB více než jen 2 trasy: to se stává pouze tehdy, když přímé je uzavřena sousedními překážkami. Odhad je hrubý (± 10 dB), zejména pro σ0.


Bez ztráty na hoře (možnost, od 1.3.2). S "Via monte bez ztráty až k hoře" box pád mezi stanicí a difrakční bod je považován za null: je to jako uvedení stanice na vrchol (anténa 10 m nad bodem, stejný výkon, anténa a kabel). Obálka pak vybere bod s nejvíce volným horizontem směrem k korespondentovi (v paritě, nejvyšší) a výsledek ukazuje cestu z bodu do korespondenta, se signálem a S / N, vedle celku s difuzí. Je to optimistický limit: říká, pokud se směr otevře, když hora zvedne signál dobře, nebo kam jít v notebooku. Každý bod je uveden s ten- znak.

## 10 ter. Vstup do vzdáleného vedení

Pokud vedení, které chytá kapelu, začíná daleko za horizontem stanice, signál musí dorazit. Program přináší signál do výchozího bodu, uprostřed vedení, pro difrakci: podél profilu Copernicus GLO-30 hledá okraj s nejvyšším Fresnelovým parametrem (ITU-R P.526), s otokem ekvivalentní půdy,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

větší útlum způsobený zakřivením horní části (zaoblená překážka, P.526-16 § 4.2) s poloměrem R odhadovaným z půdy Copernicus GLO-30 na ± 1 km od okraje,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(pro m · n > 4 je formulář 34b doporučení). Barsis (NBS, 1963) měřeno na třech dlouhých trasách za horou (Colorado, Aljaška, Evropa) průměrné ztráty 10- 20 dB vyšší než ideální okraj Fresnel- Kirchhoff: zaokrouhlení vysvětluje hodně (Barsis a Kirby, 1961: Pikes Peak s poloměrem asi 11.5 km). Výsledek se srovnává s difrakce na hladké sférické půdě; je nejhorší. Pak se signál pohybuje v potrubí: volný prostor na celé trase, zbytkové útlum P.452 na úseku v potrubí a spojení odpovídající (3 dB uvnitř, 1 dB každých 10 m venku). Pokud je tato ztráta nižší než očekávaná ztráta, stává se mechanismem ("chování (vstup difrakcí)"). Je to předpoklad autora o italské geografii: s nedalekou překážkou hluboko pod čárou, je negativní a vstup stojí málo, s hřbetní přední náklady 15-30 dB.

## 10 kvaterů. ITM (dlouhozrnná rýže) a výstup z potrubí

Od 1.3.2 program obsahuje nepravidelný Terrain Model 1.2.2 NTIA / ITS (Longley a Rice, ESSA ERL 79-ITS 67, 1968; Hufford, Longley a Kissid, NTIA 82-100, 1982), přeložen do C # oficiálním kódem americké vlády, který je bez práv. V překladu jsou uvedena stejná čísla jako originál: automatická kompilace ji vždy srovnává s kódem NTIA C + + v pěti zkušebních případech (pod 0,01 dB).

ITM počítá ztrátu v normální atmosféře na skutečném profilu Copernicus GLO-30: vidět s odrazem od země, difrakce (spigol a sférické půdy vážené na drsnosti půdy Δh, to je rozdíl mezi 10. a 90 ° percentil kvót kolem rovné minimální čtverce) a troposcatter. Reaktivita půdy je snížena na průměrnou část trasy, $N_s = N_0\,e^{-h/9460}$, a dává zakřivení ekvivalentní půdy,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

Program využívá radiové klima zvolené trasy jako v § 10 pohlaví (do 1.3.4 vždy mírné moře, s N0 320 na zemi a 350 na moři), s N0 z průměrné reaktivity místa (půda εr 15, δ 0,005 S / m; moře εr 81, δ 5 S / m), horizontální polarizace a variabilita v čase bez místa (profil je znám). Ukazuje, že ztráta překročila 50% času a ta, kterou máte za 10% a 1% nejlepšího času. ITM nemodeluje kanály: jeho variabilita v čase je statistická, podle klimatu. Slouží jako druhý výpočet základní linie vedle P.452; rozdíl mezi těmito dvěma dává představu o nejistotě.

Druhým použitím je konečný úsek za spojkou, která končí před příslušnou. Na výstupním místě je umístěna virtuální anténa v polovině cesty potrubím a ITM počítá trakt až do odpovídající, jako překročení volného prostoru v 50% času. Celková ztráta je

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

kde A TX je spojovací zařízení antény (3 dB uvnitř, 1 dB každých 10 m vně), pokud je vodič v blízkosti, jinak vstupní difrakce v hodnotě § 10 ter. Je to limit, který si autor dal: kontinuita vrstvy plus, nanejvýš, zbytkové útlum. Pokud je nižší než očekávaná ztráta, stává se mechanismem ("direct (exit and final tract ITM)").

## 10 quinquies. Prohloubení: ostrovy, úžiny a nekontinuita zemského moře

Příklad z Neapolského zálivu (Anacapri, JN70CN) do západního Středomoří ukazuje, kde trasy přes ostrovy:

| Země určení | Azimut | Kde přechází ostrovy | Překážka |
| --- | --- | --- | --- |
| Barcelona |  279°  | severně od Sardinie (Gallura) do 41,05 ° s. š., mezi 420 a 490 km | asi 30 km jižně od Bocche di Bonifacio; Limbara (1359 m) asi 20 km od trati |
| Bocche di Bonifacio |  282°  | v blízkosti 41,3 ° s. š. | asi 11 km |
| Marseille |  296°  | Střední Korsika při 42,2 ° s. š. | hory do 2700 m: potrubí pod 2 km přerušuje |
| Valencie, Balearics |  260–265°  | Střední Sardinie | vnitřní reliéfy |

Pro Barcelona stačí ukázat na 282 ° místo 279 °, protože osa prochází z úst: 3., uvnitř paprsku normální yagi.

Jsou ústa úzká? Pro nížké kanály, pod pár set metrů, ano. Ostrovy jsou zazděny, a nad zemí, v den, topení prolomí inverze. Samotná úžina je dostatečně široká: asi 11 km, proti první zóně Fresnelu méně než jeden kilometr až polovinu 1000 km trasy v 144 MHz. Problém je počasí. Mouths jsou trychtýř pro vítr: štíhlý a mistral urychlit a odstranit nízkou vrstvu. Často průchod je otevřen jako geometrie, ale narušen jako atmosféra. S stabilním anticyklonem a malým větrem může být místo toho dobrý průchod.

Pozemsko-mořské rozdíly. Počítají se. Na tyrhénském pobřeží je přerušeno vedení: signál vychází z vedení (sekce po výstupu, § 10 kvater) a musí se vrátit do jiného vedení na moři Balearics, platit znovu spojení. Proudy ve výšce nad 1500 m přecházejí přes Galluru, aniž by si to uvědomili; pro centrální Korsiku neplatí.

V praxi: pokud trasa překročí horský ostrov, zkuste nějaký stupeň korekce směrem k úseku volného moře, ale nepočítejte na cestu se silným větrem v úzkém.

## 10 pohlaví. TN101 rádiová odchylka klimatu a času (od 1.3.5)

TN101 § 10 [25] popisuje, jak se ztráta trasy za horizontem mění v dlouhém období kolem mediánu, s různými křivkami podle klimatu: funkce Y (q) říká, kolik dB ztráta klesne v q% nejlepší doby. ITM obsahuje tyto křivky pro sedm podnebí. Podnebí se hodně počítá: na moři v mírném mořském klimatu, při 144 MHz, v 10% času vyděláte mnohem více dB než na zemi v kontinentálním klimatu, protože kanály jsou častější.

Program už neopravuje klima: volí ho pro každý střední bod, takže funguje po celém světě a nejen v Evropě. Stáhněte si z Open- Meteo [26] tři roky denních hodnot reanalýzy ERA5 (teplota, vlhkost a tlak půdy, déšť) pro buňku 0,5 ° průměrného bodu, pouze jednou; hodnoty zůstávají v Data / CLIMA. Obnova půdy

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

den za dnem, pak roční průměr a výlet mezi měsíčními průměry, průměrnou vlhkostí a ročním deštěm. Pravidla se řídí popisem podnebí TN101 § 10.2; hranice mezi klimatem a klimatem jsou kritériem autora:

- nad 60 ° zeměpisné šířky: kontinentální temperované ( TN101 nemá žádné křivky pro polární klima);
- deště menší než 250 mm za rok a průměrná vlhkost pod 50%: poušť (typicky 280 Ns);
- do 20 ° od rovníku, Ns nejméně 350 a exkurze do 30: rovníková (Ns typická 360);
- do 32 ° a exkurze nejméně 60: subtropické kontinentální, tj. monzuny (typická exkurze 60- 100);
- mezi 10 ° a 32 ° s Ns nejméně 340: subtropické moře (N typicky 370);
- obě obzory na moři, přes 20 °: moře temperované na moři (to je definice TN101);
- exkurze do 30 u moře (moře na trase nebo průměrná vlhkost nejméně 75%): mírné moře na zemi;
- jinak mírné kontinentální (typická exkurze 20-40).

N0 pro ITM je průměr snížený na hladinu moře, N0 = Ns · e ^ (h / 9460). Bez sítě použijete rezervní pravidlo pouze se zeměpisnou šířkou a mořským zlomkem a hranice to říká.

Testy s údaji ERA5 2023-2025: Capri Ns 339 s exkurzí 45 (kontinentální temperovaný na zemi, moře temperovat na moři, když jsou obě obzory na moři); Londýn 327 a 16 Vídeň 319 a 24 Abidjan 381 a 11 (rovníková); Miami 365 a 36 (subtropický manžel); Dillí 337 a 82 (subtropické concontinental); Riad 278 a 37, 90 mm déšť (poušť). V Chile: Antofagasta 341 a 19 (subtropické šev: pobřeží Atacama, s téměř pevnou Pacifickou inverzí), Calama 232 na zemi, 2257 m, 14 mm deště (poušť), Valparaíso 331 a 11 (temperovaná hvězda), Punta Arenas 313 a 5 (temperovaná šev).

Řádek "Radio Climate ( TN101)" ukazuje klima, důvod, N s polovinou výletu a Y: kolik dB vydělat 10% a 1% času a kolik ztratit v 90%. Je to dlouhodobá statistika a zůstává oddělen od prognózy: očekávaná ztráta vyplývá z dnešní doby s profily GFS, a shrnout dvě věci by počítat dvakrát stejné abnormální šíření.

## Devadesát. Spolehlivost predikce a ověřování s radiozony (od 1.4)

Kontrola radiace. GFS vidí kanály méně dobře, než se zdá: jeho vertikální rozlišení v blízkosti země je asi deset metrů, a vrstva obrátky je často tenčí. Chcete-li vědět, jak moc věřit modelu zde a v těchto dnech, program srovnává ji s reálnými rádiovými vlnami nejbližší stanice, z archivu IGRA v2 NOAA [27] (veřejné domény):

- bere ze seznamu stanic nejbližší aktivní v okruhu 600 km (pro Capri, Practice of Mare, ITM00016245);
- Stáhnout soubor aktuálního roku (aktualizace každých několik dní) a udržet spuštění 00 a 12 UTC za posledních 15 dní;
- pro každý start se odvozuje úroveň reaktivity N po úrovni (s vlhkostí nebo depresí rosného bodu), nadmořské výšky úrovní, které je nemají s ipsometrickou rovnicí od výšky stanice, gradient prvního km a nejsilnější vodič pod 3000 m (M, který spadá s podílem nejméně 2 jednotky);
- stáhnout ze služby historických předpovědí Open- Meteo [15] profily GFS stejného bodu ve stejnou dobu a analyzovat je se stejným kódem předpovědi;
- počítá pozorované kanály, které GFS viděl, chybějící ty a falešné alarmy, a průměrnou a čtvercovou odchylku gradientu.

Ověření probíhá v pozadí až do prvního výpočtu léčby, maximálně každých 12 hodin; soubory zůstávají v databázi Data / IGRA a čísla v registru výpočtů. Radiosonde zprávy přicházející ze světové sítě počasí (TEMP) mají pouze standardní a významné úrovně: velmi tenké kanály uniknout také k nim, a srovnání říká především, pokud GFS je velmi špatně, tak či onak.

Spolehlivost. Přímka "Pochybnost" dává vysoký, střední nebo nízký úsudek o očekávaném zisku. Není to kalibrovaná pravděpodobnost, která by vyžadovala roky srovnání s reálnými odkazy (§ 14), ale součet bodů o tom, jak nezávislé stopy (autorův kód):

| Adresa | Body |
|---|---|
| Dohoda mezi modely: průměrná odchylka mezi očekávanou ztrátou a P.452 s kanály, parabolická rovnice a mezi základní hodnotou a ITM | do 3 dB + 1; nad 8 dB − 1 |
| Předběžná předpověď | do 24 hodin + 1; více než 72 hodin − 1 |
| Kontinuita zakládací vrstvy při ošetření | nejméně 70% + 1; méně než 30% − 1 |
| Vytrvalost vrstvy v sousedních hodinách | nejméně 70% + 1 |
| Ověření radiosondy | GFS alespoň třikrát ze 4 + 1; méně než jedna ze dvou − 1; chybný gradient větší než 15 N / km − 1 (maximálně − 1) |
| Živé potvrzení na trase (cluster, PSKReporter, APRS, FM-DX), pouze pro aktuální čas | 1-2 páry stanic + 1; 3 nebo více + 2; otvory s očekávaným ziskem pod 2 dB − 1 |

Vysoký ze 3 bodů, průměr od 0 do 2, nízký pod nulou. Živé potvrzení se počítá jako pár různých stanic, ve směru do 20 ° od směru trasy a s průměrným bodem do 150 km od její trati, v poslední hodině a půl. V případě archivů (§ 3 ter) nejsou žádné radiosondy ani živá potvrzení.

## 11. Srovnání s ITU- R P.452

Přímka P.452 používá metodu ITU pro kanály a reflexe na vrstvách (P.452 § 4.5 [6]) s mediánem ΔN GFS namísto klimatologické a p =20% jako kalibrační konstanta, jako ve studii CSIRO [10]. Zahrnuje ztrátu empirického spoje Alf pod 0,5 GHz (cca28 dB až144 MHz, 3.532 Je to pouze srovnání: očekávaná ztráta zůstává ztráta podle odstavce9.

Od 1.4: P.452-18 kompletní a ověřené. Srovnání nyní využívá všechny základní metody P.452-18 [29] (§ 4.1-4.6): volný prostor s plynem a multipath, difrakce s sférickou zemí a Bullington profil na správném hladkém povrchu pro překážky, troposcatter, kanály a reflexe na vrstvách, a jejich kombinaci. ΔN a N0 pocházejí z GFS a z místa místo ITU mapy. Kód byl ověřen s oficiálními testovacími případy studijní skupiny ITU 3 (shromážděné ve projektu Py452 [29]): na 194 případech do 2 GHz bez pohlcení země je průměrná odchylka celkové ztráty 0,06 dB, maximální 0,54 dB; difrakce 0,10 dB v průměru, troposcatter 0,002 dB. Ověření opravilo dvě chyby předchozích verzí: doba spojení kanálů používala frekvenci v MHz místo v GHz (asi 60 dB příliš mnoho, kompenzované jinde) a difrakce se odchýlila od kvót hladkého povrchu již omezeného, s chybami do 15 dB na určitých profilech.

ITM (§ 10 kvater) byl také srovnán s NTIA [30] (point-point): pět částí oficiálního souboru dává stejné hodnoty dB centu.

## 11 bis. Parabolická rovnice (od 1.3.1)

Parabolická rovnice Line je čtvrtý výpočet, pouze srovnání, vyrobené jako profesionální programy pro kanály (PETOOL; wave- propagace rámec M. Lytaev, MIT licence): místo odhadování zisk z vrstev, to posune vlnu podél trasy s split- step metoda Fourierova v modifikovaném M refrakční profil GFS, převzaté z bodu prognózy blíže k každé vzdálenosti. Úroveň GFS přidává odhadované skoky potenciálních kanálků (výpočet A, 50 m v polovrstvě). Půda Koperník GLO-30 vstupuje kroky (pod zemí pole je null), půda je vodič a paprsek antény je Gaussian s odhadem otevření od zisku. Výpočet vidí vedení, ty, které ztrácejí, difrakci a spojení antén; nevidí troposcatter, který se přidává odděleně. Další je 'profil zápas': stejný se standardní atmosférou méně ten s očekávaným profilem.

Od 1.3.2:

- propagátor je v širokém úhlu, s přesnou fází volného prostoru:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- dno moře a pobřežní pláň v nulové nadmořské výšce se odráží s koeficientem Fresnelu ve vodorovné polarizaci, εc = εr − j · 60 · λ · δ (moře εr = 81 a ∞ = 5 S / m; země 13 a 0.006 S / m), v jasném úhlu trasy:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- drsnost moře snižuje konzistentní odraz podle Miller a Brown, s efektivní výškou vln z větru na 10 m (σh = 0,0051 · U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- na moři profil M zahrnuje odpařovací kanál (odstavec 9 ter) s neutrálním logaritmickým profilem:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Testuje prototypem (10 m anténa na moři, zisk na standardní atmosféře na 100- 300 km): s δ = 10- 30 m odpařovací kanál dává 1-3 dB až 144 MHz, 8-37 dB až 432 MHz a 21- 66 dB až 1296 MHz. Při 144 MHz v horizontální polarizaci se moře odráží téměř jako kov (IR 124; η IR 124; více než 0,99 až několik desetin stupně) a drsnost se počítá málo: nové dno mění několik desetin dB; počítá se více od 432 MHz nahoru.

Mezní hodnoty: nad zemí zůstává vertikální profil úrovně GFS, takže tenké kanály zůstávají neviditelné; půda na schodech je přibližná; paprsek zůstává v rozmezí6.

## 12. antény, signál a hluk

- Yagi DL6WU: zisk 9,4 + 7,8 · log10 (boom / λ) dBd (2,35 dB pro dvojí boom, DL6WU opatření na VKV komunikace 3 / 1982), plus 2,15 pro dBi [12].
- EIRP = výkon − kabel + zisk TX.
- Obdržený signál = EIRP − očekávaná ztráta + zisk RX − RX kabel. S- metr IARU: S9 = − 93 dBm, 6 dB na jednotku.
- Vnější hluk podle ITU-R P.372 [13]: galaktický (Fa = 52 − 23 log f) více umělý podle prostředí (město, obytné, venkovské, klidné venkovské) nebo ručně psaná teplota antény.
- Tsys = Ta + Tpre + [290 (Lc − 1) + 290 (Fr − 1) · Lc] / Gpre na terminály antény (Friis vzorec). Od 1.3.5 má přijímací stanice vždy anténní preamp, pevný parametr: hodnota hluku 0,8 dB (Tpre = 59 K) a získává 20 dB. Za nimi je kabel (ztráta Lc) a rádio se základním hlukem Fr č. 6 dB. S 1 dB kabelem klesne kabel a rádiový příspěvek z cca 1160 K na 12 K: hluk rozhoduje o obloze, životním prostředí a preampu. Zisk 20 dB je typická hodnota zvolená programem.
- S / N v SSB, CW a FT8 v pásmu každého směru ve srovnání s nastaveným prahem.
- Pravděpodobnost pro období (od 1.3.2): evanescence během hodiny je normální rozdělení S / N kolem průměrné hodinové hodnoty. Bray (QST, listopad 1961, s. 39, na křivce Norton 1959) dává amplitudu 13,5 dB nad 100 mil, tj. asi 7 dB pod a 7 nad průměrem, který padá téměř přímo pod 100 mil (3,5 dB až 50 mil); pro "pevné" spojení trvá 7 dB od rozpočtu. Zabráno ± 7 dB jako ± 2∞: λ = 3,4 dB nad 160 km, úměrné vzdálenosti uvedené níže. Pravděpodobnost, že období překročí práh cesty je

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  s normální distribuční funkcí: marže 0 dB = 50%, + 3,4 dB = 84%, + 7 dB (pevná marže Bray) = 98%. Nezahrnuje nejistotu modelu, který je větší.
- Digitální způsoby: S / N v 2500 Hz ve srovnání s prahovými hodnotami naměřenými při 50% dekódování, bez předběžných informací. FT8 − 21 dB a FT4 − 17,5 dB u bílého hluku; je-li mechanismem troposcatter, použijí se prahové hodnoty s "narušenou střední šířkou", FT8 − 18,6 dB a FT4 − 15,2 dB [21]. B a C mají tóny 2 a 4 krát širší a s rozšířením malé Doppler na 144 MHz troposféře, stejný práh. V letadle rozptyl Doppler může překročit tóny Q65 -60A (1,7 Hz): tam jsou lepší 30B nebo 15C. JT65A − 25 dB [22]. AP dekódování (název již známé nebo konec QSO) dává asi 2 dB navíc pro FT8 a 1,5 až 2,6 dB pro Q65; nevstupuje na práh, protože to není platné pro všechny QSO. Hodnoty "− 24 dB", které jsou často čteny pro FT8, jsou limitem vztahů WSJT-X nebo AP dekódování, nikoli prahovou hodnotou 50%. Q65 Q65 Q65 [24]

## 13. Doba odezvy a údajů

Každý výpočet měří svůj vlastní čas: GFS profily (síť, analýza, povinné přestávky 20 s mezi šaržemi pro Open- Meteo limit), Copernicus GLO-30 terén (se stažením tabulek, 15-30 MB každý, pouze poprvé), výpočet. Časová linie odezvy je shrnuje; v registru začínají řádky pomocí TEMPI. Při modernizaci sítě registr také hlásí použitý závod GFS, kdy byl k dispozici a jak staré jsou data.

Od 1.3.2 si můžete také vybrat ICON-2I, model agentury ItaliaMeteo a Arpae na Itálii na asi 2.2 km, přes Open- Meteo (model Fialia meteo arpae icon 2i, dva závody denně, 3 dny). Pokrývá pouze Itálii a nedaleké moře a má méně nízké úrovně GFS (1000, 925, 850, 700, 500 hPa): pro kanály v nadmořské výšce není lepší než GFS, ale jemná mřížka popisuje dobře pobřeží, ostrovy a moře na 2 m, to je odpařovací potrubí. Proměnné, které model nemá (stranický limit, teplota povrchu...), se z požadavku odstraňují. Od 1.3.2 používá automatický zdroj pouze NOMADS; Open- Meteo slouží, pokud NOMADS neodpovídá a pro historické případy. S "Aktualizace sama o sobě" box (osvětlené chybou) je předpověď nekliknutá: na otevření, na každém novém GFS závodu na NOMADS (asi 5 hodin po době závodu) a když viditelná plocha vyjde na více než čtvrtinu od mřížky, maximálně pokus každých 15 minut, nikdy s historickým případem.

Žádosti na Open- Meteo mají limity za minutu, hodinu a den pro každou internetovou adresu. Stažené profily jsou uloženy na disku (Dati / cache- gfs) pro každý závod a každý model: se stejným závodem, který se mění každých 6 hodin, již stažené body se neptají znovu. S automatickým zdrojem začnete od NOMADS a Open- Meteo slouží pouze pro chybějící body; s Open- Meteo pouze, v době nebo denní limit okamžitě zastavit a říká, když se pokusíte znovu. Historické případy nejsou uloženy.

## 14. Potvrdit model

Předpověď by měla být porovnána se skutečnými spoji. Záznamy výpočtů uchovávají každé číslo; archiv programu uchovává reklamy a dekódování. Pro 432 a 1296 MHz, kde je málo míst, potřebují zprávy operátorů: kdo navázal spojení, v jaké době, s jakým signálem. Po mnoho hodin porovnejte očekávaný zisk s měřeným signálem říká, že prahové hodnoty mají být přesunuty.

Zkušební programy používané pro P.452 a ITM jsou ve složce se zdrojovými kódy; testovací případy ITU musí být staženy samostatně, protože program nedistribuuje data ITU.

## Zdroje

1. NOAA / NCEP, Global Forecast System (GFS), globální model na 0,25 °, čtyři závody denně.
2. Open- Meteo, předpověď API (open- meteo. com), gfs bezešvý model, proměnné na tlakových úrovních a závodní metadata.
3. Společnost Copernicus DEM Glo-30 (ESA; WorldDEM © DLR e.V. 2010-2014 e © Airbus Defence and Space GmbH 2014-2018, dodávaná v rámci společnosti Copernicus Evropskou unií a ESA), 1 druhý oblouk, rámce GeotiFF na otevřeném registru internetových služeb společnosti Amazon. Rezerva: NASA / USGS Copernicus Glo-30 v Terrain dlaždice "skadi" AWS.
4. ITU- R P.453, The radio refractive index: its formule and refractive date, with digital channel maps (Study Group 3, © ITU, personal and non-commercial use).
5. B. R. Bean, E. J. Dutton, Radio Meteorology, NBS Monograph 92, 1966: Tabulka 6.5 a § 4.4.
6. ITU-R P.452-16, Predikční postupy pro hodnocení rušení mezi stanicemi na povrchu Země při frekvencích nad 0,1 GHz: § 4.2 (difrakční), eq. 45 (troposcatter), § 4.5 a eq. 49 (prováděný).
7. ITU- R P.834, Účinky troposférického lomu na šíření radiovln.
8. ITU- R P.525, Výpočet útlumu volného prostoru.
9. ITU- R P.526, propagace difrakcí: eq. 31 (cutcheon) a § 3 (sférická půda).
10. B.
11. D. E. Kerr, Propagation of Short Radio Waves, MIT Radiation Laboratory Series vol.13,1951: eq.17 a18.
12. G. Hoch DL6WU, "Extremely Long Yagi Antennas", VHF Communications 3 / 1982, pp. 130 et seq., obr. 1 (měřeno 432 a 1296 MHz podle délky boomu).
13. ITU- R P.372, Rádiový hluk: galaktický a umělý hluk pro životní prostředí.
14. NOAA / NCEP, NOMADS, GRIB filtr GFS 0,25 ° (nomads.ncep.noa.gov); WMO GRIB2 formát, komplexní balení s prostorovými rozdíly.
15. Open- Meteo, Historická předpověď API (modelový předpokládaný archiv asi od roku 2021).
16. LukiBox, TropoLink, design troposcatter tras s P.617, NBS TN101 a ITM flanked (GitHub, Apache 2.0 licence).
17. ITU- R P.617-5, Propagační predikční techniky a data potřebná pro návrh transhorizontálních radiorelé systémů,2019.
18. RSGB, VKV / UHF Handbook; DL2FZN implementace (andi-f / troposcatter on GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Troposférický rozptyl šíření a atmosférické oběhy", Journal of Research of the NBS 64D, 1960, doi 10.6028 / jres.064d.014: signál za horizontem (1365 a 9380 MHz, na moři) a vertikální pohyb vzduchu.
20. Příručka ARRL 2022 (99a ed.), § 19.4.3-19.4.4: počasí a troposférické šíření.
21. S. Franke, B. Somerville, J. Taylor, The FT4 and FT8 Communication Protocols, QEX July / August2020.
22. W3SZ, prahy pomalých digitálních režimů ( JT65, JT9, QRA64) a volba režimu podle šíření,2019.
23. QST, "The World Above 50 MHz", November 2022: open of 14-15 August 2022 between Manitoba and Kansas / Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Quick-Start Guide to Q65, 3 April 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss Predictions for Troposféric Communication Circuits, NBS Technical Note 101, 1967 magazín edition: § 9 (troposcatter, F (θd), H0), § 10 a příloha III (rádiové podnebí a variabilita v čase).
26. Open- Meteo, Historické počasí API (ECMWF ERA5 recenze od roku 1940; Copernicus Climate Change Service, CC BY 4.0 licence).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), version 2, NOAA National Centers for Environmental Information, doi 10.7289 / V5X63K0Q (public domain): datový formát igra2-data-format.txt a seznam stanic.
28. FM-DX Webserver (NoobishSVK a kolaboranti, licence GPL-3.0) a veřejný seznam servers.fmdx. Org.
29. ITU-R P.452-18, Predikční postupy pro hodnocení rušení mezi stanicemi na povrchu Země při frekvencích nad 0,1 GHz, 2023; zkušební případy studijní skupiny 3 (příklady validace), jak byly shromážděny v I. Stevenovic, Py452 (GitHub).
30. NTIA / ITS, Nepravidelný Terrain Model (ITM) 1.2.2, referenční kód a bodové zkoušky (GitHub NTIA / itm).
31. ITU-R M.1371, Technické vlastnosti automatického identifikačního systému s využitím mnohonásobného časového dělení v námořním mobilním kmitočtovém pásmu VHF.
32. Kystverket (Norská pobřežní správa), AIS data otevřena v reálném čase, IEC průtok 62320-1 na 153.44.253.27: 5631, NLOD licence.
