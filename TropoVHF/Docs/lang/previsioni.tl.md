# Hulaan ang manwal

> Awtomatikong salin ng Italyano: sakaling may pag - aalinlangan ang giyang Italyano ay may bisa.

Kinakalkula ng task kung sino ang troposfer propagation: isang mapa ng indise sa nakikitang lugar at ang hudyat na ibinigay sa pagitan ng istasyon nito at ng isang kabalitaan. Inilalarawan ng manwal na ito ang bawat datos, kung paano ito kinakalkula at kung alin ang pinagmulan nito. Ang mga numero sa square brackets ay tumutukoy sa mga pinagkunan sa ilalim; sa programa ang bawat datos ng mga resulta ay may komiks (simbolo i) na may parehong pinagmulan at pagtukoy sa parapo.

## 1. Ang kaniyang ginagawa at ginagawa

Ang prediksiyon ng GFS [1, 2] model's vertical temperature at shamity profile ay kumukuha ng reaktibidad ng layer ng hangin sa pamamagitan ng layer at pagtatantiya kung gaano kalaki ang pagtaas ng signal kumpara sa isang normal na atmospera. Sa landas ay idinaragdag ang tunay na lupa (Copernicus GLO-30 [3]), diffraction, troposcatter, ducts at receiver ingay.

Hindi ito isang panukat: ito ay isang tantiya na ginawa sa isang modelo ng lagay ng panahon na may malalayong antas na daan - daang metro. Inihahambing nito ang mga kalagayan (sa ngayon ay mas mabuti kaysa kahapon, 70 cm na mas mabuti kaysa 2 m, ang paggamot na ito ay mas mabuti kaysa riyan), hindi upang garantiyahan ang kaugnayan. Ipinaliliwanag ng Parapo 14 kung paano kukuha ng ebidensiya para patunayan ito.


> " Ang produksiyon ay hindi maaaring gawing pangkalahatan, subalit pinag - aralan may kaugnayan sa lokal na morpolohiya.
> — Volker Grassmann, DF5AI, iniulat ni Flavio Egano, IK3XTV (Propagation on 2 metres)

Ito ang prinsipyong gumagabay sa punto-point na kalkulasyon: ang bawat ruta ay kinakalkula sa lupa nito, na may mga abot-tanaw nito, ang dagat nito at ang mga relief nito; ang mapa ay nagbibigay ng pangkalahatang larawan, ay tumatalakay sa sagot.

## 2. Mga utos ng wika

- Band: 144, 222, 432, 1296 o 2320 MHz (222 at 2320 mula sa 1.5.0). Ginagamit sa mapa at kalkulasyon ang napiling banda. Ang 222 MHz ay isang banda ng tanging Rehiyon 2 (Ameriks). Noong 2320 MHz ang pakinabang sa antena ay ang sa isang yagi habang ang ipinahiwatig na boom (formula DL6WU): para sa isang talinghaga ay inilagay ninyo ang boom na nagbibigay ng parehong pakinabang.
- Ngayon: ang di - inaasahang pangyayari ay nag - aalis ng hula mula ngayon hanggang 72 oras na patiuna, sa loob ng 3 oras.
- Updated premise (viible zone): download ang mga profile ng GFS sa isang grid ng karamihan 240 puntos na sumasaklaw sa nakikitang mapa. Ang grid pitch (0.5° o higit pa) ay depende sa magnipikasyon.
- Stop: Huminto sa pag-download o pagkalkula.
- Mga detalye upang ipakita (tamang panel ng mapa): tatlong antas, Essential, Normal at Complete, buksan ang isang grupo ng mga kahon; ang bawat kahon ay maaaring magbago sa pamamagitan ng kamay. Ang mga kahon ay nasa tatlong grupo:
  - Sa mapa: isolinee del Gain, 3–7 dB (tracting), isobare, thermal inversion, weather signs S ↓ ↑ ↑, correlation surge/pression, sona ng direktang pananaw (parapo 4, 5, 7 at 9 bis). Laging nananatili ang mga kulay.
  - Sa kalkulasyon ng hudyat: lahat ng linya ng kalkulasyon, flat Earth profile, pagkalkula ng log at detalyadong file log.
  - Mga pagtutuwid at live na datos: mga pagtutuwid ng panahon (Misme, reducence), pagkakaiba-iba ng himpapawid-dagat, in-deepth weather (ICON/AROME, METAR), probabilidad ng bridge sa pakinabang (prova), media na may mga batik (corridoi), APRS 2 m jumps at LoRa, lampas sa bundok nang walang pagkalugi (parapo 4 bis, 9 bis, 9 quater, 9 quinquies, 9 sexies at 10 bi).
  - Mahalaga ay mayroon lamang mga isoline, lagay ng panahon at media na may mga lugar; ang Normal ay nagdaragdag ng isobare, inversion, mga weather sign, direktang pananaw, patag na lupa, himpapawid-dagat at APRS; Complete reverse ito. Binabago lamang ng antas ang nakikita mo at kung anong mga pagtutuwid ang pumapasok: ang mga kalkulasyon ay hindi nagbabago.
- Pinagmulan ng datos at makasaysayang kaso: mula sa kung saan nagmula ang profile at kung aling araw ka tumingin (parapo 3 bis at 3 ter).
- Ang aking istasyon at ang katumbas nito: locator, antena, kuryente, kable, ingay (parapo 7 at 12).
- Tuusin ang signal at Takpan sa optika: ang dalawang kalkulasyon sa lupa (parapo 8–13).
- Pagkalkula sa logo: bawat hakbang na may bilang na ginagamit, din sa Data/paghula-calcoli.log file.

## 3. Mula sa GFS data hanggang sa profile

Sa bawat punto ng grid at bawat oras ay binabasa natin ang presyon sa lupa, temperatura at kaumiduhan sa 2 m, hangin sa 10 m, taas ng hangganang patong, ang CAPE at temperatura at halumigmig na may kaugnayan sa 1000, 975, 950, 925, 900, 850, 800, 700, 600 at 500 hPa. Mula 1.3.0 maaari mo ring basahin ang hangin hanggang 850 hPA at ang patayong bilis hanggang 850 at 700 hPA (parapo 9 bi.)

Ang mga antas ay kinakalkula gamit ang pormulang opsometric at ang bertikal na temperatura; ang mga antas sa ilalim ng lupa ay kakaunti. Sa bawat antas:

- N = 77,6/T · (P + 4810·e/T), kasama ang T sa kelvin, P at sa hPa, at sa pamamagitan ng pwersang pwersa ng ITU-R P.453-14, eq. 9, na may EF recision factor (pinamamahala sa opisyal na teksto) [4].
- M = N + 157·h, may h sa km: ang binagong reaktibidad. Kung saan umaakyat ang M ay may isang padaluyan.

## 3 bis. Pinagmulan ng Data

Pinipili ng Date Source menu kung saan galing ang mga profile:

- Automatic (recommended): GFS una mula sa NOBDS [14], ang serbisyo ng NOAA na namamahagi ng modelo: para sa bawat sandali ang programa ay humihingi ng dalawang cutouts ng lugar sa GRIB2 format at binabasa ang mga ito mula sa sarili nito; ang NOMADS ay walang pang-araw-araw na limitasyon, isa lamang sa bawat minuto na iginagalang ng programa. Sa pamamagitan ng malalapad na grid (mula 0.5° hanggang pataas) ay gumamit ng mga files hanggang 0.5° o 1st bawat 3 oras, mas magaan. Ang mga punto na hindi ibinibigay ng NOMADS, o lahat kung hindi tumutugon ang NOMADS, ay nagtatanong ng Open-Meteo [2]. Ang dalawang reperensiya ay nagbibigay ng iisang modelo at iisang pagtakbo, kaya maaari kang maghalo sa iisang grid.
- GFS mula sa Open-Meteo: tanging Open-Meteo, kagaya ng sa 1.2 (sa hangganan bawat minuto ay inaasahan).
- MGA GF mula sa NOAA NOMAD: mga NOMAD lamang. Mabagal na mag-download (dalawang files kada oras, kalahating segundo sa pagitan ng isang kahilingan at ang isa pa ay hindi dapat lumampas sa limitasyon ng NOAA), ngunit hindi nila nauubos ang limitasyong Open-Meteo.
- ICON-EU (DWD) at ECMWF IFES 0.25°, mula sa Open-Meteo: mga modelo maliban sa GFS, na kumakapit sa buong grid at para sa mga ruta. Ang mga ito ay hindi humahalo sa GFS: ang paghahambing ng dalawang modelo sa parehong panahon ay simpleng paraan upang makita kung paano ang paghula ay hindi tiyak. Ang ICON-EU ay sumasaklaw lamang sa Europa; ang ECMWF ay walang lahat ng GFS pressure levels (ang nawawalang antas ng pagtalon) at maaaring walang hangganang layer.

Ang pinagkunang ginagamit ay nakasulat sa linya ng katayuan at sa unang linya ng mga resulta (Data Source), na may ilang puntos na nagmula sa bawat serbisyo at kung ilan ang galing sa cache. Ang disk cache ay pinaghihiwalay ng modelo.

## 3 ter. Makasaysayang mga kaso

Nirerepaso ng Historic Case menu ang isang dokumentadong pagbubukas sa pamamagitan ng Open-Meteo [15] archive GFS na mga hula: ang mapa ay lumilipat sa lugar ng kaso, ang banda ay nagtatakda ng sarili nito at ang panahon ay nagreresulta ng mga dahon mula sa unang araw ng kaso. Sa pamamagitan ng masusing pagsasabi ng Update na i-upload mo ang mga profile ng mga panahong iyon; ang signal na kalkulasyon ay gumagana kung tungkol sa kasalukuyang paghula. Inihahambing nito ang modelo sa kung ano talaga ang nangyari.

Ang unang kaso ay sa 14–15 Agosto 2022 na isinaad sa QST (Nobyembre 2022, "The World Above 50 MHz" [23]): isang pagbubukas sa ilalim ng isang mataas na presyon sa pagitan ng Manitoba at Kansas/Missouri, mula 144 hanggang 1296 MHz halos lahat sa FT8, na may record sa Canada sa 10 GHz ng 1228,56 km sa Q65 at mga signal hanggang 1941 km. Ang ikalawa ay ang pagbubukas sa pagitan ng 29 Disyembre 2021 at 2 Enero 2022 sa Tyrhenian at sa kanlurang Mediterraneo sa 144 MHz, mula sa mga ulat ng IC8TEM: unang pagbubukas sa 29 (hanggang 737 km), mas malawak sa 31 ( IT9GSF – EB5EA 1217 km), malaking pagbubukas sa 1 Enero sa pagitan ng Italya, Sicily at Espanya. Para sa mga mas lumang kaso (hal. Setyembre 2000) ang arkibong Open-Meteo ay walang datos. Sa arkibo ay walang taas ng hangganang patong: doon ang pagtutuwid nito ay hindi kumakapit.

## 4. Ang indise at mga kulay

Sa bawat patong sa pagitan ng dalawang antas ay inihahambing ng programa ang N d drop sa mga stands ng mesa 6.5 ng Bean at Dutton [5]: halimbawa sa pagitan ng 1000 at 850 hPa isang pagbawas hanggang 60 N/km ay normal, mahigit 100 N/km ay super-refraction. Ang isang super-refractive layer ay nagkakahalaga ng 10 hanggang 15 dB ng pakinabang; isang daluyan na sumisilo sa banda mula 20 hanggang 25 dB, ayon sa deficit ng M. Malakas na hangin sa lupa, ang mataas na limitasyong layer at mataas na CAPE ay binabawasan ang pakinabang, dahil inaalis o sinisira nito ang mga patong [5, § 4.4].

Ang kulay ay ang tinatayang pakinabang sa dB, na may tiyak na sukat na pantay sa lahat ng tema:

| Pakinabang | Colour | Kahulugan |
| Sa Ilalim ng 7 dB | Walang sinuman. | halos normal na atmospera |
| 7–10 dB | asul | Patung - patong sa normal |
| 10–13 dB | berde | super-refractive layer |
| 13–16 dB | dilaw | matibay na layer, ngunit walang duct para sa banda |
| 16–18.5 dB | kahel | Napakatibay na suson o napakanipis na daluyan |
| 18,5–21 dB | pula | Conduit Traping Band |
| mula 21 dB | Purpura | Matibay at malalim na daluyan |

Sa pamamagitan din ng display box 3–7 dB zones sa pagitan ng 3 at 7 dB, kung saan may isang bagay na nabubuo ngunit nananatili sa ilalim ng scale, makikita mo sa pamamagitan ng isang light gray point; ang mga kulay ay hindi nagbabago. Ang lugar na natatakpan ng sarili nitong hula at nagpapakita ng pinakamalaking nakikitang pakinabang: kung sa ilalim ng 7 dB ang mapa ay mananatiling walang kulay sapagkat ang atmospera ay halos normal, hindi dahil sa ang impormasyon ay nawawala. Sa panahon ng pag-download ng isang bagong klik sa Update ay hindi ito sumasabad; upang ihinto ito ay top.

Ang mga kulay ay opaque hanggang 82%, kaya't ang likuran ng tema ay nagbabago lamang ng mga ito. Ang locator grid at square na mga pangalan ay idinisenyo sa ibabaw ng mga kulay. Kung saan wala ang iyong hula subalit ang Hepburn o F5LEN ay nagbibigay ng 5 o higit pang mga chess card ay lumilitaw na may kulay ng pinagmumulang iyon.

Ang mapa ang humahatol sa bawat punto. Sa halip ay kinokontrol ng kalkulasyon ng hudyat na ang suson ay nagpapatuloy sa ruta (parapo 9): ang ruta na tumatawid nang napakadilaw ay maaaring magbigay sa iyo ng hindi gaanong maliwanag na mapa.

## 4 bis. Katamtamang hula para sa mga komersiyal: mga pasilyo (mula 1.3.3)

Criteria ng awtor: Ang isang kawing lamang ay hindi dapat gumuhit ng isang padaluyan. Ang isang nakabukod at maikling pagtanggap ay maaaring ang pagsasabog ng isang transiting plane (ang pakete ng APRS ay napakaikli), isang pagbubukas ng ilang minuto o isang pagkakamali, at magbibigay ng "drop-conduct" na kanilang dinadaya. Kinikilala ng programa ang isang pasilyo nang, sa banda ring iyon:

- Di - kukulangin sa 3 pares ng nagsasariling mga istasyon (walang kabahaging istasyon) ang nagtatrabaho sa mga ruta na di - kukulangin sa 300 km;
- ang mga ruta ay magkakahilera: azimut sa loob ng ±15°, katamtamang puntos sa loob ng 150 km mula sa karaniwang axis;
- sa nakalipas na 30 minuto, na ang sinag ay umuulit sa layo na hindi kukulangin sa 10 minuto (persistensiya);
- Para sa mga ARS, ang pagtalon ay mahalaga lamang kung ang parehong pagtalon ay inuulit;
- mula 1.3.4, ang mga ruta sa ibabaw ng 1500 km na pagbilang lamang kung ang sinag ay nagmula sa hindi bababa sa dalawang magkaibang pinagmulan (halimbawa ang PSKReporter at isang kumpol): mula sa isang pinagmulan, hanggang sa mga distansiyang iyon sa 2 m, ay mas madalas na EME, nakakalat na meteor o maling locator kaysa tropo.
- mula 1.3.4, hindi nila binibilang ang mga himpilan "sa mga ray": na sa huling oras ay may hindi bababa sa 5 kabalitaan sa 1000 km na kumalat sa isang tagahanga ng hindi bababa sa 150°. Sa 2 m, ang trope ay direksiyonal; ang isang receiver na "malaya" na magkasama ang Israel, Portugal, Inglatera at Italya mula 2000–3700 km, na kadalasang may positibong mga hudyat, ay halos tiyak na ang dalas na hindi maayos. Sa 17–22/11/2026 I5MZY archive 72% ng residence sa 2 m sa 1000 km ay nagmula sa mga istasyon kaya; sa 22/11 sa 10:53 UTC ay OH6HLH, OZ1ITS, F4LUK, OM8ABC at SP2JLR, at kasama ang filter ang pinakamahabang pasilyo ay bumababa mula 2175 km (regole 1.3.3) tungo sa 615 km.

Pinagmulan: cluster spots (hindi ang mga may markang AS/ACS), PSKREporter sa pamamagitan ng MQTT, ang kanilang QSO at WSJT-X/JTDX/MSHV decodings, at APRS ay tumalon sa 2 m at LoRa 433/868 MHz.

APRS: 2 m at LoRa. Ang APRS-IS ay nagbabasa-lamang na programa (rotate. aprs2.net, filter sa Europa) at kumukuha ng radio jumps sa pagitan ng mga kilalang istasyon ng lokasyon (sorgente → dispueater → IGate), tulad ng VHF map ng DXView at APRS PropView (RF-YVY, Apache 2.0). May halaga ang tatlong banda: 2 m, LoRa 433 MHz (bandang pasilyo 432) at LoRa 868 MHz (corridoi na may bilang na 1296: isang padaluyan na nagdadala rin ng 868 MHz na pinakamataas na frequency). Ang banda ay mula sa talaang LoRa tocal (aprs-deviceid) at mula sa mga frequency o salita sa komento; ang pagtalon ay may bisa lamang sa pagitan ng dalawang himpilan ng parehong banda.

Ang maselan na punto ay ang mga aktibong umuulit: isang signal na natatanggap sa 500 km ay maaaring dumating na may dalawa o tatlong mga daglat na pang-hukay. Kaya ang pagtalon ay mahalaga lamang kung ito ay sa pagitan ng dalawang tunay at magkasunod na transmiter:

- Ang landas ay dapat na bakasin: bawat tagahukay na muling natanggal ay naglagay ng pangalan nito, at ang pagtalon ay sinusukat sa pagitan ng isa at kasunod; ang isang alyas na ginagamit nang walang nominative (WIDE1*, WIDE2*, regional alyas) ay nababasag sa kadena at ang kahabaan ay hindi nabibilang;
- Natatagong mga retransmission: ginugunita ng programa ang landas na karaniwang itinatanong ng bawat pinagkunan (halimbawa ang WIDE2-2). Kung ang isang pakete ay dumating na may leap sa mas mababa (WIDE2-1) at walang nominative ang nagpapaliwanag nito, muling kinukuha ito ng isang glipipeater nang hindi sinusubaybayan at ang pakete ay itinatapon; ang mga mapagkukunan ay hindi kailanman nakita bago pa man ay hindi nabibilang;
- Tagapaghukay sa gitna ng daan: kung sa pagitan ng dalawang istasyon, humigit-kumulang sa daan, mayroong isang tagahukay ng parehong aktibong banda sa huling tatlong oras, ang pagtalon ay itinatapon, dahil maaari itong muling i-transcripted (lalo na para sa tagahukay na si LoRa na nagreresulta nang hindi binabago ang landas);
- Ang mga di-radio package (qAC, qAX, TCPIP), ang mga pinapatakbo ng internet sa radyo mula sa isang IGate (ikatlong partido), HF at iba't ibang frequency, mga istasyon sa taas na higit sa 1500 m (palloni, sasakyang panghimpapawid) at tumalon sa mahigit 1500 km.

Epekto sa mapa (mula 1.3.4). Hinahatak lamang nito ang lugar kung saan ginagarantiyahan ang minimum: isang pangkat ng ±60 km sa paligid ng gitnang bahagi ng bawat ruta (mula 15% hanggang 85% ng haba nito), hindi sa mga istasyon sa mga dulo, kung saan maaaring wala roon ang padaluyan. Ang mga bigkis ng lahat ng mga koridor ay magkakadugtong, sa isang neutral na kulay (ang teksto) at semi-transparent: ang mga magkasanib na bahagi ay hindi naidaragdag, at ang kulay ay hindi ikinalilito sa ube ng sukatan (21 dB at lampas pa). Ang mga etiketa (traits, katamtamang distansiya, minimum na pakinabang) ay sinusuri sa isa't isa; lumilitaw ang mga ruta ng pasilyo na dumaraang kasama ng daga.

Sa lugar, at malapit lamang sa kasalukuyang panahon (±90 minuto), ang paghula ay hindi nababawasan. Ang pangangatuwiran ay: kung ang mga istasyon ay talagang daraan, naroon ang propagation, anuman ang sabihin ng modelo ng panahon.

Dahil maliit lamang ang halaga ng maiikling ruta (mula 1.3.4). Sa 2 m, sa pagitan ng 300 at 600 km, ang dalawang mahuhusay na istasyon (mga daang watt, antena, FT8 o CW) ay nag - uugnay halos araw - araw kahit na sa normal na atmospera, para sa troposcatter: ang hudyat na ikinakalat ng maliliit na depekto ng hangin sa iisang lakas ng dalawang bungkos. Tatlo o apat na batik sa 500 km ay nagsasabi na ang banda ay gumagana gaya ng dati, hindi na may bukasan: GEKO Magazine n. 69 ( IU3QEZ) tantiya para sa troposcatter na may 2×10 dumadaloy na elemento ng humigit-kumulang 440 km sa SSB QRP, 510 km sa SSB na may 50 W, 600 km sa CW QRP at 640 km sa SSB na may 500 W (sources, labing-isang lap). Mahigit lamang sa 600–700 km ang troposcatter ay hindi na sapat at ang isang serye ng magkakahilerang koneksiyon ay talagang nagpapahiwatig ng isang padaluyan o patong. Umabot sa 1.3.3 ang isang pasilyo na may 450–600 km ay nagpataas ng hinulaan sa 9–12 dB, at ang mapa ay nagpakita ng isang pagpapabuti na wala roon.

Ang halaga kung gayon ay depende sa katamtamang distansiya ng mga ruta:

- hanggang 400 km: 3 dB;
- mula 400 hanggang 700 km: asin sa linyang daan mula 3 hanggang 10 dB (500 km → 5,3 dB; 600 km → 7,7 dB);
- mula 700 hanggang 900 km: mula 10 hanggang 16 dB; mahigit 900 km ang natitira sa 16 dB.

Sa ilalim ng 7 dB, yaon ay, sa ilalim ng simula ng scale, ang minimum ay nananatili na: ang koridor ay iginuhit na may tatak nito, nakikita na ang banda ay gumagana, ngunit ang mga kulay ng mapa ay hindi nagbabago (sa pamamagitan din ng Show 3–7 dB kahon lumilitaw ang gray segment). Sa ibabaw ng 7 dB ang halaga ay tinitimbang, kalahati at kalahati, na may bilang ng mga independiyenteng ruta (3 ruta → 0.25; 6 o higit pa → 1) at kasama ang median S/N ng mga relasyon (−20 dB → 0.5; 0 dB o higit pa → 1; hindi kilala, gaya ng sa mga batik ng mga kumpol, → 0,75), simula 7 dB.

Ang minimum na distansiya ay nananatiling 300 km: ang pag-angat nito sa 500 km ay mag-aalis din ng tunay na mga short-range openings (halimbawa ay isang padaluyan sa Tyrhenian sa 400 km, na kinikilala sa pamamagitan ng weather age at napakalakas na mga signal higit sa mula sa malayo lamang). Sa arkibong I5MZY, sa 22/11/2026 sa 10:53 UTC, na ang tuntuning ito at ang ray filter ang pinakamahabang pasilyo ay 615 km (7.7 dB) at 540 km (6.3 dB); na may mga tuntuning 1.3.3 naabot nito ang 2175 km at 16 dB.

Hanggang 1.3.3 ang minimum ay tama sa lahat ng regulatory ng pasilyo at umaasa lamang sa layo (mula 10 dB hanggang 300 km hanggang 16 dB hanggang 900 km): na may maraming mahahabang pasilyo na magkakasama (halimbawa ay 22/11/2026, labindalawang pasilyo hanggang 2620 km) ang nag-angat sa halos buong Europa hanggang 16 dB.

Ang pagkakamit ng mga kurba ay hindi na nagdurulot ng «gocceić: ang mas maliit na mga pulo ng 220 km sa lahat ng dalawang mga direksiyon ay nananatiling may kulay ngunit walang nakasarang kurba, maliban kung ang isang pasilyo ay nagpapatunay sa mga ito. Ito ay nagreresulta sa pamamagitan ng "Prevision leader by the spots".

## 4 ter. Live sensor: FM-DX webserver at AIS receiver (mula 1.4)

Dalawa pang pinagmumulan ng tunay na mga obserbasyon, na pumapasok sa mga pasilyo ng banda ng 2 m at ang paghatol ng pagkamaaasahan (§ 10 septies). Binubuksan nila at binubuksan ang task tables.

Webserver FM-DX. Maraming remote reception extensive in FM (88–108 MHz) ay nagpapanatili ng isang receiver na konektado sa internet kasama ang libreng programang FM-DX Webserver (GPL-3.0); ang talaang pampubliko ay mga server.fmdx.org [28]. Ang bawat server ay nagsasabi, sa pahina /api, ang nakapirmeng frequency, ang signal sa dBf at, kung ito ay nag-decode ng RDS, ang transmitter na kinikilala ng database nito. Ang programa:

- download ang listahan tuwing 30 minuto at panatilihin ang 60 pinakamalapit online servers sa loob ng 1500 km ng QTH;
- Isa - isang sinusuri ang mga ito, na kumakalat sa loob ng 3 minuto, na may pinakamataas na oras na 8 segundo (walang server na tumatanggap ng mahigit sa isang kahilingan sa bawat 3 minuto);
- panatilihin ang pagtanggap kapag ang transmitter ay 150 km o higit pa at ang signal ay hindi bababa sa 10 dBf; ang posisyon ng transmitter ay hinango mula sa server, azimuth at ang layo.

Ang banda ng FM ay mas mababa sa 2 m, at ang mga duct na nagdadala nito ay hindi palaging nagdadala ng 144 MHz; ngunit ang isang FM reception sa 300–600 km sa labas ng abot-tanaw ay halos palaging tropo (o, sa tag-araw, Elast, na sa 100 MHz ay dumarating ng mahigit 900 km: sapagkat ito ay higit sa 1500 km ang pamamahala ng mga pasilyo ay nagtatanong ng dalawang magkaibang mapagkukunan, § 4 bis). Sa mapa ang mga resepsiyon ay mga linyang lila "FM n km"; sa status bar ay bar ang konde, na may listahan sa komiks.

ISIS mula sa iyong receiver. Ang mga barko ay naghahatid ng kanilang posisyon sa 161,975 at 162,025 MHz (ITU-R M.1371 [31]), halos kapareho ng 2 m. Isang AIS receiver (AIS-catcher, rl-ais, isang dedikadong receiver) na pasulong sa mga pariralang NMEA! Binabago ng AIVDM sa UDP sa daungan 10110 ang bawat barko sa malayo tungo sa isang windping sensor: ang programang decodes position message (type 1, 2, 3, 4, 18, 19 at 21, kahit na sa maraming piraso) at inihahambing ang distansiya sa normal na abot - tanaw ng radyo

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

na may taas ng antena ng barko na tinatayang mula sa tipo (20 m para sa mga barkong pangkargamento, 30 m para sa mga pasahero, 6 m para sa pangingisda at kasiyahan, 10 m para sa iba) at ng antena ng receiver set (basiko 10 m). Ang isang barko na higit sa 1.5 beses sa abot-tanaw at higit sa 50 km ay isang respektibong sa pamamagitan ng padaluyan: ito ay lumilitaw sa mapa bilang isang asul na linya mula sa QTH na may isang ugong «AIS n km». Ito rin ang ideya ng pag-aaral ng CSIRO [10], na gumamit ng 162 MHz AIS receptions upang matiyak ang prediksiyon ng GFS pipelines. Ito ay pinapatay nang pangunahin: ito'y nagsisilbi sa isang wastong tagatanggap.

IS mula sa mga himpilan sa baybayin ng Norway. Ang mga walang receiver ay maaaring gumamit ng bukas na daloy ng Norwegian Coastal Administration (Kystverket [32], NLOD lisensiya, nang walang rehistro): ang mga hilaw na parirala ng mahigit na 50 himpilan base sa kahabaan ng baybayin, tanging reseptor mula sa lupa (ang satelayt ay nasa saradong bahagi ng network). Itinatapon ng programa ang mga mensahe na muling tinanggap ng mga umuulit (nagpapahiwatig na naiiba sa sero) at natututuhan ang lokasyon ng mga himpilan mula sa kanilang tipo 4 na mensahe. Kung ang parirala ay nagdadala ng pagkakakilanlan ng istasyong tumatanggap, ang distansiya ay sinusukat mula roon; kung hindi mula sa himpilang himpilan na pinakamalapit sa barko, na isang ligtas na mas mababang hangganan: kung sino ang tumanggap ng barko ay sa paano man ang distansiyang iyon. Sa antena ng mga base na tinatayang 300 m (marami ang nasa taas), ang isang barko na mahigit sa 150 km at mahigit na 1.5 beses ang abot-tanaw ay isang reception sa pamamagitan ng padaluyan; ang base–ship pares ay pumapasok sa mga pasilyo tulad ng iba pang mga mapagkukunan. Takpan ang Dagat Hilaga at ang Dagat ng Norway; sapagkat walang bukas na pinagmumulan ang Mediteraneo ng kilalang tagatanggap. Ito ay pinapatay dahil ito ay patuloy na daloy ng mga 3 kB/s.

## 5. Pagpili ng linya at paghahambing sa presyon at pagbaligtad

Matamo ang mga kurba: mga linya sa 7, 10, 13, 16, 18,5 at 21 dB, ang mga gilid ng sukatan, na iginuhit sa larangan na pinakinis ng paraan ng pagmamartsang parisukat, na may tatak sa dB.

Isobare: presyon sa antas ng dagat tuwing 4 hPa mula sa parehong GFS, hanggang sa oras ng paghula, na may mga sentrong H at L.

Thermal inversion: ang mga kurba ay natatakpan ng kung gaano karaming hangin sa 925 o 850 hPa ay mas mainit kaysa sa 2 m, sa +1, +3, +5 at +8 °C.

Sa ilalim ng mga kontrol ang isang linya ay nagbibigay ng pagsang-ayon sa presyon at sa pagbaligtad sa nakikitang lugar: ang correlation cofity ng Pearson, mula sa −1 hanggang +1. Ang mga duct ay kadalasang pinanganak sa mga antisiklono (ang hangin na nagpapababa ng mga init at bumubuo ng baligtad), samakatuwid ang isang positibong kasunduan sa presyon ay normal; ngunit sa loob ng parehong anticyclone ang pakinabang ay nagbabago nang malaki sa pagitan ng dagat, baybayin at mga bundok. Ang baligtad lamang ay hindi sapat: ibaluktot lamang ang mga alon kung sa ibabaw ng hangin ay din ang dryer [5]. Nakikita na ngayon ng linya kung alin sa dalawa ang pinakamahusay na nagpapaliwanag sa mga lugar na may kulay. Ang katulad na paghahambing ay nakasulat sa rehistro.

## 6. Potensiyal na mga tubo: dobleng kalkulasyon

Ang mga antas ng GFS ay mula 200 hanggang 1000 m: ang isang manipis na inversion ay kumakalat at hindi nakikita ng modelo ang padaluyan. Kung ang N collection sa pagitan ng dalawang antas ay lumampas sa normal (40 N/km), ang hangin ay matatag (thermal judge sa ilalim ng 3 K/km) at sa itaas ay tuyo (specific shadience ratite sa ibaba 0.8), isinasaalang-alang ng programa ang isang potensiyal na duct at kinakalkula ito sa dalawang paraan:

- Pagkalkula A: lahat ng labis na pagbaba sa 50 m.
- Pagkalkula B: ang parehong pagbaba na ipinamahagi sa karaniwang kapal ng mga tubo ng lugar na iyon, na kinuha sa mga mapa ng klima ng ITU-R P.453 [4] (lupa o mataas).

Para sa deficit at para sa sukdulang nabitag na wavelength ang pinakamababang halaga ay ginaganap: ito ay isang matalinong tantiya.

ITU-R P.453 data ay © ITU at maaaring gamitin para sa mga layuning personal at di-commercial sa pamamagitan ng pagbanggit sa pinagkunan, ngunit hindi maaaring i-registributed: sa kadahilanang ito sila ay wala sa pakete ng programa. Upang buksan ang kalkulasyong B, i-upload lamang ang mga mapa ng P.453 mula sa ITU sa tab: ang programa, pagkatapos ipakita ang mga kondisyon ng paggamit, download ang arkibo ng mga tubo mula sa ITU site (elevated at ibabaw duct.zip) para sa personal na gamit ng gumagamit, kunin ang mga file sa Data/ P453 at buksan ang kalkulasyon nang walang rebooting. Sa alternatibong paraan, sila ay nag-download mula sa ITU-R Study Group 3 digital product page (itu.int, ITU-R Study Group 3, Digital na mga produkto, P.453, Surface data at upfised duct data) at ilagay ang pitong S OCUR files. TXT, THICK. TXT, SSTREN. TXT, E OCUR. TXT, himpilang E. TXT, EHICK. TXT at ESTREN. TXT sa Data/ P453 folder sa tabi ng programa, pagkatapos ay restart. Kung wala ang mga file, ang programa ay gumagamit lamang ng kalkulasyong A at isinusulat ito sa tab at sa rehistro. Ang katumbasan sa pagitan ng deficit A at ng karaniwang katindihan na P.453 ay parang aomatiko: kung ilang beses na mas malakas ang tubo ngayon kaysa normal.

## 7. Mga Istasyon at mga Lugar

Ang kabesera ay maaaring magkaroon ng 4, 6, 8 o 10 karakter. Sa 8 o 10 karakter ang posisyon ay tumpak at ang lupang kabahagi ay nagmula kay Copernicus GLO-30: ang taas ng antena ay sapat na mula sa lupa. May 4 o 6 na karakter ang liwasan ay napakalaki: mas mainam na isulat ang koleksyon ng antena sa dagat; kung ang programa ay nananatiling 0 ang tantiya na may lupang SRTM sa gitna ng liwasan pati na ang taas nito mula sa lupa at isenyas ito sa mga resulta. Para sa katumbas ng default na taas ay 3 m mula sa lupa; na ang taas sa dagat 0 ang SRTM lupa ay ginagamit plus tangkad.

## 8. Lupa, diffraction at troposcatter

Ang profile ng ruta ay naimpluwensyahan sa Copernicus GLO-30 tuwing 30 m (mahigit sa 120 km ang lapad). Ang Earth oversion na katumbas ay k = 157/(157 + ΔN), na may ΔN ang pagbaba ng N sa unang km mula sa profile ng GFS sa kahabaan ng ruta ng [6, 7].

Mga relief na malapit sa mga istasyon (mula 1.3.2, pamantayan ng awtor). Ang P.452 ay nagbabayad sa abot - tanaw na anggulo na li halos, 0.573 dB sa bawat mrad: ang ginhawa ng ilang sampu - sampung metro sa loob ng ilang daang metro mula sa antena ay nagkakahalaga ng sampu - sampung dB, higit pa sa nakikita. Dahil dito ang mga relief sa loob ng 20 km mula sa bawat istasyon ay maaaring magdagdag hanggang 6 dB: ang abot-tanaw na anggulo dahil sa mga ito ay limitado sa pinakamalayong reliefs plus 10,5 mrad. Ito ay makatuwiran para sa iyong istasyon at para sa kabalitaan. Ang linya na « « « ay nagsasabi kung ilang dB ang lumipad.

Pinagmumulan ng lupa (mula 1.3.2). Ang mga kota ay mula kay Copernicus DEM GLO-30 [3]: 1 pangalawang arc, ang dagat ay 0 at ang baybayin ay malinaw. Hanggang 1.3.1, ginamit ng programa ang Terrain Tiles na "skadi" ng AWS. Malapit sa baybayin, ang mga liwasang iyon ay naghahalo ng SSRTM sa mababang resolution seashore data at nagpalaganap ng parte ng isla sa dagat: sa paligid ng Capri ang mga ito ay lumilikha ng multong singsing na 80–100 m sa pagitan ng 0.5 at 1 km mula sa dalampasigan. Noong 21 Nobyembre 2026 ang IC8TEM ay nag-ulat ng isang hindi eksistensiyal na abot-tanaw sa hilaga-kanluran; ang punto-by-point na paghahambing kay Copernicus ay nagpatunay nito (94 m sa dagat sa hilaga-kanluran ng Marina Grande laban sa 0). Ang maling abot - tanaw na iyan, ng +2,6°, ay nagkakahalaga ng humigit - kumulang 26 dB ng troposcatter sa mga istasyon sa baybayin. Ang skadi panes ay nananatiling reserba lamang kapag hindi tumugon si Copernicus. Ang mga balangkas na Copernicus ay may timbang na 15–30 MB at inilalabas minsan lamang; ang mga nasa tanging dagat ay hindi umiiral at may 0 lamang.

- Libreng espasyo: Lfs = 92,44 + 20 log f(GHz) + 20 log d(km) [8].
- Diffraction: Bullington method sa real profile platform ITU-R P.452-16 § 4.2 [6] delta-Bullington round land recruitment, na may ITU-R P.526 [9] circle Los.
- Unang sonang Fresnel: reclusion √(λ·d1·d2/d); malaya kung ang lupa ay nag-iiwan ng hindi bababa sa 0.6 ng radiasyon. Sa bawat hadlang makikita mo ang parameter v at pagkawala J(AN) ng gilid ng kutsilyo [9].
- Sa disenyo ng profile ang direktang paikot ay berde sa optikal at pulang tanawin kung ito ay dumaraan sa ilalim ng lupa o sa ilalim ng kurba ng lupa; ang mga pulang tuldok ay ang mga hadlang na sumasalakay sa 1st area ng Fresnel (travio line). Sa dagat ang "red point" sa taas na 0 m ay hindi isang bundok: ito ang dagat na tumataas para sa kurba. Ang pagpapasa ng daga sa paikot o sa isang punto ay lumilitaw na isang komiks na may paliwanag at mga pamantayan.
- Kapag ang isang relief malapit sa antena ay nagsara ng direksiyon (halimbawa ang isang abot-tanaw ng sampu-sampung digri), ang diffraction at troposcatter ay nagbibigay ng pagkawala ng daan-daang dB: higit sa 300 dB ang programa ay nagsusulat ng "> 300 dB" at "direction ay isinara ng isang kalapit na hadlang", ang signal na "< −230 dB" at ang S/N ratiolates "−60 dB". Kung gayon, makabubuting tingnan ang «Recommended plantific at «Via monte».
- Troposcatter: ITU-R P.452-16 eq. 45 hanggang 50% ng oras ng [6], na mayular na distansiya mula sa mga abot-tanaw at N0 mula sa mga profile.
- Walang tropo: kabuuan ng mga kapangyarihan ng diffraction at troposcatter, hindi kailanman sa ilalim ng malayang kalawakan.

## 8 bis. Troposcatter: Apat na modelo at kawalang - katiyakan

Kasunod ng P.452 kinakalkula ng programa ang troposcatter na may tatlong iba pang modelo, gayon din ang programang TropoLink [16], at ipinapakita ang pagkakaiba ng mga ito bilang kawalang katiyakan:

- NBS TN101 § 9 [25] (mula sa 1.3.5), median: L = 30 log f − 20 log d + F(θ) − F0 + H0 + Lgp. F(θ) ay ang attenuation function ng Annex III sa kanyang mababang analog na mga porma (Ns 301) na may pagtutuwid para sa Ns, H0 ang madalas na pagkakamit ng § 9.2: sa 144 MHz, na may mga mababang antena sa mga wavelength, na may pagbura sa mga aktom ng lupa sa mga bahagyang displohestiko ng saklaw ng saklaw ng mga – 310. Ang Ns ay ang oras na GFS profile, ang epektibong mga abot-tanaw at taas ay nagmula sa profile ni Copernicus, Lgp = 0.07·e^(0,055(Gt+Gr)) ay ang panimulang episodyong pagkawala. Ito rin ang anyo na ginagamit ng ITM sa loob nito, ngunit may reaksyon sa ngayon sa halip na sa klima. Sinusuri nito ang mga patag na seksiyon sa 144 MHz na may antena sa 20 m: sa loob ng 2–4 dB mula ITM sa pagitan ng 150 at 900 km at mga 2 dB sa pinasimpleng anyo na 9.2b ng TN101, na walang H0.

- ITU-R P.617-5 [17], median: L = F + 22 log f + 35 log θ + + 17 log d + Lc, may f sa MHz, θ sa mrad, d sa km, F = 0.18· N0 ·e^(−hs/7,35) − 0.23·ΔN at Lc = 0.07·e^(0,05(Gr). Karaniwang ang N0 at ΔN ay kinukuha mula sa mga mapa ng klima ng ITU; dito ay ginagamit natin ang mga profile ng GFS ( N0 ·e^(−hs/7,35) ay ang reactivity sa lupa, ΔN ang pagbaba sa unang km), kaya ang troposcatter rin ang sumusunod sa oras.
- RSGB VHF/UHF Handbook Formula, DL2FZN [18]: L = Lfs + 24,44 + 4,283 ln f + 0.06656 d. Ang dalisdis na may layo ay halos katumbas ng PROPBER (0,067 dB/km).

Karaniwang tomo (mula 1.3.1): ito ang punto kung saan nagtatagpo ang mga sinag ng dalawang istasyon, bawat isa'y nakahilig sa abot-tanaw na anggulo nito, sa isang Lupang may katumbas na paikot na ae = k·6371 km. Mula sa TX ang radiasyon ay tumataas bilang z = hTX + x·θ + + d2/(2·ae); katumbas ng sa RX ay nakukuha mo ang distansiyang x = (hRX − + + d·θr + d2/(2·ae)) / θ, na may θ = d/e + θ + + + + + + + + + + + + + +) na may mga patag na abot-tanaw at antena sa parehong taas na halaga(2/8/e·8 km) hanggang sa 3.5 km) na halos 3 km, 3°02 km; 3°02 km. Mientras mas mataas ang volume, mas maraming tuyo at bihira ang hangin at mas kaunti ang kumakalat ito: sa kadahilanang ito mahigit 800–1000 km ang naubusan ng troposcatter. Sa mga resulta ay ang bahagi at posisyon ng base, reactivity, ang swail at kaumiduhan ng GFS sa taas na iyon, at ang katumbas na layo ng Bray (QST, Nobyembre 1961): ang bawat antas ng abot-tanaw sa humigit-kumulang na 111 km ang layo. Reference: ang palabas na "Sa abot - tanaw sa VHF" ni IU3QEZ (GEKO Magazine n. 69).

Ang Troposcatter line, ang iba pang mga modelo ay nagpapakita ng dalawang pagkalugi at kawalang katiyakan bilang kalahati ng pagkakaiba sa pagitan ng pinaka-optimikong modelo at ang pinaka pesimista. Ang mga ito ay mga paghahambing lamang: ang kawalan na walang tropo ay nananatiling sa P.452.

## 8 ter, hapon troposcatter sa mga relief (mula 1.3.4)

Ang IK3XTV, mula sa Thie ( JN55, kasama ang Alps sa 10 km), ay gumagana sa mga hapon ng tag-init sa timog-silangang Alemanya sa 400–500 km, walang visuals, na may malakas na signal ngunit may mabilis at malalim na evancence; ang mga ito ay itinuring ng may akda na ang mga ito ay "convective cells na tumutugma bilang isang mabagal na tren". Ang obserbasyon ay pinatutunayan; ang paliwanag na pinagtibay sa programa ay isa pa, mas matatag sa pisikal.

Sa hapon ay pinupukaw ng araw ang hangin sa ibabaw ng mga relief at ang limitasyong layer ay tumataas sa 2–3 km. Sa tuktok nito ang mahalumigmig na hangin sa ibaba ay nagtatagpo sa tuyong hangin sa itaas: doon ang pagyanig ng refractionive index (ang laki na namamahala sa troposcatter) ay sukdulan. Kapag ang tuktok na iyon ay umabot sa karaniwang dami ng ruta, na sa 400–500 km ay mga 2–3 km, ang troposcatter ay pinatitibay. Ipinaliliwanag nito ang oras sa hapon, mataas na presyon (tahimik na platform, matinding pagpapainit) at mabilis na paglaki, na karaniwan sa diffup at hindi sa mga duct. Ang mga selulang nag - uugnay ay hindi kumikilos bilang mga lente: ang mga ito'y lumilikha ng pagyanig, at ito'y yumayanig sa ibabaw ng reconducted layer na nagkakalat ng signal.

Mga resulta ng pagbabasa ng mga hula:

- Sa lupa ang unang hapon ang pinakamasamang panahon para sa mababang mga dukto at mga patong, subalit hindi para sa troposcatter sa kabila pa roon ng mga bundok: ang dalawang bagay ay binabasa nang magkahiwalay;
- ang programa ay mayroon nang dalawang datos na nagsisilbi, ang taas ng limitasyong patong na inilaan ng modelo at ang bahagi ng karaniwang dami ng ruta (register "Common Volume" sa mga resulta): kapag sila ay malapit na, ang isang ruta sa bundok ng hapon ay maaaring mas maigi kaysa kalkulasyon sa normal na atmospera;
- mula sa 1.3.4 ang punto-point na kalkulasyon ay isinasaalang-alang: kung ang karaniwang volume ay nasa lupa, sa kahabaan ng ruta ay may mga relief ng hindi bababa sa 800 m, ang araw ay higit sa 15° at ang hangganang layer ay lampas sa 800 m, at ang tuktok ng layer reshaping (model soil + + limitasyong patong na taas) ay nasa loob ng 500 m mula sa base ng common volume, ang troposcatter ay nagkamit ng 3B; sa pagitan ng 500 at 1000 m ang linya ay bumabagsak sa sero. Ang linya "Troposcatter hapon". Dahil sa niyebe sa kahabaan ng ruta (hindi bababa sa 10 cm sa lupa ayon sa modelo, ang lalim ng niyebe ay nag-iiba-iba ng Open-Meteo o SNOD ng GFS mula sa NOMADS) hindi kumakapit ang stainment: sa niyebe ang lupa ay nananatiling malamig at ang re-shaped layer ay hindi lumalaki. Pansamantala lamang ang halaga ng 3 dB at dapat na may tunay na mga koneksiyon; ito'y nauuwi sa mga pagtutuwid sa lagay ng panahon.

Mga napagkunan: mga obserbasyon ni F. Egano IK3XTV (Radio Rivista e www.qsl.net/ik3xtv, «Propagazione sulle 2 metri», «Celle convettiveić, «Troposcatter sa ibabaw ng Alps»), sources § 13.

## 9. Ang simulang suson sa ruta

Ito ang sentro ng pagtaya sa hudyat. Sa kahabaan ng ruta, kinukuha ang mga profile ng GFS tuwing mga 25 km. Para sa bawat patong ng presyon, ang pinakamahabang strip kung saan ang parehong layer ay naroroon sa mga sunod sunod na puntos; bilang duct lamang ang mga makapal na layer ng hindi bababa sa 40 m [10]. Sila'y sumusukat:

- Pagpapatuloy: mula sa kung anong km hanggang sa anong km, at ang maliit na bahagi ng ruta;
- Itaas at ibaba, at hilig sa m/km;
- lupa sa loob ng patong: ang km kung saan ang mga bundok ay tumataas sa ibabaw ng patungan;
- Lupang natatakpan: sa dagat ang padaluyan ay halos laging, nagpapasiya sa kahabaan ng lupa [10]. Kung ang lupa ay lumampas sa 10% ng ruta, ang praksiyong ginagamit ay ang pinakamaliit sa pagitan ng tuluy-tuloy at pang-lupaing takip.

Ang trope na pakinabang ay ang pakinabang ng patong para sa ginagamit na seleksiyon. Kung ang higit sa kalahati ng mga profile ay sub-refractive ang pakinabang ay negatibo.

## 9 bis. Mga pagtutuwid sa lagay ng panahon: katatagan, paghupa, pagsalakay

Mula 1.3.0 ang profile ay nagbibigay rin ng tatlong meteorolohikal na impormasyon, na makikita sa rehistro (reveved «stability (Misme)»), sa Meteo line sa ruta ng mga resulta at, kasama ang Segni meteo box, sa mapa.

- Katatagan ng Misme 5, Kabanata 6]. Ang misme ay nagbibigkis sa field na lampas pa sa abot-tanaw tungo sa isang compound parameter: M = a·(ge − 40 + b·ΔW), na may a = 0,5 dB sa bawat N/km, ang katumbas na platform ge at ang thermal na katatagan ΔW, ang trabaho upang itaas ang hangin ng 1 km. Kinakalkula ng programa ang ΔW = g·∫(θ −)/θ0 dz sa pagitan ng lupa at 1 km sa itaas, na may θ potensiyal na temperatura; ang pamantayang atmospera ay mga 56 J/kg. Ang terminong idinagdag sa pakinabang ay 0.07 dB para sa J/kg na lampas sa pamantayan, limitado sa pagitan ng −4 at +6 dB, at mahalaga lamang kung saan walang probinsyang sumisilo sa banda (ang spring ay nasa indise na ng Bean at Dutton). Pansamantala lamang ang calibration: dapat itong mapatunayan sa mga tumbasan (parapo 14).
- Subsidence at uphill air [19]. Moler at Holden, sa mga rutang 125–305 km patungo sa dagat sa edad na 1365 at 9380 MHz, ay natagpuan ang pinakamataas na signal ng mga 2.5 dB sa katamtaman na may hanging bumababa na may pagtaas ng hangin, at sa isang kaso ay isang pagpapatibay ng mga 20 dB sa loob ng 3 oras sa simula ng paghupa, na sinundan ng pagbaba ng 22 dB kapag ang hangin ay bumalik upang magtipon. Ang GFS ay nagbibigay ng patayong bilis sa 850 at 700 hPa. Kung sa parehong antas ang hangin ay bumababa ng higit sa 1 cm/s at may baligtad o matalas na pagbaba sa potensiyal na refractive index K (Ang N ay nag-ulat ng adiyatipikal sa 1000 hPa, na nagtatampok sa tuyo at mainit na hangin na bumababa mula sa itaas na [5]), 1.5 dB ay idinaragdag; kung ang hangin ay tumataas ng higit sa 5 cm/s, ang mga ito ay nag-aalis ng 2.
- Scirocco [20]. Ang mainit at tuyong hangin mula sa Sahara sa mas sariwa na hangin sa dagat ay nagbibigay ng napakalakas na mga pagbaligtad mula sa silangang Mediteraneo hanggang sa Gibraltar. Ang tanda ng S ay lumilitaw kung saan sa 850 hPa ang hangin ay nagmumula sa 100–200° na may hindi bababa sa 7 m/s at ang temperatura ay hindi bababa sa 16 °C, sa Mediteraneo. Ipinahihiwatig lamang ito: ang pakinabang ang nagpapasiya sa mga suson ng profile.

Kung walang padaluyan na sumisilo sa banda ang kabuuang pakinabang ay hindi hihigit sa 16 dB, ang dulo ng dilaw: ang mga pagtutuwid ay gumagawa ng mas maliwanag na mga patong ngunit hindi ito ipinapasa sa pamamagitan ng mga duct (ang pula at lila ay nananatili sa mga dukto).

- Ang pagtitiyaga (mula 1.3.1). Ang pinakamalaking mga pagbubukas ay dumarating pagkatapos ng mga mahusay na high-pressure days (VHF/UHF DX Book; Biancomano at Leyshon 1998, pamamahala ng 12 oras; ang mga ulat ng 29/12/2021–2/1/2022 ay lumago mula sa una hanggang ikaapat na araw). Sa bawat selula binibilang ng programa ang mga oras ng naunang 24 na may pakinabang na hindi bababa sa 13 dB at nagdaragdag ng hanggang 2 dB ayon sa proporsiyon, kung saan lamang ang pakinabang ay hindi bababa sa 10 dB. Ginagamit ng pagtaya sa hudyat ang katamtamang ruta.

Kung paano babasahin ang mga tanda sa mapa (Change Weather Signs; mula 1.3.2 ang sagisag ay malaki na doble at ang pagpasa sa mouse sa isang karatula ay lumilitaw na isang komiks na may paliwanag at mga pagpapahalaga ng selula):

| Tanda | Colour | Ano ang ibig sabihin nito? | Epekto sa trope |
|---|---|---|---|
|  ↓  | berde | Paghupa: Ang mga patak ng hangin (anticyclone), init para sa compression at dry, ay nagpapalakas sa pagbaligtad at nagpapanatili ritong matatag | pagsang - ayon, +1.5 dB |
|  ↑  | pula | hangin sa itaas (harap, mababang presyon, convection): paghaluin ang mabababang suson at basagin ang mga version at duct | Hindi kanais - nais, −2 dB |
|  S  | kahel | Syrup: mainit at tuyong hangin mula sa Sahara sa ibabaw ng sariwang hangin sa dagat | mabuting himaton, walang pagtutuwid: magpasiya sa mga suson |

Ang isang lugar na punô ng berdeng ↓ sa ilalim ng anticyclone ay ang klasikong tanda ng isang matigas na butas; ang pulang mga panang ↑ sa kahabaan ng ruta ay nagsasabi na ang mga patong ay nasisira, bagaman ang kulay ng selula ay mabuti pa rin.

Ang kahon ng Weather Correctitions ay tumabi sa mga pagtutuwid na ito upang makita ang modelo ng 1.2.

Defessionation (parapo 14): sa 593 na koneksiyon sa 144 MHz sa pagitan ng 29 Disyembre 2021 at 2 Enero 2022, kumpara sa parehong mga ruta at dalawang linggo mamaya, ang indise ng paghihiwalay (0,5 = wala, 1 = perpekto) ay 0,79 walang mga pagtutuwid at 0,91 na may mga pagtutuwid (bago ang bubong sa 16 dB). Ang parehong paghahambing ay nagpapakita ng pangunahing hangganan: ang padaluyan sa dagat sa mababang altitud, na noong mga panahong iyon ay nagdala ng mga hudyat sa pagitan ng Campania at Liguria, ay hindi nakikita sa mga antas ng GFS.

## 9 ter. Balita 1.3.2: dalawang pagtantiya, kisame, mataas na presyon, dagat, istasyon, tagaytay

Matalino at agresibong pagtaya. Ang pakinabang mula sa scaffold ay lumalaki mula 0 dB hanggang sa hangganan ng normal hanggang 10 dB hanggang sa pagsisimula ng super-refraction. Sa 1000–850 patong, ang maingat na pasukan ay ang Bean at Dutton (100 N/km); ang agresibong pasukan ay ang klasikong Super-Refraction stand ng 79 N/km (k≈ 2; P.453 ay gumagamit ng −100 N/km sa unang 100 m), na may k50 = 157/(157 −) ay ≈ 2 (k = 2,5 katumbas ng mga 94 N/km). Ang punto-point na kalkulasyon ay nagpapakita ng dalawang pagkalugi na magkatapat; sa pamamagitan ng isang padaluyan na sumisilo sa banda na magkatapat. Ang mapa ay gumagamit ng pag - iingat.

Attic ng 2500 m. Ang mga daan at duct ay sinasaliksik lamang hanggang 2500 m sa ibabaw ng lupa: ang mas mataas na antena ng mga baguhang radyo ay hindi nagsasamantala sa mga ito. Dahil sa 1500 m ang awdisyon ay nawalan ng punto ng paghihiwalay at 4% ng mga koneksiyon sa itaas ng 16 dB, dahil sa sa taglamig ang regresyong reversion ay kadalasang nasa pagitan ng 1500 at 2500 m.

Umabot ang matinding panggigipit. +1 dB kung saan ang hindi bababa sa 7 ng 9 na selula sa paligid ay nabawasan ang presyon sa dagat ng 1020 hPa o higit pa at ang hangin ay mahina sa mababang mga patong (10 m sa ilalim ng 5 m/s, 850 hPa sa ilalim ng 8 m/s), maliban sa pag-akyat ng mga galaw.

Bigat ng dagat. Sa point-point na kalkulasyon ang pakinabang ng mga patong ay pinarami ng 0.8 + 0.4·μ1, kung saan ang μ1 ay ang salik ng ITU-R P.452 (eq. 51) sa mas matagal na tuluy-tuloy na kahabaan ng lupa: 1 sa laot ng dagat, maliit na may mahabang kahabaan ng lupain.

Istasyon at pangangasiwa. Kapag ang isang padaluyan na sumisilo sa banda ay sumasaklaw lamang sa bahagi ng tract, ang bahagi ng bawat antena ay inihahambing sa base at tuktok ng padaluyan sa simula at dulo ng bahaging natatakpan; ang pakinabang ay pinarami ng 0.5 + 0.5·ific(−ΔTX/300)·e^(−ΔhRX/300)), na may Δh ang layo sa metro mula sa dukto. Kasama ng padaluyan sa halos lahat ng ruta ay ang pagsasanib ng § 10.

Layer at mga tagaytay. Kung ang tuktok ng hangganang patong ng GFS (soil rate ng pinaka hangganang layer high model) ay lumampas sa mga eskwelahan ng ruta (maximum lokal na higit sa 300 m, kung ang pinakamataas ay lumampas sa 500 m), ang patong ay dumadaan sa ibabaw ng mga bundok nang hindi nasisira: +1.5 dB para sa pragmento ng natatakpang mga tagaytay. Ito ay ang pagmamasid ng IT9GSF sa mga pagbubukas mula Sicilia hanggang Alemanya na may kaaya-ayang Tyrrhenian.

Mga taas na malapit sa lupa sa dagat. Sa mga NOMAD ay pinanggagalingan din ng programa ang temperatura sa ibabaw (sa dagat ay ang SST), temperatura at halumigmig sa 80 m at sa patong 30–0 hPa sa ibabaw ng lupa. Sa mga sea point (model rate sa ilalim ng 5 m) ang mga antas na ito ay idinaragdag sa profile, sa ilalim ng unang antas ng presyon, upang makita ang duct sa 100–200 m na hindi nalulutas ng mga antas ng presyon. Sa lupa ay hindi ginagamit: ang mga suson ng gabi at araw ay hindi pa mabisa. Ang open-Meteo ay nagbibigay lamang ng temperatura sa ibabaw.

Mga tubo para sa paglikas. Mula sa SST, mula sa temperatura at halumigmig hanggang sa 2 m ay tinatayang ang δ na taas ng daluyan ng pagsingaw na may neutral na logarithmic profile (gaya ng sa modelo ni Paulus at Jeske, nang walang pagtutuwid ng katatagan): kaya ang hangin hanggang sa buhok ng tubig ay tigmak sa SST (98% para sa asin), samakatuwid ang hangin hanggang sa buhok ng asin),

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

ay may hangganan sa pagitan ng 0 at 40 m. Upang mabitag 144 MHz ito ay kukuha ng mga 180 m (Kerr), pagkatapos sa 144 MHz ang explosion duct ay hindi gaanong nagpapatibay; mula 432 MHz up, na may mababang antena sa dagat, malaki (parapo 11 bis). Ipasok ang parabolikong ekwasyon at sa linya ay magtuwid ng 1.3.2.

Oras ng araw (visit). Kinakalkula ng programa ang taas ng araw sa bawat punto. Sa araw - araw sa lupa, na ang araw ay mahigit na 15° at nililimitahan ang suson na mahigit na 800 m o hangin na mahigit na 5 m/s, ay nagbababala na ang mga kanal na panglupa ay muling nahahati; sa gabi, na ang araw ay nasa ilalim ng −3°, hangin sa ilalim ng 3 m/s at nililimitahan ang patong sa ilalim ng 300 m, ay nagbababala na ang tahimik na kalangitan ay posibleng pinangangasiwaan ng impradisyon, na bumabagsak pagkatapos sumikat ang araw. Hindi sa dagat. Sa ngayon ang mga ito ay batikan, hindi ang mga numero: Ang bersalidad sa Disyembre ay walang sapat na mga araw ng tag-init upang i-cilibrate ang mga ito. Ito ang dalawang punto na itinuturing ng awtor na mahalaga, mula sa araw - araw na pagmamasid.

Normal na profile CRPL (alternatibo). Sa halip na 40 N/km ang nagtakda ng normal na pagbaba ay sumusunod sa exponential reference na atmosperang CRPL: N(h) = Ns·e^(−c·h), na may −N sa unang km = 7.32·e^(0,005577·Ns) (Bean at Thayer 1959). Sa pamamagitan ng basang hangin (Ns high) ang normal ay mas matarik at nagsisilbi ng mas malakas na dalisdis upang magbigay ng pakinabang; sa taas ito ay mas matamis. Isagawa ang masama hanggang sa sabihin ng afession na nakatutulong ito.

## 9 quater. Ihambing ang hangin-dagat at mababang dagat: ang Adriatiko (mula 1.3.3)

Hindi nararamdaman ng mga radio wave ang pinakasahig ng dagat: nadarama nila ang pagkakaiba ng hangin at ng ibabaw ng tubig. Ang lalim ay mahalaga sapagkat ito ang nagpapasiya kung gaano kabilis sinusundan ng temperatura ng dagat ang hangin.

Ang Adriatiko ay isang mababang dagat. Ang katamtamang lalim ay halos 250 m, ngunit ang hilagang lunas ay bihirang lumampas sa 100 m at ang Golpo ng Trieste ay nananatiling mas mababa sa 25 m; hanggang sa timog lamang ay bumababa ng higit sa 1200 m. Ang isang suson ng tubig na napakanipis ay umiinit at lumalamig sa loob ng ilang araw, ang Tyrrhenian sa loob ng ilang linggo. May tatlong karaniwang situwasyon:

1. Tagsibol at maagang tag - araw, kaaya - aya. Ang dagat ay malamig pa rin, kahit na para sa tubig - tabang ng mga ilog ng Alpino at Po; dumarating ito na mainit at tuyong hangin mula sa kapatagan o sa Balkans. Ang mainit na hangin sa ibabaw ng malamig na tubig ay bumubuo ng isang pagbaligtad sa dagat (advection pipeline): ito ang klasikong kondisyon ng mga butas sa pagitan ng Italya, Slovenia at Croatia.
2. Taglagas at taglamig na may bora, hindi kaaya - aya. Malamig na hangin sa ibabaw ng mas mainit na dagat: ang mababang layer ay nagiging hindi matatag, ang mga mixes at ang daluyan ay nasisira.
3. Pagkatapos ng isang bora, pagkakataon. Dahil lamang sa mababa ang dagat, pinalalamig ito ng isang bora sa loob ng ilang mga araw. Kung papasok ka sa isang anticyclone na may mainit na hangin, ang pagkakaiba ng hangin-dagat ay malakas at ang padaluyan ay mas matibay kaysa karaniwan.

Ang Adriatiko ay isa ring saradong lagusan sa pagitan ng Apennines at Dinastiya, wala pang 200 km ang lapad: ang patong-dagat ay nananatiling nakakulong, at ang mga ruta sa kahabaan ng axis (Apulia–Venice–Trieste, mga 700 km) ay nananatiling lahat sa dagat, ang pinakamahusay na kondisyon para sa isang mahabang padaluyan.

Ang tinataya ng programa. Sa mga punto ng dagat, na may mga pagtutuwid ng panahon at ang kahon ng «Contrasto aria-mareisensiya:

| Kalagayan | Pagtutuwid |
| --- | --- |
| Posibleng temperatura sa 925 hPa (o 950) sa SST ng 4 K |  |
| Lampas sa SST ng 7 K | +2 dB |
| na ang hangin ay mamasa - masa sa 925 hPa (mahigit na 80%) | −0,5 dB sa mga bonus na ito |
| Malamig na dagat na 1.5 °C o higit pa sa 72 oras bago nito, na may mabuting pagkakaiba |  |
| Mas mainit na dagat ng hangin sa 2 m ng 2 °C (mixing) | −1.5 dB |
| Mas mainit na dagat na 4 °C | −3 dB |

Ang kabuuang pagtutuwid ay nananatili sa pagitan ng −3 at +3 dB at, kung walang padaluyan, ang pakinabang ay nananatili sa ilalim ng dilaw na bubong. Pansamantala lamang ang mga pasukan: sa pamantayang atmospera ang potensiyal na temperatura hanggang 925 hPa ay lampas pa sa dagat ng mga 2–3 K, pagkatapos ay 4 K na ang nagpapakita ng pagbaligtad.

Ang alaala ng SST. Pinananatili ng mga modelo ang temperatura ng dagat na halos hindi nagbabago sa panahon ng paghula. Ang kamakailang pagbaba ay hinango mula sa analisis ng tatlong araw bago (Open-Meteo, tanging temperatura sa ibabaw, tanging mga selula sa dagat): sukdulang 72 oras bago ang minus ng kasalukuyang halaga. Kung ang serbisyo ay hindi tumutugon, ang bonus sa memorya ay hindi kumakapit.

Mga limitasyon. Ang SST ng mga modelo sa ibaba ng baybayin at sa itaas na Adriatico ay magaspang; halimbawa, ang malamig na panulat ng Po ay hindi malutas. Hindi pumapasok ang bakterya sa kalkulasyon: laging ibinibigay ng mga pinagkukunan ang SST, na bumubuo sa epekto ng sahig ng dagat. Ang air-sea contrast coups sa isang bahagi sa dulo ng Misme katatagan (§ 9 bis); dahil dito ang mga bonus ay maliit. Ang mga pasukan ay magiging tarado na may mga pasilyo ng mga patalastas at ng QSO sa pamamagitan ng Adriatiko.

## Siyam na quinquies. In-depth weather: malamig na hangin sa lupa, mainit na dagat at kawit sa mga layer sa altitud (mula 1.6.0)

Ang GFS ay may mga selula na mga 25 km at iilang antas malapit sa lupa: hindi nito nakikita ang malamig na hangin na nabubuo sa isang payapang gabi at kalmado sa paligid ng istasyon, ni ang tunay na pagkakaiba ng hangin at dagat sa kahabaan ng baybayin. Sa "In-depth Method (ICON/AROME, MEAR)" box, ang kalkulasyon ng ruta ay humihingi ng higit pa.

Data. Sa dalawang sukdulan at sa 2–4 intermediate points (ayon sa haba) ang programa ay nagtatanong sa Open-Meteo ng mahusay na mga huwaran ng paggagning, mula sa karamihan hanggang sa pinakamalapad: AROME HD di Météo-France (1,3 km, Pransiya at Corsica), ICON-2I di ItliaMeteo-ARPAE (2,2 km, Italya), ICON-EU del DWD (7 km, Europa). Dinadala nito ang temperatura sa 2, 80, 120 at 180 m, hamog, hangin sa 10 m, temperatura sa ibabaw (sa dagat ay SST) at presyon. Ang pinakamalapit na paliparan ay ang METAR (aviationweather.gov, NOAA), kung ito ay nasa loob ng 40 km at wala pang 200 m ng pagkakaiba ng altitud: temperatura at hamog na napagmasdan, sa parte ng istasyon (−6,5 K/km at −2 K/km), kapalit ng modelo sa 2 m. Ang impormasyon ay iniingatan sa loob ng 30 minuto; sa makasaysayang mga kaso ay hindi sila humihingi.

Malamig na hangin sa lupa sa sukdulan. Dahil sa espesipikong halumigmig ng 2 m na hindi nagbabago (prudent hypothesis), kinakalkula ng programa ang refractive split sa pagitan ng 2 m at pinakamataas na antas (180, 120 o 80 m) at, kung ang M ay bumaba, ang kakulangan at ang sukdulang nakulong na wavelength (Kerr).

| Labis na Kalagayan (antenna sa loob ng suson) | Pagtutuwid |
| --- | --- |
| inversion (mainit na hangin di - kukulangin sa 1 K) na may ground duct na sumisilo sa banda | +3 |
| Pagbaligtad sa pamamagitan ng super-refraction (dN/dh ≤ −79 N/km) |  |
| antena sa ibabaw ng baligtad, o walang kabaligtaran |  0  |

Ang kabuuan ng dalawang sukdulan ay sa karamihan +4 dB. Sa 144 MHz ay bihirang siluin ang banda ng 100–200 m (ito ay mangangailangan ng malakas na deficit): ito ay karaniwang nagpapalakas lamang ng refraction. Paglalaan ng mga pamantayang moral, na dapat lagyan ng mga batik.

Pinakamainit na dagat sa himpapawid. Sa taglamig, sa isang baybayin tulad ng baybaying Tyrrhenian, ang dagat (16–17 °C) ay kadalasang mas mainit kaysa sa hangin (10–12 °C). Ang malamig na hangin sa ibabaw ng mainit na tubig ay umiinit mula sa ilalim, nagiging mabuway at humahalo: sa daanan ng dagat ang mga tubo ay naglalaho sa lupa at yaong sa pagsingaw. Isang patong sa altitud (e.g. isang regence reversion sa 950–925 hPa) ang nananatili. Dahil dito, mula 1.6.0, ang parusang hangin-dagat na § 9 quater (−1.5 at −3 dB) ay may bisa lamang para sa mga patong na malapit sa lupa; sapagkat ang isang patong na may baseng higit sa 150 m mula sa lupa ay walang inaalis, parehong nasa mapa at nasa kalkulasyon ng ruta. Sa kalkulasyon ng ruta, ang dumi ng hangin–dagat ay nagmumula sa mga mahuhusay na modelo, at ang resulta ay malinaw na nagsasabi nito: "ang mas mainit na dagat ng hangin ng 6 °C: sa loob ng daanan ng dagat ay hinahalo ang hangin, walang humahantong sa lupa o pagsingaw; binibilang lamang nito ang patong sa altitud".

Nakadikit ako sa isang suson sa taas (mapanganib na anggulo). Ang isang nakataas na suson ay nagdadala lamang ng hudyat na maaaring pumasok. Ang isang pahalang na partikulong paikot mula sa isang antena ay umaabot sa Δ metrong mas mataas na may anggulo ng mga √(2 √/ae), na may ae ≈ 8500 km; ang duct ay humahawak nito kung ang anggulo ay hindi lumalampas sa kritikal na anggulo na √(2·deficit·10−6). Ang pinakamalaking grupo sa pagitan ng antena at suson:

Δmax = ae · deficit · 10−6 ≈ 8.5 m para sa bawat M deficit unit

Sa kakulangan ng 20 M pumapasok ang signal kung ang antena ay nasa loob ng mga 170 m mula sa base ng layer. Ang kalkulasyon ay gumagamit ng Δmax sa dalawang punto: sa padaluyan sa buong seksiyon (§ 10) ang partikulong ito ay itinuturing lamang na lampas sa Δmax (3 dB + 1 dB sa bawat 10 m pa); sa partikulong padaluyan ang salik sa mga istasyon ay 0.3 + 0.7·√(fT·fR), na may f = e^(−(distacco −)/200 m). Kung alinman sa dalawang antena ay hindi dumating sa patong, ang resulta ay hudyat dito: mahinang magkasanib, malamang na butas malibang ang suson ay bumaba sa baybayin o may antena sa taas (tingnan ang "bundok na daan", § 10 bis).

Ang "local method" na linya ng resulta ay nagpapakita ng mga modelong ginamit, ang METAR, ang reverse sa dalawang sukdulan, ang itinapong air-sea at ang hook. Ang kahon ay maaaring patayin upang ibalik sa kalkulasyon na 1.5.

## 9 sekso. Ang bisa ng pagbaha sa radyo (mula 1.7.0)

Ang GFS ay may iilang antas na malapit sa lupa (2 m, pagkatapos ay 1000, 975, 950, 925 hPa): isang 30–100 m na padaluyan ay kadalasang bumabagsak sa pagitan ng dalawang antas at ang profile ay hindi ito nalulutas. Kung ihahambing sa isang taon ng radio wave sa arkibong GFS, nakita na ang GFS refractive frayf sa pagitan ng lupa at 100 m lamang ay kumikilala sa mga tubo na mas mahusay kaysa sa kaso (AUC 0.58). Mas mainam ang paggawa nila ng iba pang mga sukat na mabuti ang GFS.

Pagsasanay ng datos. 13 297 radio waves (00 at 12 UTC) Talaan ng 22 istasyon ng Mediterraneo (IGRA v2 archive ng NOAA, Disyembre 2021 – Nobyembre 2022): Gawain ng Dagat, Trapani, Decimomanu, Grottaglie, Udine, San Pietro Capofiume, Cuneo, Ajaccio, Nîmes, Madrid, Murcia, Palma de Mallorca, Zadar, Atenas, Thessal na si Heraklion, Miracinia, Cyprushrugi, Mathuni, Thuni. Sa bawat survey, ang isang padaluyan ay hinahanap sa unang 500 m (dN/dh ≤ −157 N/km sa pagitan ng dalawang antas): may sa 34% ng mga kaso, sa lupa (base sa ibaba ng 50 m) sa 23%, na itinaas sa 11%. Ang GFS ng parehong puntos at ng parehong oras ay mula sa Open-Meteo, na may parehong variables na download ng programa.

Maaaring baguhin. Ang modelo ay tumatanaw: ang mga singit ng N sa 0–100, 100–300 at 300–500 m (inikalkula ngquote mula sa lupa gaya ng sa natitirang bahagi ng programa); temperatura at halumigmig sa 2 m; hangin sa 10 m; pagkakaiba sa pagitan ng hangin sa 2 m at ibabaw (sa dagat ang SST); baligtad at pagtalon ng halumigmig sa pagitan ng 2 m at unang antas sa itaas ng lupa sa pagitan ng 975, 950 at 925 hPa, at ang taas ng antas na iyon; Ang pinakakapaki - pakinabang ay ang pagtalon ng halumigmig, ang temperatura ay 2 m, ang mas mainit o mas malamig na hangin sa ibabaw at ang baligtad.

Modelo. Isang set ng 200 mababaw na mga puno ng pasiya (gradient boong) para sa bawat isa sa tatlong kaso: isinasagawa ang anuman, sa lupa, nakataas. Ang mga puno ay isinusulat sa programa bilang mga talahanayan (walang panlabas na aklatan, ito rin ay nagtatrabaho sa Windows 7). Tingnan ang kalahati ng mga buwan na hindi pa nasasanay:

| Pamamaraan | PAG - AUC | Ang CSI ang Pinakamagaling |
| --- | --- | --- |
| GFS 0–100 m (gaya ng dati) lamang |  0,58  |  0,34  |
| modelo ng radio wave, na isinasagawa ang anumang |  0,78  |  0,45  |
| modelo, mga duct lamang sa lupa |  0,73  |  —  |
| modelo, mga nakaangat na duct lamang |  0,83  |  —  |

Ang pag-aalis ng isang buong istasyon sa isang panahon (ang kaso ng isang lugar na walang mga radioson) ang AUC ay nananatili sa pagitan ng 0,68 at 0,89 halos sa lahat ng dako: mga isla at baybayin 0,68–0,75 (Ajaccio, Cyprus, Heraklion, Palma), Italya at Adriatiko 0,79–0,85. Hindi ito gumagana sa loob ng Anatolia (Smirne, Isparta, 0.5): sa labas ng klima ng Mediteraneo sa baybayin ang halaga ay dapat na maingat. Ang isang modelo na sinanay sa ERA5 sa halip na radio surges ay mas masahol pa (AUC 0,67) at hindi ginagamit.

Gamitin sa pagkalkula. Ang probabilidad ay kinakalkula sa bawat punto ng grid at sa ruta. Ang "Conduit Probability" na linya ng resulta ay nagpapakita ng average sa kahabaan ng ruta, sa lupa at sa itaas, at ang climatological frequency (34%).

Sa pamamagitan ng «Probability of bridge sa pakinabang (try)» sa Details ang probabilidad ay pumapasok din sa pakinabang, kapag ang profile ng GFS ay wala nang buo o malambot na duct, na sumisilo sa banda:

| Kakayahan | Pagtutuwid |
| --- | --- |
| na mahigit 34% | mula 0 hanggang +4 dB (100% → +4 dB) |
| sa ilalim ng 34% | mula 0 hanggang −2 dB (0% → −2 dB) |

Kung walang padaluyan ay nalutas ang pakinabang ay nananatili sa ilalim ng bubong ng dilaw (16 dB).

Sapagkat ang kahon ay pinatay. Sa mga decoding FT8 ng Abril 2022 (§ 14) hindi lamang ang probabilidad ni ang pagtutuwid ang naghihiwalay sa mga simulang araw mula sa mga araw ng paghahambing. Ang katamtamang probabilidad sa kahabaan ng tinanggap na mga ruta ay mas mababa sa mga araw ng pagbubukas pagkalipas ng dalawang linggo: AUC 0.38 para sa anumang duct, 0.36 para sa nabanggit. Dagdag pa sa pakinabang, ang paghihiwalay ay ibinababa mula 0.53 hanggang 0.50–0,52 sa lahat ng mga variant na sinubok (+4/−2 dB, +6/−3 dB, ekstra lamang, mataas lamang). Kinikilala ng modelo ang mga duct na sinusukat ng mga radioson, halos palaging mababa at kadalasang nasa ibabaw ng lupa, hindi nagbubukas sa 144 MHz sa daan-daang kilometro ng dagat. Ang pagsubok sa kaso sa katapusan ng Disyembre 2021 ay gagawin pa. Hanggang sa panahong iyon ang datos ay isa lamang impormasyon.

Ang pag-aaral at iskrip na lumilikha ng mga puno ay nasa mga kasangkapan/networks (pag-aaral. py).

## 10. Namumuhay sa buong ruta

Kung ang patong ay sumisilo sa banda sa hindi bababa sa 80% ng seleksiyon na ginagamit at ang mga istasyon ay hindi nakikita, ito rin ay kinakalkula ang pagkawala sa daluyan: malayang espasyo, pati na ang pagsasanib ng mga antena (3 dB kung ang mga ito ay nasa loob ng padaluyan, mas marami kung ang mga ito ay nasa itaas o nasa ibaba), at stage attenuation πd = 5·10−5·ae·f^(1/3) dB/mrad ng IQTU-R452. Kung ito ay mas mababa sa kawalan nang walang trope ang inaasahang kawalan. [6]

Ang isang banda ay nananatili lamang sa daluyan ng tubig kung ang wavelength nito ay hindi hihigit sa mustro = 2°2·2·(2/3)·√(ΔM·10−)·d (Kerr, eq. 17 [11]). Dahil dito ang parehong patong ay maaaring mabitag ang 23 cm at 70 cm ngunit hindi ang 2 m. Gayunman, ang limitasyon ay hindi net: Si Kerr ay nagbabala na kahit ang mga alon ay ilang beses na mas matagal na dumaranas ng maraming mga daluyan ng tubig, at ang Hepburn at ang VHF/UHF DX Book ay bumabanggit ng mga "sphered" na gilid at "lost" ducts. Mula 1.3.1 ang programme ay gumagamit ng isang malambot na padaluyan: kung ang mustromax ay nasa pagitan ng λmax at 3·λmax, ang pakinabang ay unti-unting nagreresulta mula 15 dB (mga λ = 3·λmax) hanggang sa buong daluyan ng tubig (ile = λmax), na may s = (alingmax/ilevers − 1/3)/(2/3). Kung gayon ang mga kulay sa duct ay ipinahihintulot. Ang troso at ang linyang Meteo sa kahabaan ng ruta ay nagpapahiwatig ng mga punto na may malambot na duct.

## 10 bis. Via Monte

Kapag ang kabalitaan ay isinara sa likuran ng abot - tanaw, ang programa ay naghahanap ng pinakamabuting direksiyon upang ituro ang mga antena: ikinakalat ng maliwanag na dalisdis ang hudyat bilang isang target ng radar. Tumatakbo ito sa abot - tanaw tuwing ika - 5 (maliban sa ±15° sa paligid ng kabalitaan) at sa bawat direksiyon ay umaabot sa maliwanag na abot - tanaw, mahigit na 100 m at sa pagitan ng 1 at 60 km. Ang isang mabilis na tantiya (free space, bitactic transbersiyon at 10 dB para sa bawat antas ng abot - tanaw mula sa tagakalat hanggang sa kabalitaan) ay pumipili ng 4 na lubhang maaasahan, hindi kukulanging 15° mula sa isa; para sa bawat isa:

- Ilagay ang 1, station → relief, sa libreng lugar;
- ang 2, ginhawa → kabalitaan, kinalkula na para bang ang ginhawang inihatid mula 10 m sa itaas, na may gayunding prediksiyon (nang walang parabolikong ekwasyon);
- Pagkumberte sa bistatikong radar ekwasyon, na may σ = σ0·A, σ0 = −15 dB (bundok sa VHF/UHF) at A ang lugar na tinatanglawan ng sinag na R1 (hanggang 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

Ang linyang "Recommended Point" ay nagpapahiwatig ng zimuth ng pinakamahusay na ruta, kung ito ay nagkakahalaga ng mas mababa sa direkta. Sa 144 MHz, na may ginhawa sa 20 km at isang 15° yagi, ang daan sa bundok ay nagkakahalaga ng halos 45 dB ng higit kaysa sa 2 ruta lamang: nangyayari lamang ito kapag ang direkta ay isinara ng mga kalapit na balakid. Ang tantiya ay malubha (±10 dB), lalo na para sa σ0.


Walang nawawala sa bundok (option, mula 1.3.2). Sa "Via monte walang nawawala hanggang sa bundok" ang pagbagsak sa pagitan ng istasyon at ng punto ng diffraction ay itinuturing na null: ito ay tulad ng pagdadala ng istasyon sa tuktok (na antena sa 10 m sa ibabaw ng punto, parehong kapangyarihan, antena at kable). Pagkatapos ay pinipili ng abot-tanaw ang punto na may pinaka-malayang abot-tanaw patungo sa kabalitaan (sa parsiyal, ang pinakamataas) at ang resulta ay nagpapakita ng ruta mula sa punto hanggang sa kabalitaan, na may hudyat at S/N, katabi ang kabuuan sa diffication. Ito'y isang optimistikong hangganan: sinasabi nito kung ang direksiyon ay bumubukas kapag itinataas ng bundok ang hudyat nang mahusay, o kung saan pupunta sa laptop. Ang bawat punto ay ibinibigay gamit ang sampung-character.

## 10 ter. Pagpasok sa isang malayong padaluyan

Kung ang padaluyan na sumisilo sa banda ay nagsisimula sa malayo, sa dako pa roon ng istasyon, dapat na dumating ang hudyat. Dinadala ng programa ang hudyat sa panimulang punto, sa gitna ng padaluyan, para sa diffraction: sa kahabaan ng Copernico profile GLO-30 search sa gilid na may pinakamataas na Fresnel parameter (ITU-R P.526), na may pamamaga ng katumbas na lupain,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

ay mas marami pang attenuation dahil sa kurba ng tuktok (rounded block, P.526-16 § 4.2), na may Rcluving na tinatayang mula sa lupang Copernicus GLO-30 hanggang ±1 km mula sa gilid,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(Para sa m·n > 4 ang anyong 34b ng rekomendasyon). Ang Barsis (NBS, 1963) na sinusukat sa tatlong mahabang mga ruta sa ibabaw ng isang bundok (Colorado, Alaska, Europa) ay average na nawawalan ng 10–20 dB na mas mataas sa huwarang gilid ng Fresnel-Kirchhoff: ang pag-ikot ay nagpapaliwanag ng isang malaking (Barsis at Kirby, 1961: Pikes Peak na may radiasyon na halos 11.5 km). Ang resulta ay maihahambing sa diffraction sa makinis na bilog na lupa; ito ang pinakamasama. Pagkatapos ang hudyat ay naglalakbay sa daluyan ng tubig: malayang espasyo sa buong ruta, ang natitirang attenuation ng P.452 sa bahaging nasa daluyan ng tubig at pinagdugtong ng katumbas (3 dB sa loob, 1 dB sa bawat 10 m sa labas). Kung ang pagkawalang ito ay mas mababa kaysa sa inaasahang kawalan ito ay nagiging mekanismo ("conduct (industriya sa pamamagitan ng diffraction)"). Ito ay ang batayan ng may akda sa heograpiyang Italyano: na may hadlang na malapit sa ilalim ng linya, ang v ay negatibo at ang pasukan ay kaunti lamang ang gastos; na may dorsal na front ay nagkakahalaga ng 15–30 dB.

## 10 quater. ITM (Longley-Rice) at output mula sa duct

Mula 1.3.2 ang programa ay naglalaman ng Irreguular Terrain Model 1.2 ng NTIA/ITS (Longley and Rice, ESSA ERL 79-ITS 67, 1968; Hufford, Longley and Kissick, NTIA 82-100, 1982), isinalin sa C# sa pamamagitan ng opisyal na kodigo ng pamahalaan ng US, na malaya mula sa mga karapatan. Ang salin ay nagbibigay ng parehong bilang gaya ng orihinal: awtomatikong pag-iipon ay naghahambing nito sa bawat pagkakataon sa NTIA C++ code sa limang test cases (nababa sa 0.01 dB).

Tinataya ng ITM ang pagkawala sa normal na atmospera sa tunay na profile na Copernicus GLO-30: na nakikita kasama ng pagninilay-nilay mula sa lupa, diffraction (makapal at pabilog na lupain na may timbang sa pagiging magaspang ng lupa Δ, iyan ang pagkakaiba ng ika-10 at 90° porsyento ng mga kota sa palibot ng tuwid ng mga minimum na parisukat) at troposcatter. Ang reaktibidad ng lupa ay nababawasan sa katamtamang bahagi ng ruta, $N_s = N_0\,e^{-h/9460}$, at nagbibigay ng kurba ng katumbas na lupain,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

Ang programa ay gumagamit ng radio climate ng napiling ruta gaya ng sa § 10 sexies (hanggang 1.3.4 ay palaging ang katamtamang dagat, na may N0 320 sa lupain at 350 sa dagat), na may N0 mula sa average na reactivity ng lugar (soil εr 15, σ 0,005 S/m; dagat ε 81, σ 5 S/m), pahalang polarization at variable sa paglipas ng panahon na wala ang lugar na iyon (ang profile ay kilala). Ipinapakita nito ang kawalan na lumagpas sa 50% ng panahon at ang isa na mayroon ka sa 10% at 1% ng pinakamahusay na panahon. Ang ITM ay hindi nagmomodelo ng mga ducts: ang pagiging madaling gamitin nito sa paglipas ng panahon ay estadistikal, sa pamamagitan ng klima. Nagsisilbi itong pangalawang kalkulasyon ng baseline na katabi ng P.452; ang pagkakaiba ng dalawa ay nagbibigay ng ideya ng kawalang katiyakan.

Ang ikalawang gamit ay ang pangwakas na banat pagkatapos ng isang padaluyan na nagtatapos bago ang katumbas na bahagi. Sa labasan, ang isang virtual na antena ay nakalagay ng kalahati sa daluyan ng tubig at ang ITM ay tumatantiya ng tract sa katumbas na isa, bilang labis sa malayang espasyo sa 50% ng panahon. Ganap na kawalan

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

Kung saan ang isang TX ay ang pagsasanib ng antena (3 dB sa loob, 1 dB sa bawat 10 m sa labas) kung ang padaluyan ay nagsisimula malapit, kung hindi ay ang pagpasok ng § 10 ter. Ito ang limitasyon na ibinigay ng awtor sa kaniyang sarili: ang pagpapatuloy ng suson at, sa kalakhang bahagi, ang pananatili sa attenuation. Kung ito ay mas mababa kaysa sa inaasahang kawalan ito ay nagiging mekanismo ("conduct (exit at final strip ITM)").

## 10 quinquies. Pagpapalalim: mga pulo, mga kipot at land-sea Diversity

Isang halimbawa mula sa Gulpo ng Naples (Anacapri, JN70CN) hanggang sa kanlurang Mediteraneo ang nagpapakita kung saan ang mga ruta ay tumatawid sa mga isla:

| Pag - aalis | Azimut | Kung saan ito tumatawid sa mga isla | Obstacle |
| --- | --- | --- | --- |
| Barcelona |  279°  | hilaga ng Sardinia (Galtura) hanggang 41,05° N, sa pagitan ng 420 at 490 km | mga 30 km timog ng Bocche di Bonifacio; ang Limbara (135 m) mga 20 km mula sa linya |
| Bocche di Bonifacio |  282°  | ang makitid hanggang 41,3° N | mga 11 km |
| Marseille |  296°  | Central Corsica sa edad na 42,2° N | bundok hanggang 2700 m: isang padaluyan sa ilalim ng 2 km doon ay humihinto |
| Valencia, Baleariko |  260–265°  | Gitnang Sardinia | panloob na mga ginhawa |

Para sa Barcelona ito ay sapat upang tukuyin ang 282° sa halip na 279° dahil ang axis ay dumadaan mula sa bibig: 3rd, sa loob ng sinag ng isang normal na yagi.

Ang mga bibig ba ay isang kipot? Para sa mabababang tubo, sa ilalim ng ilang daang metro, oo: ang mga isla ay napapaderan, at sa ibabaw ng lupa, sa araw, sinisira ng init ang pagbaligtad. Ang kipot mismo ay sapat ang lapad: mga 11 km, laban sa isang unang sona ng Fresnel na wala pang isang kilometro hanggang kalahati ng isang 1000 km ruta sa 144 MHz. Ang problema ay lagay ng panahon. Ang mga intuwisyon ay isang imbudo para sa hangin: ang ligal at mistral ay bumibilis at inaalis ang mababang suson. Kadalasang bukas ang daanan bilang heometriya ngunit nagambala bilang atmospera. Sa halip, ang mabuting daanan ay ang tuluy - tuloy na paglaban sa siklo at kaunting hangin.

Ang Earth-sea Diversion. Kinabibilangan nila ito. Isang padaluyan ng tubig na nabuo sa baybayin ng Tyrrhenian ay natigil: ang hudyat ay lumalabas mula sa daluyan ng tubig (ang bahagi pagkatapos ng labasan, § 10 quater) at dapat bumalik sa isa pang padaluyan sa dagat ng Balearics, na muling nagbabayad sa paghati. Ang mga padaluyan sa taas, sa itaas ng 1500 m, ay dumaraan sa ibabaw ng Gallura nang hindi namamalayan; sapagkat ang gitnang Corsica ay hindi kumakapit.

Sa aktuwal: kung ang ruta ay tatawid sa isang bulubunduking isla, subukin ang ilang antas ng pagtutuwid patungo sa kahabaan ng malayang dagat, subalit huwag umasa sa daanan na may malakas na hangin sa makipot na dako.

## 10 sekso. TN101 radio climate at time variable (mula 1.3.5)

Ang TN101 § 10 [25] ay naglalarawan kung paanong ang pagkawala ng isang ruta sa kabila ng abot-tanaw ay nag-iiba sa kahabaan ng median, na may iba't ibang kurba sa pamamagitan ng klima: ang tungkuling Y(q) ay nagsasabi kung gaano karaming dB ang nawawala sa q% ng pinakamahusay na panahon. Ang ITM ay naglalaman ng mga kurbang iyon para sa pitong klima. Ang klima ay mahalaga: sa dagat sa katamtamang klima ng dagat, sa 144 MHz, sa 10% ng panahon na ikaw ay kumikita ng mas maraming dB kaysa sa lupa sa klima ng kontinente, dahil ang mga duct ay mas madalas.

Hindi na naaayos ng programa ang klima: pinipili nito ang klima sa bawat katamtamang punto, kaya nagtatrabaho ito sa buong daigdig at hindi lamang sa Europa. Download mula sa Open-Meteo [26] tatlong taon ng araw-araw na halaga ng ERA5 reanalysis (temperature, halumigmig at presyon ng lupa, ulan) para sa selula ng 0.5° ng karaniwang puntos, minsan lamang; ang mga halaga ay nananatili sa Data/CLIMA. Pagbabalik ng lupa

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

Sa araw - araw, pagkatapos ang taunang katamtamang bilang at ekstinksiyon sa pagitan ng buwanang katamtamang dami, katamtamang halumigmig at taunang ulan. Sinusunod ng mga tuntunin ang mga paglalarawan ng mga klima ng TN101 § 10.2; ang mga hangganan sa pagitan ng isang klima at ng isa pa ay isang pamantayan ng may akda:

- mahigit na 60° na may latitud: kontinental na amo (ang TN101 ay walang mga kurba para sa klima ng polo);
- Wala pang 250 mm na ulan bawat taon at katamtamang halumigmig na mababa sa 50%: disyerto (Ns karaniwang 280);
- sa loob ng 20° mula sa ekwador, Ns ng hindi kukulanging 350 at ekstinksiyon hanggang sa 30: ekuwador (Ns karaniwang 360);
- sa loob ng 32° at ekstinksiyon ng hindi bababa sa 60: subtropikal na kontinental, samakatuwid nga, mga monsoon (karaniwang ekstinksiyon 60–100);
- sa pagitan ng 10° at 32°N 37°0:E / 32°N 370°W / 32°N 370;
- parehong abot-tanaw sa dagat, mahigit 20°: katamtamang dagat sa dagat (ito ang kahulugan ng TN101);
- umaabot sa 30 malapit sa dagat (dagat sa ruta o katamtamang halumigmig na hindi bababa sa 75%): katamtamang dagat sa lupa;
- kung hindi ay katamtamang kontinental (karaniwang ekstinksiyon 20–40).

N0 for ITM ang katamtamang nabawasan sa antas ng dagat, N0 = Ns·e^(h/9460). Kung walang network, ang isang reserbang tuntunin ay ginagamit na may latitud lamang at ang seleksiyon ng dagat, at ang linya ay nagsasabi nito.

Mga pagsubok na may datos ERA5 2023–2025: Capri Ns 339 na may ekstinksiyong 45 (continental tempered sa lupa, sea temperate kapag ang parehong abot-tanaw ay nasa dagat); London 327 at 16 (tempered star); Vienna 319 at 24 Abidjan 381 at 11 (equatorial); Miami 365 at 36 (stropical na asawa); Delhi 337 at 82 (stropical concontinental concontinental); Riad 278 at 37, 90 mm (pagulan). Sa Chile: Antofagasta 341 at 19 (stropical seam: ang baybayin ng Atacama, na may halos nakapirmeng mababang reverse ng Pasipiko), Calama 232 sa lupa, 2257 m, 14 m ng ulan (desert), Valparaíso 331 at 11 (tempered seam), Punta Arenas 313 at 5 (tempered seam).

Ang linyang "Radio climate ( TN101)" ay nagpapakita ng klima, ang dahilan, Ns na may kalahati ng ekstinksiyon at Y: gaano karaming dB ang kumikita sa 10% at 1% ng panahon at kung gaano karami ang nawawala sa 90%. Ito ay long-term statistics at nananatiling hiwalay sa propesiya: ang inaasahang pagkawala ay sumusunod sa panahon ngayon na may profile ng GFS, at ang kabuuan ng dalawang bagay ay bibilang ng dalawang beses sa parehong abnormal na propaksiyon.

## 10 septies. Muling makikita ang prediksiyon at beripikasyon sa pamamagitan ng mga radioson (mula 1.4)

Pagsusuri sa Radioson. Hindi gaanong nakikita ng GFS ang mga duct kaysa sa wari: ang patayong resolusyon nito malapit sa lupa ay mga sampung metro, at ang suson ng isang baligtad ay kadalasang mas manipis. Upang malaman kung gaano ang pagtitiwala sa modelo rito at sa mga panahong ito, inihahambing ito ng programa sa tunay na radio waves ng pinakamalapit na istasyon, mula sa arkibong IGRA v2 ng NOAA [27] (public domain):

- mula sa talaan ng mga istasyon ang pinakamalapit na aktibo sa loob ng 600 km (para sa Capri, Gawain ng Mare, ITM00016245);
- I-download ang kasalukuyang talaksang taon (ito ay nag-a-update tuwing ilang araw) at pinananatili ang mga launker ng 00 at 12 UTC na tumatagal ng 15 araw;
- para sa bawat paglulunsad ay nakukuha ang reactivity N level sa pamamagitan ng antas (na may halumigmig o depresyon sa punto ng hamog), ang mga kota ng mga antas na walang mga ito na may opsometric ekwasyon na nagsisimula sa taas ng istasyon, ang taas ng unang km at ang pinakamalakas na daluyan sa ilalim ng 3000 m (M na bumabagsak na may kahatian ng hindi bababa sa 2 yunit);
- Mag-download mula sa serbisyo ng mga makasaysayang hula ng Open-Meteo [15] ang mga profile ng GFS ng parehong puntos sa parehong oras at suriin ang mga ito ng parehong kodigo ng paghula;
- ang naobserbahang mga duct na nakita ng GFS, ang nawawalang mga kagamitan at maling mga alarma, at ang katamtaman at kuwadradong pagtatapon ng palanas.

Ang beripikasyon ay nasa likuran ng unang kalkulasyon ng isang gamot, sa karamihan ng 12 oras; ang mga file ay nananatili sa Data/IGRA at ang mga numero ay nasa tala ng kalkulasyon. Ang mga mensaheng radiosonde na nagmumula sa pandaigdigang network ng lagay ng panahon (TEMP) ay mayroon lamang pamantayan at mahahalagang antas: ang napakapayat na mga duct ay tumatakas din sa mga ito, at ang paghahambing ay nagsasabi higit sa lahat kung ang GFS ay masyadong mali sa paano man.

Madaling tanggapin. Ang "Affibility" line ay nagbibigay ng mataas, katamtaman o mababang hatol sa inaasahang pakinabang. Hindi ito isang napakalaking probabilidad, na mangangailangan ng mga taon ng paghahambing sa tunay na mga kawing (imperyo 14), kundi isang kabuuan ng mga punto sa kung paano ang independiyenteng mga himaton (author's code):

| Pangungusap | Mga Punto |
|---|---|
| Kasunduan sa pagitan ng mga modelo: katamtamang paglihis sa pagitan ng inaasahang kawalan at P.452 na may mga duct, ang parabolikong ekwasyon, at sa pagitan ng baseline at ITM | hanggang 3 dB +1; mahigit 8 dB −1 |
| Patiunang pagtaya | sa loob ng 24 na oras +1; mahigit 72 oras −1 |
| Patuloy na pagtatayo ng suson sa paggamot | Hindi bababa sa 70% +1; wala pang 30% −1 |
| Pagpupumilit sa suson sa kalapit na mga oras | Hindi bababa sa 70% +1 |
| Pag - unlad ng Radiosonde | Ang GFS ay hindi bababa sa 3 beses lamang sa 4 +1; mas mababa sa isa sa dalawang −1; maling frayf ng higit sa 15 N/km −1 (maximum −1 sa lahat) |
| Mabuhay kumpil sa kahabaan ng ruta (cluster, PSKReporter, APRS, FM-DX), para lamang sa kasalukuyang panahon | 1–2 pares ng mga istasyon +1; 3 o higit pa +2; mga bukasan na may inaasahang pakinabang sa ilalim ng 2 dB −1 |

Mataas mula 3 puntos, katamtaman mula 0 hanggang 2, mababa sa sero. Ang isang live na kumpanya ay tumataya bilang isang pares ng iba't ibang istasyon, sa direksiyon sa loob ng 20° mula sa ruta at may katamtamang punto sa loob ng 150 km mula sa linya nito, sa huling oras at kalahati. Sa kaso ng mga arkibo (§ 3 ter) walang mga radioson o live na kumpil.

## 11. Paghahambing sa ITU-R P.452

Ang paghahambing na linya P.452 ay naglalapat ng paraang ITU para sa mga duct at repleksiyon sa mga layer (P.452 § 4.5 [6]) sa ΔN median ng GFS sa halip ng climatological one at p = 20% bilang isang calibration constant, tulad ng sa pag-aaral ng CSIRO [10]. Kabilang dito ang pagkawala ng empirikal na pagsasanib na Alf sa ilalim ng 0.5 GHz (mga 28 dB hanggang 144 MHz, 3.5 Isa lamang itong paghahambing: ang inaasahang kawalan ay nananatili sa parapo 9.

Mula 1.4: P.452-18 kumpleto at napatunayan. Ang paghahambing ay gumagamit ngayon ng lahat ng pangunahing pamamaraan ng P.452-18 [29] (§ 4.1–4.6): malayang espasyo na may gas at multipath, diffraction na may pabilog na lupain at profile ni Bullington sa tamang makinis na ibabaw para sa mga balakid, troposcatter, ducts at repleksiyon sa mga layer, at ang kanilang kombinasyon. Ang ΔN at ang N0 ay nagmula sa GFS at mula sa lugar sa halip na sa mga mapa ng ITU. Ang code ay napatunayan sa pamamagitan ng opisyal na test cases ng grupong ITU pag-aaral 3 (na tinipon sa proyektong Py452 [29]): sa 194 kaso hanggang 2 GHz nang hindi nilalamon ang lupa ang average na paglihis sa kabuuang pagkawala ay 0.06 dB, ang sukdulang 0.54 dB; diffraction 0.10 dB sa katamtaman, troposcatter 0.002 dB. Ang beripikasyon ay nakapagtuwid ng dalawang pagkakamali ng mga naunang bersyon: ang termino ng pagsasanib ng mga duct ay gumamit ng dalas sa MHz sa halip na sa GHz (mga 60 dB ng labis, offset sa ibang lugar), at ang diffraction ay humiwalay sa mga koleksyon ng makinis na ibabaw na limitado na, na may mga pagkakamali hanggang 15 dB sa ilang profile.

Inihambing din ang ITM (§ 10 quater) sa mga test case ng NTIA [30] code (point-point): ang limang bahagi ng opisyal na talaksan ay nagbibigay ng parehong halaga kada porsiyento ng dB.

## 11 bis. Parabolikong ekwasyon (mula 1.3.1)

Ang Parabolikong Equation Line ay isang pang-apat na kalkulasyon, na paghahambing lamang, na ginawa bilang mga propesyonal na programa para sa mga duct (PETOOL; ang wave-propagation frameion ng M. Lytaev, lisensiyang MIT): sa halip na i-estima ang pakinabang mula sa mga patong, ang alon ay sumusulong sa kahabaan ng ruta sa pamamagitan ng split-paste na pamamaraan ng Fourier sa loob ng binagong M repractive profile ng GFS, na kinuha mula sa punto ng mas malapit sa bawat distansiya. Ang mga antas ng GFS ay idinaragdag sa tinatayang mga pagtalon ng mga potensiyal na duct (calculum A, 50 m sa kalahating layer). Ang lupang si Copernicus GLO-30 ay pumapasok sa mga hakbang (sa ilalim ng lupa ang field ay null), ang lupa ay konduktor at ang sinag ng antena ay isang Gaussian na may tinatayang bukas mula sa pakinabang. Nakikita ng kalkulasyon ang mga padaluyan, yaong natatalo, ang diffraction at ang pagsanib ng mga antena; hindi nito nakikita ang troposcatter, na pinaghihiwalay. Kasunod nito ang 'profile match': katulad ng sa pamantayang atmospera ay mas mababa ang isa na may inaasahang profile.

Mula 1.3.2:

- Ang propator ay nasa malapad na anggulo, na may eksaktong yugto ng malayang espasyo:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- ang ilalim sa dagat at sa baybaying kapatagan sa sero altitud ay sumasalamin sa codibilidad ni Fresnel sa pahalang na polarisasyon, anc = ε − − − −·60·σ (sea εr = 81 at σ = 5 S/m; bansa 13 at 0.006 S/m), sa malinaw na anggulo ng ruta:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- Ang pagiging magaspang ng dagat ay nagbabawas ng hindi nagbabagong pagninilay-nilay ayon kina Miller at Brown, na may epektibong taas ng alon mula sa hangin hanggang 10 m (σh = 0,0051·U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- sa dagat, kasama sa profile M ang tubo ng pagsingaw (parapo 9 ter) na may neutral na logarithmic profile:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Ito ay sumusubok sa prototype (10 m antena sa dagat, magkamit sa pamantayang atmospera sa 100–300 km): na may δ = 10–30 m ang droption duct ay nagbibigay ng 1–3 dB sa 144 MHz, 8–37 dB hanggang 432 MHz at 21–66 dB hanggang 1296 MHz. Sa 144 MHz sa pahalang na polarisasyon ang dagat ay sumasalamin halos bilang isang metal (| | η higit sa 0,99 hanggang sa ilang ikasampung bahagi ng digri) at magaspang ay may kaunting halaga: ang bagong ilalim ay nagbabago ng ilang mga ikasampu ng dB; ito ay may halaga ng higit mula 432 MHz pataas.

Mga hangganan: sa ibabaw ng lupa ang patayong profile ay nananatili na gaya ng sa mga antas ng GFS, kaya ang manipis na mga duct ay nananatiling hindi nakikita; ang lupa sa mga hakbang ay tinatayang; ang sinag ay nananatili sa loob ng ika - 6.

## 12. Mga antena, hudyat at ingay

- Yagi DL6WU: ≈ 9,4 + 7,8·log10(boom/Grp) dBd (2,35 dB para sa dobleng boom, DL6WU sukat sa VHF Communications 3/1982), at 2.15 para sa dBi [12].
- EIRP = kuryente − kable + TX pakinabang.
- Signal na natanggap = EIRP − inaasahang pagkawala + RX with − RX cable. S-meter IARU: S9 = −93 dBm, 6 dB kada yunit.
- External na ingay ayon sa ITU-R P.372 [13]: galactic (Fa = 52 − 23 log f) na mas artipisyal ayon sa kapaligiran (city, residential, rural, tahimik na rural) o isang sulat-kamay na temperatura ng antena.
- Tsys = Ta + Tpre + [290(Lc − 1) + 290(Fr − 1)·Lc] / Gpre hanggang sa mga terminal ng antena (Friis force). Mula 1.3.5 ang himpilang tumatanggap ay palaging may antenang preamp, nakapirmeng parameter: numerong ingay 0.8 dB (Tpre = 59 K) at nagkamit ng 20 dB. Sa likod ay naroon ang kable (los Lc) at ang radyo, na may saligang F ingay bilang 6 dB. May 1 dB na kable ang kable at ang kontribusyon ng radyo ay bumababa mula mga 1160 K hanggang 12 K: ang ingay ang nagpapasiya sa kalangitan, sa kapaligiran at sa preamp. Ang pagkakamit ng 20 dB ay isang karaniwang halaga na pinili ng programa.
- S/N sa SSB, CW at FT8 sa banda ng bawat paraan, kumpara sa stand set.
- Ang probability for period (mula 1.3.2): evancence sa loob ng oras ay isang normal na distribusyon ng S/N sa paligid ng katamtamang oras na halaga. Ang Bray (QST, Nobyembre 1961, p. 39, sa mga kurba ng Norton 1959) ay nagbibigay ng amplitude na 13.5 dB na higit sa 100 milya, i.e. mga 7 dB na mababa at 7 na mas mataas sa katamtaman, na halos bumabagsak na mababa sa 100 milya (3,5 dB hanggang 50 milya); para sa isang 'solid' connection ito ay nangangailangan ng 7 dB mula sa badyet. Nakuha ±7 dB bilang ±2°N σ = 3,4 dB mahigit 160 km, proporsiyonal sa layo sa ibaba. Ang probabilidad na ang isang yugto ay nakahihigit sa bungad ng daan ay

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  na may Φ normal na tungkuling pamamahagi: margin 0 dB = 50%, +3,4 dB = 84%, +7 dB (ang 'solid' na gilid ng Bray) = 98%. Hindi kasama rito ang kawalang katiyakan ng modelo, na mas malaki.
- Digital Ways: S/N in 2500 Hz kumpara sa mga stage na may sukat na 50% decoding, walang naunang impormasyon (AP). FT8 −21 dB at FT4 −17,5 dB sa puting ingay; kapag ang mekanismo ay troposcatter, ang mga gateway ay ginagamit na may evancence "media latitud na nagambala", FT8 −18,6 dB at FT4 −15,2 dB [21]. Ang B at C ay may mga tono na 2 at 4 na beses na mas malawak at, sa pamamagitan ng maliit na Doppler extension ng 144 MHz troposphere, ang parehong stack. Sa sasakyang panghimpapawid, ang Doppler ay maaaring lumagpas sa mga tono ng Q65 -60A (1,7 Hz): mayroong mas mainam na 30B o 15C. JT65A −25 dB [22]. Ang AP decoding (pangalan ng alam na o dulo ng QSO) ay nagbibigay ng mga 2 dB ekstra para sa FT8 at 1.5 hanggang 2,6 dB para sa Q65; hindi pumapasok sa bungad dahil hindi ito tanggap para sa lahat ng QSO. Ang «−24 dB» na kadalasang binabasa para sa FT8 ay ang limitasyon ng mga ugnayang WSJT-X o AP decoding, hindi ang stall sa 50%. Q65 Q65 Q65 [24]

## 13. Sagot at mga panahong datos

Ang bawat kalkulasyon ay sumusukat sa sarili nitong oras: GFS profile (network, analysis, integral na breaks ng 20 s sa pagitan ng mga stage para sa Open-Meteo limit), Copernicus GLO-30 kalupaan (na may download ng mga panes, 15–30 MB bawat isa, lamang ang unang pagkakataon), kalkulasyon. Binubuod sila ng Response Time line; sa rehistro nagsisimula ang mga hanay sa TEMPI. Kapag ini-upgrade ang grid, ang rehistro ay nag-uulat din ng GFS race na ginagamit, kapag ito ay naging available at kung gaano katanda ang datos.

Mula 1.3.2 maaari mo ring piliin ang ICON-2I, ang modelo ng Agency ItaliaMeteo at Arpae sa Italya sa halos 2.2 km, sa pamamagitan ng Open-Meteo (model italia meteo arpae icon 2i, dalawang lahi kada araw, 3 araw). Ito ay sumasaklaw lamang sa Italya at sa mga kalapit na dagat at may hindi gaanong mababang antas ng GFS (1000, 925, 850, 700, 500 hPa): para sa mga duct sa taas ay hindi mas mabuti kaysa sa GFS, ngunit ang pinong grid ay naglalarawan ng mahusay na mga baybayin, isla at dagat sa 2 m, na ang daluyan ng pagsingaw. Ang mga variable na ang isang modelo ay walang (strate limit, temperatura ng ibabaw...) ay nag-aalis ng kanilang mga sarili mula sa kahilingan. Mula 1.3.2 ang awtomatikong pinagkukunan ay gumagamit lamang ng NOMADS; nagsisilbi ang Open-Meteo kung hindi tumutugon ang NOMADS at para sa mga kasong pangkasaysayan. Sa "Update by self" box (ipinaliwanag ng fault) ang propesiya ay hindi na-clacked: sa pagbubukas, sa bawat bagong GFS race sa NOMADS (mga 5 oras pagkatapos ng panahon ng karera) at kapag ang nakikitang lugar ay lumabas para sa higit sa sangkapat mula sa grid; sa karamihan ng pagtatangka sa bawat 15 minuto, hindi kailanman may makasaysayang kaso.

Ang mga kahilingan ng open-Meteo ay may hangganan bawat minuto, kada oras at bawat araw para sa bawat internet address. Ang mga downloaded profile ay natitipid sa disk (Dati/cache-gfs) para sa bawat karera at bawat modelo: na may parehong karera, na nagbabago sa bawat 6 na oras, ang mga punto na na-download na ay hindi na muli. Sa awtomatikong pag-uumpisa mo mula sa NOMADS at Open-Meteo nagsisilbi lamang para sa mga nawawalang puntos; sa Open-Meteo lamang, sa oras o araw-araw na limitasyon ay huminto ka agad at sinabi kapag sinubukan mo muli. Ang makasaysayang mga kaso ay hindi kinakupkop.

## 14. Ipakitang tama ang modelo

Ang paghula ay dapat ihambing sa tunay na mga koneksiyon. Pinananatili ng talaan ng kalkulasyon ang bawat numero; iniingatan ng arkibo ng programa ang mga anunsiyo at mga decoding. Para sa 432 at 1296 MHz, kung saan kakaunti ang mga batik, kailangan nila ng mga ulat mula sa mga operator: sino ang gumawa ng koneksyon, sa anong oras, sa anong hudyat. Ihambing sa loob ng maraming oras ang inaasahang pakinabang sa panukat na hudyat ay nagsasabi kung ang mga pasukan ay ililipat.

Ang mga test program na ginagamit para sa P.452 at ITM ay nasa source code tools folder; ITU test cases ay dapat i-download ng hiwalay, dahil ang programa ay hindi redistribote ITU data.

## Pinagmumulan

1. NOAA/NCEP, Global Expecide System (GFS), global model sa 0.25°, apat na karera kada araw.
2. Open-Meteo, propesiya ng API (bukas-meteo. com), gfs distinct model, variables sa mga antas ng presyon at racing metadata.
3. Copernicus DEM GLO-30 (ESA; WorldDEM © DLR e.V. 2010–2014 e © Airbus Defence and Space GmbH 2014–2018, na inilaan bilang bahagi ng Copernicus ng Unyong Europeo at ESA), 1 ikalawang arc, GeoTIFF frames sa bukas na rehistro ng Amazon Web Services. Reserve: NASA/USGS Copernicus GLO-30 sa Terrain Tiles "skadi" ng AWS.
4. ITU-R P.453, The radio refractionive index: ang pormula at refractivity date nito, na may digital channel maps (School Group 3, © ITU, personal at hindi-commercial na gamit).
5. B. R. Bean, E. J. Dutton, Radio Meteorology, NBS Monograph 92, 1966: Table 6.5 at § 4.4.
6. ITU-R P.452-16, mga pamamaraan ng paghula para sa pagtatasa ng interbensiyon sa pagitan ng mga istasyon sa ibabaw ng Lupa sa mga frequency sa itaas ng mga 0.1 GHz: § 4.2 (diffration), eq. 45 (troposcatter), § 4.5 at eq. 49 (conducted).
7. ITU-R P.834, Mga Epekto ng tropospherikong refraction sa radiowave propagation.
8. ITU-R P.525, kalkulasyon ng free-space attenuation.
9. ITU-R P.526, Propagasyon sa pamamagitan ng diffraction: eq. 31 (cutcheon) at § 3 (sphereng lupain).
10. B. Indermuehle, H. Suzuki, Tropospheric Ducting Prediction batay sa GFS Model Data sa Inyarrimanha Ilgari Bundara, ang CSIRO Murchison Radio-astronomy Observatory, Publications ng Astronomical Society of Australia, 2026 (arXiv 2608.12861).
11. D. E. Kerr, Propagation of Short Radio Alones, MIT Radiation Laboratory Series vol. 13, 1951: eq. 17 at 18.
12. G. Hoch DL6WU, «Extremely Long Yagi Antennas», VHF Communications 3/1982, p. 130 et seq., igos. 1 (Ginamit 432 at 1296 MHz ayon sa haba ng boom).
13. ITU-R P.372, ingay ng radyo: galactonic at artipisyal na ingay para sa kapaligiran.
14. NOAA/NCEP, NOMADS, GRIB filter of the GFS 0.25° time (nomads.ncep.noa.gov); WMO GRIB2 format, komplikadong pag-impake na may mga pagkakaiba-iba ng spray.
15. Open-Meteo, Historical Aspect API (model presect archive mula sa mga 2021).
16. LukiBox, TropoLink, disenyo ng mga ruta ng troposcatter na may lisensiyang P.617, NBS TN101 at ITM sideed (GitHub, Apache 2.0).
17. ITU-R P.617-5, Propagation promision techniques at data na kailangan para sa disenyo ng trans-horizon radio-relay system, 2019.
18. RSGB, VHF/UHF Handbook; DL2FZN pagpapatupad (andi-f/troposcatter on GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Tropospheric dinadaglat ang propagasyon at sirkulasyon ng atmospera", Journal of Research of the NBS 64D, 1960, doi 10.6028/jres.064d.014: signal na lampas pa sa abot-tanaw (1365 at 9380 MHz, sa dagat) at patayong paggalaw ng hangin.
20. ARRL Handbook 2022 (99a ed.), § 19.4.3–19.4.4: Troposferical weather at propagation.
21. S. Franke, B. Somerville, J. Taylor, The FT4 and FT8 Communication Protocols, QEX Hulyo/Agosto 2020.
22. W3SZ, digital slow mode clocks ( JT65, JT9, QRA64) at mode choice ayon sa propagation, 2019.
23. QST, "The World Abody 50 MHz", Nobyembre 2022: pagbubukas ng 14–15 Agosto 2022 sa pagitan ng Manitoba at Kansas/Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Quick-Start Guide to Q65, 3 Abril 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss for Tropospheric Communication Circuits, NBS Technical Note 101, 1967 edisyon ng magasin: § 9 (troposcatter, F(θ), H0), § 10 at Annex III (radio klima at variable sa paglipas ng panahon).
26. Open-Meteo, Historical Weather API (ECMWF ERA5 review mula 1940; Copernicus Climate Change Service, CC BY 4.0 lisensiya).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), bersyon 2, NOAA National Centers for Environmental Information, doi 10.7289/ V5X63K0Q (public domain): data format igra2-data-format.txt at station list.
28. Ang FM-DX Webserver (NobishSVK at cooperators, lisensiya GPL-3.0) at talaang pampubliko ng mga server.fmdx. Org.
29. ITU-R P.452-18, ang mga pamamaraan ng paghula para sa pagtatasa ng interbensiyon sa pagitan ng mga istasyon sa ibabaw ng Lupa sa mga frequency sa itaas ng mga 0.1 GHz, 2023; mga test case ng grupong pag-aaral 3 (validation cases), gaya ng nakolekta sa I. Stevanovic, Py452 (GitHub).
30. NTIA/ITS, Irreguular Terrain Model (ITM) 1.2.2, reference code at point-point test cases (GitHub NTIA/itm).
31. ITU-R M.1371, Technical characters para sa isang automatic identification system gamit ang time division multiple access sa VHF maritime mobile frequency band.
32. Kystverket (Norwegian Coastal Administration), AIS data open sa tunay na oras, IEC flow 62320-1 sa 153.44.253.27:5631, NLOD lisensiya.
