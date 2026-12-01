# Manual de previziune

> Traducere automată de către italian: în caz de îndoială ghidul italian este valabil.

Fila de prognoză calculează de la sine propagarea troposferului: o hartă a indicelui pe zona vizibilă și semnalul furnizat între stația sa și un corespondent. Acest manual descrie fiecare date, modul în care sunt calculate și de unde provine. Numerele în paranteze pătrate se referă la sursele din partea de jos; în program fiecare date ale rezultatelor are un comic (simbolo i) cu aceeași sursă și trimiterea la alineatul.

## 1. Ce face şi ce face

Previzionarea profilelor verticale de temperatură și umiditate ale modelului GFS [1, 2] derivă din reactivitatea stratului de aer pe strat și estimează cât de mult câștigă semnalul în comparație cu o atmosferă normală. Pe traseu se adaugă sol real (Copernicus GLO-30 [3]), difracție, Troposcatter, conducte și zgomot receptor.

Nu este o măsură: este o estimare făcută pe un model meteo cu niveluri îndepărtate sute de metri. Acesta servește la compararea situațiilor (mai bine decât ieri, 70 cm mai bine de 2 m, acest tratament mai bine decât atât), pentru a nu garanta o conexiune. Punctul 14 explică modul în care se colectează probe pentru validarea acesteia.


> "Producţia nu poate fi generalizată, ci studiată în relaţie cu morfologia locală.
> Volker Grassmann, DF5AI, raportat de Flavio Egano, IK3XTV (Propagare pe 2 metri)

Este principiul care ghidează calculul punct-punct: fiecare rută este calculată pe teren, cu orizonturile sale, marea sa și reliefurile sale; harta oferă imaginea generală, tratează răspunsul.

## 2. Comenzi lingvistice

- Bandă: 144, 222, 432, 1296 sau 2320 MHz (222 și 2320 de la 1.5.0). Harta și calculul utilizează banda aleasă. 222 MHz este o bandă de numai regiunea 2 (America). Pe 2320 MHz câștigul antenei este cel al unui Yagi atâta timp cât boom-ul indicat (formula DL6WU): pentru o parabolă ai pus boom-ul care dă același câștig.
- Acum: cursorul mută prognoza de acum până la 72 de ore înainte, în 3 ore.
- Prognoza de actualizare (zona vizibilă): descărcați profilurile GFS pe o grilă de cel mult 240 de puncte care acoperă harta vizibilă. Smoala grilei (0,5° sau mai mult) depinde de mărire.
- Stop: întrerupe o descărcare sau calcul.
- Detalii de arătat (figura din dreapta a hărții): trei nivele, esențiale, normale și complete, porniți un grup de cutii; fiecare cutie poate apoi schimba manual. Cutiile sunt în trei grupe:
  - Pe hartă: izolinee del win, de asemenea, 3 Culorile rămân mereu.
  - În calculul semnalului: toate liniile de calcul, profilul plat al Pământului, jurnalul de calcul și jurnalul de fișiere detaliate.
  - Corecții și date live: corecții meteorologice (Misme, subsidence), contrast aerian-mare, vreme profundă (ICON/AROME, METAR), medii cu pete (corridoi), APRS 2 m salturi și LoRa, dincolo de munte fără pierderi (punctele 4 bis, 9 bis, 9 quater, 9 quinquies și 10 bis).
  - Essential deține numai izoline, corecturi meteo și media cu pete; normal adaugă izobare, inversiune, semne meteorologice, vedere directă, pământ plat, aer-mare și APRS; complet-l activați. Nivelul schimbă doar ceea ce vezi și ce corecturi introduc: calculele rămân aceleași.
- Sursa de date și caz istoric: de unde apar profilurile și în ce zi vă uitați (punctele 3 bis și 3 ter).
- Stația mea și locul corespunzător: localizator, antene, putere, cabluri, zgomot (punctele 7 și 12).
- Se calculează semnalul și capacul în optica: cele două calcule de la sol (între 8 și 13).
- Jurnalul de calcul: fiecare pas cu numerele utilizate, de asemenea, în fișierul Data/ prognoza-calcoli.log.

## 3. De la datele GFS la profil

Pentru fiecare punct al rețelei și la fiecare oră citim presiunea pe sol, temperatura și umiditatea la 2 m, vântul la 10 m, înălțimea stratului limită, CAPE și temperatura și umiditatea în raport cu 1000, 975, 950, 925, 900, 850, 800, 700, 600 și 500 hPa. De la 1.3.0 puteți citi și vântul la 850 hPa și viteza verticală la 850 și 700 hPa (punctul 9 bis).

Nivelurile sunt calculate cu formula ipsometrică și temperatura virtuală; nivelurile de sub sol sunt eliminate. Pentru fiecare nivel:

- N = 77,6/T · (P + 4810·e/T), cu T în kelvin, P și hPa și cu presiunea de saturare a UIT-R P.453-14, eq. 9, cu factorul de corecție EF (controlat în textul oficial) [4].
- M = N + 157·h, cu h în km: reactivitatea modificată. În cazul în care M merge acolo este o conductă.

## 3 bis. Sursa datelor

Meniul Data Source alege de unde provin profilele:

- Automat (recomandat): GFS mai întâi de la NOMADS [14], serviciul NOAA care distribuie modelul: pentru fiecare moment programul cere două decupaje ale zonei în format GRIB2 și le citește de la sine; NOMADS nu are limită zilnică, doar una pe minut pe care programul o respectă. Cu grile largi (de la 0,5° la mai sus) foloseste 0.5° sau 1st fisiere la fiecare 3 ore, mult mai usor. Punctele pe care NOMADS nu le dă sau toate dacă NOMADS nu răspunde, întrebați Open-Meteo [2]. Cele două arcuri oferă acelaşi model şi aceeaşi cursă, astfel încât să puteţi amesteca în aceeaşi reţea.
- GFS de la Open-Meteo: numai Open-Meteo, ca în 1.2 (la limita pe minut este de așteptat).
- GFS de la NOAA NOMADS: numai nominalizări. Mai lent de descărcat (două fișiere pe oră, jumătate de secundă între o cerere și cealaltă pentru a nu depăși limita NOAA), dar nu consumă limita Open-Meteo.
- ICON-UE (DWD) și ECMWF IFS 0,25°, de la Open-Meteo: alte modele decât GFS, care se aplică în întreaga rețea și pentru rute. Acestea nu se amestecă cu GFS: compararea a două modele în același timp este o modalitate simplă de a vedea cum prognoza este incertă. ICON-UE acoperă doar Europa; ECMWF nu are toate nivelurile de presiune GFS (sar nivelurile lipsă) și este posibil să nu aibă nivelul limită.

Sursa utilizată este scrisă în linia de stare și în prima linie de rezultate (Data source), cu câte puncte au sosit de la fiecare serviciu și câte din cache. Cache-ul discului este separat prin model.

## 3 ter. Cazuri istorice

Meniul Istoric Case analizează o deschidere documentată cu o arhivă Open-Meteo [15] Previziunile GFS: harta se mută în zona cazului, banda se stabilește singură și cursorul de timp pleacă din prima zi a cazului. Apăsând Prognoza Actualizării, descărcați profilurile acelor zile; calculul semnalului funcționează ca pentru prognoza curentă. Serveşte la compararea modelului cu ceea ce s-a întâmplat cu adevărat.

Primul caz este cel din 14 și 15 august 2022, menționat la QST (noiembrie 2022, "Lumea peste 50 MHz" [23]): o deschidere sub o presiune ridicată între Manitoba și Kansas/Missouri, de la 144 la 1296 MHz aproape toate în FT8, cu recordul canadian la 10 GHz de 1228,56 km în Q65 și semnale până la 1941 km. Cea de-a doua este deschiderea între 29 decembrie 2021 și 2 ianuarie 2022 cu privire la tiren și vestul Mediteranei la 144 MHz, din relațiile IC8TEM: primele deschideri pe 29 (până la 737 km), mai larg la 31 ( IT9GSF Pentru cazurile mai vechi (de exemplu septembrie 2000), arhiva Open-Meteo nu are date. În arhivă nu există o înălţime limită a stratului: nu se aplică corecţia acestuia. EB5EA

## 4. Indexul și culorile

Pentru fiecare strat între două nivele programul compară picurarea N cu pragurile din tabelul 6.5 de Bean și Dutton [5]: de exemplu între 1000 și 850 hPa o scădere de până la 60 N/km este normală, peste 100 N/km este super-refracție. Un strat super-refractiv este în valoare de 10 până la 15 dB de câștig; o conductă care blochează banda de la 20 la 25 dB, în funcție de deficitul de vânt puternic M. pe sol, nivel de limită ridicată și CAPE ridicat reduce câștigul, deoarece îndepărtează sau rup straturile [5, § 4.4].

Culoarea este câștigul estimat în dB, cu o scală fixă egală în toate temele:

| Câştig | Culoare | Semnificație |
| 7 dB | Nimeni | Atmosfera aproape normală |
| 7 | albastru | gradient peste normal |
| 10 | verde | strat super-refractiv |
| 13 | galben | strat puternic, dar fără conductă pentru bandă |
| 16:18.5 dB | portocaliu | strat foarte puternic sau canal prea subțire |
| 1 | roșu | Banda de prindere a conduitului |
| de la 21 dB | Purpuriu | Conductă puternică și profundă |

Cu caseta de afișare, de asemenea, 3 Un geam punctat delimitează zona acoperită de propria sa prognoză și prezintă câștigul vizibil maxim: dacă harta rămâne fără culori, deoarece atmosfera este aproape normală, nu pentru că datele lipsesc. În timpul descărcarii unui nou clic pe Prognoza Actualizare nu-l întrerupe; pentru a-l opri acolo este Stop.

Culorile sunt opace la 82%, astfel încât fundalul temei doar le schimbă. Grila de localizare și numele pătrate sunt proiectate peste culori. În cazul în care predicția dumneavoastră nu este acolo, dar Hepburn sau F5LEN da 5 sau mai multe cărți de șah apar cu culoarea acelei surse.

Harta judecă fiecare punct singur. Calculul semnalului controlează în schimb faptul că stratul este continuu de-a lungul traseului (punctul 9): o rută care traversează foarte galben poate da mai puțin decât harta te face să crezi.

## 4 bis. Previziuni la vedere: coridoare (de la 1.3.3)

Criteriile autorului: un singur link nu trebuie să tragă o conductă. O recepție izolată și scurtă poate fi dispersarea unui plan de tranzit (pachetul APRS este foarte scurt), o deschidere de câteva minute sau o eroare, și ar da "ducții de dropping" ei înșelă. Programul recunoaște un coridor atunci când, în aceeași bandă:

- cel puțin 3 perechi de stații independente (fără stație comună) lucrează pe rute de cel puțin 300 km;
- rutele sunt paralele: azimutul se situează la ±15°, punctele medii la 150 km de axa comună;
- toate în ultimele 30 de minute, iar fasciculul se repetă la o distanță de cel puțin 10 minute (persistență);
- pentru ARS, un salt contează numai dacă se repetă același salt;
- de la 1.3.4, rutele de peste 1500 km contează numai dacă fasciculul provine din cel puțin două surse diferite (de exemplu, PSKReporter și un cluster): de la o singură sursă, până la acele distanțe de 2 m, sunt mai des EME, meteoriți dispersați sau locatori greșiți decât Tropo.
- de la 1.3.4, acestea nu numără staţiile "la raze": care în ultima oră au cel puţin 5 corespondenţi peste 1000 km răspândiţi pe un ventilator de cel puţin 150°. În 2 m tropa este direcţională; un receptor care "free" împreună Israel, Portugalia, Anglia şi Italia de la 2000;3700 km, de multe ori cu semnale pozitive, are aproape sigur frecvenţa configurat prost. În arhiva de 17 I5MZY OH6HLH OZ1ITS F4LUK OM8ABC SP2JLR

Surse: cluster spot (nu AS/ACS), PSKReporter prin MQTT, QSO și WSJT-X/JTDX/MSHV decodings și APRS sare în 2 m și LoRa 433/868 MHz.

2 m şi Lora. Programul APRS-IS de citire numai (rotate. aprs2.net, filtru pe Europa) și extrage salturi radio între stații de locație cunoscute (sursa → digipeater → IGate), cum ar fi harta VHF a DXView și APRS PropView (RF-YVY, Apache 2.0). Trei benzi sunt în valoare de: 2 m, LoRa 433 MHz (coridoarele de bandă 432) și LoRa 868 MHz (corridoi care contează pentru 1296: o conductă care aduce și frecvențele de 868 MHz). Trupa vine de la LoRa pentru a apela (lista de dispozitive) și de la frecvențele sau cuvintele din comentariu; un salt este valabil doar între două stații ale aceleiași benzi.

Punctul delicat este repetoare active: un semnal primit la 500 km poate fi sosit cu două sau trei retransmisii digipeater. Prin urmare, un salt contează numai dacă este între două transmițătoare reale și consecutive:

- calea trebuie să fie urmărită: fiecare digipeater care a retransmitat și-a pus numele, iar saltul este măsurat între unul și altul; un alias utilizat fără nominalizare (WIDE1*, WIDE2*, alias regional) rupe lanțul și acea întindere nu se pune;
- retransmisii ascunse: programul reaminteşte calea pe care fiecare sursă o cere de obicei (de exemplu WIDE2-2). În cazul în care un pachet vine cu un salt în mai puțin (WIDE2-1) și nu se explică nominativ, un digipeater l-a retransmit fără urmărire și pachetul este aruncat; sursele nu au mai fost văzute înainte nu conta;
- Digipeater in the middle of the road: if between the two stations, more or less on the street, there is a digipeater of the same active band in the last three hours, the jump is spulbered, because it could have retransmised (it specificly for the digipeater LoRa that retransmit without change the way);
- pachetele non-radio (qAC, qAX, TCPIP), cele direcţionate de pe internet de la un IGate (a treia parte), HF şi frecvenţe diferite, staţii la altitudine peste 1500 m (paloni, avioane) şi salturi peste 1500 km.

Efectul asupra hărții (de la 1.3.4). Acesta atrage doar zona în care este garantat minimul: o bandă de ±60 km în jurul părții centrale a fiecărei rute (de la 15% la 85% din lungimea sa), nu pe stațiile de la capete, în cazul în care conducta nu poate fi prezentă. Benzile tuturor coridoarelor sunt trase împreună, într-o culoare neutră (textul) și semi-transparentă: suprapunerile nu se adaugă, iar culoarea nu confundă cu violetul scalei (21 dB și dincolo). Etichetele (trasee, distanţă medie, câştig minim) sunt scanate una cu cealaltă; trecerea cu mouse-ul pe o etichetă apar secţiunile coridorului.

În zonă și numai în apropierea timpului curent (±90 minute), prognoza nu scade sub minim. Raţionamentul este: dacă staţiile trec cu adevărat, propagarea este acolo, indiferent de modelul meteo.

Deoarece rutele scurte valorează puțin (de la 1.3.4). În 2 m, între 300 și 600 km, două stații bune (aproximativ sute de wați, antene, FT8 sau CW) se conectează aproape în fiecare zi chiar și cu atmosfera normală, pentru troposcatter: semnalul difuzat de micile nereguli ale aerului în volumul comun al celor două pachete. Trei sau patru locuri la 500 km spun că trupa funcționează ca de obicei, nu că ar exista o deschidere: GEKO Magazine n. 69 ( IU3QEZ) estimări pentru Troposcatter cu 2×10 elemente care curge de aproximativ 440 km în SSB QRP, 510 km în SSB cu 50 W, 600 km în CW QRP și 640 km în SSB cu 500 W (surse, unsprezece tur). Troposcatterul nu mai este suficient doar peste 600-700 km şi o serie de conexiuni paralele indică într-adevăr o conductă sau un strat. Până la 1.3.3 un coridor de 450 de kilometri a ridicat prognoza la 9/12 dB, iar harta a arătat o îmbunătățire care nu exista.

Prin urmare, valoarea inițială corespunde distanței medii a rutelor:

- până la 400 km: 3 dB;
- de la 400 la 700 km: sare în mod liniar de la 3 la 10 dB (500 km → 5,3 dB; 600 km → 7,7 dB);
- de la 700 la 900 km: de la 10 la 16 dB; peste 900 km rămân la 16 dB.

În cadrul celor 7 dB, adică la începutul scării, rămâne minimul că: coridorul este desenat cu eticheta sa, se observă că banda funcționează, dar culorile hărții nu se schimbă (cu caseta Show, de asemenea, 3 Peste 7 dB valoarea este cântărită, jumătate și jumătate, cu numărul de rute independente (3 accidente vasculare cerebrale → 0,25; 6 sau mai mult → 1) și cu mediana S/N a relațiilor (−20 dB → 0,5; 0 dB sau mai mult → 1; necunoscută, ca în punctele clusterelor, → 0,75), începând de la 7 dB.

Distanţa minimă rămâne de 300 km: ridicarea acesteia la 500 km ar fi îndepărtat de asemenea adevăratele deschideri cu rază scurtă de acţiune (de exemplu o conductă pe Tyrrenian la 400 km, care este recunoscută prin prognoza meteo şi semnale foarte puternice mai mult decât de la distanţă). În arhiva I5MZY, pe 22/11/2026 la 10:53 UTC, cu această regulă și filtrul de raze cele mai lungi coridoare au fost 615 km (7,7 dB) și 540 km (6,3 dB); cu normele de 1.3.3 a ajuns la 2175 km și 16 dB.

Până la 1.3.3 cel puțin era valabil pe întregul dreptunghi al coridorului și depindea numai de distanță (de la 10 dB la 300 km până la 16 dB la 900 km): cu multe coridoare lungi (de exemplu 22/11/2026, douăsprezece coridoare de până la 2620 km) au ridicat aproape toată Europa la 16 dB.

Curbele de câştig nu se mai trage Se opreşte cu "Previziunea mediată de pete."

## 4 ter. Senzori live: Webserver FM-DX și receptor AIS (de la 1.4)

Încă două surse de observații reale, care intră în coridoarele benzii de 2 m și în hotărârea de fiabilitate (§ 10 septii). Se pornesc și se închid în fila Detalii.

Webserver FM-DX. Mulți entuziaști de recepție la distanță în FM (88 Fiecare server spune, pe pagina /api, frecvența reglată, semnalul în dBf și, în cazul în care a decodat RDS, transmițătorul și transmițătorul recunoscut din baza sa de date. Programul: [28]

- descărcarea listei la fiecare 30 de minute și menținerea celor mai apropiate 60 de servere online la 1500 km de QTH;
- le interoghează pe rând, răspândite pe o perioadă de 3 minute, cu un timp maxim de 8 secunde (nici un server nu primește mai mult de o cerere la fiecare 3 minute);
- păstrează o recepție atunci când transmițătorul este de 150 km sau mai mult și semnalul este de cel puțin 10 dBf; poziția transmițătorului este derivată din cea a serverului, azimutul și distanța.

Banda FM este mai mică de 2 m, iar conductele care o transportă nu transportă întotdeauna cele 144 MHz; dar o recepție FM la 300 Pe hartă recepțiile sunt linii violet "FM n km"; în bara de stare numărul, cu lista în cartea de benzi desenate.

AIS de la receptor. Navele își transmit poziția la 161 975 și 162 025 MHz (ITU-R M.1371 [31]), aproape aceeași frecvență ca 2 m. Un receptor AIS (AIS-catcher, rtl-ais, un receptor dedicat) care transmite frazele NMEA! AIVDM în UDP pe portul 10110 transformă fiecare navă într-un senzor de conductă: programul decodează mesajele de poziție (tipuri 1, 2, 3, 4, 18, 19 și 21, chiar și pe fragmente multiple) și compară distanța cu orizontul radio normal

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

cu înălțimea antenei navei estimată din tipul (20 m pentru navele de marfă, 30 m pentru pasageri, 6 m pentru pescuit și agrement, 10 m pentru celelalte) și cea a antenei setului receptorului (baza 10 m). O navă de peste 1,5 ori orizontul şi mai mult de 50 km este o recepţie prin conductă: aceasta apare pe hartă ca o linie albastră din QTH cu un răcnet Este aceeaşi idee ca şi studiul CSIRO [10], care a utilizat recepţii de 162 MHz AIS pentru a verifica predicţia conductelor GFS. Este oprit de bază: are nevoie de un receptor adecvat.

AIS de la staţiile de coastă norvegiene. Cei care nu au un receptor pot utiliza fluxul deschis al Administrației Norvegiene de Coastă (Kystverket [32], licență NLOD, fără înregistrare): frazele brute de peste 50 de stații de bază de-a lungul coastei, numai recepție de la sol (satelitul este în partea închisă a rețelei). Programul aruncă mesajele retransmise de repetoare (se repetă indicatorul diferit de zero) și învață locația stațiilor de bază din mesajele lor de tip 4. Dacă fraza poartă identitatea staţiei de primire, distanţa este măsurată de la aceasta; în caz contrar, de la staţia de bază cea mai apropiată de navă, care este o limită mai mică: cine a primit nava a fost cel puţin acea distanţă. Cu antena de baze estimate la 300 m (multe sunt pe înălțimi), o navă peste 150 km și mai mult de 1,5 ori orizontul este o recepție prin conductă; perechile de nave de bază intră pe coridoare ca celelalte surse. Acopera Marea Nordului si Marea Norvegiei; pentru Marea Mediterană nu exista nici o sursa deschisa cu receptorul cunoscut. Este oprit deoarece este un flux continuu de aproximativ 3 kB/s.

## 5. Linii opționale și comparație cu presiunea și inversarea

Curbele de câştig: linii la 7, 10, 13, 16, 18,5 şi 21 dB, marginile scalei, trasate pe câmp netezite cu metoda de marş, cu eticheta în dB.

Isomare: presiune la nivelul mării la fiecare 4 hPa de la același GFS, până la ora de prognoză, cu centre H și L.

Inversiune termică: curbe acoperite cu cât aer este mai cald la 925 sau 850 hPa decât la 2 m, la +1, +3, +5 și +8 °C.

Sub control o linie oferă acordul de câștig cu presiunea și cu reversul pe suprafața vizibilă: coeficientul de corelare al Pearson, de la −1 la +1. Conductele se nasc adesea în anticiclone (aerul care scade căldură și formează inversiunea), prin urmare, un acord pozitiv cu presiunea este normal; dar în același anticiclon câștigul se schimbă mult între mare, coastă și munți. Inversul singur nu este suficient: îndoiţi undele doar dacă deasupra aerului este chiar uscator [5]. Linia servește pentru a vedea, acum, care dintre cele două cele mai bune explică zonele colorate. Aceeași comparație este scrisă în registru.

## 6. Conducte potențiale: dublă calculare

Nivelurile GFS variază între 200 și 1000 m: o inversiune subțire este răspândită și modelul nu vede conducta. Dacă între două niveluri scăderea N depășește normal (40 N/km), aerul este stabil (gradient termic sub 3 K/km) și mai sus este uscat (raportul specific de umiditate sub 0,8), programul consideră o conductă potențială și calculează-l în două moduri:

- Calculul A: toate excesul concentrat scade în 50 m.
- Calculul B: aceeaşi scădere distribuită pe grosimea tipică a conductelor din acea zonă, luată din hărţile climatice ale UIT-R P.453 [4] (ground sau ridicat).

Pentru deficit și pentru lungimea maximă de undă prinsă se păstrează cea mai mică valoare: este o estimare prudentă.

Datele UIT-R P.453 sunt © UIT şi pot fi folosite în scopuri personale şi necomerciale prin menţionarea sursei, dar nu pot fi redistribuite: din acest motiv nu se găsesc în pachetul programului. Pentru a porni calculul B, pur și simplu descărcați hărțile P.453 de la UIT în filă: programul, după ce a arătat condițiile de utilizare, descărcați arhiva conductelor de pe site-ul UIT (elevate și de suprafață.zip) pentru uzul personal al utilizatorului, extrageți fișierele din Data/ P453 și activați calculul fără repornire. Alternativ, ei descarca de pe pagina de produs digital ITU-R Studiu Group 3 (itu.int, ITU-R Study Group 3, produse digitale, P.453, date de suprafata si date de conducte ridicate) si pun cele sapte fisiere S OCCUR. TXT, THICK. TXT, STREN. TXT, E OCCUR. TXT, baza E. TXT, E THICK. TXT şi E Stren. TXT în dosarul Data/ P453 lângă program, apoi reporniți. Fără fișiere programul folosește doar calculul A și îl scrie în filă și în registru. Raportul dintre deficitul A și intensitatea tipică P.453 este anomalia: de câte ori conducta de astăzi este mai puternică decât în mod normal.

## 7. Stații și locatori

Proprietarul poate avea 4, 6, 8 sau 10 caractere. Cu 8 sau 10 caractere poziția este corectă și cota solului provine de la Copernicus GLO-30: înălțimea antenei este suficientă din sol. Cu 4 sau 6 caractere pătratul este prea mare: este mai bine să scrieţi cota de antenă pe mare; în cazul în care programul rămâne 0 estimarea cu sol SRTM la centrul pătratului plus înălţimea de la sol şi semnale în rezultate. Pentru înălțimea implicită corespunzătoare este 3 m de la sol; cu altitudinea pe mare 0 se utilizează solul SRTM plus înălțimea.

## 8. Land, difracție și troposcatter

Profilul rutei este eșantionat pe programul Copernicus GLO-30 la fiecare 30 m (mai mult de 120 km lățime). Raza echivalentă a Pământului este k = 157/ (157 + ΔN), cu ΔN declinul N în primii km de la profilurile GFS de-a lungul rutei [6, 7].

Reliefuri aproape de stații (de la 1.3.2, criteriul autorului). P.452 plătește unghiul orizontului liniar, 0,573 dB per mrad: o reliefare de câteva zeci de metri la câteva sute de metri de antenă costă zeci de dB, mult mai mult decât se observă. Din acest motiv, reliefurile la 20 km de fiecare stație pot adăuga până la 6 dB: unghiul orizontului datorat acestora este limitat la cel al celor mai îndepărtate reliefuri plus 10,5 mrad. Este valabil pentru postul dumneavoastră și pentru corespondent. Linia "Reliefs Near," spune câte dBs au decolat.

Sursa de teren (de la 1.3.2). Cotele provin de la Copernicus DEM GLO-30 [3]: 1 secundă arc, marea este 0 și coasta este clară. Până la 1.3.1, programul a folosit cutiile "skadi" ale lui Terrain Tiles. Aproape de coastă, aceste pătrate amestecă SSRTM cu date de joasă rezoluție de pe fundul mării și împrăștie cota insulei pe mare: în jurul Capri creează un inel-fantomă între 0,5 și 1 km de mal. La 21 noiembrie 2026 IC8TEM a raportat un orizont neexistent spre nord-vest; compararea punct cu punct a Copernic a confirmat-o (94 m pe mare la nord-vest de Marina Grande față de 0). Acest orizont fals, de +2,6°, costa aproximativ 26 dB de Troposcatter la staţiile de coastă. Geamurile skadi rămân ca rezervă numai atunci când Copernicus nu răspunde. Ramele Copernicus au o greutate cuprinsă între 15 și 30 MB și sunt descărcate o singură dată; cele de numai mare nu există și sunt 0.

- Spaţiu liber: Lfs = 92,44 + 20 log f(GHz) + 20 log d(km) [8].
- Difracție: Metoda Bullington pe profilul real plus UIT-R P.452-16 § 4.2 [6] delta-Bullington corecție sferică a solului, cu ITU-R P.526 [9] pierdere sferică.
- Prima zonă Fresnel: raza Marginea cuțitului [9] este afișată pentru fiecare obstacol.
- În proiectarea profilului raza directă este verde în vedere optică și roșie dacă trece sub pământ sau sub curbura pământului; punctele roșii sunt obstacolele care invadează prima zonă de Fresnel (linia punctată tradițională). Pe mare "punct roșu" la altitudine 0 m nu este un munte: este marea în creștere pentru curbură. Trecerea cu mouse-ul pe raza sau pe un punct apare un comic cu explicație și valori.
- Atunci când o relief în apropierea antenei închide direcția (de exemplu, un orizont de zeci de grade), difracția și troposcatrul dau pierderi de sute de dB: peste 300 dB programul scrie "> 300 dB" și "direcție închisă de un obstacol vecin," semnalul "< − 230 dB" și raportul S/N "−60 dB." În acest caz, este recomandabil să se uite la plante recomandate și
- Troposcatter: UIT-R P.452-16 eq. 45 până la 50% din timpul [6], cu distanță unghiulară față de orizonturi și N0 față de profile.
- Fără Tropo: suma puterilor de difracție și troposcatter, niciodată sub spațiul liber.

## 8 bis. Troposcatter: patru modele și incertitudine

Lângă P.452 programul calculează Troposcatter cu alte trei modele, așa cum face programul TropoLink [16], și arată diferența lor ca incertitudine:

- BNS TN101 § 9 [25] (de la 1.3.5), mediana: L = 30 log f - 20 log d + F(θd) − F0 + H0 + Lgp. F(θd) este funcția de reducere a emisiilor din anexa III în formele sale analitice (Ns 301) cu corecția Ns, H0 funcția de câștig de frecvență a § 9.2: la 144 MHz, cu antene mici în lungimi de undă, reflexia din sol șterge parțial câmpul în partea inferioară a volumului comun și pierderea de sare de 3 Ns este cea a profilurilor GFS de oră, orizonturile și înălțimile efective provin din profilul Copernicus, Lgp = 0,07·e^(0,055(Gt+Gr))))) este pierderea de cuplare de deschidere. Este aceeași formă pe care ITM o utilizează în interiorul său, dar cu reactivitatea de astăzi în loc de cea a climei. Se testează pe secțiuni plane la 144 MHz cu antene la 20 m: în intervalul 2 - 4 dB de la ITM între 150 și 900 km și aproximativ 2 dB în forma simplificată 9,2b de TN101, care nu are H0.

- UIT-R P.617-5 [17] L = F + 22 log f + 35 log θ + 17 log d + Lc, cu f în MHz, θ în mrad, d în km, F = 0,18· N0 ·e^(−hs/7,35) − 0,23· De obicei, N0 și ΔN sunt preluate din hărțile climatice ale UIT; aici folosim la fiecare oră profilurile GFS ( N0 ·e^(hs/7,35) este reactivitatea la sol, ΔN declinul în primul km), astfel încât, de asemenea, Troposcatter urmează timpul.
- RSGB VHF/UHF Manual Formula, DL2FZN [18]: L = Lfs + 24,44 + 4,283 ln f + 0,06656 d. Panta cu distanța este aproape egală cu cea a PROPBER (0,067 dB/km).

Volumul comun (de la 1.3.1): este punctul în care razele celor două stații sunt traversate, fiecare înclinată spre unghiul orizontului său, pe un Pământ cu raza echivalentă ae = k·6371 km. De la TX, raza creşte ca z = hTX + x·θt + x2/(2·ae); egalizând-o cu cea a RX obţineţi distanţa x = (hRX − hTX + d·θr + d2/(2·ae)) / θ, cu θ = d/ae + θt + θr. Cu orizonturi plate şi antene la aceeaşi altitudine baza este în valoare de d2/(8·ae): aproximativ 1,3 km la 300 km, 3,7 km la 500 km, 9,4 km la 800 km. Cu cât volumul este mai mare, cu atât aerul este mai uscat și rarefiat și cu atât mai puțin se răspândește: din acest motiv mai mult de 800 În rezultate sunt cota și poziția bazei, reactivitatea, gradientul și umiditatea GFS la acea altitudine, și distanța echivalentă de Bray (QST, noiembrie 1961): fiecare grad de orizont în mai mult sau mai puțin este de aproximativ 111 km. Referinţă: prezentarea "La orizont în VHF" de IU3QEZ (GEKO Magazine n. 69).

Linia Troposcatter, alte modele arată cele două pierderi și incertitudine ca jumătate din diferența dintre modelul cel mai optimist și cel mai pesimist. Acestea sunt doar comparații: pierderea fără tropo rămâne cea a P.452.

## 8 ter. După-amiază Troposcatter peste reliefuri (de la 1.3.4)

IK3XTV, din Thiene ( JN55, cu Alpii la 10 km), lucreaza in dupa-amiezile de vara din sudul Germaniei la 400.00.500 km, fara vedere, cu semnale puternice dar cu o evanescenta rapida si profunda; autorul le-a atribuit "celulelor convective aliniate ca un tren lent." Observatia este confirmata; explicatia adoptata in program este alta, fizic mai solida.

După - amiază, soarele stârneşte aerul peste reliefuri, iar stratul limită se ridică la 2 - 3 km. În partea de sus a aerului umed de mai jos se întâlnește aerul uscat de mai sus: acolo turbulența indicelui de refracție (dimensiunea care guvernează troposcatrul) este maximă. Atunci când vârful ajunge la volumul comun al traseului, care la 400 de kilometri și 500 de kilometri este de aproximativ 2 Acest lucru explică ora de după-amiază, presiunea ridicată (cer liniștit, încălzire puternică) și evanescența rapidă, tipică difuziei și nu conductelor. Celulele convective nu acţionează ca lentile: produc turbulenţe şi turbulenţe în partea superioară a stratului reemis care răspândeşte semnalul.

Consecințele prognozelor de citire:

- pe pământ, prima după-amiază este cea mai rea perioadă pentru conductele şi straturile joase, dar nu şi pentru Troposcatrul de dincolo de munţi: cele două lucruri sunt citite separat;
- programul dispune deja de cele două date care servesc, înălțimea stratului limită furnizat de model și ponderea volumului comun al traseului (registrul " volum comun" în rezultate): atunci când acestea sunt aproape, o secțiune montană de după-amiază poate merge mai bine decât calculul în atmosferă normală;
- de la 1.3.4 calculul punctului ia în considerare: în cazul în care volumul comun este pe pământ, de-a lungul traseului există reliefuri de cel puțin 800 m, soarele este peste 15° și stratul limită depășește 800 m, iar partea superioară a stratului de remodelare (modelul ratei solului + înălțimea stratului limită) este la 500 m de baza volumului comun, troposcatrul câștigă 3 dB; între 500 și 1000 m câștigul liniar scade la zero. Linia "Troposcatter după-amiază." Cu zapada de-a lungul traseului (cel putin 10 cm pe pamant conform modelului, adancimea de zapada variabila a Open-Meteo sau SNOD a GFS de la NOMADS) armarea nu se aplica: pe zapada solul ramane rece si stratul re-in forma nu creste. Valoarea de 3 dB este temporară și trebuie calibrată cu conexiuni reale; se stinge cu corecții meteorologice.

Surse: observații ale F. Egano IK3XTV (Radio Rivista e www.qsl.net/ik3xtv, "Propagation on 2 meters," "Convective Cells," "Troposcatter over the Alpi"), surse § 13.

## 9. Stratul fondator de-a lungul traseului

Este centrul de calcul al semnalului. Profilurile GFS sunt luate de-a lungul traseului la fiecare aproximativ 25 km. Pentru fiecare strat de presiune te uiți pentru cea mai lungă întindere în care același strat este prezent pe puncte consecutive; conta ca conducte numai straturi groase de cel puțin 40 m [10]. Acestea măsoară:

- continuitate: de la ce km la ce km şi fracţiunea de traseu;
- partea superioară și baza și înclinația în m/km;
- sol în interiorul stratului: km unde munţii se ridică deasupra bazei;
- teren acoperit: pe mare conducta este aproape întotdeauna, decide întinderea de teren [10]. Dacă terenul depășește 10% din traseu, fracția utilizată este minimă între continuitate și acoperire a pământului.

Câştigul trope reprezintă câştigul stratului pentru fracţiunea utilizată. Dacă mai mult de jumătate din profile sunt sub-refractive, câştigul este negativ.

## 9 bis. Corecții meteorologice: stabilitate, subsidență, grevă

De la 1.3.0 profilul oferă, de asemenea, trei informații meteorologice, care pot fi văzute în registru (regave

- Stabilitatea Misme [5, capitolul 6]. Misme leagă câmpul din afara orizontului de un parametru compus: M = a·(ge − 40 + b· Programul calculează ΔW = g · Termenul adăugat la câștig este de 0,07 dB pentru J/kg peste standardul, limitat între −4 și +6 dB, și se numără numai în cazul în care nu există capcane de conductă pentru banda (gradibilitatea este deja în indicele Bean și Dutton). Calibrarea este temporară: trebuie verificată cu raportul (punctul 14).
- Subsidence și Uphill Air [19]. Moler și Holden, pe rutele de 125 GFS oferă viteza verticală la 850 și 700 hPa. Dacă la ambele niveluri aerul scade mai mult de 1 cm/s și există o scădere inversă sau ascuțită a indicelui de refracție K potențial (N raportat adiabatic la 1000 hPa, care evidențiază aerul uscat și cald care a scăzut de la [5] top), se adaugă 1,5 dB; în cazul în care aerul crește cu mai mult de 5 cm/s în cazul în care decolează 2.
- Scirocco [20]. Aerul cald şi uscat din Sahara, deasupra aerului de mare mai proaspăt, oferă inversiune foarte puternică din estul Mediteranei către Gibraltar. Semnul S apare în cazul în care la 850 hPa vântul vine de la 100 Este doar o indicație: câștigul decide straturile profilului.

Fără o conductă care capturează banda câștigul total nu depășește 16 dB, capătul galbenului: corecțiile fac mai evidente straturile puternice, dar nu le trec prin conducte (roșu și purpuriu rămân în conducte).

- Persistență (de la 1.3.1). Cele mai mari deschideri vin după zile de înaltă presiune deja bune (VHF/UHF DX Book; Biancomano și Leyshon 1998, regula de 12 ore; rapoartele de 29/12/2 ION2/1/2022 cresc de la prima la a patra zi). Pentru fiecare celulă, programul numără orele celor 24 de ore anterioare, cu un câștig de cel puțin 13 dB și adaugă până la 2 dB proporțional, numai în cazul în care câștigul este deja de cel puțin 10 dB. Calculul semnalului utilizează media de-a lungul traseului.

Cum se citesc semnele de pe hartă (Schimbarea semnelor meteo; de la 1.3.2 simbolul este mare dublu și trece cu mouse-ul peste un semn apare un comic cu explicația și valorile celulei):

| Semnează | Culoare | Ce înseamnă asta? | Efectul asupra trope |
|---|---|---|---|
|  ↓  | verde | subsidence: picături de aer (anticiclon), se încălzește pentru compresie și uscat, consolidează inversiunea și îl menține ferm | favorabil, +1,5 dB |
|  ↑  | roșu | aer în sus (față, joasă presiune, convecție): se amestecă straturi joase și se rupe inversiuni și conducte | defavorabil, −2 dB |
|  S  | portocaliu | Sirop: aer cald și uscat din Sahara peste aerul proaspăt de mare | indiciu favorabil, nici o corecție: decide straturile |

O zonă plină de verde ↓ sub un anticiclon este semnul clasic al unei deschideri dure; săgeți roșu ↑ de-a lungul traseului spun că straturile sunt de rupere, deși culoarea celulei este încă bună.

Cutia de corecţii meteo opreşte aceste corecţii pentru a vedea modelul de 1.2.

Validarea (punctul 14): privind conexiunile 593 la 144 MHz între 29 decembrie 2021 și 2 ianuarie 2022, comparativ cu aceleași rute și două săptămâni mai târziu, indicele de separare (0,5 = zero, 1 = perfect) este 0,79 fără corecții și 0,91 cu corecții (înainte de acoperiș la 16 dB). Aceeaşi comparaţie arată limita principală: conducta de pe mare la altitudine scăzută, care în acele zile a adus semnalele între Campania şi Liguria, nu este vizibilă la nivelul GFS.

## 9 ter. Ştiri 1.3.2: două estimări, tavan, presiune ridicată, mare, staţii, creste

estimare prudentă şi agresivă. Câștigul de la gradient crește de la 0 dB până la limita normală de până la 10 dB până la pragul de superrefracție. În stratul 1000/850, pragul prudent este Bean și Dutton (100 N/km); pragul agresiv este pragul clasic de super-refracție de 79 N/km (k Calculul punct-punct arată cele două pierderi flancate; cu o conductă care blochează banda coincide. Harta foloseşte precauţie.

Podul de 2500 m. Drumurile şi conductele sunt căutate doar până la 2500 m deasupra solului: cu cât antenele radio amatori nu le exploatează. Cu 1500 m validarea a pierdut un punct de separare și 4% din conexiunile de peste 16 dB, deoarece iarna inversările subsidence sunt adesea între 1500 și 2500 m.

Presiune mare extinsă. +1 dB în cazul în care cel puțin 7 din cele 9 celule din jur au redus presiunea în mare de 1020 hPa sau mai mult și vântul este slab în straturile joase (10 m sub 5 m/s, 850 hPa sub 8 m/s), cu excepția mișcărilor ascendente.

Greutatea mării. La calculul punctual, câștigul straturilor se înmulțește cu 0,8 + 0,4·μ1, unde μ1 este factorul UIT-R P.452 (eq. 51) pe lungimea continuă a terenului mai lung: 1 pe mare liberă, mic cu întinderi lungi de teren.

Stații și efectuate. În cazul în care o conductă care blochează banda acoperă doar o parte a liniei, ponderea fiecărei antene este comparată cu baza și partea superioară a conductei la începutul și la sfârșitul secțiunii acoperite; câștigul se multiplică cu 0,5 + 0,5·hTX/300)·e^(−hRX/300)), cu Δh distanța în metri în afara conductei. Cu conducta pe aproape tot traseul este cuplarea § 10.

Strat si creste. În cazul în care partea superioară a stratului de frontieră al GFS (rata de sol a modelului de înălțime a stratului maxim) depășește culmile traseului (spații maxime peste 300 m, dacă cele mai mari depășesc 500 m), stratul trece peste munți fără a se rupe: +1,5 dB pentru fracția de creste acoperite. Este observația IT9GSF privind deschiderile din Sicilia în Germania cu Tyrrhenian favorabil.

Nivele apropiate de sol pe mare. Cu sursa NOMADS programul descarcă, de asemenea, temperatura de suprafață (pe mare este SST), temperatura și umiditatea la 80 m și în stratul de 30 Pe puncte de mare (rata de model mai mică de 5 m) aceste niveluri sunt adăugate la profil, sub primul nivel de presiune, pentru a vedea conducta de la 100 Pe sol nu sunt utilizate: straturile de noapte și de zi nu sunt încă valabile. Open-Meteo oferă doar temperatura de suprafață.

Conducta de evacuare. De la SST, de la temperatura și umiditate la 2 m se estimează înălțimea δ a conductei de evaporare cu profilul logaritmic neutru (ca în modelul Paulus și Jeske, fără corectarea stabilității): aerul la parul apei este saturat la SST (98% pentru sare), prin urmare,

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Limitat între 0 și 40 m. Pentru a prinde 144 MHz ar fi nevoie de aproximativ 180 m (Kerr), apoi la 144 MHz conducta de evaporare se consolidează puțin; de la 432 MHz în sus, cu antene mici pe mare, mult (punctul 11 bis). Introduceţi ecuaţia parabolică şi în linia Corecţii 1.3.2.

Ora zilei (vizita). Programul calculează înălţimea soarelui pe fiecare punct. Din zi în zi pe pământ, cu soarele peste 15° şi cu stratul limită peste 800 m sau vânt peste 5 m/s, avertizează că conductele terestre sunt remodelate; pe timp de noapte, cu soare sub −3°, vânt sub 3 m/s şi strat limită sub 300 m, avertizează că prin cer senină sunt posibile iradieri, care cad după răsărit. Nu pe mare. Pentru moment, acestea sunt reperate, nu numere: validarea decembrie nu are suficiente zile de vară pentru a le calibra. Acestea sunt două puncte pe care autorul le consideră importante, din observarea zilnică.

Profilul normal CRPL (alternativ). În loc de 40 N/km fix, scăderea normală urmează atmosferei de referință exponențiale CRPL: N(h) = Ns·e^(−c·h), cu − Cu aer umed (Ns mare) normal este mai abrupt și servește un gradient mai puternic pentru a da câștig; la altitudine este mai dulce. Se dovedeşte rău până când validarea spune că ajută.

## 9 quater. Contrastul dintre mare și mare joasă: Marea Adriatică (de la 1.3.3)

Undele radio nu simt fundul mării: ele simt contrastul dintre aer şi suprafaţa apei. Adâncimea contează pentru că decide cât de repede temperatura mării urmează cea a aerului.

Marea Adriatică este o mare joasă. Adâncimea medie este de aproximativ 250 m, dar bazinul nordic rareori depășește 100 m iar Golful Trieste rămâne sub 25 m; numai la sud coboară peste 1200 m. Un strat de apă atât de subţire se încălzeşte şi se răceşte în câteva zile, Tyrrhenian în câteva săptămâni. Există trei situații tipice:

1. Primăvara şi vara devreme, favorabile. Marea este încă rece, chiar și pentru apa dulce a râurilor Alpine și Po; ea ajunge la aer cald și uscat din câmpie sau din Balcani. Aerul cald deasupra apei reci formează o inversare pe mare (ducta de advecţie): este condiţia clasică a deschiderilor dintre Italia, Slovenia şi Croaţia.
2. Toamna și iarna cu bora, nefavorabil. Aer rece deasupra unei mări mai calde: stratul scăzut devine instabil, se amestecă și conducta se rupe.
3. După un bora, şansă. Doar pentru că marea e joasă, o boră o răceşte în câteva zile. Dacă introduceţi un anticiclon cu aer cald, contrastul aer-mare este puternic şi conducta este mai robustă decât de obicei.

Marea Adriatică este, de asemenea, un canal închis între Apenini și Dinastia, mai puțin de 200 km lățime: stratul mării rămâne limitat, iar rutele de-a lungul axei (Apulia

Ce calculează programul. Pe punctele de mare, cu corecțiile meteorologice pe și caseta

| Stare | Corecție |
| --- | --- |
| temperatura potențială la 925 hPa (sau 950) peste SST de 4 K |  |
| peste SST de 7 K | +2 dB |
| cu aer umed la 925 hPa (peste 80%) | −0,5 dB pentru aceste bonusuri |
| mare răcită cu 1,5 °C sau mai mult în 72 de ore înainte, cu contrast favorabil |  |
| mare cu aer cald la 2 m de 2 °C (mixare) | −1,5 dB |
| mare mai caldă de 4 °C | −3 dB |

Corecția totală rămâne între −3 și +3 dB și, fără conductă, câștigul rămâne sub acoperișul galben. Pragurile sunt temporare: in atmosfera standard temperatura potentiala la 925 hPa o depaseste pe cea a marii de cca 2

Memoria SST. Modelele menţin temperatura mării aproape constantă în timpul predicţiei. Scăderea recentă rezultă din analiza celor trei zile anterioare (Open-Meteo, numai temperatura suprafeței, numai celulele marine): maxim 72 de ore înainte de a minus valoarea curentă. Dacă serviciul nu răspunde, bonusul de memorie nu se aplică.

Limite. SST-ul modelelor de mai jos și în Marea Adriatică superioară este aspru; stiloul rece al Po, de exemplu, este rezolvat prost. Batimetry nu intră în calcul: sursele oferă întotdeauna SST, care rezumă deja efectul fundului mării. Contrastul aer-mare se suprapune în parte la sfârșitul stabilității Misme (§ 9 bis); din acest motiv bonusurile sunt mici. Pragurile vor fi tarate cu coridoarele de la fața locului și QSO prin Marea Adriatică.

## Nouă quinquies. Vremea în profunzime: aer rece pe sol, mare caldă și cârlig la straturile la altitudine (de la 1,6.0)

GFS are celule de aproximativ 25 km și puține niveluri aproape de sol: nu vede aerul rece care se formează într-o noapte liniștită și calmă în jurul stației, nici adevărata diferență dintre aer și mare de-a lungul coastei. Cu caseta "Metoda aprofundată (ICON/AROME, METAR)," calculul rutei cere ceva mai mult.

Data. La cele două extreme și în 2 Acesta ia temperatura la 2, 80, 120 și 180 m, roua, vânt la 10 m, temperatura suprafeței (pe mare este SST) și presiunea. Cel mai apropiat aeroport este METAR (aviationweather.gov, NOAA), în cazul în care acesta este în termen de 40 km şi cu mai puţin de 200 m altitudine: temperatura şi roua observate, la cota staţiei (−6,5 K/km şi −2 K/km), substituie modelul la 2 m. Datele sunt păstrate timp de 30 de minute; în cazuri istorice, acestea nu cer.

Aer rece la sol la extreme. Cu umiditatea specifică a celor 2 m constanti (ipoteza pridentă), programul calculează gradientul refractiv între 2 m și cel mai înalt nivel disponibil (180, 120 sau 80 m) și, dacă M scade, deficitul și lungimea maximă de undă prinsă (Kerr).

| Starea extremă (antenă în interiorul stratului) | Corecție |
| --- | --- |
| Inversiune (aer cald cel puțin 1 K) cu conductă de pământ care blochează banda | +3 |
| inversiune cu superrefracție (dN/dh ≤ −79 N/km) |  |
| antena peste revers, sau nu invers |  0  |

Totalul celor două extreme este de cel mult +4 dB. La 144 MHz, o inversare a benzii de 100 Valori provizorii, calibrate cu pete.

Cea mai fierbinte mare din aer. În timpul iernii, pe o coastă ca coasta tireniană, marea este adesea mai caldă decât aerul (10/12 °C). Aerul rece de deasupra apei calde se încălzește de jos, devine instabil și se amestecă: pe tractul marin conductele dispar la sol și cele de evaporare. La altitudine rămâne un strat (de exemplu, o inversare a subsidenței la o valoare de 925 hPa). Din acest motiv, de la 1,6.0, pedeapsa aeriană-de-mare de § 9 quater (−1.5 și −3 dB) este valabilă numai pentru straturile apropiate de sol; pentru un strat cu baza mai mult de 150 m de la sol nu se îndepărtează nimic, atât pe hartă, cât și în calculul traseului. În calculul tratează aerul-mare aruncat vine de la modele fine, iar rezultatul spune clar: "Marea mai caldă a aerului de 6 °C: pe tractul marin aerul este agitat, nimic transportat la sol sau de evaporare; conta doar stratul la altitudine."

Ataşez un strat la înălţime (unghi critic). Un strat ridicat aduce doar semnalul care poate intra. O rază orizontală a unei părți de la o antenă atinge Δ metri mai mare, cu un unghi de aproximativ Detaşarea maximă între antenă şi strat:

Δmax = ae · deficit · 10−6 m;

Cu un deficit de 20 M, semnalul intră dacă antena se află la aproximativ 170 m de baza stratului. Calculul utilizează Δmax în două puncte: în conducta de pe întreaga secțiune (§ 10), cuplarea nu numără decât detașarea dincolo de Δmax (3 dB + 1 dB fiecare 10 m mai mult); în conducta parțială factorul de pe stații este 0,3 + 0,7· În cazul în care nici una dintre cele două antene nu ajunge la strat, rezultatul semnalizează: cuplare slabă, deschidere improbabilă, cu excepția cazului în care stratul coboară spre coastă sau cu o antenă la altitudine (a se vedea "drum montan," § 10 bis).

Linia "metodă locală" a rezultatului arată modelele utilizate, METAR, inversarea la cele două extreme, aruncarea în mare și cârligul. Caseta poate fi oprit pentru a reveni la calculul de 1.5.

## 10. Condus pe întreaga rută

În cazul în care stratul blochează banda pe cel puțin 80% din fracția utilizată și stațiile nu sunt la vedere, se calculează, de asemenea, pierderea în conductă: spațiul liber, plus cuplarea antenelor (3 dB dacă acestea sunt în interiorul conductei, mai mult dacă sunt deasupra sau dedesubt), plus atenuarea reziduală γd = 5·10−5·ae·f^(1/3) dB/mrad a UIT-R P452. Dacă pierderea este mai mică decât pierderea fără tropice devine pierderea aşteptată. [6]

O bandă rămâne în conductă numai dacă lungimea sa de undă nu depășește λmax = 2 Pentru aceasta acelasi strat poate prinde 23 cm si 70 cm dar nu 2 m. Cu toate acestea, limita nu este netă: Kerr avertizează că chiar valuri de mai multe ori mai mult suferă o mulțime de conducta, și Hepburn și VHF / UHF DX Carte vorbesc de margini "sferte" și conducte "iertătoare." De la 1.3.1 programul utilizează o conductă moale: dacă λmax este între λmax și 3·λmax, câștigul trece treptat de la 15 dB (λ = 3·λmax) la câștigul total al conductei (λ = λmax), cu factorul s = (λmax/λ − 1/3)/(2/3). În acest caz, culorile conductei sunt permise. Jurnalul și linia Meteo de-a lungul traseului indică punctele cu conductă moale. [11]

## 10 bis. Via Monte

Când corespondentul este închis în spatele orizontului, programul caută cea mai bună direcție pentru a indica antenele: panta iluminată răspândește semnalul ca o țintă radar. Acesta face cercul orizontului la fiecare 5th (cu excepția ±15° în jurul corespondentului) și în fiecare direcție ia punctul orizont iluminat, peste 100 m și între 1 și 60 km. O estimare rapidă (spațiu liber, conversie bitactică și 10 dB pentru fiecare nivel de orizont de la difuzor la corespondent) alege 4 cele mai promițătoare, cel puțin 15° fiecare dintre ele; pentru fiecare:

- trata 1, stație → relief, în spațiul liber;
- tratează 2, relief → corespondent, calculat ca și în cazul în care relieful transmis de la 10 m deasupra partea de sus, cu aceeași predicție (fără ecuație parabolică);
- conversia cu ecuație radar bistatic, cu σ = σ0 · A, σ0 = − 15 dB (conversație montană în VHF/UHF) și A zona iluminată de fasciculul R1 (până la 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

Linia "punct recomandat" indică azimutul celei mai bune rute, dacă costă mai puțin decât direct. La 144 MHz, cu o reducere de 20 km și un yagi de 15°, drumul montan costă cu aproximativ 45 dB mai mult decât singura rută de 2 MHz: se întâmplă doar atunci când direct este închis de obstacole învecinate. Estimarea este brută (±10 dB), în special pentru σ0.


Fără pierderi la munte (opțiune, de la 1.3.2). Cu cutia "Via monte fără pierderi până la munte," căderea dintre stație și punctul de difracție este considerată nulă: este ca și cum ai aduce stația în partea de sus (antena la 10 m deasupra punctului, aceeași putere, antenă și cablu). Orizontul alege apoi punctul cu orizontul cel mai liber spre corespondent (la paritate, cel mai înalt), iar rezultatul arată traseul de la punct la corespondent, cu semnal și S/N, lângă total cu difuzia. Este o limită optimistă: se spune dacă direcția se deschide atunci când muntele ridică semnalul bine, sau unde să meargă în laptop. Fiecare punct este dat cu zece caractere.

## 10 ter. Intrarea într-o conductă îndepărtată

Dacă conducta care prinde banda începe departe, dincolo de orizontul staţiei, semnalul trebuie să sosească. Programul aduce semnalul la punctul de pornire, în mijlocul conductei, pentru difracție: de-a lungul profilului Copernicus GLO-30 caută marginea cu cel mai mare parametru Fresnel (ITU-R P.526), cu umflarea terenului echivalent,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

mai mult reducerea datorată curburii vârfului (obstacol rotund, P.526-16 § 4.2), cu raza R estimată de la solul Copernicus GLO-30 la ±1 km de margine;

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(pentru m·n > 4 este forma 34b a recomandării). Barsis (NBS, 1963) a măsurat pe trei rute lungi dincolo de un munte (Colorado, Alaska, Europa) pierderi medii cu 10 Rezultatul se compară cu difracția pe sol sferic neted; este cel mai rău. Apoi semnalul se deplasează în conductă: spațiul liber pe întreaga rută, atenuarea reziduală a P.452 pe secțiunea din conductă și cuplarea corespunzătoare (3 dB în interior, 1 dB la fiecare 10 m în afara acesteia). În cazul în care pierderea este mai mică decât pierderea preconizată, aceasta devine mecanismul ("conductă (inpută prin difracție)"). Este premisa autorului pe geografia italiană: cu un obstacol în apropiere mult sub linie, este negativ și costurile de intrare mici; cu o față dorsală costurile 15

## 10 quater. ITM (Longley-Rice) și ieșirea din conductă

De la 1.3.2 programul conține modelul neregulat de teren 1.2.2 al NTIA/ITS (Longley and Rice, ESSA ERL 79-ITS 67, 1968; Hufford, Longley și Kissick, NTIA 82-100, 1982), tradus în C# de codul oficial al guvernului american, care este liber de drepturi. Traducerea oferă aceleași numere ca originalul: compilația automată îl compară de fiecare dată cu codul NTIA C++ în cinci cazuri de testare (sub 0,01 dB).

ITM calculează pierderea în atmosferă normală pe profilul real Copernicus GLO-30: văzută cu reflexie de la sol, difracție (pigol și teren sferic cântărit pe rugozitatea solului Δh, aceasta este diferența dintre percentila 10 și 90° a cotelor din jurul dreptei pătratelor minime) și troposcatrul. Reactivitatea solului se reduce la partea medie a traseului, $N_s = N_0\,e^{-h/9460}$, și oferă curbura terenului echivalent;

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

Programul utilizează climatul radio al traseului ales ca în § 10 sexies (până la 1.3.4 întotdeauna marea temperată, cu N0 320 pe uscat și 350 pe mare), cu N0 de la reactivitatea medie a locului (sol εr 15, σ 0,005 S/m; mare εr 81, σ 5 S/m), polarizare orizontală și variabilitate în timp fără cea a locului (profilul este cunoscut). Acesta arată pierderea depășită în 50% din timp și cel pe care îl aveți în 10% și 1% din timpul cel mai bun. ITM nu modelează conductele: variabilitatea sa în timp este statistică, prin climă. Acesta servește drept al doilea calcul al valorii de referință de lângă P.452; diferența dintre cele două oferă o idee de incertitudine.

A doua utilizare este ultima întindere după o conductă care se termină înaintea celei corespunzătoare. La punctul de ieșire, o antenă virtuală este plasată la jumătatea conductei, iar ITM calculează tractul la cel corespunzător, ca exces peste spațiul liber la 50% din timp. Pierderea totală este

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

unde A TX este cuplarea antenei (3 dB în interior, 1 dB la fiecare 10 m în afara) dacă conducta începe aproape, în caz contrar, difracția de intrare a § 10 ter. Este limita dată de autor: continuitatea stratului plus, cel mult, atenuarea reziduală. Dacă este mai mică decât pierderea preconizată, aceasta devine mecanismul ("conductă (ieșire și întindere finală ITM)").

## 10 quinquies. Aprofundare: insule, strâmtori și discontinuitate la mare

Un exemplu din Golful Napoli (Anacapri, JN70CN) până în vestul Mediteranei arată unde se intersectează rutele:

| Destinația | Azimut | Unde traversează insulele. | Obstacol |
| --- | --- | --- | --- |
| Barcelona |  279°  | la nord de Sardinia (Gallura) până la 41,05° N, între 420 și 490 km | aproximativ 30 km sud de Bocche di Bonifacio; Limbara (1359 m) aproximativ 20 km de linie |
| Bocche di Bonifacio |  282°  | aproape de 41,3° N | aproximativ 11 km |
| Marsilia |  296°  | Corsica Centrală la 42,2° N | munţi până la 2700 m: o conductă sub 2 km acolo întrerupe |
| Valencia, Balears |  260–265°  | Sardinia Centrală | reliefuri interne |

Pentru Barcelona este suficient pentru a indica la 282° în loc de 279°, deoarece axa trece din gura: 3rd, în interiorul grinzii unui Yagi normal.

Gurile sunt strâmte? Pentru conductele joase, sub câteva sute de metri, da: insulele sunt zidite, și deasupra pământului, în ziua, încălzirea rupe inversiunea. Strâmtoarea însăşi este suficient de largă: aproximativ 11 km, faţă de o primă zonă de Fresnel mai puţin de un kilometru până la jumătatea unei rute de 1000 km în 144 MHz. Problema e vremea. Gurile sunt o pâlnie pentru vânt: macră şi mistrală accelerează şi îndepărtează stratul scăzut. Adesea pasajul este deschis ca geometrie, dar perturbat ca atmosfera. Cu un anticiclon stabil și puțin vânt poate fi în schimb pasajul bun.

Diferenţă de mare. Contează. O conductă formată pe coasta tireniană este întreruptă: semnalul iese din conductă (sectiunea după ieșire, § 10 quater) și trebuie să se întoarcă la o altă conductă pe marea Balerics, plătind din nou cuplarea. Conductele la altitudine, peste 1500 m, trec peste Gallura fără să-şi dea seama; pentru Corsica centrală nu se aplică.

În practică: dacă traseul traversează o insulă muntoasă, încercați un anumit grad de corecție spre întinderea mării libere, dar nu conta pe calea cu vânt puternic îngust.

## 10 sexi. TN101 radioclimat și variabilitatea timpului (de la 1.3.5)

TN101 § 10 [25] descrie modul în care pierderea unei rute dincolo de orizont variază de-a lungul perioadei lungi din jurul medianei, cu diferite curbe de climă: funcția Y(q) spune cât de multe dB scade pierderea în q% din timpul cel mai bun. ITM conține aceste curbe pentru șapte climate. Clima contează foarte mult: pe mare în climatul marin temperat, la 144 MHz, în 10% din timp câştigi mult mai mult dB decât pe uscat în climatul continental, deoarece conductele sunt mai frecvente.

Programul nu mai repară climatul: îl alege pentru fiecare punct mediu, așa că funcționează peste tot în lume și nu numai în Europa. Descarcă din Open-Meteo [26] trei ani de valori zilnice ale reanalizei ERA5 (temperatura, umiditatea și presiunea solului, ploaia) pentru celula de 0,5° din punctul mediu, o singură dată; valorile rămân în Date/CLIMA. Restaurarea solului

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

zi de zi, apoi media anuală și excursii între mediile lunare, umiditate medie și ploaie anuală. Normele urmează descrierile climatelor din TN101 § 10.2; limitele dintre un climat și altul sunt un criteriu al autorului:

- peste 60° latitudine: temperat continental ( TN101 nu are curbe pentru climatul polar);
- mai puțin de 250 mm de ploaie pe an și umiditate medie sub 50%: deșert (Ns tipic 280);
- în termen de 20° de la ecuator, Ns de cel puțin 350 și excursie până la 30: ecuatorial (Ns tipic 360);
- în limita a 32° și a unei excursii de cel puțin 60: continental subtropical, adică musoni (excursie tipică 60
- între 10° și 32° cu Ns de cel puțin 340: marină subtropicală (Ns tipic 370);
- ambele orizonturi pe mare, peste 20°: marine temperate pe mare (este definiția TN101);
- excursii până la 30 în apropierea mării (mare pe traseu sau umiditate medie de cel puțin 75%): mare temperată pe pământ;
- în caz contrar temperat continental (excursie tipică 20

N0 pentru ITM este media redusă la nivelul mării, N0 = Ns·e^(h/9460). Fără reţea foloseşti o regulă de rezervă doar cu latitudinea şi fracţiunea de mare, şi linia o spune.

Teste cu date ERA5 În Chile: Antofagasta 341 și 19 (cusătură subtropicală: coasta Atacama, cu inversiunea aproape fixă a Pacificului), Calama 232 pe sol, 2257 m, 14 mm de ploaie (deșert), Valparaíso 331 și 11 (stea temperată), Punta Arenas 313 și 5 (cusătură temperată).

Linia "Climat radio ( TN101) " arată clima, motivul, Ns cu jumătate din excursie și Y: cât de multe dBs câștigă în 10% și 1% din timp și cât de multe pierd în 90%. Este statistica pe termen lung și rămâne separată de prognoză: pierderea așteptată urmează momentul actual cu profilurile GFS, și suma două lucruri ar conta de două ori aceeași propagare anormală.

## 10 septi. Fiabilitatea predicției și verificării cu radiosoni (de la 1.4)

Verificare radio. GFS vede conductele mai puțin bine decât pare: rezoluția sa verticală în apropierea solului este de aproximativ zece metri, iar stratul de un revers este adesea mai subțire. Pentru a ști cât de mult să aibă încredere în modelul aici și în aceste zile, programul îl compară cu undele radio reale ale celei mai apropiate stații, de la arhiva IGRA v2 a NOAA [27] (domeniul public):

- ia din lista de stații cel mai apropiat activ pe o rază de 600 km (pentru Capri, Practica Mare, ITM00016245);
- Descarcă fișierul din anul curent (actualizează la fiecare câteva zile) și păstrează lansările 00 și 12 UTC durează 15 zile;
- pentru fiecare lansare se obține nivelul de reactivitate N pe nivel (cu umiditatea sau depresia punctului de rouă), cotele nivelurilor care nu le au cu ecuația ipsometrică pornind de la cota stației, gradientul primului km și cel mai puternic canal sub 3000 m (M care cade cu cota de cel puțin 2 unități);
- descărcarea din serviciul prognozelor istorice ale Open-Meteo [15] profilurile GFS ale aceluiași punct în aceleași ore și analizarea acestora cu același cod de prognoză;
- numără conductele observate pe care GFS le-a văzut, cele lipsă și alarme false și abaterea medie și pătrată a gradientului.

Verificarea se efectuează în fundal la primul calcul al unui tratament, cel mult la fiecare 12 ore; fișierele rămân în Data/IGRA și numerele din jurnalul de calcul. Mesajele radiosonde provenind de la reţeaua meteo mondială (TEMP) au doar nivelurile standard şi semnificative: conductele foarte subţiri scapă şi ele, iar comparaţia spune mai presus de toate dacă GFS este foarte greşită într-un fel sau altul.

Fiabilitate. Linia "Affidabilitate" oferă o judecată ridicată, medie sau scăzută asupra câștigului așteptat. Nu este o probabilitate calibrată, care ar necesita ani de comparație cu link-uri reale (§ 14), ci o sumă de puncte privind modul în care indiciile independente (codul autorului):

| Adresă | Puncte |
|---|---|
| Acord între modele: abatere medie între pierderea preconizată și P.452 cu conductele, ecuația parabolică, și între valoarea inițială și ITM | până la 3 dB +1; peste 8 dB −1 |
| Prognoza în avans | în 24 ore +1; peste 72 ore −1 |
| Continuitatea stratului de fondare a tratamentului | cel puțin 70% +1; sub 30% −1 |
| Persistenţa stratului în orele învecinate | cel puțin 70% +1 |
| Verificarea radiosondei | GFS de cel puțin 3 ori din 4 + 1; mai puțin de 1 din 2 − 1; gradient greșit de peste 15 N/km −1 (maxim −1 în total) |
| Confirmare live de-a lungul traseului (cluster, PSKReporter, APRS, FM-DX), numai pentru timpul curent | 1 |

Ridicat de la 3 puncte, media de la 0 la 2, scăzut sub zero. O confirmare live contează ca o pereche de stații diferite, în direcția în termen de 20° față de ruta și cu punctul mediu în termen de 150 km de linia sa, în ultima oră și jumătate. În cazul arhivelor (§ 3 ter) nu există radiosoni sau confirmări live.

## 11. Comparație cu UIT-R P.452

Linia P.452 aplică metoda UIT pentru conducte și reflexie pe straturi (P.452 § 4.5 [6]) cu GFS median ΔN în loc de cea climatologică și p = 20% ca constantă de calibrare, ca în studiul CSIRO [10]. Aceasta include pierderea cuplării empirice Alf sub 0,5 GHz (aproximativ 28 dB până la 144 MHz, 3,5 Este doar o comparație: pierderea preconizată rămâne cea de la alineatul (9).

De la 1.4: P.452-18 complet și verificat. Comparaţia utilizează acum toată metoda de bază a P.452-18 [29] (§ 4.1-2): spaţiu liber cu gaz şi multipat, difracţie cu terenul sferic şi profilul lui Bullington pe suprafaţa netedă corectă pentru obstacole, troposcatter, conducte şi reflecţie pe straturi, precum şi combinaţia lor. ΔN și N0 provin din GFS și din loc de hărțile UIT. Codul a fost verificat cu cazurile oficiale de testare ale grupului de studiu ITU 3 (colectate în proiectul Py452 [29]): în cele 194 de cazuri până la 2 GHz fără a înghiți solul, abaterea medie la pierderea totală este de 0,06 dB, maximum 0,54 dB; difracție 0,10 dB în medie, troposcatter 0,002 dB. Verificarea a corectat două erori ale versiunilor anterioare: termenul de cuplare a conductelor a utilizat frecvența în MHz în loc de GHz (aproximativ 60 dB de prea mult, compensat în altă parte), iar difracția s-a îndepărtat de cotele suprafeței netede deja limitate, cu erori de până la 15 dB pe anumite profile.

ITM (§ 10 quater) a fost, de asemenea, comparat cu NTIA [30] (punct): cele cinci secțiuni ale fișierului oficial oferă aceleași valori la sută de dB.

## 11 bis. Ecuație parabolică (de la 1.3.1)

Linia Ecuație Parabolică este un al patrulea calcul, doar de comparație, realizat ca programe profesionale pentru conducte (PETOOL; cadrul de unda-propagare a M. Lytaev, licență MIT): în loc de estimarea câștigului din straturi, avansează valul de-a lungul traseului cu metoda Fourier pas în cadrul profilului de refracție M modificat al GFS, luate din punctul de prognoza mai aproape de fiecare distanță. Nivelurile GFS adaugă salturile estimate ale conductelor potenţiale (calcularea A, 50 m în jumătate de strat). Solul Copernicus GLO-30 intră în trepte (sub pământ câmpul este nul), solul este conductor și fasciculul antenei este un gaussian cu deschiderea estimată din câștig. Calculul vede conductele, cele care pierd, difracția și cuplarea antenei; nu vede troposcatrul, care este adăugat separat. Următorul este "profil meci": același lucru cu atmosfera standard mai puțin cea cu profilul așteptat.

De la 1.3.2:

- propagatorul se află în unghi larg, cu faza exactă a spațiului liber:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- fundul mării și câmpia de coastă la altitudine zero reflectă cu coeficientul Fresnel în polarizare orizontală, εc = εr − j·60·λ·σ (sea εr = 81 și σ = 5 S/m; țara 13 și 0,006 S/m), la unghiul clar al traseului:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- rugozitatea mării reduce reflexia consecventă în funcție de Miller și Brown, cu înălțimea efectivă a valurilor de la vânt la 10 m (σh = 0,0051·U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- pe mare, profilul M include conducta de evaporare (punctul 9 ter) cu profilul logaritmic neutru:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Acesta testează cu prototipul (10 m antenă pe mare, câștigă pe atmosfera standard la 100 de mile 300 km): cu conducta δ = 10h30 m conducta de evacuare oferă 1hh3 dB până la 144 MHz, 8h37 dB până la 432 MHz și 21h66 dB până la 1296 MHz. La 144 MHz în polarizare orizontală, marea reflectă aproape ca un metal (

Limite: deasupra pământului profilul vertical rămâne cel al nivelurilor GFS, astfel încât conductele subţiri rămân invizibile; solul la trepte este aproximativ; fasciculul rămâne în a 6-a.

## 12. antene, semnal și zgomot

- Yagi DL6WU: DL6WU [12]
- EIRP = putere − cablu + câştig TX.
- Semnal recepţionat = EIRP − pierdere aşteptată + câştig RX − cablu RX. S-metru IARU: S9 = −93 dBm, 6 dB pe unitate.
- Zgomotul exterior conform UIT-R P.372 [13]: galactic (Fa = 52 − 23 log f) mai artificial în funcție de mediu (oraș, rezidențial, rural, rural liniștit) sau o temperatură de antenă scrisă.
- Tsys = Ta + Tpre + [290(Lc - 1) + 290(Fr - 1) ·Lc] / Gpre la terminalele antenei (formula Friis). De la 1.3.5 stația de primire are întotdeauna o antenă preamp, parametru fix: cifra de zgomot 0,8 dB (Tpre = 59 K) și câștigă 20 dB. În spate se află cablul (pierderea Lc) și radioul, cu numărul de zgomot de bază al FR 6 dB. Cu un cablu de 1 dB, cablul și contribuția radio scade de la aproximativ 1160 K la 12 K: zgomotul decide cerul, mediul și preamperiul. Câştigul de 20 dB este o valoare tipică aleasă de program.
- S/N în SSB, CW și FT8 în banda fiecărui mod, comparativ cu pragul stabilit.
- Probabilitatea pentru o perioadă (de la 1.3.2): Evanescența în decurs de o oră este o distribuție normală a S/N în jurul valorii medii pe oră. Bray (QST, noiembrie 1961, p. 39, pe curbele Norton 1959) oferă o amplitudine de 13,5 dB pe aproximativ 100 de mile, adică aproximativ 7 dB mai jos și 7 deasupra mediei, care cade aproape drept sub 100 de mile (3,5 dB la 50 mile); pentru o legătură "solidă" ia 7 dB din buget. Luate ±7 dB ca ±2σ: σ = 3,4 dB pe 160 km, proporțional cu distanța de mai jos. Probabilitatea ca o perioadă să depășească pragul drumului este

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  cu funcția de distribuție normală de "%": marjă 0 dB = 50%, +3,4 dB = 84%, +7 dB (marja "solidă") = 98%. Aceasta nu include incertitudinea modelului, care este mai mare.
- Căi digitale: S/N în 2500 Hz comparativ cu pragurile măsurate la 50% decodare, fără informații prealabile (AP). FT8 −21 dB și FT4 −17,5 dB la zgomotul alb; atunci când mecanismul este Troposcatter, pragurile sunt utilizate cu evanescence B și C au tonuri de 2 și 4 ori mai mari și, odată cu extinderea micului Doppler al troposferei de 144 MHz, același prag. În cazul aeronavelor împrăștiate, Doppler poate depăși tonurile de Q65 -60A (1,7 Hz): există mai bine 30B sau 15C. JT65A −25 dB [22]. Decodarea AP (numele QSO deja cunoscut sau sfârșitul acestuia) oferă aproximativ 2 dB suplimentar pentru FT8 și 1,5-2,6 dB pentru Q65; nu intră în prag deoarece nu este valabilă pentru toate QSO. Valorile care sunt adesea citite pentru FT8 sunt limita relațiilor WSJT-X sau decodarea AP, nu pragul de 50%. FT8 FT4 [21] Q65 Q65 Q65 [24]

## 13. Timpi de răspuns și date

Fiecare calcul măsoară timpul său propriu: profile GFS (rețea, analiza, pauzele obligatorii de 20 de s între loturile pentru limita Open-Meteo), teren Copernicus GLO-30 (cu descărcarea de panele, 15 Linia timpului de răspuns le rezumă; în registru rândurile încep cu TEMPI. La modernizarea grilei, registrul raportează, de asemenea, cursa GFS utilizată, atunci când a devenit disponibilă și cât de vechi sunt datele.

De la 1.3.2 puteti alege si ICON-2I, modelul Agentiei ItaliaMeteo si Arpae pe Italia la aproximativ 2,2 km, prin Open-Meteo (model italian meteo arpae icon 2i, doua curse pe zi, 3 zile). Acesta acoperă numai Italia și mările din apropiere și are niveluri mai scăzute ale GFS (1000, 925, 850, 700, 500 hPa): pentru conductele de la altitudine nu este mai bună decât GFS, dar rețeaua fină descrie coastele, insulele și marea la 2 m, care este conducta de evaporare. Variabilele pe care un model nu le are (limita de strat, temperatura suprafeţei...) se elimină din cerere. De la 1.3.2 sursa automata foloseste numai NOMADS; Open-Meteo se serveste daca NOMADS nu raspunde si pentru cazurile istorice. Cu cutia "Update de la sine" (iluminat de implicit) prognoza este neclicată: la deschidere, la fiecare nouă cursă GFS pe NOMADS (la aproximativ 5 ore de la momentul cursei) și când zona vizibilă iese pentru mai mult de un sfert de grila; cel mult o încercare la fiecare 15 minute, niciodată cu un caz istoric.

Cererile la Open-Meteo au limite pe minut, pe oră și pe zi pentru fiecare adresă de internet. Profilele descărcate sunt salvate pe disc (Dati/cache-gfs) pentru fiecare cursă și fiecare model: cu aceeași cursă, care se schimbă la fiecare 6 ore, punctele descărcate deja nu mai cer din nou. Cu sursa automată porniți de la NOMADS și Open-Meteo servește numai pentru punctele lipsă; numai cu Open-Meteo, la momentul sau limita zilnică vă opriți imediat și spune atunci când încercați din nou. Cazurile istorice nu sunt distruse.

## 14. Validarea modelului

Prognoza ar trebui comparată cu conexiunile reale. Jurnalul de calcul păstrează fiecare număr; arhiva programului păstrează anunțuri și decodări. Pentru 432 și 1296 MHz, unde locurile sunt puține, acestea au nevoie de rapoarte de la operatori: care au făcut conexiunea, la ce oră, cu ce semnal. Comparați timp de multe ore câștigul așteptat cu semnalul măsurat spune dacă pragurile trebuie să fie mutate.

Programele de testare folosite pentru P.452 și ITM sunt în dosarul de instrumente de cod sursă; cazurile de testare ITU trebuie descărcate separat, deoarece programul nu redistribuie datele UIT.

## Surse

1. NOAA/NCEP, Global Prognoze System (GPS), model global la 0,25°, patru curse pe zi.
2. Open-Meteo, prognoza API (open-meteo. com), gfs model fără sudură, variabile la nivelurile de presiune și metadate de curse.
3. Copernic DEM GLO-30 (ESA; WorldDEM © DLR e.V. 2010 Rezerva: NASA/USGS Copernicus GLO-30 în Terrain Tiles "skadi" de AWS.
4. UIT-R P.453, Indexul de refracţie radio: formula şi data refracţiei, cu hărţi de canal digitale (Studiul Grupului 3, © UIT, uz personal şi non-comercial).
5. B. R. Bean, E. J. Dutton, Radio Meteorologie, Monografia BNS 92, 1966: Tabel 6.5 și § 4.4.
6. UIT-R P.452-16, Proceduri de predicție pentru evaluarea interferențelor dintre stațiile de pe suprafața Pământului la frecvențe de aproximativ 0,1 GHz: § 4.2 (diffration), eq. 45 (troposcatter), § 4.5 și eq. 49 (conducted).
7. UIT-R P.834, Efectele refracţiei troposferice asupra propagării undelor radio.
8. UIT-R P.525, Calcularea reducerii spațiului liber.
9. UIT-R P.526, Propagare prin difracție: eq. 31 (cutcheon) și § 3 (teren sferic).
10. B. Indermuehle, H. Suzuki, Tropospheric Ducting Prediction based on GFS Model Data at Inyarrimanha Ilgari Bundara, the CSIRO Murchison Radio-astronomie Observatory, Publications of the Astronomical Society of Australia, 2026 (arXiv 2608.12861).
11. D. E. Kerr, Propagarea undelor radio scurte, MIT Radiation Laboratory Series vol. 13, 1951: eq. 17 și 18.
12. G. Hoch DL6WU,
13. UIT-R P.372, Zgomot radio: zgomot galactic și artificial pentru mediu.
14. NOAA/NCEP, NOMADS, filtru GRIB al GFS 0,25° timp (nomads.ncep.noa.gov); format WMO GRIB2, ambalaj complex cu diferențe spațiale.
15. Open-Meteo, Prognoza istorica API (model previzional arhiva de la aproximativ 2021).
16. LukiBox, Tropolink, designul traseelor Troposcatter cu P.617, BNS TN101 și ITM flancate (GitHub, Apache 2.0).
17. UIT-R P.617-5, Tehnici de predicție a propagării și date necesare pentru proiectarea sistemelor de radiorelay trans-horizon, 2019.
18. RGB, Manualul VHF/UHF; implementarea DL2FZN (andi-f/troposcatter on GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Scatter Tropospheric şi circulaţii atmosferice," Journal of Research of the BNS 64D, 1960, doi 10.6028/jres.064d.014: semnal dincolo de orizont (1365 şi 9380 MHz, pe mare) şi mişcare verticală a aerului.
20. ARRL Handbook 2022 (99a ed.), § 19.4.3
21. S. Franke, B. Somerville, J. Taylor, The FT4 and FT8 Communication Protocols, QEX July/August 2020.
22. W3SZ, praguri de moduri digitale lente ( JT65, JT9, QRA64) și alegerea modului în funcție de propagare, 2019.
23. QST, "Lumea peste 50 MHz," Noiembrie 2022: deschiderea între Manitoba și Kansas/Missouri din 14 și 15 august 2022.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Quick-Start Guide to Q65, 3 aprilie 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Predicții privind pierderile de transmisie pentru circuitele de comunicare troposferică, BNS Nota tehnică 101, 1967 ediția revistei: § 9 (troposcatter, F(θd), H0), § 10 și anexa III (climate radio și variabilitate în timp).
26. Open-Meteo, Historical Weather API (ECMWF ERA5 review from 1940; Copernicus Climate Change Service, CC BY 4.0 license).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrate Global Radiosonde Archive (IGRA), versiunea 2, NOAA Centre naționale pentru informații despre mediu, doi 10.7289/ V5X63K0Q (domeniul public): format de date igra2-data-format.txt și listă de stații.
28. FM-DX Webserver (NoobishSVK și colaboratori, licență GPL-3.0) și lista publică a serverelor.fmdx. Org.
29. UIT-R P.452-18, proceduri de predicţie pentru evaluarea interferenţelor dintre staţiile de pe suprafaţa Pământului la frecvenţe mai mari de 0,1 GHz, 2023; cazuri de testare ale grupului de studiu 3 (exemple de validare), aşa cum au fost colectate la I. Stevanovic, Py452 (GitHub).
30. NTIA/ITS, Iregular Terrain Model (ITM) 1.2.2, codul de referință și cazurile de încercare punct (GitHub NTIA/itm).
31. UIT-R M.1371, Caracteristici tehnice pentru un sistem automat de identificare folosind o diviziune temporală de acces multiplu în banda de frecvențe mobile maritime VHF.
32. Kystverket (Norwegian Coast Administration), date AIS deschise în timp real, flux IEC 62320-1 pe 153.44.253.27:5631, licență NLOD.
