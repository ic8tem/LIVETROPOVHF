# Prognozės vadovas

> Automatinis vertimas italų kalba: jei kyla abejonių, galioja Italijos vadovas.

Prognozės skirtukas pats apskaičiuoja troposferos sklidimo: matomo ploto rodyklės ir tarp stoties ir korespondento teikiamo signalo žemėlapis. Šiame vadove aprašomi visi duomenys, kaip jie apskaičiuojami ir iš kurio jie gaunami. Skaičiai laužtiniuose skliaustuose nurodo šaltinius apačioje; programoje kiekvienas rezultatų duomenys turi komiksų (simbolo i) su tuo pačiu šaltiniu ir nuoroda į punktą.

## 1. Ką jis daro ir ką daro

GFS [1, 2] modelio vertikalios temperatūros ir drėgmės profilių prognozė lemia oro sluoksnio reaktyvumą pagal sluoksnį ir įvertina, kiek signalo prieaugis, palyginti su įprasta atmosfera. Maršrute jis prideda realią žemę (Copernicus GLO- 30 [3]), difrakcijos, troposcatter, ortakiai ir imtuvų triukšmo.

Tai nėra priemonė: tai apytikriai apskaičiuotas oro modelis su tolimais lygiais šimtais metrų. Ji tarnauja palyginti situacijas (šiandien geriau nei vakar, 70 cm geriau nei 2 m, tai gydyti geriau nei tai), o ne užtikrinti ryšį. 14 straipsnyje paaiškinama, kaip rinkti įrodymus, kad jis būtų patvirtintas.


> "Dauginimas negali būti apibendrintas, bet tiriamas atsižvelgiant į vietinę morfologiją".
> - Volker Grasmann, DF5AI, pranešė Flavio Egano, IK3XTV (Propagacija 2 metrais)

Tai principas, kuriuo vadovaujamasi apskaičiuojant taškus: kiekvienas maršrutas yra apskaičiuojamas ant žemės, su savo horizontais, jūra ir jos reljefais; žemėlapis suteikia bendrą vaizdą, gydo atsakymą.

## 2. Kalbų komandos

- Grupė: 144, 222, 432, 1296 arba 2320 MHz (222 ir 2320 iš 1.5.0). Žemėlapis ir skaičiavimas naudoti pasirinktą juostą. 222 MHz yra tik 2 regiono (Aerics) juosta. 2320 MHz antenos prieaugis yra jagi tol, kol nurodyta bumas (formulė DL6WU): už parabolę jūs įdėti bumas, kuris suteikia tą patį pelną.
- Dabar: Žymeklis juda prognozę nuo dabar iki 72 valandos į priekį, per 3 valandas.
- Atnaujinti prognozę (matomas plotas): atsisiųsti GFS profilius į ne daugiau kaip 240 taškų tinklelį, apimantį matomą žemėlapį. Tinklelio žingsnis (ne mažesnis kaip 0,5 °) priklauso nuo didinimo.
- Sustabdyti: pertraukti atsiuntimą arba apskaičiavimą.
- Informacija, kurią reikia parodyti (dešinis žemėlapio vaizdas): trys lygiai, esminis, normalus ir pilnas, įjunkite dėžių grupę; kiekvienas langelis gali pasikeisti ranka. Langeliai susideda iš trijų grupių:
  - Žemėlapyje: izolee del Gain, taip pat 3- 7 dB (traukos), izobare, terminė inversija, meteorologiniai ženklai S ↓ ↑, koreliacijos padidėjimas / presavimas, tiesioginio matymo zona (4, 5, 7 ir 9 bis dalys). Spalvos visada išlieka.
  - Skaičiuojant signalą: visos apskaičiavimo eilutės, plokščias Žemės profilis, skaičiavimo žurnalas ir detalus failų žurnalas.
  - Korekcijos ir gyvieji duomenys: meteorologiniai pataisymai (Misme, subsidence), oro ir jūros kontrastas, prastas oras (ICON / AROME, METAR), užkardos tikimybė (prova), terpė su dėmėmis (corridoi), APRS 2 m šuoliai ir LoRa, už kalno be nuostolių (4 bis, 9 bis, 9 quater, 9 kvinquies, 9 sex ir 10 bis).
  - Esminiai turi tik izoliatai, oras ir medija pataisymai su dėmėmis; Normalus prideda izobare, inversija, oro ženklai, tiesioginis vaizdas, plokščia žemė, oro jūra ir APRS; Užbaigti apverčia jį. Lygis keičia tik tai, ką matote ir ką įveda pataisymai: skaičiavimai lieka tokie patys.
- Duomenų šaltinis ir istorinis atvejis: iš kur profiliai ateina ir kurią dieną jums atrodo (3 bis ir 3 ter dalys).
- Mano stotis ir korespondentas: lokatorius, antenos, galia, kabeliai, triukšmas (7 ir 12 dalys).
- Apskaičiuojamas signalas ir viršelis optikoje: du skaičiavimai ant žemės (8-13 pastraipos).
- Skaičiavimo žurnalas: kiekvienas žingsnis naudojant numerius, taip pat duomenų / prognozavimo-calcoli.log failą.

## 3. Nuo GFS duomenų iki profilio

Kiekvieno tinklelio taško ir kiekvieną valandą mes skaitome slėgį į žemę, temperatūra ir drėgmė 2 m, vėjas 10 m, ribinio sluoksnio aukštis, CAPE ir temperatūra ir drėgmė, atsižvelgiant į 1000, 975, 950, 925, 900, 850, 800, 700, 600 ir 500 hPa. Nuo 1.3.0 taip pat galite skaityti vėjas į 850 hPa ir vertikalus greitis į 850 ir 700 hPa (9 bis dalis).

Lygiai apskaičiuojami naudojant iptomitrinę formulę ir virtualią temperatūrą; žemiau žemės esantys lygiai išmetami. Kiekvieno lygio:

- N = 77,6 / T · (P + 4810 · e / T), su T kelvinu, P ir hPa, ir ITU- R P.453- 14, eq. 9 soties slėgiu, su AP korekcijos koeficientu (pakartotinai kontroliuojama oficialiame tekste) [4].
- M = N + 157 · h, su h km: modifikuotas reaktyvumas. Ten, kur M krenta, yra kanalas.

## 3 bis. Duomenų šaltinis

Duomenų šaltinis meniu pasirenka, kur profiliai yra iš:

- Automatinis (rekomenduojama): GFS pirmas iš NOMADS [14], NOAA paslauga, kuri platina modelį: kiekvieną kartą programa prašo du iškarpas srityje GRIB2 formatu ir skaityti juos pati; NOMADS neturi dienos limito, tik vieną minutę, kad programa gerbia. Su plačiais tinkleliais (nuo 0,5 ° iki daugiau) jis naudoja 0,5 ° arba 1 failus kas 3 valandas, daug lengvesni. Taškai, kad NOMADS nesuteikia, arba visi, jei NOMADS neatsako, paklauskite Open- Meteo [2]. Abu šaltiniai suteikia tą patį modelį ir tą patį paleisti, todėl jūs galite maišyti tame pačiame tinklelyje.
- GFS iš Open- Meteo: tik Open- Meteo, kaip 1.2 (ne per minutę tikimasi).
- NOMADS GFS iš NOAA: tik NOMADS. Sulėtinkite atsisiųsti (du failai per valandą, pusė sekundės tarp vieno prašymo ir kito ne viršyti NOAA ribą), bet ne vartoti Open- Meteo ribą.
- ICONES (DWD) ir ECMWF IFS 0,25 °, iš Open- Meteo: modeliai, išskyrus GFS, kurie taikomi visame tinkle ir maršrutams. Jie nederina su GFS: palyginti du modelius tuo pačiu metu yra paprastas būdas pamatyti, kaip prognozė yra neaiški. ICOES apima tik Europą; ECMWF neturi visų GFS slėgio lygių (trūkstamo lygio šuolis) ir gali būti ne ribinio lygmens.

Šaltinis naudojamas yra parašyta statuso eilutėje ir pirmoje eilutėje rezultatų (Duomenų šaltinis), su kiek taškų atėjo iš kiekvienos paslaugos ir kiek iš talpyklos. Disko talpykla atskiriama pagal modelį.

## 3 ter. Istoriniai atvejai

Istorinis atvejis meniu peržiūri dokumentais atidarymą su Open- Meteo [15] archyvo GFS prognozes: žemėlapis juda į bylos srityje, juosta nustato pati ir laiko žymeklis palieka nuo pirmosios bylos dieną. Paspaudus Atnaujinti prognozę atsisiųsti šių dienų profilius; signalo skaičiavimas veikia kaip dabartinės prognozės. Jis padeda palyginti modelį su tuo, kas iš tikrųjų įvyko.

Pirmasis atvejis yra tas, kad 2022 m. rugpjūčio 14- 15 sakė QST (lapkritis 2022, "Pasaulis virš 50 MHz" [23]): atidaryti aukšto slėgio tarp Manitobos ir Kansas / Missouri, nuo 144 iki 1296 MHz beveik visi FT8, su Kanados įrašo 10 GHz 1228,56 km Q65 ir signalai iki 1941 km. Antra, nuo 2021 m. gruodžio 29 d. iki 2022 m. sausio 2 d. atsiveria 144 MHz tironijos ir vakarinės Viduržemio jūros dalies linija nuo IC8TEM pranešimų: pirmosios angos 29 (iki 737 km), platesnės 31 ( IT9GSF - EB5EA 1217 km), o sausio 1 d. - tarp Italijos, Sicilijos ir Ispanijos. Senesniems atvejams (pvz., 2000 m. rugsėjo mėn.) Open- Meteo archyvas neturi duomenų. Archyve nėra ribinio sluoksnio aukščio: jo pataisa netaikoma.

## 4. Indeksas ir spalvos

Kiekvienam sluoksniui tarp dviejų lygių programa lygina N lašą su 6.5 lentelės ribomis Bean ir Dutton [5]: pavyzdžiui, 1000-850 hPa sumažėjimas iki 60 N / km yra normalus, daugiau nei 100 N / km yra superrefrakcija. Aukštesnio lūžio sluoksnio vertė yra nuo 10 iki 15 dB; konduktas, kuris sutraukia juostą nuo 20 iki 25 dB, pagal M. Stipraus vėjo deficitą žemėje, aukštos ribos sluoksnį ir aukštos CAPE sumažinti pelną, nes jie pašalinti arba sulaužyti sluoksnius [5, 4.4 punktas].

Spalva yra apskaičiuotas pelnas dB, su fiksuoto masto lygias visose temose:

| Gain | Spalva | Reikšmė |
| Mažiau kaip 7 dB | Niekas | beveik normali atmosfera |
| 7-10 dB | mėlyna | gradientas virš normalaus |
| 10-13 dB | Žalieji | superrefrakcijos sluoksnis |
| 13- 16 dB | geltona | stiprus sluoksnis, bet be ortakio juostos |
| 16- 18,5 dB | oranžinis | labai stiprus sluoksnis arba per plonas ortakio |
| 18-21 dB | raudona | Stencils |
| nuo 21 dB | Violetinė | Stiprus ir gilus ortakio |

Be to, ekrane yra 3-7 dB zonos nuo 3 iki 7 dB, kur kažkas yra formuojamas, bet lieka po skale, galite matyti su šviesiai pilka atšoka; spalvos nesikeičia. Pabrėžta polangis delimituoja plotą, kuriam taikoma jo paties prognozė ir rodo maksimalų matomą prieaugį: jei po 7 dB žemėlapis lieka be spalvų, nes atmosfera yra beveik normalus, o ne dėl to, kad trūksta duomenų. Atsisiunčiant naują spustelėkite Atnaujinimo prognozė nenutraukia; sustabdyti tai yra Stop.

Spalvos yra nepermatomos iki 82%, todėl temos fonas tiesiog pakeičia juos. Vietovių tinklelis ir kvadratiniai pavadinimai yra skirti virš spalvų. Kur jūsų prognozė nėra ten, bet Hepburn arba F5LEN duoti 5 ar daugiau šachmatų kortelės atrodo su to šaltinio spalva.

Žemėlapis rodo kiekvieną tašką. Vietoj to signalo apskaičiavimas kontroliuoja, kad sluoksnis būtų ištisinis maršrute (9 pastraipa): kelias, kuris kerta labai geltona gali duoti mažiau nei žemėlapis leidžia jums galvoti.

## 4 bis. Pietų vidurio prognozė: koridoriai (nuo 1.3.3)

Autoriaus kriterijai: tik nuoroda niekada negali atkreipti tinklo. Atskiras ir trumpas priėmimas gali būti tranzitinės plokštumos sklaida (APRS paketas yra labai trumpas), kelių minučių atidarymas arba klaida, ir būtų suteikti "drop-elgesio" jie apgauti. Programa pripažįsta koridorių, kai, toje pačioje juostoje:

- ne mažiau kaip 3 poros nepriklausomų stočių (be bendros stoties) dirba ne mažiau kaip 300 km maršrutais;
- maršrutai yra lygiagretūs: azimutas - ± 15 °, vidutiniai taškai - 150 km atstumu nuo bendrosios ašies;
- per pastarąsias 30 minučių, kai spindulių pluoštas kartojasi bent 10 minučių atstumu (patvarumas);
- ARS atveju šuolis skaičiuojamas tik tuo atveju, jei tas pats šuolis kartojamas;
- nuo 1.3.4 maršrutai virš 1500 km skaičiuojami tik tuo atveju, jeigu spindulis sklinda bent iš dviejų skirtingų šaltinių (pvz., PSKReporter ir klasterio): nuo vieno šaltinio iki tų atstumų 2 m atstumu dažniau yra EME, išsibarstymas meteoritas arba klaidingas lokatorius nei tropas.
- nuo 1.3.4, jie neskaičiuoja stočių "į spindulius": kurie per paskutinę valandą turi ne mažiau kaip 5 korespondentai per 1000 km pasklido per ventiliatorius ne mažiau kaip 150 °. 2 m tropas yra kryptis; imtuvas, kuris "nemokamai" kartu Izraelyje, Portugalijoje, Anglijoje ir Italijoje nuo 2000- 3700 km, dažnai su teigiamais signalais, beveik neabejotinai dažnis sukonfigūruotas blogai. 17- 22 / 11 / 2026 I5MZY archyvas 72% apgyvendinimo 2 m virš 1000 km atvyko iš stočių, todėl 22 / 11 10: 53 UTC buvo OH6HLH, OZ1ITS, F4LUK, OM8ABC ir SP2JLR, ir su filtru ilgiausias koridorius nusileidžia nuo 2175 km (regole 1.3.3) į 615 km.

Šaltiniai: klasterio dėklas (ne AS / ACS), PSKReporter per MTQTT, jo QSO ir WSJT-X / JTDX / MSHV dekoderiai ir APRS šuoliai per 2 m ir LORa 433 / 868 MHz.

APRS: 2 m ir LoRa. APRS- IS read- only programme (rotat. aprs2.net, filter on Europe) ir išskiria radijo šuolius tarp žinomų vietos stočių (sorgente → digipeater → IGate), pavyzdžiui, VHF žemėlapis DXView ir APRS PropView (RF- YVY, Apache 2.0). Trys juostos yra vertingos: 2 m, LoRa 433 MHz (432 juostos koridoriai) ir LoRa 868 MHz (1296 MHz skaičiuojant corridoi - tai tinklas, kuris taip pat užtikrina aukščiausią 868 MHz dažnį). Juosta yra iš LoRa totall (aprs- deviceid sąrašas) ir iš dažnių ar žodžių komentare; šuolis galioja tik tarp dviejų stočių tos pačios juostos.

Subtilus taškas yra aktyvus retransliatorius: ne 500 km gaunamas signalas gali būti pateiktas su dviejų ar trijų digipeater retransliacijos. Todėl šuolis skaičiuoja tik tada, jei jis yra tarp dviejų realių ir iš eilės siųstuvų:

- kelias turi būti atsektas: kiekvienas retransliuotas digipeteris uždėjo savo vardą, o šuolis matuojamas tarp vieno ir kito; be vardinio (WIDE1 *, WIDE2 *, regioninis slapyvardis) naudojamas slapyvardis nutraukia grandinę ir tas ruožas neskaičiuojamas;
- paslėpta retransliacijos: programa primena kelią, kad kiekvienas šaltinis paprastai prašo (pavyzdžiui, WIDE2-2). Jei paketas ateina su šuolis į mažiau (WIDE2-1) ir joks nominatyvus paaiškina, Digipeater retransfers it without track ir pakuotės yra išmetamos; šaltiniai niekada nematė anksčiau nereikia skaičiuoti;
- Digipeater kelio viduryje: jei tarp dviejų stočių, daugiau ar mažiau kelyje, yra tos pačios aktyvios juostos digipeater per pastarąsias tris valandas, šuolis yra išmetama, nes jis galėjo būti retransmisijos (tai ypač digipeater LoRa, kad retransliuoti nekeičiant kelio);
- ne radijo paketai (qAC, qAX, TCPIP), tie, kurie eksploatuojami internetu radijo iš IGate (trečiųjų šalių), HF ir įvairių dažnių, stotys virš 1500 m aukščio (Palloni, orlaivių) ir šokinėja virš 1500 km.

Poveikis žemėlapiui (nuo 1.3.4). Jis nubrėžia tik plotą, kuriame garantuojamas minimumas: ± 60 km ruožą aplink kiekvieno maršruto centrinę dalį (nuo 15% iki 85% jo ilgio), o ne stotyse, esančiose galuose, kur gali nebūti vamzdyno. Visų koridorių juostos yra sudarytas kartu, neutralios spalvos (tekstas) ir pusiau skaidrus: dubliavimosi nesudeda, ir spalva nesupainioja su skalės violetinės spalvos (21 dB ir už). Etiketės (savybės, vidutinis atstumas, mažiausias pelnas) skenuojamos viena su kita; einant su pele ant etiketės atsiranda koridoriaus maršrutai.

Teritorijoje ir tik netoli dabartinio laiko (± 90 minučių) prognozė nenukrenta žemiau minimumo. Argumentas yra toks: jei stotys tikrai praeis, sklidimas yra ten, kad ir ką oro modelis sako.

Kadangi trumpi maršrutai yra mažai verti (nuo 1.3.4). 2 m, tarp 300 ir 600 km, dvi geros stotys (apie šimtas vatų, antenos, FT8 arba CW) sujungti beveik kasdien net su normalia atmosfera, už troposcatter: signalas sklinda mažų pažeidimų oro bendro tūrio dviejų ryšulių. Trys ar keturi taškai 500 km pasakyti, kad juosta veikia kaip įprasta, ne tai, kad yra atidarymas: GEKO Magazine n. 69 ( IU3QEZ) apskaičiavimai troposcatter su 2 × 10 tekančių elementų apie 440 km SSB QRP, 510 km SSB su 50 W, 600 km CW QRP ir 640 km SSB su 500 W (šaltiniai, vienuolika ratas). Tik daugiau nei 600-700 km troposcatter nebėra pakankamai ir iš lygiagrečių jungčių serija tikrai rodo jungtį ar sluoksnį. Iki 1.3.3 450- 600 km koridorius padidino prognozę iki 9-12 dB, o žemėlapis parodė, kad padėtis pagerėjo taip, kaip nebuvo.

Todėl pradinė vertė atitinka vidutinį maršrutų atstumą:

- iki 400 km: 3 dB;
- 400-700 km: druska tiesiu būdu nuo 3 iki 10 dB (500 km → 5,3 dB; 600 km → 7,7 dB);
- nuo 700 iki 900 km: nuo 10 iki 16 dB; daugiau kaip 900 km lieka iki 16 dB.

Pagal 7 dB, tai yra, pagal skalės pradžioje, minimalus lieka, kad: koridorius yra sudarytas su jo etiketė, matyti, kad juosta veikia, bet žemėlapio spalvos nesikeičia (su Rodyti taip pat 3-7 dB langelį pilka atšoka atrodo). Didesnė kaip 7 dB vertė yra pasveriama pusiau, kai nepriklausomų maršrutų skaičius (3 smūgiai → 0.25; 6 arba daugiau → 1) ir ryšio mediana S / N (− 20 dB → 0.5; 0 dB arba daugiau → 1; nežinoma, kaip yra klasterių vietose, → 0,75), pradedant nuo 7 dB.

Minimalus atstumas išlieka 300 km: pakėlus jį iki 500 km taip pat būtų pašalintos realios trumpojo nuotolio angos (pavyzdžiui, 400 km tiltelio tiltas Tyrhenian, kuris yra pripažintas orų prognoze ir labai stipriais signalais daugiau nei vien tik nuo atstumo). I5MZY archyve, 22 / 11 / 2026 10: 53 UTC, su šia taisykle ir spindulių filtras ilgesni koridoriai buvo 615 km (7,7 dB) ir 540 km (6,3 dB); su 1.3.3 taisyklės pasiekė 2175 km ir 16 dB.

Iki 1.3.3 minimumas galiojo visame koridoriaus stačiakampyje ir priklausė tik nuo atstumo (nuo 10 dB iki 300 dB iki 16 dB iki 900 km): daugelis ilgų koridorių kartu (pvz., 22 / 11 / 2026, dvylika koridorių iki 2620 km) pakėlė beveik visą Europą iki 16 dB.

Pelno kreivės nebėra atkreipti "gocce": Mažosios salos 220 km visomis dviem kryptimis lieka spalvos, bet be uždara kreivė, nebent koridorius patvirtina juos. Jis išsijungia su "Vaizdas tarpininkauja dėmės".

## 4 ter. Gyvi jutikliai: FM- DX web serveris ir AIS imtuvas (nuo 1.4)

Dar du realių stebėjimų šaltiniai, įeinantys į 2 m diapazono koridorius ir į patikimumo vertinimą (§ 10). Jie įsijungia ir išjungia skirtuką Detalės langelyje.

Webserver FM- DX. Daugelis nuotolinio priėmimo entuziastai FM (88-108 MHz) laikyti ant Internet prijungtas imtuvas su FM- DX Webserver free programme (GPL- 3.0); viešas sąrašas yra servers.fmdx.org [28]. Kiekvienas serveris sako, puslapyje / api, derintas dažnis, signalas dBf ir, jei jis dekodavo RDS, siųstuvas ir pripažintas iš savo duomenų bazės. Programa:

- kas 30 minučių atsisiųsti sąrašą ir 60 artimiausių interneto serverių laikyti 1500 km QTH;
- užklausa juos vienu metu, pasklidus per 3 minutes, ne ilgiau kaip 8 sekundes (nė vienas serveris negauna daugiau kaip vieno užklausos kas 3 minutes);
- palaiko priėmimą, kai siųstuvas yra 150 km ar didesnis ir signalas yra ne mažesnis kaip 10 dBf; siųstuvo padėtis yra gauta iš serverio, azimuto ir atstumo.

FM juosta yra žemiau kaip 2 m, o ją vežantys ortakiai ne visada turi 144 MHz; tačiau FM priėmimas 300-600 km atstumu už horizonto beveik visada yra tropas (arba vasarą, kai 100 MHz yra daugiau kaip 900 km, koridorių taisyklė reikalauja dviejų skirtingų šaltinių, § 4 bis). Žemėlapyje priėmimai yra violetinės linijos "FM n km"; būsenos juostoje skaičius, su komiksų knygoje sąrašą.

AIS iš jūsų imtuvo. Laivai perduoda savo poziciją 161,975 ir 162,025 MHz dažnių juostoje (ITU- R M.1371 [31]), beveik tokiu pat dažniu kaip 2 m. AIS imtuvas (AIS- catcher, rtl- ais, skirtas imtuvas), kuris persiunčia frazes NMEA! AIVDM UDP dėl 10110 uosto transformuoja kiekvieną laivą į tinklo jutiklis: programa iššifruoja vietos pranešimus (tipai 1, 2, 3, 4, 18, 19 ir 21, net ant kelių fragmentų) ir lygina atstumą su normaliu radijo horizontu

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

su laivo antenos aukštis nuo tipo (20 m krovininiams laivams, 30 m keleiviams, 6 m žvejybai ir pramogoms, 10 m kitiems) ir imtuvo antenos aukštis (pagrindinis 10 m). Laivas, daugiau nei 1,5 karto didesnis už horizontą ir daugiau nei 50 km yra priėmimas per vamzdyną: žemėlapyje jis rodomas kaip mėlyna linija nuo QTH su riaumojimo "AIS n km". Tai ta pati idėja kaip ir CSIRO [10] tyrime, kuriame buvo naudojami 162 MHz AIS imtuvai GFS vamzdynų prognozei patikrinti. Jis išjungtas pagrindinis: jis tarnauja tinkamą imtuvą.

AIS iš Norvegijos pakrantės stočių. Tie, kurie neturi imtuvo gali naudoti atvirą srautą Norvegijos pakrantės administracija (Kystverket [32], NLOD licencija, be registracijos): neapdorotų frazių daugiau nei 50 bazinių stočių palei pakrantę, tik priėmimas iš žemės (palydovas yra uždaroje tinklo dalyje). Programa išmeta retransliuotus pranešimus (kartotinis rodiklis skiriasi nuo nulio) ir sužino bazinių stočių vietą iš jų tipo 4 pranešimus. Jei frazėje nurodoma priimančios stoties tapatybė, atstumas matuojamas nuo jos; priešingu atveju nuo bazinės stoties, esančios arčiausiai laivo, o tai yra saugi apatinė riba: kas priėmė laivą, buvo bent tas atstumas. Su bazėmis antena 300 m (daugelis yra ant aukščio), laivas daugiau nei 150 km ir daugiau nei 1,5 karto horizontas yra priėmimas per vamzdyną; baziniai laivų poros patenka į koridorius, kaip ir kiti šaltiniai. Apima Šiaurės jūrą ir Norvegijos jūrą; Viduržemio jūros regione nėra atviro šaltinio su žinomu imtuvu. Jis yra išjungtas, nes tai yra nuolatinis srautas apie 3 kB / s.

## 5. Neprivalomos linijos ir palyginimas su slėgiu ir inversija

Gaun kreivės: linijos 7, 10, 13, 16, 18,5 ir 21 dB, skalės kraštai, nubrėžti ant lauko išlyginti žydėjimo kvadratų metodą, su etikete dB.

Izobaras: slėgis jūros lygyje kas 4 hPa nuo tos pačios GFS, iki prognozės valandą, su centrais H ir L.

Šiluminė apversija: kreivės padengtos kiek oro esant 925 arba 850 hPa yra šiltesnis nei esant 2 m, + 1, + 3, + 5 ir + 8 ° C.

Pagal kontrolės linija suteikia gauti susitarimą su spaudimu ir su atvirkštine matomoje srityje: koreliacijos koeficientas Pearson, nuo − 1 iki + 1. Konduitai dažnai gimsta anticiklonuose (oras, kuris sušildo ir formuoja inversiją), todėl teigiamas susitarimas su spaudimu yra normalus; tačiau tame pačiame anticiklone pelnas labai pasikeičia tarp jūros, pakrantės ir kalnų. Atvirkštinio vien nepakanka: lenkimo bangos tik jei virš oro taip pat džiovintuvas [5]. Linija tarnauja pamatyti, dabar, kuris iš dviejų geriausių paaiškina spalvos srityse. Tas pats palyginimas įrašytas registre.

## 6. Potencialūs vamzdynai: dvigubas skaičiavimas

GFS lygis svyruoja nuo 200 iki 1000 m: plonas inversija plinta ir modelis nemato vamzdyno. Jei tarp dviejų lygių N sumažėjimas yra didesnis nei įprasta (40 N / km), oras yra stabilus (terminis gradientas mažesnis nei 3 K / km) ir didesnis yra sausas (savitasis drėgmės santykis mažesnis nei 0.8), programa laiko potencialų ortakį ir apskaičiuoja jį dviem būdais:

- Apskaičiavimas A: visi koncentruotas perteklius lašas per 50 m.
- Apskaičiavimas B: tas pats sumažėjimas, paskirstytas pagal tipišką tos zonos vamzdynų storį, paimtas iš ITU- R P.453 [4] klimato žemėlapių (žemės arba aukštos).

Esant deficitui ir didžiausiam užfiksuotam bangos ilgiui, laikoma mažiausia vertė: tai apdairus įvertinimas.

ITU- R P.453 duomenys yra © ITU ir gali būti naudojami asmeniniais ir nekomerciniais tikslais cituojant šaltinį, bet negali būti perskirstyti: dėl šios priežasties jie nėra programos pakete. Norėdami įjungti skaičiavimą B, tiesiog atsisiųsti P.453 žemėlapius iš ITU skirtukas: programa, po to, kai rodo naudojimo sąlygas, atsisiųsti vamzdynų archyvą iš ITU svetainėje (iškilęs ir paviršiaus duct.zip) vartotojo asmeniniam naudojimui, ištraukite failus į duomenų / P453 ir įjungti skaičiavimo be perkodavimo. Arba, jie atsisiųsti iš ITU- R Study Group 3 skaitmeninio produkto puslapį (itude, ITU- R Study Group 3, Digital products, P.453, Paviršiaus duomenys ir padidėjęs ortakio duomenys) ir įdėti septynis S OCCUR failus. TXT, S TICK. TXT, S STREN. TXT, E OCCUR. TXT, E bazė. TXT, E TICK. TXT ir E STREN. TXT duomenų / P453 aplanke šalia programos, tada paleisti iš naujo. Be failų programa naudoja tik skaičiavimą A ir rašo jį kortelėje ir registre. Tarp deficito A ir tipiško intensyvumo P.453 santykis yra anomalija: kiek kartų šiandien vamzdynas yra stipresnis nei įprasta.

## 7. Stotys ir vietos

Nuomininkas gali turėti 4, 6, 8 arba 10 simbolių. Su 8 arba 10 simbolių padėtis yra tiksli ir dirvožemio dalis ateina iš programos "Copernicus GLO- 30: antenos aukštis yra pakankamai iš žemės. Su 4 arba 6 simbolių kvadratas yra per didelis: tai geriau rašyti antenos kvotą ant jūros; jei programa lieka 0 su SRTM dirvožemio ties aikštės centre plius aukštis nuo žemės ir signalizuoja rezultatus. Atitinkamas numatytasis aukštis yra 3 m nuo žemės; jūros aukštyje 0 naudojamas SEBP dirva plius aukštis.

## 8. Žemė, difrakcijos ir troposekteris

Maršruto profilis nustatomas pagal programą "Copernicus Glo- 30" kas 30 m (daugiau nei 120 km). Žemės spindulio ekvivalentas yra k = 157 / (157 + ΔN), o ΔN - N sumažėjimas pirmaisiais kilometrais nuo GFS profilių [6, 7] maršrutu.

Laidai netoli stočių (nuo 1.3.2, autoriaus kriterijus). P.452 moka horizonto kampą tiesiškai, 0,573 dB vienam mrad: kelių dešimčių metrų atstumas iki kelių šimtų metrų atstumu nuo antenos kainuoja dešimtis dB, daug daugiau nei yra pastebėta. Dėl šios priežasties per 20 km nuo kiekvienos stoties sumažinimai gali sudaryti iki 6 dB: horizonto kampas dėl jų yra apribotas iki tolimiausių atšakų plius 10,5 mrad. Jis galioja jūsų stočiai ir korespondentui. Eilutė "Netoli reljefai" sako, kiek dBs pakilo.

Žemės šaltinis (nuo 1.3.2). Kvotos gaunamos iš "Copernicus" GLO30 [3] DEM: 1 antras lankas, jūra yra 0 ir pakrantė yra švari. Iki 1.3.1, programa naudojamas Terrain Tiles 'sadi' dėžutes AWS. Arti pakrantės, tie kvadratų sumaišoma SSRTM su mažos skiriamosios gebos jūros dugno duomenis ir skleisti salos dalį jūroje: aplink Capri sukurti vaiduoklių žiedas 80-100 m 0.5-1 km nuo kranto. 2026 m. lapkričio 21 d. Tai klaidingas horizontas, + 2,6 °, kainavo apie 26 dB troposcatter į pakrantės stotis. Kabi plokštės lieka rezervu tik tada, kai programa "Copernicus" nereaguoja. "Copernicus" rėmeliai sveria 15- 30 MB, o iškrova - tik vieną kartą; jūros rėmeliai neegzistuoja ir yra 0. IC8TEM

- Laisva erdvė: Lfs = 92,44 + 20 log f (GHz) + 20 log d (km) [8].
- Differencija: Bullington metodas realiame profilyje plius ITU- R P.452- 16 § 4.2 [6] delta- Bullington sferinis sausumos korekcija, ITU- R P.526 [9] sferinis praradimas.
- Pirmoji Fresnel zona: radiolokacija (λ · d1 · d2 / d); nėra, jei dirvožemis palieka bent 0,6 spindulio. Kiekvienai kliūčiai rodomas [9] peilio kraštas.
- Profilio projekte tiesioginis spindulys yra žalios spalvos optiniu ir raudonu vaizdu, jei jis eina po žeme arba pagal žemės kreivumą; raudoni taškai yra kliūtys, kad įsiveržti į 1 plotas Fresnel (tradicinė punktyrinė linija). Ant jūros "raudonas taškas" aukštyje 0 m nėra kalnas: tai jūra kyla kreivumo. Eiti su pele spindulys arba taškas atrodo komiksas su paaiškinimais ir vertėmis.
- Kai prie antenos esantis reljefas uždaro kryptį (pvz., dešimčių laipsnių horizontą), difrakcijos ir troposkaterio nuostoliai sudaro šimtus dB: virš 300 dB programa rašo "> 300 dB" ir "kryptis uždaryta kaimyninės kliūties", signalas "< - 230 dB" ir S / N santykis "-60 dB". Tokiu atveju patartina pažvelgti į "Rekomenduojamą augalą" ir "Via monte".
- Troposcatter: ITU- R P.452-16 eq. 45-50% [6] laiko, su kampiniu atstumu nuo horizontų ir N0 nuo profilių.
- Be tropo: difrakcijos ir troposekterio galių suma, niekada po laisva erdve.

## 8 bis. Troposcatter: keturi modeliai ir neapibrėžtis

Šalia P.452 programa apskaičiuoja su trijų kitų modelių troposcatter, kaip ir TropoLink [16] programa, ir rodo jų skirtumą kaip netikrumą:

- NBS TN101 § 9 [25] (nuo 1.3.5), mediana: L = 30 log f − 20 log d + F (θd) − F0 + H0 + Lgp. F (θd) yra III priedo silpninimo funkcija jo analitinėse formose (Ns 301) su Ns pataisa, H0 dažnio stiprinimo funkcija § 9.2: 144 MHz, su žemomis antenomis bangų ilgiuose, atspindys nuo žemės dalies iš dalies ištrina sritį apatinėje bendro tūrio dalyje ir 3- 10 dB nuostolių druska. Ne, kad valandos GFS profiliai, efektyvūs horizontai ir aukščiai ateina iš "Copernicus" profilio, Lgp = 0.07 · e ^ (0,055 (Gt + Gr)) yra atidarymo sukabinimo nuostoliai. Tai ta pati forma, kad ITM naudoja savo interjerą, bet su šiandien, o ne klimato reaktyvumas. Jis išbando plokščias 144 MHz dalis, kurių antenos yra 20 m atstumu: per 2-4 dB nuo ITM 150-900 km atstumu iki maždaug 2 dB supaprastinta forma 9,2b TN101, kuri neturi H0.

- ITU- R P.617-5 [17] L = F + 22 log f + 35 log θ + 17 log d + Lc, su f MHz, θ mrad, d km, F = 0,18 × N0 · e ^ (- hs / 7,35) − 0,23 · ΔN ir Lc = 0,07 · e ^ (0,055 (Gt + Gr)). Paprastai N0 ir ΔN yra paimami iš ITU klimato žemėlapiuose; čia mes naudojame kiekvieną valandą GFS profiliai ( N0 · e ^ (− hs / 7,35) yra reaktyvumas į žemę, ΔN pirmųjų km nuosmukis), taip pat troposcatter seka laiko.
- RSGB VHF / UHF Handbook Formulės, DL2FZN [18]: L = Lfs + 24,44 + 4,283 ln f + 0,06656 d. Atstumo nuolydis beveik lygus PROSPER (0,067 dB / km) nuolydžiui.

Bendras tūris (nuo 1.3.1): tai yra taškas, kuriame dviejų stočių spinduliai, kiekvienas pakreipus į horizonto kampą, atitinka Žemės lygiaverčio spindulio ae = k · 6371 km. Nuo TX spindulys pakyla kaip z = hTX + x · θt + x2 / (2 · ae); lyginant jį su RX atstumu x = (hRX − hTX + d · θr + d2 / (2 · ae)) / θ, su θ = d / ae + θt + θr. Kuo didesnis tūris, tuo daugiau oras yra sausas ir suriebęs, tuo mažiau jis plinta: dėl šios priežasties daugiau nei 800- 1000 km troposcatter baigiasi. Rezultatuose yra pagrindo dalis ir padėtis, reaktyvumas, gradientas ir GFS drėgmė tame aukštyje, ir lygiavertis atstumas Bray (QST, November 1961): kiekvienas horizonto laipsnis daugiau ar mažiau yra apie 111 km. Drausminė nuoroda: IU3QEZ pristatymas "Už horizonto VHF" (GEKO Magazine n. 69).

"Troposcatter" linija, kiti modeliai rodo du nuostolius ir netikrumą kaip pusę optimistiškiausio modelio ir pesimizmo skirtumo. Tai tik palyginimai: be tropo nuostoliai lieka, kad P.452.

## 8 p. popietinė troposcatter per reljefų (nuo 1.3.4)

IK3XTV, iš Thiene ( JN55, su Alpės 10 km), dirba vasaros popietėmis pietinėje Vokietijoje 400- 500 km, be matymo, su stipriais signalais, bet su greitai ir giliai eganescencija; autorius priskyrė juos prie "convolve cells suderinta kaip lėtas traukinys". Pastaba yra patvirtinta; į programą priimtas paaiškinimas yra dar vienas, fiziškai tvirtesnis.

Po pietų saulė sukelia orą virš reljefų ir ribinis sluoksnis pakyla iki 2-3 km. Jo viršuje drėgnas oras žemiau atitinka sauso oro aukščiau: ten lūžio indekso turbulencija (dydis, kuris reguliuoja troposcatter) yra didžiausias. Kai šis viršus pasiekia bendrą maršruto, kuris 400- 500 km yra apie 2-3 km, troposcatter yra sustiprintas. Tai paaiškina popietinį laiką, aukštą spaudimą (tylus dangus, stiprus šildymas) ir greitą eganescenciją, būdingą difuzijai, o ne ortakiams. Konvekcinės ląstelės veikia ne kaip lęšiai: jos gamina turbulenciją, ir tai yra turbulencija ne iš naujo išleidžiamo sluoksnio viršuje, kad plinta signalas.

Skaitymo prognozių pasekmės:

- Žemėje pirmoji popietė yra blogiausias metas žemiems vamzdžiams ir sluoksniams, bet ne troposkatams už kalnų, abu dalykai skaitomi atskirai.
- programa jau turi du duomenis, kurie tarnauja, iš modelio ribinio sluoksnio aukštis ir bendro tūrio maršruto dalis (registras "Bendras tūris" rezultatai): kai jie yra arti, popietė kalnų maršrutas gali eiti geriau nei normalioje atmosferoje skaičiavimo;
- nuo 1.3.4 punkto apskaičiavimo atsižvelgiama į: jei bendras tūris yra žemėje, maršrute yra bent 800 m reljefo, saulė yra virš 15 °, ribinis sluoksnis viršija 800 m, o sluoksnio performavimas (pavyzdinis dirvožemio greitis + ribinis sluoksnio aukštis) yra ne toliau kaip 500 m nuo bendro tūrio pagrindo, troposcator padidėja 3 dB; nuo 500 iki 1000 m tiesinis prieaugis sumažėja iki nulio. Eilutė "Troposcatter popietę". Su sniego palei maršrutą (ne mažiau kaip 10 cm ant žemės pagal modelį, sniego gylio kintamasis Open- Meteo arba SNOD GFS iš NOMADS) armatūra netaikoma: ant sniego dirvožemis lieka šalta ir performuotas sluoksnis neauga. 3 dB vertė yra laikina ir turi būti sukalibruota realiomis jungtimis; ji išsijungia esant oro sąlygų pataisoms.

Šaltiniai: F. Egano IK3XTV (Radio Rivista e www.qsl.net / ik3xtv, "Propagazione sulle 2 metri", "Celle conventtive", "Troposcatter over the Alps"), šaltiniai § 13.

## 9. Pagrindinis sluoksnis išilgai maršruto

Tai yra signalo skaičiavimo širdis. Maršrute GFS profiliai imami kas 25 km. Kiekvienam slėgio sluoksniui Jūs ieškote ilgiausio ruožo, kuriame tas pats sluoksnis yra iš eilės einančiuose taškuose; skaičiuojama kaip ortakio storio sluoksniai, ne mažesni kaip 40 m [10]. Pagal jas vertinama:

- tęstinumas: nuo km iki km ir maršruto dalis;
- viršus ir pagrindas bei pokrypis (m / km);
- dirva sluoksnyje: km, kur kalnai kyla virš pagrindo;
- uždengta žemė: jūroje konduit beveik visada, nusprendžia sausumos ruožas [10]. Jei žemė viršija 10% maršruto, naudojama mažiausia dalis tarp tęstinumo ir žemės dangos.

Tropo prieaugis yra panaudotos frakcijos sluoksnio prieaugis. Jei daugiau nei pusė profilių yra subreaktyvūs, prieaugis yra neigiamas.

## 9 bis. Oro pataisos: stabilumas, nusėdimas, streikas

Nuo 1.3.0 profilis taip pat suteikia tris meteorologinę informaciją, kuri gali būti matoma registre (regave "stabilumas (Misme)"), Meteo linija palei rezultatų maršrutą ir, su Segni meteo langelį, žemėlapyje.

- Misme stabilumas [5, 6 skyrius]. Misme jungia lauką už horizonto su sudėtiniu parametru: M = a · (ge − 40 + b · ΔW), su a = 0,5 dB / N / km, lygiavertis gradientas ge ir šiluminis stabilumas ΔW, darbas pakelti orą 1 km. Programa apskaičiuoja ΔW = g · τ (θ - θ0) / θ0 dz tarp dirvožemio ir 1 km virš, su θ potenciali temperatūra; standartinė atmosfera yra apie 56 J / kg. Į prieaugį įtrauktas terminas yra 0,07 dB J / kg, viršijantis standartą, apribotas nuo -4 iki + 6 dB, ir skaičiuojamas tik tada, kai juostelė nefiksuojama (gradientas jau nurodytas Bean ir Dutton indekse). Kalibravimas yra laikinas: jis turi būti tikrinamas naudojant santykį (14 skirsnis).
- Subsidence and upill air [19]. Moler ir Holden, 125- 305 km ilgio maršrutuose į jūrą 1365 MHz ir 9380 MHz dažnių juostoje, nustatė didžiausią maždaug 2,5 dB signalą, kai oras sklinda, o tuo atveju apie 20 dB sustiprinimas 3 valandas nuošalumo pradžioje ir 22 dB sumažėjimas, kai oras sukasi. Pagal GFS vertikalus greitis yra 850 ir 700 hPa. Jei abiem lygiais oras nukrenta daugiau kaip 1 cm / s ir potencialus lūžio rodiklis K (N praneštas adiabiškai iki 1000 hPa, o tai rodo sausą ir šiltą orą, iškritusį iš viršaus [5]), pakyla daugiau kaip 5 cm / s, pridedama 1,5 dB.
- Scirocco [20]. Karštas ir sausas oras iš Sacharos virš šviežesnio jūros oro suteikia labai stiprių inversijų iš rytinės Viduržemio jūros dalies į Gibraltarą. S ženklas rodo, kur 850 hPa vėjo ateina nuo 100- 200 ° su bent 7 m / s ir temperatūra yra bent 16 ° C, Viduržemio jūroje. Tai tik nuoroda: pelnas nusprendžia profilio sluoksnius.

Be tinklo, kuris spėja juostą bendras prieaugis neviršija 16 dB, geltonas galas: pataisymai padaryti aiškiau stiprius sluoksnius, bet ne perduoti juos ortakiais (raudonos ir violetinės lieka į kanalus).

- Patvarumas (nuo 1.3.1). Didžiausios angos yra po gerų aukšto slėgio dienų (VHF / UHF DX Book; Biancomano ir Leyshon 1998, taisyklė 12 valandų; ataskaitos 29 / 12 / 2021-2 / 1 / 2022 auga nuo pirmos iki ketvirtos dienos). Kiekvienai ląstelei programa skaičiuoja ankstesnio 24 valandų skaičiaus prieaugį bent 13 dB ir proporcingai padidina iki 2 dB tik tada, kai prieaugis jau yra ne mažesnis kaip 10 dB. Skaičiuojant signalą naudojamas maršruto vidurkis.

Kaip skaityti ženklus žemėlapyje (Pakeisti orų ženklai; nuo 1.3.2 simbolis yra didelis dvigubai ir eina su pele virš ženklo atrodo komiksas su paaiškinimo ir vertės langelio):

| Pasirašymas | Spalva | Ką tai reiškia? | Poveikis tropiui |
|---|---|---|---|
|  ↓  | Žalieji | subsidence: oro lašai (anticiklonas), įkaista suspaudimo ir sausumo, stiprina atvirkštinę pusę ir išlaiko ją tvirtai | + 1,5 dB |
|  ↑  | raudona | įpūtimo oras (priekinis, žemo slėgio, konvekcija): maišo žemus sluoksnius ir pertraukas inversijos ir ortakiai | nepalankios, - 2 dB |
|  S  | oranžinis | Sirupas: karštas ir sausas oras iš Sacharos virš šviežio jūros oro | palankios clue, be korekcijos: nuspręsti sluoksnius |

Plotas, pilnas žalios ↓ pagal anticiklono yra klasikinis ženklas, sunku atidarymo; raudona ↑ rodyklės palei maršrutą pasakyti, kad sluoksniai laužo, nors ląstelių spalva vis dar gera.

Orų pataisymų dėžutė išjungia šiuos pataisymus, kad matytųsi 1.2 modelis.

Patvirtinimas (14 punktas). Tas pats palyginimas rodo, kad pagrindinė riba yra ta, kad žemame aukštyje esanti jūra, kuri tomis dienomis atnešė signalus tarp Kampanijos ir Ligūrijos, nėra matoma GFS lygiuose.

## 9 ter. Naujienos 1.3.2: du apskaičiavimai, lubos, aukštas slėgis, jūra, stotys, keteros

apdairus ir agresyvus vertinimas. Nuolydis iš gradiento padidėja nuo 0 dB iki normos ribos iki 10 dB iki superrefrakcijos slenksčio. 1000-850 sluoksnyje apdairi riba yra Bean ir Dutton (100 N / km); agresyvi riba yra klasikinė itin refrakcijos riba 79 N / km (k rėm. Point-taškas skaičiavimas rodo du nuostoliai flanked; su tinklo, kad spąstai juosta sutampa. Žemėlapis naudojamas atsargiai.

Keliai ir ortakiai ieškomi tik iki 2500 m virš žemės: kuo daugiau mėgėjų radijo antenų jų neišnaudoja. 1500 m vertės patvirtinimas prarado atskyrimo tašką ir 4% didesnių nei 16 dB jungčių, nes žiemą inversijos iš nusėdimo dažnai būna 1500-2500 m.

Aukštas slėgis pailgėjo. + 1 dB, kai mažiausiai 7 iš 9 aplinkinių ląstelių slėgis jūroje yra ne mažesnis kaip 1020 hPa ir vėjas yra silpnas žemuose sluoksniuose (10 m žemiau 5 m / s, 850 hPa žemiau 8 m / s), išskyrus didėjančius judesius.

Jūros svoris. Skaičiuojant taškais, sluoksnių prieaugis dauginamas iš 0,8 + 0,4 · μ1, kur μ1 yra ITU- R P.452 (eq. 51) veiksnys, nuolat driekiantis ilgesnę sausumą: 1 atviroje jūroje, mažas su ilgais ruožais.

Stotys ir vykdomas. Kai juosta fiksuojama tik iš dalies, kiekvienos antenos dalis lyginama su jos baze ir viršumi dengiamos dalies pradžioje ir gale; prieaugis dauginamas iš 0,5 + 0,5 · Ω (− ΔhTX / 300) · e ^ (− ΔhRX / 300), su Δh atstumu metrais nuo tinklo. Su konduit beveik visame maršrute yra § 10 sujungimas.

Sluoksnis ir keteros. Jei GFS ribinio sluoksnio viršus (didžiausio ribinio sluoksnio aukščio modelio antžeminis greitis) viršija maršruto keteras (maksimalus plotas virš 300 m, jei didžiausias aukštis didesnis kaip 500 m), sluoksnis nesulaužomas per kalnus: + 1,5 dB už dengiamų keterų dalį. Tai IT9GSF stebėjimas iš Sicilijos angos į Vokietiją su palankiomis Tirėnų.

Lygiai arti jūros. Su NOMADS šaltinis programa taip pat parsisiunčia paviršiaus temperatūrą (ant jūros yra SST), temperatūra ir drėgmė 80 m ir sluoksnis 30-0 hPa virš žemės. Jūros taškuose (modelio greitis mažesnis nei 5 m) šie lygiai pridedami prie profilio, pirmojo slėgio lygio, kad būtų galima matyti 100-200 m skersmens ortakį, kurio slėgio lygiai neišsprendžia. Žemėje nenaudojama: nakties ir dienos sluoksniai dar negalioja. Open- Meteo suteikia tik paviršiaus temperatūrą.

Garavimo vamzdynas. Nuo SST, nuo temperatūros ir drėgmės iki 2 m apskaičiuojamas δ aukštis garinimo konduito su neutraliu logaritminio profilio (kaip Paulus ir Jeske modelis, be stabilumo korekcijos): oras į vandens plaukus yra prisotintas SST (98% druskos), todėl

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

apribojamas nuo 0 iki 40 m. 144 MHz gaudyklei užtektų apie 180 m (Kerr), tada 144 MHz garavimo ortakis nedaug sustiprėtų; iš 432 MHz į viršų, su žemomis antenomis jūroje, daug (11 bis punktas). Įveskite parabolinę lygtį ir eilutėje Pataisymai 1.3.2.

Dienos laikas (apsilankymas). Programa apskaičiuoja saulės aukštis kiekviename taške. Dieną nuo dienos žemėje, kai saulė viršija 15 ° ir ribinis sluoksnis viršija 800 m / s arba vėjas viršija 5 m / s, įspėja, kad žemės kanalai yra performuotas; naktį, saulė iki -3 °, vėjas iki 3 m / s ir ribinis sluoksnis iki 300 m, įspėja, kad su erene dangaus galima atlikti švitinimo, kuris patenka po saulėtekio. Tik ne jūroje. Kol kas jie pastebimi, o ne skaičiai: gruodžio mėn. patvirtinimas neturi pakankamai vasaros dienų jiems kalibruoti. Tai yra du dalykai, kuriuos autorius laiko svarbiais, nuo kasdienio stebėjimo.

Normalus profilis CRPL (alternatyva). Vietoj 40 N / km nustatytas normalus sumažėjimas atitinka eksponentinę etaloninę atmosferą CRPL: N (h) = N · e ^ (− c · h), su − ΔN pirmame km = 7,32 · e ^ (0,005577 · Ns) (Bean and Thayer 1959). Su šlapiu oru (Ns aukštas) normalus yra stabilesnis ir tarnauja stipresnis gradientas duoti pelną; aukštyje jis yra saldesnis. Pasirodo blogai, kol patvirtinimas sako, kad padeda.

## 9 quater. Kontrastas oro ir jūros: Adrijos (nuo 1.3.3)

Radijo bangos nejaučia jūros dugno: jos jaučia oro ir vandens paviršiaus kontrastą. gylis svarbus, nes jis nusprendžia, kaip greitai jūros temperatūra atitinka oro temperatūrą.

Adrijos jūra yra žema. Vidutinis gylis yra apie 250 m, tačiau šiaurinis baseinas retai viršija 100 m, o Triesto įlanka išlieka žemiau 25 m; tik į pietus nusileidžia daugiau nei 1200 m. Taip plonas vandens sluoksnis per kelias dienas šildo ir aušina, o per kelias savaites - Tirėnų. Yra trys tipiškos situacijos:

1. Pavasario ir vasaros pradžioje, palanki. Jūra vis dar šalta net Alpių ir Po upių gėlo vandens atžvilgiu; ji iš lygumos ar Balkanų pasiekia karštą ir sausą orą. Karštas oras virš šalto vandens - tai jūros atstatymas (pakėlimo vamzdynas) - tai klasikinė angų tarp Italijos, Slovėnijos ir Kroatijos būklė.
2. Ruduo ir žiema su bora, nepalanki. Šaltas oras virš šiltesnės jūros: žemasis sluoksnis tampa nestabilus, maišomas ir nutrūksta vamzdynas.
3. Po boro. Tik todėl, kad jūra yra žema, boras per kelias dienas ją šiek tiek išlygina. Jei tada įvesite anticikloną su karštu oru, oro ir jūros kontrastas yra stiprus ir kanalas yra stipresnis nei įprasta.

Adrijos jūra taip pat yra uždaras kanalas tarp Apeninų ir dinastijos, mažiau nei 200 km pločio: jūros sluoksnis lieka uždaras, o maršrutai išilgai ašies (Apulia- Venice- Trieste, apie 700 km) lieka visi ant jūros, geriausia sąlyga ilgą konduit.

Ką programa apskaičiuoja. Ant jūros taškų, su oro pataisas ir langelį "Kontrasto aria- mare":

| Sąlygos | Korekcija |
| --- | --- |
| Galima temperatūra 925 hPa (arba 950) virš 4 K SST |  |
| SST 7 K | + 2 dB |
| su oro drėgme 925 hPa (virš 80%) | - 0,5 dB už šias priemokas, |
| atvėsinta jūra 1,5 ° C ar daugiau per 72 valandas prieš, su palankiu kontrastu |  |
| šiltesnis oras 2 m esant 2 ° C (maišymas) | - 1,5 dB |
| 4 ° C šiltesnė jūra | - 3 dB |

Bendra pataisa išlieka nuo -3 iki + 3 dB, o be vamzdyno prieaugis lieka po geltonu stogu. Ribos yra laikinos: standartinėje atmosferoje potenciali temperatūra iki 925 hPa viršija jūros maždaug 2-3 K, tada 4 K jau rodo atvirkštinę.

SST atmintis. Modeliai išlaikyti jūros temperatūrą beveik pastovus prognozavimo metu. Neseniai sumažėjimas yra gautas iš trijų dienų prieš analizę (Open- Meteo, tik paviršiaus temperatūra, tik jūros ląstelių): daugiausia 72 valandos prieš atėmus dabartinę vertę. Jei paslauga neatsako, atminties premija netaikoma.

Ribos. Modelių žemiau kranto ir viršutinėje Adrijos jūros yra šiurkštus SST; šaltas rašiklis po, pavyzdžiui, yra išspręsta blogai. Batiometrija neįeina į apskaičiavimą: šaltiniai visada suteikia SST, kuris jau apibendrina jūros dugno poveikį. Oro ir jūros kontrastas iš dalies sutampa Misme stabilumo pabaigoje (§ 9 bis); dėl šios priežasties premijos yra mažos. Ribos bus eiti tarate su vietoje koridorių ir QSO per Adrijos jūros.

## Devyni kvininiai. Negilus oras: šaltas oras ant žemės, šilta jūra ir kablys iki aukščio sluoksnių (nuo 1.6.0)

GFS yra maždaug 25 km ir kelių lygių šalia žemės: ji nemato šalto oro, kuris susidaro ramybėje ir ramioje naktį aplink stotį, nei tikrasis skirtumas tarp oro ir jūros palei pakrantę. Naudojant langelį "In- sound Method (ICON / AROME, METAR)", maršruto apskaičiavimas reikalauja kažko daugiau.

Duomenys. Tuo du kraštutinumai ir 2-4 tarpinių taškų (pagal ilgį) programa klausia Open- Meteo bauda Knit modelius, nuo labiausiai pabaigos iki plačiausio: AROME HD di Météo-France (1,3 km, Prancūzija ir Korsika), ICONE-2I di ItaliaMeteo-ARPAE (2,2 km, Italija), ICON- EU del DWD (7 km, Europa). Tai užima temperatūrą iki 2, 80, 120 ir 180 m, rasa, vėjas iki 10 m, paviršiaus temperatūra (ant jūros yra SST) ir slėgis. Artimiausias oro uostas yra METAR (aviationweather.gov, NOAA), jei jis yra ne toliau kaip 40 km, o aukštis mažesnis kaip 200 m: stebima temperatūra ir rasa ties stoties dalimi (-6,5 K / km ir -2 K / km), vietoj modelio 2 m atstumu. Duomenys saugomi 30 minučių; istoriniais atvejais jie neprašo.

Šaltas oras iki žemės kraštutinumų. Su specifinė drėgmė 2 m laikomas pastovus (atsargi hipotezė), programa apskaičiuoja lūžio gradientas tarp 2 m ir aukščiausio esamo lygio (180, 120 arba 80 m) ir, jei M lašai, deficitas ir didžiausias įstrigęs bangos ilgis (Kerr).

| Būklė ekstremalių (antena viduje sluoksnis) | Korekcija |
| --- | --- |
| inversija (karšto oro bent 1 K) su žemės kanalu, kad spėja juostą | + 3 |
| inversija su viršutiniu lūžiu (dN / dh ≤ − 79 N / km) |  |
| Antena už atbulinės eigos arba be atbulinės eigos |  0  |

Bendra šių dviejų kraštutinumų suma yra daugiausia + 4 dB. Esant 144 MHz dažniui, 100-200 m nuokrypis retai fiksuoja juostą (tai užtikrintų didelį jos trūkumą): paprastai ji tik sustiprina lūžį. Laikinos vertės, kalibruojamos taškais.

Karščiausia jūra ore. Žiemą, ant kranto kaip Tirėnų pakrantėje, jūra (16- 17 ° C) dažnai yra šiltesnis nei oras (10- 12 ° C). Šaltas oras virš karšto vandens šildo iš apačios, tampa nestabilus ir maišo: jūrų takų vamzdžiai išnyksta į žemę ir garavimo. Aukščio sluoksnis išlieka (pvz., 950- 925 hPa posidence reverse). Dėl šios priežasties nuo 1.6.0, oro-jūros baudos § 9 quater (− 1.5 ir − 3 dB) galioja tik sluoksnių netoli žemės; sluoksnis su pagrindu daugiau nei 150 m nuo žemės nieko nėra pašalintas tiek žemėlapyje ir apskaičiuojant maršrutą. Skaičiuojant gydo mesti orą - jūra ateina iš puikių modelių, ir rezultatas sako, kad tai aiškiai: "šiltesnė jūra oro 6 ° C: ant jūros takų oras yra maišomas, nieko nešamas į žemę ir garavimo; skaičiuoja tik sluoksnis aukštyje".

Aš prie aukšto (kritinis kampas) sluoksnis. Aukštas sluoksnis atneša tik signalą, kuris gali įeiti. Horizontali šalis nuo antenos pasiekia Δ metrą aukštesnį, o jos kampas yra apie Δ (2Δ / ae), o ilgis - apie 8500 km; ortakis jį išlaiko, jei kampas neviršija kritinio kampo ^ (2 · trūkumas · 10 − 6). Didžiausias atstumas tarp antenos ir sluoksnio:

Δmax = ae · deficient · 10 − 6 maždaug 8,5 m kiekvienam M deficito vienetui

20 M trūkumu laikomas signalas, jeigu antena yra maždaug 170 m atstumu nuo sluoksnio pagrindo. Skaičiavimas atliekamas dviem taškais Δmax: visos sekcijos sankaboje (§ 10) sankaba įskaičiuojama tik už Δmax (po 3 dB + 1 dB kiekvienam 10 m daugiau); dalinėje sankaboje stočių faktorius yra 0,3 + 0,7 · Ω (fT · fR), su f = e ^ (− (distrong- Δmax) / 200 m). Jei nė viena iš dviejų antenų nepatenka į sluoksnį, rezultatas rodo jį: silpnas sujungimas, neįmanomas atsidarymas, nebent sluoksnis nusileidžia į pakrantę arba su antena aukštyje (žr. "kalnų kelias", § 10 bis).

Rezultato "vietinis metodas" rodo naudojamus modelius, METAR, dviejų kraštutinumų atkūrimą, pašalinimą iš jūros ir sujungimą. Dėžutė gali būti išjungta, kad grįžtų prie 1.5 skaičiavimo.

## 9 sex. Radijo užtvindymo tikimybė (nuo 1.7.0)

GFS turi kelis lygius netoli žemės (2 m, tada 1000, 975, 950, 925 hPa): 30-100 m konduit dažnai patenka tarp dviejų lygių ir profilis nėra išspręsti. Lyginant su radijo bangos metais su GFS archyvu matyti, kad GFS reaktyvumo gradientas tarp žemės ir vien 100 m atpažįsta vamzdynus tik geriau nei atveju (AUC 0,58). Daug geriau jie padaryti kitų dydžių, kad GFS suteikia geras.

Mokymo duomenys. 13 297 radijo bangos (00 ir 12 UTC) iš 22 stočių Viduržemio jūros (IGRA v2 archyvo NOAA, gruodis 2021 - lapkritis 2022): praktika jūros, Trapani, Decimomannu, Grottaglie, Udine, San Pietro Capofiume, Cuneo, Ajaccio, Nîmes, Madridas, Murcia, Palma de Mallorca, Zadar, Atėnai, Salonikai, Heraklion, Kipras, Isparta, Algiers, Tunis, Marsa Matruh. Kiekvieno tyrimo metu per pirmuosius 500 m (dN / dh ≤ − 157 N / km tarp dviejų lygių) ieškoma kondueto: 34% atvejų - ant žemės (pagrindas mažesnis nei 50 m) - 23%, 11% didesnė. To paties taško ir tuo pačiu metu GFS ateina iš Open- Meteo, su tais pačiais kintamaisiais, kad programa parsisiunčia.

Kintamasis. Modelis atrodo taip: N nuolydžiai 0- 100, 100- 300 ir 300- 500 m (citata apskaičiuojama nuo žemės kaip likusios programos); temperatūra ir drėgmė 2 m; vėjas 10 m; skirtumas tarp oro 2 m atstumu nuo paviršiaus (ant jūros SST); inversija ir drėgmės šuolis tarp 2 m ir pirmojo lygio virš žemės 975, 950 ir 925 hPa, ir to lygio aukštis; Naudingiausia yra drėgmės šuolis, temperatūra 2 m, šiltesnis arba šaltesnis oras paviršiaus ir reverso.

Modelis. 200 seklaus apsisprendimo medžių rinkinys (gradiento didinimas) kiekvienu iš trijų atvejų: atliktas bet, ant žemės, iškeltas. Medžiai yra parašyta programoje kaip lentelės (nėra išorinės bibliotekos, ji taip pat veikia Windows 7). Pasitikrinkite pusę mėnesių, praleistų baigus mokymą:

| Metodas | AUC | CSI Best |
| --- | --- | --- |
| Tik gradientas GFS 0-100 m (kaip anksčiau) |  0,58  |  0,34  |
| radijo bangų modelis, vykdomas bet |  0,78  |  0,45  |
| modelis, tik žemės ortakiai |  0,73  |  —  |
| modelis, tik aukštos ortakiai |  0,83  |  —  |

Išeinant iš visos stoties vienu metu (vietos be radiozondų atveju) AUC lieka 0,68-0,89 beveik visur: salos ir pakrantės 0,68- 0,75 (Ajačo, Kipras, Heraklionas, Palma), Italija ir Adrijos jūros 0,79- 0,85. Ji neveikia Anatolijos interjere (Smirne, Isparta, 0.5): už Viduržemio jūros pakrantės klimato ribų vertę reikėtų vertinti atsargiai. Modelis, išmokytas naudoti ERA5, o ne radijo bangomis, buvo blogesnis (AUC 0,67) ir nėra naudojamas.

Naudojimas apskaičiuojant. Tikimybė apskaičiuojama kiekviename tinklelio taške ir visame maršrute. Rezultato "konduito tikimybė" linija rodo maršruto, ant žemės ir virš jos vidurkį ir klimatologinį dažnį (34%).

Su "Tikimybė konduit pelnas (pabandyti)" Detalės tikimybė taip pat patenka į pelną, tik tada, kai GFS profilis dar neturi visą arba minkštas ortakio, kuris spėja juostą:

| Tikimybė | Korekcija |
| --- | --- |
| daugiau kaip 34% | nuo 0 iki + 4 dB (100% → + 4 dB) |
| mažiau nei 34% | nuo 0 iki − 2 dB (0% → − 2 dB) |

Be konduit išspręsti prieaugis lieka po geltona stogo (16 dB).

Nes dėžutė išjungta. 2022 m. balandžio mėn. dekoduose FT8 (14 pastraipa) nei vien tikimybė, nei korekcija neskiria darbo dienų nuo palyginimo dienų. Vidutinė tikimybė gauti maršrutus buvo mažesnė atidarymo dienomis nei dvi savaitės: AUC 0,38 bet ortakio, 0,36 aukščiau. Be to, visų išbandytų variantų (+ 4 / - 2 dB, + 6 / - 3 dB, tik papildomas, tik didesnis) atstumas sumažėja nuo 0,53 iki 0,50-0,52. Modelis atpažįsta radionuklidais matuojamus ortakius, beveik visada žemus ir dažnai virš žemės, o ne 144 MHz angas šimtuose jūros kilometrų. 2021 m. gruodžio mėn. pabaigoje dar reikia atlikti šio atvejo bandymą. Iki tol duomenys yra tik informacija.

Tyrimas ir scenarijų, kad gamina medžius yra įrankiai / tinklai (studija. py).

## 10. Visas maršrutas

Jei sluoksnis fiksuoja juostą ne mažiau kaip 80% naudojamos frakcijos ir stotys nematomos, taip pat apskaičiuojamas nutrūkimas vamzdyne: laisvoji erdvė ir antenų sujungimas (3 dB, jei jos yra tinklo viduje, daugiau, jei jos yra aukščiau ar žemiau), liekamasis silpnėjimas γd = 5 · 10-5 · ae · f ^ (1 / 3) dB / mrad ITU- R P452. Jei jis yra mažesnis nei nuostolių be tropos tampa tikėtinas nuostolis. [6]

Juosta išlieka kondute tik tuo atveju, jei jos bangos ilgis neviršija λmax = 2 ^ 2 · (2 / 3) · ^ (ΔM · 10 − 6) · d (Kerr, eq. 17 [11]). Dėl to paties sluoksnio gali gaudyti 23 cm ir 70 cm, bet ne 2 m. Tačiau riba nėra neto: Kerr įspėja, kad net bangos kelis kartus ilgiau kenčia nuo tinklo daug, ir Hepburn ir VHF / UHF DX Knyga kalbėti "sferored" kraštai ir "atleisti" ortakiai. Nuo 1.3.1 programa naudoja minkštą jungtį: jei λmax yra tarp λmax ir 3 · λmax, prieaugis palaipsniui pereina nuo 15 dB (λ = 3 · λmax) iki viso konduit prieaugio (λ = λmax), o koeficientas s = (λmax / λ − 1 / 3) / (2 / 3). Tokiu atveju latako spalvos yra leidžiamos. Maršrute esantis žurnalas ir Meteo linija nurodo taškus su minkštu ortakiu.

## 10 bis. Via Monte

Kai korespondentas yra uždarytas už horizonto, programa siekia geriausia kryptimi nustatyti antenos: apšviestas nuolydis plinta signalą kaip radaro taikinys. Jis daro horizonto apskritimą kas 5 (išskyrus ± 15 ° aplink korespondentą) ir kiekviena kryptimi trunka apšviestą horizonto tašką, virš 100 m ir 1-60 km. Greitas įvertis (laisva erdvė, bitų konversija ir 10 dB kiekvienam horizonto lygiui nuo difuzoriaus iki korespondento) pasirenka 4 perspektyviausius, ne mažiau kaip 15 ° vienas nuo kito; kiekvienam:

- 1, stotis → reljefas, laisvoje erdvėje;
- apdoroja 2, reljefo → korespondentas, apskaičiuojamas taip, tarsi reljefo perduodama iš 10 m virš viršaus, su ta pačia prognoze (be parabolinės lygties);
- konversija į bistatinę radarų lygtį, kai bangos ilgis - σ0 · A, σ0 = − 15 dB (kalnų pokalbis VHF / UHF), o plotas, apšviestas R1 spinduliu (iki 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

"Rekomenduojamo taško" linija nurodo geriausio maršruto azimuto, jei jis kainuoja mažiau nei tiesioginis. 144 MHz, kai greitis 20 km ir 15 ° gylis, kalnų kelias kainuoja apie 45 dB daugiau nei vien tik 2 maršrutas: tai vyksta tik tada, kai tiesioginius skrydžius uždaro gretimos kliūtys. Apskaičiavimas yra bendrasis (± 10 dB), ypač σ0 atveju.


Be nuostolių kalnų (variantas, nuo 1.3.2). Su "Via monte be nuostolių iki kalno" dėžutė kritimas tarp stoties ir difrakcijos taško yra laikomas nulinis: tai kaip vedimas stoties viršuje (antena 10 m virš taško, ta pati galia, antena ir kabelis). Tada horizonto turas pasirenka tašką su labiausiai laisvo horizonto link korespondento (pariteto, aukščiausias) ir rezultatas rodo maršrutą nuo taško iki korespondento, su signalu ir S / N, šalia viso difuzijos. Tai optimistinė riba: sako, jei kryptis atsidaro, kai kalnas kelia signalą gerai, arba kur eiti nešiojamas. Kiekvienas taškas yra pateiktas su ten- simbolių.

## 10 ter. Įėjimas į tolimą jungtinę

Jei tinklas, kuris spėja juosta prasideda toli, už stoties horizontą, signalas turi atvykti. Programa atneša signalą į atspirties tašką, viduryje tinklo, difrakcijos: palei Copernicus profilį GLO- 30 ieško krašto su aukščiausiu Fresnel parametru (ITU- R P.526), su lygiavertės žemės patinimas,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

daugiau silpninimo dėl viršaus kreivio (suapvalinta kliūtis, P.526- 16 § 4.2), kai R spindulys nuo "Copernicus" GLO- 30 dirvožemio iki ± 1 km nuo krašto,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(m · n > 4 yra rekomendacijos 34b forma). Barsis (NBS, 1963) matuojamas trijuose ilguose maršrutuose už kalno (Kolorado, Aliaska, Europa) vidutiniai nuostoliai 10-20 dB didesnis nei idealus kraštas Fresnel- Kirchhoff: apvalinimo paaiškina daug (Barsis ir Kirby, 1961: Pikes Lead su maždaug 11,5 km spinduliu). Rezultatas lyginamas su difrakcijos ant lygaus sferinio dirvožemio; tai blogiausia. Tada signalas sklinda vamzdyne: laisva erdvė visame maršrute, P.452 liekamasis silpninimas vamzdyno dalyje ir atitinkamo sujungimo (3 dB viduje, 1 dB kas 10 m išorėje). Jei šis nuostolis yra mažesnis už tikėtiną nuostolį, jis tampa mechanizmu ("elgesys (difrakcijos būdu)"). Tai yra autoriaus prielaida apie Italijos geografiją: su šalia esanti kliūtis gerokai žemiau linijos, yra neigiamas ir įėjimo išlaidos mažai; su nugaros priekinės išlaidos 15- 30 dB.

## 10 kvartalų. ITM (Longley-Rice) ir produkcija iš ortakio

Nuo 1.3.2 programa yra Nereguliarus Terrain modelis 1.2.2 NTIA / ITS (Longley ir ryžiai, ESSA ERL 79- ITS 67, 1968; Hufford, Longley ir Kishey, NTIA 82-100, 1982), išverstas į C # pagal oficialų JAV vyriausybės kodą, kuris yra laisvas nuo teisių. Vertimas suteikia tuos pačius numerius kaip ir originalas: automatinis kompiliavimas kiekvieną kartą palygina jį su NTIA C + + kodu penkiais bandymų atvejais (žemiau 0,01 dB).

ITM apskaičiuoja normalios atmosferos praradimą realiame profilyje Copernicus GLO- 30: matyti atspindys nuo žemės, difrakcijos (spigolis ir sferinės žemės pasverti dirvožemio šiurkštumo Δh, tai yra tarp 10-90 ° procentilės kvotų aplink mažiausio kvadratų tiesia) ir troposcatter skirtumas. Žemės reaktyvumas sumažinamas iki vidutinės maršruto dalies, $N_s = N_0\,e^{-h/9460}$, ir nulemia atitinkamos žemės išlinkimą,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

Programa naudoja radijo klimatą pasirinkto maršruto, kaip § 10 sex (iki 1.3.4 visada vidutinio jūros, su N0 320 ant žemės ir 350 ant jūros), su N0 iš vidutinio reaktyvumo vietoje (dirvožemio εr 15, Bendrijoje 0,005 S / m; jūros εr 81, 5 S / m), horizontalus poliarizacija ir kintamumas per tam tikrą laiką be vietos (profilis yra žinomas). Tai rodo, kad nuostoliai viršijo 50% laiko ir vieną, kad jūs turite 10% ir 1% geriausio laiko. ITM nemodeliuoja kanalų: jo kintamumas laikui bėgant yra statistinis, priklausomai nuo klimato. Jis naudojamas kaip antras bazinio lygio apskaičiavimas šalia P.452; skirtumas tarp šių dviejų suteikia netikrumo idėją.

Antrasis naudojimas yra galutinis ruožas po vamzdyno, kuris baigiasi prieš atitinkamą. Išvykimo taške virtuali antena įrengiama įpusėjus vamzdynui, o ITM apskaičiuoja iki atitinkamo tarpo, kaip laisvos erdvės perviršis 50% laiko. Bendras nuostolis yra

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

čia TX yra antenos sujungimas (3 dB viduje, 1 dB kas 10 m išorėje), jei kanalas prasideda netoli, priešingu atveju 10 ter difrakcija. Tai yra riba, kad autorius davė save: tęstinumo sluoksnio plius, daugiausia, likutinis silpninimas. Jei jis yra mažesnis už tikėtiną nuostolį, jis tampa mechanizmu ("elgesys (išėjimas ir galutinis išėjimas ITM)").

## 10 quinquies. Sustiprinimas: salų, sąsiaurių ir jūros nestabilumas

Pavyzdys nuo Neapolio įlankos (Anacapri, JN70CN) iki vakarinės Viduržemio jūros dalies rodo, kur maršrutai per salas:

| Paskirtis | Azimutas | Kur jis kerta salas | Kliūtys |
| --- | --- | --- | --- |
| Barselona |  279°  | į šiaurę nuo Sardinijos (Gallura) iki 41,05 ° šiaurės platumos, nuo 420 iki 490 km | apie 30 km į pietus nuo Bocche di Bonifacio; apie 20 km nuo linijos |
| Bocche di Bonifacio |  282°  | beveik 41,3 ° šiaurės platumos | apie 11 km |
| Marselis |  296°  | Centrinė Korsika 42,2 ° šiaurės platumos | kalnai iki 2700 m: iki 2 km |
| Valensija, Balearų salos |  260–265°  | Centrinė Sardinija | Vidiniai atlaidai |

Barselonoje pakanka nustatyti 282 °, o ne 279 ° tašką, nes ašis eina iš burnos: 3, viduje įprasto jagi spindulių.

Ar burnos neaiškios? Žemiems ortakiams, mažesniems nei keli šimtai metrų, taip: salos užtvindytos, o virš žemės, dieną kaitinimas nutrūksta. Pati straita yra pakankamai plati: apie 11 km, nuo pirmosios zonos Fresnel mažiau nei vienas kilometras iki pusės iš 1000 km maršruto 144 MHz. Problema yra oras. Moutai yra vėjo piltuvas: liesos ir mistral paspartinti ir pašalinti žemą sluoksnį. Dažnai ištrauka yra atvira kaip geometrija, bet sutrikdyta kaip atmosfera. Su pastovus anticiklonas ir mažai vėjo gali būti gera ištrauka.

Žemės ir jūros skirtumai. Jie skaičiuoja. Dėl Tirėnų pakrantėje suformuotas konduit nutraukiamas: signalas ateina iš tinklo (po išėjimo, § 10 quater) ir turi grįžti į kitą konduit ant Balearų jūros, mokėti vėl sukabinimo. Virš 1500 m aukštyje esantys vamzdynai kerta Gallura nesuvokdami jos; centrinei Korsikai šis reikalavimas netaikomas.

Praktikoje: jei maršrutas kerta kalnuotą salą, pabandykite tam tikru laipsniu koreguoti link laisvosios jūros ruožo, bet nesitiki keliu su stipriu vėju siauroje.

## 10 sex. TN101 radijo klimatas ir laiko kintamumas (nuo 1.3.5)

TN101 § 10 [25] apibūdina, kaip maršruto praradimas už horizonto skiriasi per ilgą laikotarpį aplink medianą, su skirtingomis kreivėmis pagal klimatą: Y (q) funkcija rodo, kiek dB nuostoliai sumažėja per Q% geriausio laiko. ITM yra tos kreivės septynių klimatų. Klimatas labai svarbus: jūroje vidutinio jūros klimato, 144 MHz, per 10% laiko, kurį uždirbate daug daugiau dB, nei žemėje žemyninio klimato, nes ortakiai yra dažnesni.

Programa nebereguliuoja klimato: ji pasirenka jį kiekvienam vidutinio taško, todėl ji veikia visame pasaulyje, o ne tik Europoje. Parsisiųsti iš Open- Meteo [26] trejų metų dienos vertes ERA5 reanalysis (temperatūra, drėgmė ir dirvožemio slėgis, lietus) už 0,5 ° vidutinio taško ląstelių, vieną kartą; vertės lieka duomenų / CLIMA. Dirvožemio atkūrimas

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

kiekvieną dieną, tada metinis vidurkis ir nuokrypis tarp mėnesio vidurkių, vidutinės drėgmės ir metinio lietaus. Šios taisyklės atitinka TN101 10.2 punkto klimatų aprašymus; ribos tarp vieno klimato ir kito yra autoriaus kriterijus:

- daugiau kaip 60 ° platumos: žemyne ( TN101 neturi polinio klimato kreivių);
- mažesnis nei 250 mm lietus per metus, o vidutinis drėgnis mažesnis nei 50%: dykuma (N tipinis 280);
- 20 ° nuo pusiaujo, N - ne mažiau kaip 350 ir nuokrypis iki 30: pusiaujo (Ns tipinis 360);
- per 32 ° ir ne mažiau kaip 60 ekskursija: subtropinis kontinentinis, tai yra, monsoons (tipiškas ekskursija 60-100);
- 10-32 °, kai N yra ne mažiau kaip 340: povandeninis laivas (tipinis - 370);
- abu jūroje esantys horizontai, virš 20 °: jūros dugnas jūroje (tai TN101 apibrėžimas);
- ekskursija iki 30 prie jūros (jūra maršrute arba vidutinė drėgmė ne mažesnė kaip 75%): vidutinio klimato jūra žemėje;
- kitaip vidutinio žemyno (tipiškas ekskursija 20-40).

N0 ITM yra vidutinis sumažintas iki jūros lygio, N0 = Ns · e ^ (h / 9460). Be tinklo jūs naudojate rezervinę taisyklę su platuma ir jūros frakcija, ir linija sako, kad tai.

Bandymai su duomenimis ERA5 2023- 2025: Capri Ns 339 su ekskursija 45 (kontinentinis temperated sausumoje, jūros temperate ant jūros, kai abu horizontai yra jūroje); Londonas 327 ir 16 Vienna 319 ir 24 Abidžanas 381 ir 11 (pusiaujas); Majamis 365 ir 36 (subtropinis vyras); Delhi 337 ir 82 (subtropinis kontinentinis); Riad 278 ir 37, 90 mm lietaus (dykuma). Čilėje: Antofagasta 341 ir 19 (subtropinė siūlė: Atakamos pakrantė, beveik nekintama Ramiojo vandenyno inversija), Calama 232 ant žemės, 2257 m, 14 mm lietaus (dykuma), Valparaíso 331 ir 11 (grūdinta žvaigždė), Punta Arenas 313 ir 5 (grūdinta siūlė).

Linija "Radijo klimatas ( TN101)" rodo klimatą, priežastis, N su puse ekskursija ir Y: kiek dBs uždirbti 10% ir 1% laiko ir kiek prarasti 90%. Tai yra ilgalaikiai statistiniai duomenys ir lieka atskirti nuo prognozavimo: laukiamas nuostolis po laiko šiandien su GFS profilius, ir susumuoti du kartus tas pats nenormalus dauginimas.

## 10 sepijų. Spindulių numatymo ir tikrinimo patikimumas (nuo 1.4)

Patikrinimas radionuklidais. GFS mato ortakiai mažiau nei atrodo: jos vertikali rezoliucija netoli žemės yra maždaug dešimt metrų, ir atvirkštinės sluoksnis dažnai plonesnis. Norėdami sužinoti, kiek pasitikėti šiuo modeliu čia ir šiomis dienomis, programa lygina jį su realiomis artimiausios stoties radijo bangomis, iš NOAA [27] (viešo domeno) archyvo IGRA v2:

- priima iš stočių sąrašo artimiausią aktyvųjį per 600 km (dėl Capri, Mare praktika, ITM00016245);
- atsisiųsti einamųjų metų failą (atnaujinimai kas keletą dienų) ir išlaiko paleistus 00 ir 12 UTC pastaruosius 15 dienų;
- kiekvieno paleidimo atveju reaktyvumo N lygis nustatomas pagal lygį (su rasos taško drėgnumu arba nutrūkimu), lygių, kurie jų neturi, aukštį, prasidedantį nuo stoties aukščio, pirmųjų kilometrų nuolydį ir stipriausią kondutą pagal 3000 m (M, kuris patenka su bent 2 vienetų dalimi);
- parsisiųsdinti iš istorinių prognozių Open- Meteo [15] to paties taško GFS profilius tomis pačiomis valandomis ir analizuoti juos su tuo pačiu kodu prognozės;
- skaičiuoja pastebėtus ortakius, kuriuos matė GFS, trūkstamus ir netikrus pavojaus signalus, ir vidutinį ir kvadratinį nuolydžio nuokrypį.

Patikrinimas atliekamas pirmojo skaičiavimo metu, ne dažniau kaip kas 12 valandų; bylos lieka duomenų / IGRA ir skaičiai skaičiavimo registre. Radiozondas pranešimai iš pasaulio oro tinklo (TMP) turi tik standartinius ir didelius lygius: labai plonas kanalai pabėgti taip pat jiems, ir palyginimas sako, visų pirma, jei GFS yra labai negerai vienaip ar kitaip.

Patikimumas. "Prieinamumo" linija suteikia didelį, vidutinį arba mažą sprendimą dėl numatomo pelno. Tai nėra kalibruota tikimybė, kuri reikalauja metų palyginti su realiomis nuorodomis (§ 14), bet taškų suma, kaip nepriklausomų clues (autoriaus kodas):

| Adresas | Taškai |
|---|---|
| Susitarimas tarp modelių: vidutinis nuokrypis tarp tikėtino nuostolio ir P.452 su ortakiais, parabolinė lygtis, ir tarp bazinio ir ITM | iki 3 dB + 1; daugiau kaip 8 dB -1 |
| Išankstinė prognozė | per 24 valandas + 1; daugiau nei 72 valandos − 1 |
| Gydymo pradžios sluoksnio tęstinumas | ne mažiau kaip 70% + 1; mažiau kaip 30% − 1 |
| Patvarumas sluoksnis kaimyninių valandų | ne mažiau kaip 70% + 1 |
| Radionavigacinė patikra | GFS tik bent 3 kartus iš 4 + 1; mažiau nei 1 iš 2 − 1; klaidingas gradientas didesnis nei 15 N / km − 1 (iš viso ne daugiau - 1) |
| Gyvas patvirtinimas maršrutu (klasteris, PSKReporter, APRS, FM- DX), tik šiuo metu | 1-2 poros stočių + 1; 3 ar daugiau + 2; angos, kurių numatomas prieaugis mažesnis nei 2 dB − 1 |

Didelis nuo 3 balų, vidutinis nuo 0 iki 2, mažas žemiau nulio. Gyvas patvirtinimas skaičiuojamas kaip pora skirtingų stočių, 20 ° nuo maršruto kryptimi, o vidutinis taškas 150 km atstumu nuo linijos, paskutinę valandą su puse. Archyvų atveju (§ 3 ter) nėra nei radijo, nei gyvų patvirtinimų.

## 11. Palyginimas su ITU- R P.452

P.452 linija, kaip ir CSIRO [10] tyrimo metu, taikoma ITU kanalų ir apmąstymų ant sluoksnių metodas (P.452 § 4.5 [6]), kai ΔN mediana yra GFS, o ne klimatologinė, ir p = 20% kaip kalibravimo konstanta. Tai apima empirinio Alf prijungimo praradimą žemiau 0,5 GHz (apie 28 dB iki 144 MHz, 3,532 Tai tik palyginimas: tikėtinas nuostolis išlieka 9 paragrafe.

Iš 1.4: P.452- 18 baigtas ir patikrintas. Palyginimui dabar naudojamas visas pagrindinis metodas P.452-18 [29] (§ 4.1-4.6): laisva erdvė su dujų ir daugiapiločiu, difrakcijos su sferinės žemės ir Bullington profilį ant teisingo lygaus paviršiaus kliūčių, troposcatter, ortakiai ir atspindys sluoksniai, ir jų derinys. ΔN ir N0 yra iš GFS ir vietoje ITU žemėlapių vietoje. Kodas patikrintas oficialiais ITU 3 tyrimo grupės bandymų atvejais (surinktais projekte Py452 [29]): 194 atvejais iki 2 GHz be pagrindo vidutinis nuokrypis nuo bendro nuostolio yra 0,06 dB, didžiausia 0,54 dB; vidutinis difrakcijos koeficientas 0,10 dB, troposcatter 0,002 dB. Tikrinant buvo ištaisytos dvi ankstesnės versijos klaidos: ortakių sujungimo terminas naudojamas MHz dažniu, o ne GHz (apie 60 dB per daug kompensuota kitur), o difrakcijos metu buvo nukrypta nuo jau apribotų lygaus paviršiaus kvotų, kai tam tikruose profiliuose buvo paklaida iki 15 dB.

ITM (§ 10 quater) taip pat buvo lyginamas su NTIA [30] (point- point): penkiuose oficialios bylos skirsniuose dB centui pateikiamos tos pačios vertės.

## 11 bis. Parabolinė lygtis (nuo 1.3.1)

Parabolinė lygties linija yra ketvirtas skaičiavimas, tik palyginimas, padaryta kaip profesinės programos, skirtos ortakiams (PETOL; bangų sklidimo sistema M. Lytaev, MIT licencija): vietoj apskaičiuoti pelną iš sluoksnių, ji veda bangą palei maršrutą su split- žingsnis metodas Furier per modifikuotą M refrakcijos profilis GFS, paimtas iš prognozės arčiau kiekvieno atstumo. GFS lygiai pridėti apskaičiuotus šuoliai potencialių kanalų (apskaičiuojant A, 50 m per pusę sluoksnis). Dirvožemis "Copernicus GLO- 30" įjungia žingsnius (po žeme laukas yra nulinis), dirvožemis yra laidininkas, o antenos spindulys yra Gaussiškas su numatoma anga nuo pelno. Skaičiavimas rodo konduitus, tuos, kurie praranda, difrakcijos ir antenų sujungimo; jis nemato troposcatter, kuris pridedamas atskirai. Kitas yra "profilio atitikmuo": tas pats su standartine atmosfera, kuri yra mažesnė už tą, kurios tikimasi.

Nuo 1.3.2:

- daugiklis yra plačiu kampu, su tikslia laisvosios erdvės faze:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- jūros dugnas ir pakrantės lyguma nulinio aukščio atspindi su Fresnel koeficientą horizontalioje poliarizacijoje, εc = εr − j · 60 · λ · ů (jūros εr = 81 ir ← = 5 S / m; šalis 13 ir 0,006 S / m), aiškiu maršruto kampu:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- jūros šiurkštumas sumažina nuoseklų atspindį pagal Miller ir Brown, su efektyviu aukščio bangų nuo vėjo iki 10 m (σh = 0,0051 · U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- jūroje M profilis apima garavimo ortakį (9 ter pastraipa) su neutraliu logaritminiu profiliu:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Bandymai atliekami naudojant prototipą (10 m antena jūroje, nusistovėjusi standartinė 100-300 km aplinkos temperatūra): su δ = 10- 30 m garavimo ortakiu gaunama 1-3-144 MHz, 8- 37-432 MHz ir 21- 66 dB-1296 MHz. 144 MHz horizontalioje poliarizacijoje jūra atspindi beveik kaip metalas (maždaug 124; η 124; daugiau nei 0,99 iki kelių dešimtųjų laipsnio), o šiurkštumas yra nedidelis: naujasis dugnas keičia keletą dešimtųjų dB; jis daugiau nei 432 MHz.

Ribos: virš žemės vertikalus profilis išlieka toks pat, kaip ir GFS lygių, todėl ploni ortakiai lieka nematomi; žemė laiptais yra apytikslė; spindulis išlieka šeštoje dalyje.

## 12. antenos, signalas ir triukšmas

- Yagi DL6WU: pelnas 9,4 + 7,8 log10 (bum / λ) dBd (2,35 dB dvigubam bumui, DL6WU VHF ryšio priemonės 3 / 1982), plius 2,15 dBi [12].
- EIRP = galia − kabelis + TX padidėjimas.
- Signalas gautas = EIRP - laukiamas nuostolis + RX padidėjimas − RX kabelis. S- metras IARU: S9 = − 93 dBm, 6 dB vienam vienetui.
- Išorinis triukšmas pagal ITU- R P.372 [13]: galaktinis (Fa = 52-23 log f) labiau dirbtinis pagal aplinką (miestas, gyvenamasis, kaimo, tylus kaimo) arba ranka parašyta antenos temperatūra.
- Tsys = Ta + Tpre + [290 (Lc − 1) + 290 (Fr − 1) · Lc] / Gpre iki antenos terminalų (Friis formulė). Nuo 1.3.5 priėmimo stotis visada turi antenos preampą, fiksuotą parametrą: 0,8 dB (Tpre = 59 K) triukšmo ir įgauna 20 dB. Už jų yra kabelis (Lc nuostoliai) ir radijas, kurių pagrindinis Fr triukšmas yra 6 dB. 1 dB kabeliu kabelis ir radijo indėlis krinta nuo maždaug 1160 K iki 12 K: triukšmas nulemia dangų, aplinką ir preampą. 20 dB prieaugis yra tipiškas programos pasirinktas dydis.
- S / N SSB, CW ir FT8 juostų kiekvienu būdu, palyginti su nustatyta riba.
- Laikotarpio tikimybė (nuo 1.3.2): išsisukimas per valandą yra normalus S / N pasiskirstymas apie vidutinę valandinę vertę. Bray (QST, 1961 m. lapkričio mėn., p. 39, Norton 1959 m. kreivėse) suteikia 13,5 dB amplitudę maždaug už 100 mylių, t. y. maždaug 7 dB žemiau ir 7 viršija vidurkį, kuris beveik yra žemiau 100 mylių (nuo 3,5 dB iki 50 mylių); "kietas" kanalas iš biudžeto užima 7 dB. Paimtas ± 7 dB, kaip ± 2Ω: Δ = 3,4 dB per 160 km, proporcingas toliau nurodytam atstumui. Tikimybė, kad laikotarpis viršija kelio ribą yra

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  su normalia pasiskirstymo funkcija: marža 0 dB = 50%, + 3,4 dB = 84%, + 7 dB ("kietoji" Bray marža) = 98%. Ji neapima didesnio modelio neapibrėžtumo.
- Skaitmeniniai būdai: S / N 2500 Hz, palyginti su ribinėmis vertėmis, išmatuotomis esant 50% dekodavimui, be išankstinės informacijos (AP). FT8 -21 dB ir FT4 -17,5 dB baltuoju triukšmu; kai mechanizmas yra tropografinis, slenksčiai naudojami su ištiesinimo "vidutinės platumos sutrikdymu", FT8 -18,6 dB ir FT4 -15,2 dB [21]. B ir C turi tonus 2 ir 4 kartus plačiau ir su mažos Doplerio 144 MHz troposferos, ta pati riba. Lėktuvuose Doppler gali viršyti Q65 -60A (1,7 Hz) tonus: yra geriau 30B arba 15C. JT65A - 25 dB [22]. AP dekodavimas (QSO pavadinimas) FT8 suteikia apie 2 dB papildomą vertę, o Q65 - nuo 1,5 iki 2,6 dB, nes jis negalioja visiems QSO. "− 24 dB" vertės, kurios dažnai nuskaito FT8, yra WSJT-X santykių arba AP dekodavimo riba, o ne 50% riba. Q65 Q65 Q65 [24]

## 13. Atsako ir duomenų laikas

Kiekvienas skaičiavimas matuoja savo laiką: GFS profiliai (tinklas, analizė, privalomas pertraukas 20 s tarp partijų Open- Meteo riba), Copernicus GLO- 30 reljefas (su atsisiuntimo plokštės, 15- 30 MB kiekvienas, tik pirmą kartą), skaičiavimas. Atsakymo laiko linija juos apibendrina; registre eilutės prasideda TEMPI. Atnaujindamas tinklą, registras taip pat praneša apie naudotas GFS lenktynes, kai jos tapo prieinamos ir kiek metų yra duomenys.

Nuo 1.3.2 taip pat galite pasirinkti ICON-2I, Agentūros modelis ItaliaMeteo ir Arpae Italijoje apie 2,2 km, per Open- Meteo (modelis Icoveo arpae ikona 2i, dvi rasės per dieną, 3 dienas). Jis taikomas tik Italijai ir aplinkinėms jūroms ir turi mažiau žemą GFS lygį (1000, 925, 850, 700, 500 hPa): ortakiai aukštyje nėra geresni nei GFS, tačiau smulkus tinklas apibūdina gerai pakrantes, salas ir jūrą 2 m atstumu, tai yra garavimo ortakio. Kintamieji, kurių modelis neturi (strate riba, paviršiaus temperatūra...) pašalinti save iš prašymo. Nuo 1.3.2 automatinis šaltinis naudoja tik NOMADS; Open- Meteo tarnauja, jei NOMADS nereaguoja ir istoriniais atvejais. Su "Atnaujinti pati" langelį (apšviestas kaltės) prognozė yra nekliudoma: atidarymo, kiekvieną naują GFS lenktynes NOMADS (apie 5 valandos po lenktynių metu) ir kai matomas plotas ateina daugiau nei ketvirtį iš tinklelio; daugiausia bandymas kas 15 minučių, niekada su istoriniu atveju.

Prašymai Open- Meteo turi ribas per minutę, per valandą ir per dieną kiekvieno interneto adresą. Atsisiųsti profiliai išsaugomi diske (Dati / cache-gfs) kiekvienai rasei ir kiekvienam modeliui: su tomis pačiomis lenktynėmis, kurios keičiasi kas 6 valandas, taškai, kurie jau atsisiųsti, daugiau neprašo. Su automatiniu šaltiniu jūs pradedate nuo NOMADS ir Open- Meteo tik tarnauti trūkstamų taškų; su Open- Meteo tik, tuo metu ar dienos riba jūs sustoti iš karto ir sako, kai bandote dar kartą. Istoriniai atvejai neišbraukti.

## 14. Modelio patvirtinimas

Prognozė turėtų būti lyginama su realiomis jungtimis. Skaičiavimo žurnalas saugo kiekvieną numerį; programos archyvas saugo skelbimus ir dekodacijas. 432 ir 1296 MHz dažnių juostoje, kur taškų yra nedaug, jiems reikia operatorių ataskaitų: kas prijungė prie tinklo, kuriuo metu, kokiu signalu. Palyginkite daug valandų laukiamas pelnas su išmatuotu signalu sako, jei ribos turi būti perkeltas.

P.452 ir ITM naudojamos bandymų programos yra pradinio kodo įrankių aplanke; ITU bandymų programos turi būti atsisiunčiamos atskirai, nes programa neplatina ITU duomenų.

## Šaltiniai

1. NOAA / NCEP, Global Forecast System (GFS), Global modely at 0.25 °, four rasių per dieną.
2. Open- Meteo, prognozė API (open- meteo. com), Gfs besiūliai modelis, kintamieji slėgio lygio ir lenktynių metaduomenys.
3. "Copernicus" GLO- 30 DEM (ESA; WorldDEM © DLR e.V. 2010- 2014 e © Airbus Defence and Space GmbH 2014- 2018, tiekiama kaip programos "Copernicus" dalis Europos Sąjungos ir EKA), 1-asis lankas, GeoTIFF rėmeliai atvirame "Amazon" interneto paslaugų registre. Rezervas: NASA / USGS Copernicus GLO-30 Terrain Tiles "skadi" of AWS.
4. ITU- R P.453, Radijo refrakcijos indeksas: jo formulė ir refrakcijos data, su skaitmeninių kanalų žemėlapiai (Tyrimo grupė 3, © ITU, asmeninio ir nekomercinio naudojimo).
5. B. R. Bean, E. J. Dutton, Radio Meteorologija, NBS Monograph 92, 1966: Lentelė 6.5 ir § 4.4.
6. ITU- R P.452- 16, prognozavimo procedūros, skirtos įvertinti trukdžius tarp stočių Žemės paviršiuje didesniais kaip 0,1 GHz dažniais: § 4.2 (difuzija), eq. 45 (troposcatter), § 4.5 ir eq. 49 (atlikta).
7. ITU- R P.834, Poveikis troposferos refrakcijos radijo bangų sklidimo.
8. ITU- R P.525, Laisvos erdvės silpninimo apskaičiavimas.
9. ITU- R P.526, Dauginimas difrakcijos būdu: eq. 31 (punčeonas) ir § 3 (sferinė žemė).
10. B. Indermuehle, H. Suzuki, Tropospheric Ducting Prediction based on GFS Model Data at Inyarrimanha Ilgari Bundara, the CSIRO Murchison Radioastronomy Observatory, Publications of the astronomy Society of Australia, 2026 (arXiv 2608.12861).
11. D. E. Kerr, Propagation of Trumpo radijo bangų, MIT Radiation Laboratory Series vol. 13, 1951: eq. 17 ir 18.
12. G. Hoch DL6WU, "Extremely Long Yagi Antennas", VHF Communications 3 / 1982, pp. 130 et seq., fig. 1 (išmatuota 432 ir 1296 MHz pagal bumo ilgį).
13. ITU- R P.372, Radijo triukšmas: galaktinis ir dirbtinis triukšmas aplinkai.
14. NOAA / NCEP, NOMADS, GRIB filtras GFS 0,25 ° laiko (nomads.ncep.noa.gov); WMO GRIB2 formatas, sudėtingas pakavimas su erdviniais skirtumais.
15. Open- Meteo, Istorinė prognozė API (modelio prognozė archyvas nuo apie 2021).
16. LukiBox, TropoLink, troposcatter maršrutų projektavimas su P.617, NBS TN101 ir ITM flanked (GitHub, Apache 2.0 licencija).
17. ITU- R P.617-5, Prognozės metodai ir duomenys, reikalingi horizonto radijo relės sistemų projektavimui, 2019.
18. RSGB, VHF / UHF Handbook; DL2FZN implementation (andi- f / troposcatter on GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Troposferos sklaidos ir atmosferos apytakos", Journal of Research of the NBS 64D, 1960, doi 10.6028 / jres.064d.014: signalas už horizonto (1365 ir 9380 MHz, ant jūros) ir vertikalus judėjimas oro.
20. ARRL Handbook 2022 (99a ed.), § 19.4.3-19.4.4: oro sąlygų ir troposteriškas dauginimas.
21. S. Franke, B. Somerville, J. Taylor, The FT4 and FT8 Communication Protocol, QEX July / August 2020.
22. W3SZ, lėtų skaitmeninių režimų ribos ( JT65, JT9, QRA64) ir režimo pasirinkimas pagal sklidimą, 2019.
23. QST "Pasaulis virš 50 MHz", 2022 m. lapkričio mėn.: 2022 m. rugpjūčio 14-15 d. atidarymas tarp Manitobos ir Kanzaso / Misūrio.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Quick- Start Guide to Q65, 3 April 2021 (wsjt.sourceforge.io).
25. [dėl Pyongyang] H0
26. Open- Meteo, Istorinis Orų API (ECMWF ERA5 apžvalga nuo 1940; Copernicus klimato kaitos paslauga, CC BY 4.0 licencija).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), version 2, NOAA National Centers for Environmental Information, doi 10.7289 / V5X63K0Q (viešasis domenas): duomenų formatas igra2- data- forma.txt ir stočių sąrašas.
28. FM- DX Web serveris (NoobishSVK ir bendradarbiai, licencija GPL- 3.0) ir viešas sąrašas servers.fmdx. Orgai.
29. ITU- R P.452-18, prognozavimo procedūros, skirtos įvertinti Žemės paviršiaus stočių trukdžius dažniais, viršijančiais 0,1 GHz, 2023; 3 tyrimo grupės bandymų atvejai (patvirtinimo pavyzdžiai), surinkti I. Stevanovic, Py452 (GitHub).
30. NTIA / ITS, Nereguliarus terrain Model (ITM) 1.2.2, referencinis kodas ir taškinio bandymo atvejai (GitHub NTIA / itm).
31. ITU- R M.1371, Techninės automatinio identifikavimo sistemos charakteristikos naudojant laiko padalijimo daugkartinę prieigą VHF jūrų mobiliųjų dažnių juostoje.
32. Kystverket (Norvegijos pakrančių administracija), AIS duomenys atidaryti realiu laiku, IEC srautas 62320-1 153.44.253.27: 5631, NLOD licencija.
