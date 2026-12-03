# Forecast manual

> Automatic translation by Italian: in case of doubt the Italian guide is valid.

The Forecast tab calculates by itself the troposfer propagation: a map of the index on the visible area and the signal provided between its station and a correspondent. This manual describes every data, how it is calculated and which source it comes from. The numbers in square brackets refer to the sources at the bottom; in the program each data of the results has a comic (simbolo i) with the same source and the reference to the paragraph.

## 1. What he does and what he does

The prediction of the GFS [1, 2] model's vertical temperature and humidity profiles derives the reactivity of the air layer by layer and estimates how much the signal gains compared to a normal atmosphere. On the path adds the real ground (Copernicus GLO-30 [3]), diffraction, troposcatter, ducts and receiver noise.

It is not a measure: it is an estimate made on a weather model with distant levels hundreds of meters. It serves to compare situations (today better than yesterday, 70 cm better than 2 m, this treat better than that), not to guarantee a connection. Paragraph 14 explains how to collect evidence to validate it.


> "Prohibition cannot be generalized, but studied in relation to local morphology. »
> — Volker Grassmann, DF5AI, reported by Flavio Egano, IK3XTV (Propagation on 2 metres)

It is the principle that guides the point-point calculation: each route is calculated on its ground, with its horizons, its sea and its reliefs; the map gives the general picture, treats the answer.

## 2. Language commands

- Band: 144, 222, 432, 1296 or 2320 MHz (222 and 2320 from 1.5.0). Map and calculation use the chosen band. The 222 MHz are a band of only Region 2 (Americs). On 2320 MHz the antenna gain is that of a yagi as long as the indicated boom (formula DL6WU): for a parable you put the boom that gives the same gain.
- Now: the cursor moves the forecast from now until 72 hours ahead, within 3 hours.
- Update forecast (visible zone): download the GFS profiles on a grid of at most 240 points covering the visible map. The grid pitch (0.5° or more) depends on the magnification.
- Stop: interrupt a download or calculation.
- Details to show (right panel of the map): three levels, Essential, Normal and Complete, turn on a group of boxes; each box can then change by hand. The boxes are in three groups:
  - On the map: isolinee del Gain, also 3–7 dB (tracting), isobare, thermal inversion, weather signs S ↓ ↑, correlation gain/pression, zone of direct view (paragraphs 4, 5, 7 and 9 bis). The colors always stay.
  - In the calculation of the signal: all lines of the calculation, flat Earth profile, calculation log and detailed file log.
  - Corrections and live data: weather corrections (Misme, subsidence), air-sea contrast, in-depth weather (ICON/AROME, METAR), probability of conduit in gain (prova), media with spots (corridoi), APRS 2 m jumps and LoRa, beyond the mountain without losses (paragraphs 4 bis, 9 bis, 9 quater, 9 quinquies, 9 sexies and 10 bis).
  - Essential holds only isolinees, weather and media corrections with spots; Normal adds isobare, inversion, weather signs, direct view, flat earth, air-sea and APRS; Complete turns it on. The level only changes what you see and what corrections enter: the calculations remain the same.
- Source of data and historical case: from where the profiles come and which day you look (paragraphs 3 bis and 3 ter).
- My station and the corresponding: locator, antennas, power, cables, noise (paragraphs 7 and 12).
- Calculate the signal and Cover in optics: the two calculations on the ground (paragraphs 8–13).
- Calculations log: each step with the numbers used, also in the Data/ forecast-calcoli.log file.

## 3. From GFS data to profile

For each point of the grid and every hour we read the pressure on the ground, temperature and humidity at 2 m, the wind at 10 m, the height of the limit layer, the CAPE and temperature and humidity relative to 1000, 975, 950, 925, 900, 850, 800, 700, 600 and 500 hPa. From 1.3.0 you can also read the wind to 850 hPa and the vertical speed to 850 and 700 hPa (paragraph 9 bis).

The levels are calculated with the ipsometric formula and the virtual temperature; the levels below the ground are scarce. For each level:

- N = 77,6/T · (P + 4810·e/T), with T in kelvin, P and in hPa, and by the saturation pressure of ITU-R P.453-14, eq. 9, with the EF correction factor (recontrolled on the official text) [4].
- M = N + 157·h, with h in km: the modified reactivity. Where M goes up there is a conduit.

## 3 bis. Data source

The Data Source menu chooses where the profiles come from:

- Automatic (recommended): GFS first from NOMADS [14], the NOAA service that distributes the model: for every moment the program asks two cutouts of the area in GRIB2 format and reads them from itself; NOMADS has no daily limit, only one per minute that the program respects. With wide grids (from 0.5° to up) use files to 0.5° or 1st every 3 hours, much lighter. The points that NOMADS does not give, or all if NOMADS does not respond, ask Open-Meteo [2]. The two sources give the same model and the same run, so you can mix in the same grid.
- GFS from Open-Meteo: only Open-Meteo, as in 1.2 (at the limit per minute is expected).
- GFS from NOAA NOMADS: only NOMADS. Slower to download (two files per hour, half a second between one request and the other not to exceed the NOAA limit), but does not consume the Open-Meteo limit.
- ICON-EU (DWD) and ECMWF IFS 0.25°, from Open-Meteo: models other than the GFS, which apply throughout the grid and for the routes. They do not mix with the GFS: compare two models on the same time is a simple way to see how the forecast is uncertain. ICON-EU covers only Europe; ECMWF does not have all GFS pressure levels (the missing levels jump) and may not have the limit layer.

The source used is written in the status line and in the first line of the results (Data Source), with how many points came from each service and how many from the cache. The disk cache is separated by model.

## 3 ter. Historical cases

The Historical Case menu reviews a documented opening with the Open-Meteo [15] archive GFS forecasts: the map moves to the area of the case, the band sets itself and the time cursor leaves from the first day of the case. By pressing Update forecast you download the profiles of those days; the signal calculation works as for the current forecast. It serves to compare the model with what really happened.

The first case is that of 14–15 August 2022 told in QST (November 2022, "The World Above 50 MHz" [23]): an opening under a high pressure between Manitoba and Kansas/Missouri, from 144 to 1296 MHz almost all in FT8, with the Canadian record at 10 GHz of 1228,56 km in Q65 and signals up to 1941 km. The second is the opening between 29 December 2021 and 2 January 2022 on the Tyrrhenian and the western Mediterranean at 144 MHz, from the reports of IC8TEM: first openings on 29 (up to 737 km), wider on 31 ( IT9GSF – EB5EA 1217 km), great opening on 1 January between Italy, Sicily and Spain. For older cases (e.g. September 2000) the Open-Meteo archive has no data. In the archive lacks the height of the limit layer: there its correction does not apply.

## 4. The index and colors

For each layer between two levels the program compares the N drop with the thresholds of table 6.5 of Bean and Dutton [5]: for example between 1000 and 850 hPa a decrease up to 60 N/km is normal, over 100 N/km is super-refraction. A super-refractive layer is worth 10 to 15 dB of gain; a conduit that traps the band from 20 to 25 dB, according to the deficit of M. Strong wind on the ground, high limit layer and high CAPE reduce the gain, because they remove or break the layers [5, § 4.4].

The color is the estimated gain in dB, with a fixed scale equal in all themes:

| Gain | Colour | Meaning |
| Under 7 dB | Nobody. | almost normal atmosphere |
| 7–10 dB | blue | gradient over normal |
| 10–13 dB | green | super-refractive layer |
| 13–16 dB | yellow | strong layer, but without duct for band |
| 16–18.5 dB | orange | very strong layer or too thin duct |
| 18,5–21 dB | red | Conduit Trapping Band |
| from 21 dB | Purple | Strong and deep duct |

With the display box also 3–7 dB zones between 3 and 7 dB, where something is being formed but remains under the scale, you can see with a light gray restraint; colors do not change. A dotted pane delimites the area covered by its own forecast and shows the maximum visible gain: if under 7 dB the map remains without colors because the atmosphere is almost normal, not because the data is missing. During downloading a new click on Update forecast does not interrupt it; to stop it there is Stop.

The colors are opaque to 82%, so the background of the theme just changes them. The locator grid and square names are designed over the colors. Where your prediction is not there but Hepburn or F5LEN give 5 or more chess cards appear with the color of that source.

The map judges every point alone. The calculation of the signal instead controls that the layer is continuous along the route (paragraph 9): a route that crosses very yellow can give less than the map makes you think.

## 4 bis. Average forecast for commercials: corridors (from 1.3.3)

Author's Criteria: a link alone must never draw a conduit. An isolated and short reception can be the scatter of a transiting plane (the APRS package is very short), an opening of a few minutes or an error, and would give "drop-conduct" they deceive. The program recognizes a corridor when, in the same band:

- at least 3 pairs of independent stations (no shared station) work on routes of at least 300 km;
- the routes are parallel: azimut within ±15°, average points within 150 km from the common axis;
- all in the last 30 minutes, with the beam repeating at distance of at least 10 minutes (persistence);
- for the ARS, a jump counts only if the same jump is repeated;
- from 1.3.4, the routes over 1500 km count only if the beam comes from at least two different sources (for example PSKReporter and a cluster): from a single source, to those distances in 2 m, are more often EME, scatter meteor or wrong locators than tropo.
- from 1.3.4, they do not count the stations "to rays": who in the last hour has at least 5 correspondents over 1000 km spread over a fan of at least 150°. In 2 m the trope is directional; a receiver that "free" together Israel, Portugal, England and Italy from 2000–3700 km, often with positive signals, has almost certainly the frequency configured badly. In the 17–22/11/2026 I5MZY archive 72% of accommodation in 2 m over 1000 km came from stations so; on 22/11 at 10:53 UTC were OH6HLH, OZ1ITS, F4LUK, OM8ABC and SP2JLR, and with the filter the longest corridor descends from 2175 km (regole 1.3.3) to 615 km.

Sources: cluster spots (not those marked AS/ACS), PSKReporter via MQTT, their QSOs and WSJT-X/JTDX/MSHV decodings, and APRS jumps in 2 m and LoRa 433/868 MHz.

APRS: 2 m and LoRa. The APRS-IS read-only program (rotate. aprs2.net, filter on Europe) and extracts radio jumps between known location stations (sorgente → digipeater → IGate), such as the VHF map of DXView and APRS PropView (RF-YVY, Apache 2.0). Three bands are worth: 2 m, LoRa 433 MHz (band corridors 432) and LoRa 868 MHz (corridoi that count for 1296: a conduit that brings the 868 MHz also the highest frequencies). The band comes from the LoRa tocall (aprs-deviceid list) and from the frequencies or words in the comment; a jump is only valid between two stations of the same band.

The delicate point is the active repeaters: a signal received at 500 km can be arrived with two or three digipeater relays. A jump counts therefore only if it is between two real and consecutive transmitters:

- the path must be traced: every digipeater that has retransmitted has put its name, and the jump is measured between one and the next; an alias used without nominative (WIDE1*, WIDE2*, regional alias) breaks the chain and that stretch does not count;
- hidden retransmissions: the program recalls the path that each source usually asks (for example WIDE2-2). If a package comes with a leap in less (WIDE2-1) and no nominative explains it, a digipeater retransmitted it without tracking and the package is discarded; the sources never seen before do not count;
- digipeater in the middle of the road: if between the two stations, more or less on the road, there is a digipeater of the same active band in the last three hours, the jump is discarded, because it could have retransmitted (it is especially for the digipeater LoRa that retransmit without changing the path);
- non-radio packages (qAC, qAX, TCPIP), those operated by internet on radio from an IGate (third parties), HF and different frequencies, stations at an altitude of more than 1500 m (palloni, aircraft) and jumps over 1500 km.

Effect on the map (from 1.3.4). It only draws the area where the minimum is guaranteed: a band of ±60 km around the central part of each route (from 15% to 85% of its length), not on the stations at the ends, where the conduit may not be there. The bands of all corridors are drawn together, in a neutral color (the text) and semi-transparent: the overlaps are not added, and the color is not confused with the purple of the scale (21 dB and beyond). The labels (traits, average distance, minimum gain) are scanned with each other; passing with the mouse on a label the routes of the corridor appear.

In the area, and only near the current time (±90 minutes), the forecast does not fall under a minimum. The reasoning is: if the stations really pass, the propagation is there, whatever the weather model says.

Because the short routes are worth little (from 1.3.4). In 2 m, between 300 and 600 km, two good stations (some hundred watts, antennas, FT8 or CW) connect almost every day even with the normal atmosphere, for troposcatter: the signal diffused by the small irregularities of the air in the common volume of the two bundles. Three or four spots at 500 km say that the band works as usual, not that there is an opening: GEKO Magazine n. 69 ( IU3QEZ) estimates for the troposcatter with 2×10 flowing elements of approximately 440 km in SSB QRP, 510 km in SSB with 50 W, 600 km in CW QRP and 640 km in SSB with 500 W (sources, eleven lap). Only over 600–700 km the troposcatter is no longer enough and a series of parallel connections really indicates a conduit or layer. Up to 1.3.3 a corridor of 450–600 km increased the forecast to 9–12 dB, and the map showed an improvement that was not there.

The starting value then goes with the average distance of the routes:

- up to 400 km: 3 dB;
- from 400 to 700 km: salt in a linear way from 3 to 10 dB (500 km → 5,3 dB; 600 km → 7,7 dB);
- from 700 to 900 km: from 10 to 16 dB; over 900 km remains at 16 dB.

Under the 7 dB, that is, under the beginning of the scale, the minimum remains that: the corridor is drawn with its label, it is seen that the band works, but the colors of the map do not change (with the Show also 3–7 dB box the gray detachment appears). Above the 7 dB the value is weighed, half and half, with the number of independent routes (3 routes → 0.25; 6 or more → 1) and with the median S/N of the relationships (−20 dB → 0.5; 0 dB or more → 1; not known, as in the spots of the clusters, → 0,75), starting from 7 dB.

The minimum distance remains 300 km: raising it to 500 km would have also removed the real short-range openings (for example a conduit on the Tyrrhenian at 400 km, which is recognized by weather forecast and very strong signals more than from the distance alone). In the I5MZY archive, on 22/11/2026 at 10:53 UTC, with this rule and the ray filter the longest corridors were 615 km (7.7 dB) and 540 km (6.3 dB); with the rules of 1.3.3 it reached 2175 km and 16 dB.

Until 1.3.3 the minimum was valid on all the rectangle of the corridor and depended only on the distance (from 10 dB to 300 km to 16 dB to 900 km): with many long corridors together (for example 22/11/2026, twelve corridors up to 2620 km) lifted almost all Europe to 16 dB.

The gain curves no longer draw «gocce»: the smaller islands of 220 km in all two directions remain colored but without closed curve, unless a corridor confirms them. It switches off with the "Prevision mediated by the spots".

## 4 ter. Live sensors: FM-DX webserver and AIS receiver (from 1.4)

Two more sources of real observations, which enter the corridors of the band of 2 m and the judgment of reliability (§ 10 septies). They turn on and turn off in the tab Details tab.

Webserver FM-DX. Many remote reception enthusiasts in FM (88–108 MHz) keep a receiver connected to the internet with the free FM-DX Webserver program (GPL-3.0); the public list is servers.fmdx.org [28]. Each server says, on the page /api, the tuned frequency, the signal in dBf and, if it decoded the RDS, the transmitter recognized by its database. The program:

- download the list every 30 minutes and keep the 60 nearest online servers within 1500 km of QTH;
- interrogates them one at a time, spread over 3 minutes, with a maximum time of 8 seconds (no server receives more than one request every 3 minutes);
- keeps a reception when the transmitter is 150 km or more and the signal is at least 10 dBf; the position of the transmitter is derived from that of the server, the azimuth and the distance.

The FM band is lower than 2 m, and the ducts that carry it do not always carry the 144 MHz; but an FM reception at 300–600 km outside the horizon is almost always tropo (or, in summer, E sporadic, that at 100 MHz comes over 900 km: for this beyond 1500 km the rule of corridors asks two different sources, § 4 bis). On the map the receptions are purple lines "FM n km"; in the status bar the count, with the list in the comic book.

AIS from your receiver. Ships transmit their position at 161,975 and 162,025 MHz (ITU-R M.1371 [31]), almost the same frequency as 2 m. An AIS receiver (AIS-catcher, rtl-ais, a dedicated receiver) that forwards the phrases NMEA!AIVDM in UDP on port 10110 transforms each ship away into a conduit sensor: the program decodes position messages (types 1, 2, 3, 4, 18, 19 and 21, even on multiple fragments) and compares the distance with the normal radio horizon

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

with the height of the antenna of the ship estimated from the type (20 m for the cargo ships, 30 m for the passengers, 6 m for fishing and pleasure, 10 m for the others) and that of the antenna of the receiver set (basic 10 m). A ship more than 1.5 times the horizon and more than 50 km is a reception by conduit: it appears on the map as a blue line from the QTH with a roar «AIS n km». It is the same idea as the CSIRO [10] study, which used 162 MHz AIS receptions to verify the prediction of GFS pipelines. It is switched off basic: it serves a proper receiver.

AIS from Norwegian coastal stations. Those who do not have a receiver can use the open flow of the Norwegian Coastal Administration (Kystverket [32], NLOD license, without registration): the raw phrases of over 50 base stations along the coast, only reception from the ground (the satellite is in the closed part of the network). The program discards the messages retransmitted by the repeaters (repeat indicator different from zero) and learns the location of the base stations from their type 4 messages. If the phrase carries the identity of the receiving station, the distance is measured from that; otherwise from the base station closest to the ship, which is a safe lower limit: who received the ship was at least that distance. With the antenna of the bases estimated at 300 m (many are on heights), a ship over 150 km and over 1.5 times the horizon is a reception by conduit; the base–ship pairs enter the corridors like the other sources. Cover the North Sea and the Sea of Norway; for the Mediterranean there is no open source with the known receiver. It is switched off because it is a continuous flow of about 3 kB/s.

## 5. Optional lines and comparison with pressure and inversion

Gain curves: lines at 7, 10, 13, 16, 18,5 and 21 dB, the edges of the scale, drawn on the field smoothed with the method of marching squares, with the label in dB.

Isobare: pressure at sea level every 4 hPa from the same GFS, to the hour of forecasting, with centers H and L.

Thermal inversion: curves covered with how much air at 925 or 850 hPa is warmer than that at 2 m, at +1, +3, +5 and +8 °C.

Under the controls a line gives the gain agreement with the pressure and with the reverse on the visible area: the correlation coefficient of Pearson, from −1 to +1. The ducts are often born in anticyclones (the air that drops heats and forms the reverse), therefore a positive agreement with the pressure is normal; but within the same anticyclone the gain changes a lot between sea, coast and mountains. The reverse alone is not enough: bend the waves only if above the air is also dryer [5]. The line serves to see, now for now, which of the two best explains the colored areas. The same comparison is written in the register.

## 6. Potential pipelines: double calculation

GFS levels range from 200 to 1000 m: a thin inversion is spread and the model does not see the conduit. If between two levels the N decrease exceeds normal (40 N/km), the air is stable (thermal gradient under 3 K/km) and above is dry (specific humidity ratio below 0.8), the program considers a potential duct and calculates it in two ways:

- Calculation A: all the concentrated excess drop in 50 m.
- Calculation B: the same decrease distributed on the typical thickness of the pipelines of that area, taken from the climatic maps of ITU-R P.453 [4] (ground or high).

For the deficit and for the maximum trapped wavelength the lowest value is held: it is a prudent estimate.

ITU-R P.453 data are © ITU and can be used for personal and non-commercial purposes by citing the source, but cannot be redistributed: for this reason they are not in the program package. To turn on the calculation B, just download the P.453 maps from the ITU in the tab: the program, after showing the conditions of use, download the archive of the pipelines from the ITU site (elevated and surface duct.zip) for the user's personal use, extract the files in Data/ P453 and turn on the calculation without rebooting. Alternatively, they download from the ITU-R Study Group 3 digital product page (itu.int, ITU-R Study Group 3, Digital products, P.453, Surface data and Elevated duct data) and put the seven S OCCUR files. TXT, S THICK. TXT, S STREN. TXT, E OCCUR. TXT, E base. TXT, E THICK. TXT and E STREN. TXT in the Data/ P453 folder next to the program, then restart. Without the files the program only uses the calculation A and writes it in the tab and in the registry. The ratio between the deficit A and the typical intensity P.453 is anomaly: how many times today's pipeline is stronger than normal.

## 7. Stations and Locators

The landlord can have 4, 6, 8 or 10 characters. With 8 or 10 characters the position is accurate and the soil share comes from Copernicus GLO-30: the height of the antenna is enough from the ground. With 4 or 6 characters the square is too large: it is better to write the quota of the antenna on the sea; if the program remains 0 the estimate with the SRTM soil at the center of the square plus the height from the ground and signals it in the results. For the corresponding the default height is 3 m from the ground; with altitude on the sea 0 the SRTM soil is used plus height.

## 8. Land, diffraction and troposcatter

The profile of the route is sampled on Copernicus GLO-30 every 30 m (more than 120 km wide). The Earth radius equivalent is k = 157/(157 + ΔN), with ΔN the decline of N in the first km from the GFS profiles along the [6, 7] route.

Reliefs close to stations (from 1.3.2, author's criterion). P.452 pays the horizon angle linearly, 0.573 dB per mrad: a relief of a few tens of meters a few hundred meters from the antenna costs tens of dB, much more than is observed. For this reason the reliefs within 20 km from each station can add up to 6 dB: the horizon angle due to them is limited to that of the most distant reliefs plus 10,5 mrad. It is valid for your station and for the correspondent. The line «Near reliefs» says how many dBs have taken off.

Source of land (from 1.3.2). The quotas come from Copernicus DEM GLO-30 [3]: 1 second arc, the sea is 0 and the coast is clear. Until 1.3.1, the program used the Terrain Tiles "skadi" of AWS. Near the coast, those squares mix the SSRTM with low resolution seabed data and spread the island's share on the sea: around Capri they create a ghost ring of 80–100 m between 0.5 and 1 km from the shore. On 21 November 2026 IC8TEM reported an unexisting horizon to the north-west; the point-by-point comparison with Copernicus confirmed it (94 m at sea to the north-west of Marina Grande against 0). That false horizon, of +2,6°, cost approximately 26 dB of troposcatter to the coastal stations. The skadi panes remain only as a reserve when Copernicus does not respond. The Copernicus frames weigh 15–30 MB and discharge once only; those of only sea do not exist and are 0.

- Free space: Lfs = 92,44 + 20 log f(GHz) + 20 log d(km) [8].
- Diffraction: Bullington method on the real profile plus ITU-R P.452-16 § 4.2 [6] delta-Bullington spherical land correction, with ITU-R P.526 [9] spherical loss.
- First Fresnel zone: radius √(λ·d1·d2/d); free if the soil leaves at least 0.6 of the radius. For each obstacle you will see the parameter v and loss J(ν) of the knife edge [9].
- In the design of the profile the direct radius is green in optical and red view if it passes under the ground or under the curvature of the earth; the red dots are the obstacles that invade the 1st area of Fresnel (travio line). On the sea the "red point" at altitude 0 m is not a mountain: it is the sea rising for the curvature. Passing with the mouse on the radius or on a point appears a comic with explanation and values.
- When a relief near the antenna closes the direction (for example a horizon of tens of degrees), diffraction and troposcatter give losses of hundreds of dB: above 300 dB the program writes "> 300 dB" and "direction closed by a neighboring obstacle", the signal "< −230 dB" and the S/N ratios "−60 dB". In that case it is advisable to look at «Recommended plant» and «Via monte».
- Troposcatter: ITU-R P.452-16 eq. 45 to 50% of the [6] time, with angular distance from the horizons and N0 from the profiles.
- Without tropo: sum of the powers of diffraction and troposcatter, never under the free space.

## 8 bis. Troposcatter: four models and uncertainty

Next to P.452 the program calculates the troposcatter with three other models, as does the TropoLink [16] program, and shows their difference as uncertainty:

- NBS TN101 § 9 [25] (from 1.3.5), median: L = 30 log f − 20 log d + F(θd) − F0 + H0 + Lgp. F(θd) is the attenuation function of Annex III in its analytical forms (Ns 301) with the correction for Ns, H0 the frequency gain function of § 9.2: at 144 MHz, with low antennas in wavelengths, the reflection from the ground partially erases the field in the lower part of the common volume and the loss salt of 3–10 dB. Ns is that of the hour GFS profiles, the effective horizons and heights come from the Copernicus profile, Lgp = 0.07·e^(0,055(Gt+Gr))) is the opening coupling loss. It is the same form that the ITM uses in its interior, but with the reactivity of today instead of that of the climate. It tests on flat sections at 144 MHz with antennas at 20 m: within 2–4 dB from ITM between 150 and 900 km and about 2 dB in the simplified form 9.2b of TN101, which does not have H0.

- ITU-R P.617-5 [17], median: L = F + 22 log f + 35 log θ + 17 log d + Lc, with f in MHz, θ in mrad, d in km, F = 0.18· N0 ·e^(−hs/7,35) − 0.23·ΔN and Lc = 0.07·e^(0,055(Gt+Gr)). Usually N0 and ΔN are taken from the climate maps of the ITU; here we use every hour the GFS profiles ( N0 ·e^(−hs/7,35) is the reactivity to the ground, ΔN the decline in the first km), so also the troposcatter follows the time.
- RSGB VHF/UHF Handbook Formula, DL2FZN [18]: L = Lfs + 24,44 + 4,283 ln f + 0.06656 d. The slope with the distance is almost equal to that of PROPBER (0,067 dB/km).

Common volume (from 1.3.1): it is the point where the rays of the two stations meet, each inclined to its horizon angle, on a Earth of equivalent radius ae = k·6371 km. From the TX the radius rises as z = hTX + x·θt + x2/(2·ae); equal to that of the RX you get the distance x = (hRX − hTX + d·θr + d2/(2·ae)) / θ, with θ = d/ae + θt + θr. With flat horizons and antennas at the same altitude the base is worth d2/(8·ae): about 1.3 km to 300 km, 3.7 km to 500 km, 9,4 km to 800 km. The higher the volume, the more the air is dry and rarefied and the less it spreads: for this reason more than 800–1000 km the troposcatter runs out. In the results are the share and position of the base, the reactivity, the gradient and the humidity of the GFS at that altitude, and the equivalent distance of Bray (QST, November 1961): each degree of horizon in more or less is about 111 km away. Reference: the presentation "Over the horizon in VHF" by IU3QEZ (GEKO Magazine n. 69).

The Troposcatter line, other models shows the two losses and uncertainty as half the difference between the most optimistic model and the most pessimist. They are only comparisons: the loss without tropo remains that of P.452.

## 8 ter. afternoon troposcatter over reliefs (from 1.3.4)

IK3XTV, from Thiene ( JN55, with the Alps at 10 km), works in summer afternoons southern Germany at 400–500 km, without visuals, with strong signals but with rapid and deep evanescence; the author attributed them to "convective cells aligned as a slow train". The observation is confirmed; the explanation adopted in the program is another, physically more solid.

In the afternoon the sun stirs the air over the reliefs and the limit layer rises to 2–3 km. At its top the humid air below meets the dry air above: there the turbulence of the refractive index (the size that governs the troposcatter) is maximum. When that top reaches the common volume of the route, which on 400–500 km is about 2–3 km, the troposcatter is reinforced. This explains the afternoon time, high pressure (silent cylindrical, strong heating) and rapid evanescence, typical of diffusion and not of the ducts. The convective cells do not act as lenses: they produce turbulence, and it is turbulence at the top of the reissued layer that spreads the signal.

Consequences for reading forecasts:

- on the earth the first afternoon is the worst time for the low ducts and layers, but not for the troposcatter beyond the mountains: the two things are read separately;
- the program already has the two data that serve, the height of the limit layer provided by the model and the share of the common volume of the route (register "Common Volume" in the results): when they are close, a mountain route of afternoon can go better than the calculation in normal atmosphere;
- from 1.3.4 the point-point calculation takes into account: if the common volume is on the earth, along the route there are reliefs of at least 800 m, the sun is over 15° and the limit layer exceeds 800 m, and the top of the layer reshaping (model soil rate + limit layer height) is within 500 m from the base of the common volume, the troposcatter gains 3 dB; between 500 and 1000 m the linear gain falls to zero. The line "Troposcatter afternoon". With snow along the route (at least 10 cm on the ground according to the model, snow depth variable of Open-Meteo or SNOD of the GFS from NOMADS) the reinforcement does not apply: on the snow the soil remains cold and the re-shaped layer does not grow. The value of 3 dB is temporary and must be calibrated with real connections; it turns off with weather corrections.

Sources: observations by F. Egano IK3XTV (Radio Rivista e www.qsl.net/ik3xtv, «Propagazione sulle 2 metri», «Celle convettive», «Troposcatter over the Alps»), sources § 13.

## 9. The founding layer along the route

It is the heart of signal calculation. Along the route, GFS profiles are taken every about 25 km. For each layer of pressure, the longest stretch in which the same layer is present on consecutive points; count as duct only thick layers at least 40 m [10]. They measure:

- continuity: from what km to what km, and the fraction of the route;
- top and base, and inclination in m/km;
- soil inside the layer: the km where the mountains rise above the base;
- covered land: on the sea the conduit is almost always, decides the stretch of land [10]. If the land exceeds 10% of the route, the fraction used is the minimum between continuity and land cover.

The trope gain is the gain of the layer for the used fraction. If more than half of the profiles are sub-refractive the gain is negative.

## 9 bis. Weather corrections: stability, subsidence, strike

From 1.3.0 the profile also gives three meteorological information, which can be seen in the register (regave «stability (Misme)»), in the Meteo line along the route of the results and, with the Segni meteo box, on the map.

- Stability of Misme [5, Chapter 6]. Misme binds the field beyond the horizon to a compound parameter: M = a·(ge − 40 + b·ΔW), with a = 0,5 dB per N/km, the equivalent gradient ge and the thermal stability ΔW, the work to raise the air of 1 km. The program calculates ΔW = g·∫(θ − θ0)/θ0 dz between soil and 1 km above, with θ potential temperature; the standard atmosphere is about 56 J/kg. The term added to the gain is 0.07 dB for J/kg beyond the standard, limited between −4 and +6 dB, and counts only where no conduit traps the band (the gradient is already in the Bean and Dutton index). The calibration is temporary: it must be verified with the ratios (paragraph 14).
- Subsidence and uphill air [19]. Moler and Holden, on routes of 125–305 km to the sea at 1365 and 9380 MHz, found the highest signal of about 2.5 dB on average with air coming down that with air rising, and in a case a reinforcement of about 20 dB for 3 hours at the beginning of the subsidence, followed by a decrease of 22 dB when the air returned to converge. The GFS gives the vertical speed to 850 and 700 hPa. If at both levels the air drops more than 1 cm/s and there is a reverse or a sharp drop in the potential refractive index K (N reported adiabatically to 1000 hPa, which highlights the dry and warm air dropped from the top [5]), 1.5 dB is added; if the air rises by more than 5 cm/s, they take off 2.
- Scirocco [20]. Hot and dry air from Sahara over fresher marine air gives very strong inversions from the eastern Mediterranean to Gibraltar. The S sign appears where at 850 hPa the wind comes from 100–200° with at least 7 m/s and the temperature is at least 16 °C, on the Mediterranean. It is only an indication: the gain decides the layers of the profile.

Without a conduit that traps the band the total gain does not exceed 16 dB, the end of the yellow: the corrections make more evident the strong layers but do not pass them by ducts (red and purple remain to the ducts).

- Persistence (from 1.3.1). The biggest openings come after good high-pressure days (VHF/UHF DX Book; Biancomano and Leyshon 1998, rule of 12 hours; the reports of 29/12/2021–2/1/2022 grow from the first to the fourth day). For each cell the program counts the hours of the previous 24 with gain of at least 13 dB and adds up to 2 dB in proportion, only where the gain is already at least 10 dB. The signal calculation uses the average along the route.

How to read the signs on the map (Change Weather Signs; from 1.3.2 the symbol is large double and passing with the mouse over a sign appears a comic with the explanation and values of the cell):

| Sign | Colour | What does that mean? | Effect on the trope |
|---|---|---|---|
|  ↓  | green | subsidence: air drops (anticyclone), heats for compression and dry, strengthens the reverse and keeps it firm | favorable, +1.5 dB |
|  ↑  | red | uphill air (front, low pressure, convection): mixes low layers and breaks inversions and ducts | unfavorable, −2 dB |
|  S  | orange | Syrup: hot and dry air from Sahara over fresh sea air | favorable clue, no correction: decide the layers |

An area full of green ↓ under an anticyclone is the classic sign of a hard opening; red ↑ arrows along the route say that the layers are breaking, although the color of the cell is still good.

The Weather Corrections box turns off these corrections to see the model of 1.2.

Validation (paragraph 14): on the 593 connections to 144 MHz between 29 December 2021 and 2 January 2022, compared with the same routes and two weeks later, the separation index (0,5 = none, 1 = perfect) is 0,79 without corrections and 0,91 with corrections (before the roof at 16 dB). The same comparison shows the main limit: the conduit on the sea at low altitude, which in those days brought the signals between Campania and Liguria, is not visible at the levels of the GFS.

## 9 ter. News 1.3.2: two estimates, ceiling, high pressure, sea, stations, ridges

prudent and aggressive estimate. The gain from the gradient grows from 0 dB to the limit of normal up to 10 dB to the threshold of super-refraction. In the 1000–850 layer, the prudent threshold is Bean and Dutton (100 N/km); the aggressive threshold is the classic Super-Refraction threshold of 79 N/km (k ≈ 2; P.453 uses −100 N/km in the first 100 m), which with k50 = 157/(157 − ΔN) is ≈ 2 (k = 2,5 corresponds to about 94 N/km). The point-point calculation shows the two losses flanked; with a conduit that traps the band coincide. The map uses caution.

Attic of 2500 m. Roads and ducts are only searched up to 2500 m above the ground: the higher the antennas of amateur radios do not exploit them. With 1500 m the validation lost a separation point and 4% of the connections above 16 dB, because in winter the subsidence reversals are often between 1500 and 2500 m.

High pressure extended. +1 dB where at least 7 of the 9 cells around have reduced pressure to the sea of 1020 hPa or more and the wind is weak in the low layers (10 m under 5 m/s, 850 hPa under 8 m/s), except for ascending motions.

Sea weight. In the point-point calculation the gain of the layers is multiplied by 0.8 + 0.4·μ1, where μ1 is the factor of ITU-R P.452 (eq. 51) on the longer continuous stretch of land: 1 on the open sea, small with long stretches of land.

Stations and conducted. When a conduit that traps the band only covers part of the tract, the share of each antenna is compared with base and top of the conduit at the beginning and end of the covered section; the gain is multiplied by 0.5 + 0.5·√(−ΔhTX/300)·e^(−ΔhRX/300)), with Δh the distance in meters out of the duct. With the conduit on almost all the route is the coupling of § 10.

Layer and ridges. If the top of the boundary layer of the GFS (soil rate of the most boundary layer height model) exceeds the crests of the route (maximum local more than 300 m, if the highest exceeds 500 m), the layer passes over the mountains without breaking: +1.5 dB for the fraction of covered ridges. It is the observation of IT9GSF on the openings from Sicily to Germany with favorable Tyrrhenian.

Levels close to the ground on the sea. With the NOMADS source the program also downloads the surface temperature (on the sea is the SST), temperature and humidity at 80 m and in the layer 30–0 hPa over the ground. On sea points (model rate under 5 m) these levels are added to the profile, under the first level of pressure, to see the duct at 100–200 m that pressure levels do not solve. On the earth are not used: the night and day layers are not yet valid. Open-Meteo only gives the surface temperature.

Evaporation pipeline. From SST, from temperature and humidity to 2 m is estimated the δ height of the evaporation conduit with the neutral logarithmic profile (as in the model of Paulus and Jeske, without the correction of stability): the air to the hair of the water is saturated to the SST (98% for the salt), therefore

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

limited between 0 and 40 m. To trap 144 MHz it would take about 180 m (Kerr), then at 144 MHz the evaporation duct reinforces little; from 432 MHz up, with low antennas on the sea, much (paragraph 11 bis). Enter the parabolic equation and in the line Corrections 1.3.2.

Time of the day (visit). The program calculates the height of the sun on each point. From day to day on the earth, with the sun over 15° and limit layer over 800 m or wind over 5 m/s, warns that the ground ducts are re-shaped; at night, with sun under −3°, wind under 3 m/s and limit layer under 300 m, warns that with serene sky are possible conducted by irradiation, which fall after sunrise. Not on the sea. For now they are spotted, not numbers: December validation does not have enough summer days to calibrate them. These are two points that the author considers important, from daily observation.

Normal profile CRPL (alternative). Instead of 40 N/km fixed the normal decrease follows the exponential reference atmosphere CRPL: N(h) = Ns·e^(−c·h), with −ΔN in the first km = 7.32·e^(0,005577·Ns) (Bean and Thayer 1959). With wet air (Ns high) the normal is steeper and serves a stronger gradient to give gain; at altitude it is sweeter. Turns out bad until validation says it helps.

## 9 quater. Contrast air-sea and low seas: the Adriatic (from 1.3.3)

Radio waves do not feel the seabed: they feel the contrast between the air and the surface of the water. The depth counts because it decides how quickly the temperature of the sea follows that of the air.

The Adriatic is a low sea. The average depth is about 250 m, but the northern basin rarely exceeds 100 m and the Gulf of Trieste remains below 25 m; only to the south descends over 1200 m. A layer of water so thin warms up and cools in a few days, the Tyrrhenian in weeks. There are three typical situations:

1. Spring and early summer, favorable. The sea is still cold, even for the fresh water of the Alpine and Po rivers; it arrives hot and dry air from the plain or the Balkans. Hot air above cold water forms a reversal on the sea (advection pipeline): it is the classical condition of the openings between Italy, Slovenia and Croatia.
2. Autumn and winter with bora, unfavorable. Cold air above a warmer sea: the low layer becomes unstable, mixes and the conduit breaks.
3. After a bora, chance. Just because the sea is low, a bora cools it some degrees in a few days. If you enter an anticyclone with hot air, the air-sea contrast is strong and the conduit is more robust than usual.

The Adriatic is also a closed channel between Apennines and Dynasty, less than 200 km wide: the sea layer remains confined, and the routes along the axis (Apulia–Venice–Trieste, about 700 km) remain all on the sea, the best condition for a long conduit.

What the program calculates. On the sea points, with the weather corrections and the box «Contrasto aria-mare»:

| Condition | Correction |
| --- | --- |
| potential temperature at 925 hPa (or 950) over the SST of 4 K |  |
| beyond the SST of 7 K | +2 dB |
| with air damp at 925 hPa (over 80%) | −0,5 dB on these bonuses |
| cooled sea of 1.5 °C or more in 72 hours before, with favorable contrast |  |
| warmer sea of air at 2 m of 2 °C (mixing) | −1.5 dB |
| warmer sea of 4 °C | −3 dB |

The total correction remains between −3 and +3 dB and, without conduit, the gain remains under the yellow roof. The thresholds are temporary: in the standard atmosphere the potential temperature to 925 hPa exceeds that of the sea of about 2–3 K, then 4 K already indicates a reverse.

The memory of SST. Models keep the sea temperature almost steady during prediction. The recent decrease is derived from the analysis of the three days before (Open-Meteo, only surface temperature, only sea cells): maximum of 72 hours before minus the current value. If the service does not respond, the memory bonus does not apply.

Limits. The SST of the models below coast and in the upper Adriatic is coarse; the cold pen of the Po, for example, is solved badly. Batimetry does not enter the calculation: the sources always give the SST, which already sums up the effect of the seabed. The air-sea contrast overlaps in part at the end of Misme stability (§ 9 bis); for this reason the bonuses are small. The thresholds will be tarate with the corridors of commercials and the QSO through the Adriatic.

## Nine quinquies. In-depth weather: cold air on the ground, warm sea and hook to the layers at altitude (from 1.6.0)

The GFS has cells of about 25 km and few levels near the ground: it does not see the cold air that is formed in a serene night and calm around the station, nor the true difference between air and sea along the coast. With the "In-depth Method (ICON/AROME, METAR)" box, the calculation of the route asks for something more.

Data. At the two extremes and in 2–4 intermediate points (according to the length) the program asks Open-Meteo the fine knit patterns, from the most end to the widest: AROME HD di Météo-France (1,3 km, France and Corsica), ICON-2I di ItaliaMeteo-ARPAE (2,2 km, Italy), ICON-EU del DWD (7 km, Europe). It takes the temperature to 2, 80, 120 and 180 m, dew, wind to 10 m, surface temperature (on the sea is SST) and pressure. The nearest airport is METAR (aviationweather.gov, NOAA), if it is within 40 km and with less than 200 m of altitude difference: temperature and dew observed, at the station's share (−6,5 K/km and −2 K/km), substitute for the model at 2 m. The data is kept for 30 minutes; in historical cases they do not ask.

Cold air to the ground at the extremes. With the specific humidity of the 2 m held constant (prudent hypothesis), the program calculates the refractive gradient between 2 m and the highest available level (180, 120 or 80 m) and, if M drops, the deficit and the maximum trapped wavelength (Kerr).

| Extreme Condition (antenna inside the layer) | Correction |
| --- | --- |
| inversion (hot air at least 1 K) with ground duct that traps the band | +3 |
| inversion with super-refraction (dN/dh ≤ −79 N/km) |  |
| antenna over the reverse, or no reverse |  0  |

The total of the two extremes is at most +4 dB. At 144 MHz a reversal of 100–200 m rarely traps the band (it would need a strong deficit): it usually strengthens only refraction. Provisional values, to be calibrated with spots.

Hottest sea in the air. In winter, on a coast like the Tyrrhenian coast, the sea (16–17 °C) is often warmer than the air (10–12 °C). The cold air above the hot water heats from the bottom, becomes unstable and mixes: on the marine tract the ducts disappear to the ground and those of evaporation. A layer at altitude (e.g. a subsidence reversal at 950–925 hPa) remains. For this reason, from 1.6.0, the air-sea penalty of § 9 quater (−1.5 and −3 dB) is valid only for the layers close to the ground; for a layer with the base more than 150 m from the ground nothing is removed, both on the map and in the calculation of the route. In the calculation of the route, the air–sea waste comes from the fine models, and the result says it clearly: "the warmer sea of the air of 6 °C: on the marine tract the air is stirred, no leads to the ground or evaporation; it counts only the layer at altitude".

I attach to a layer at height (critical angle). An elevated layer only brings the signal that can enter. A horizontal party radius from an antenna reaches Δ meters higher with an angle of about √(2Δ/ae), with ae ≈ 8500 km; the duct holds it if the angle does not exceed the critical angle √(2·deficit·10−6). The maximum detachment between antenna and layer:

Δmax = ae · deficit · 10−6 ≈ 8.5 m for each M deficit unit

With a deficit of 20 M the signal enters if the antenna is within about 170 m from the base of the layer. The calculation uses Δmax in two points: in the conduit on the whole section (§ 10) the coupling only counts the detachment beyond Δmax (3 dB + 1 dB each 10 m more); in the partial conduit the factor on the stations is 0.3 + 0.7·√(fT·fR), with f = e^(−(distacco − Δmax)/200 m). If neither of the two antennas arrives at the layer, the result signals it: weak coupling, improbable opening unless the layer descends towards the coast or with an antenna at altitude (see "mountain road", § 10 bis).

The "local method" line of the result shows the models used, the METAR, the reversal to the two extremes, the discard air-sea and the hook. The box can be turned off to return to the calculation of 1.5.

## 9 sexies. Probability of radio flooding (from 1.7.0)

The GFS has few levels close to the ground (2 m, then 1000, 975, 950, 925 hPa): a 30–100 m conduit often falls between two levels and the profile does not solve it. Compared to a year of radio wave with the archive GFS, it has been seen that the GFS refractive gradient between the ground and 100 m alone recognizes the pipelines just better than the case (AUC 0.58). Much better they make other sizes that the GFS gives good.

Training data. 13 297 radio waves (00 and 12 UTC) of 22 stations of the Mediterranean (IGRA v2 archive of NOAA, December 2021 – November 2022): Practice of Sea, Trapani, Decimomannu, Grottaglie, Udine, San Pietro Capofiume, Cuneo, Ajaccio, Nîmes, Madrid, Murcia, Palma de Mallorca, Zadar, Athens, Thessaloniki, Heraklion, Cyprus, Smyrna, Isparta, Algiers, Tunis, Marsa Matruh. For each survey, a conduit is sought in the first 500 m (dN/dh ≤ −157 N/km between two levels): there is in 34% of cases, on the ground (base below 50 m) in 23%, elevated in 11%. The GFS of the same point and of the same time comes from Open-Meteo, with the same variables that the program downloads.

Variable. The model looks: the gradients of N in 0–100, 100–300 and 300–500 m (quote calculated from the ground as in the rest of the program); temperature and humidity at 2 m; wind at 10 m; difference between the air at 2 m and the surface (on the sea the SST); reverse and leap of humidity between 2 m and the first level above the ground between 975, 950 and 925 hPa, and the altitude of that level; The most useful are the humidity jump, the temperature at 2 m, the warmer or colder air of the surface and the reverse.

Model. A set of 200 shallow decision trees (gradient boosting) for each of the three cases: conducted any, on the ground, elevated. Trees are written in the program as tables (no external library, it also works on Windows 7). Check on half of the months left out of training:

| Method | AUC | CSI Best |
| --- | --- | --- |
| only gradient GFS 0–100 m (as before) |  0,58  |  0,34  |
| radio wave model, conducted any |  0,78  |  0,45  |
| model, only ground ducts |  0,73  |  —  |
| model, only elevated ducts |  0,83  |  —  |

Leaving out a whole station at a time (the case of a place without radiosons) the AUC remains between 0,68 and 0,89 almost everywhere: islands and coasts 0,68–0,75 (Ajaccio, Cyprus, Heraklion, Palma), Italy and Adriatic 0,79–0,85. It does not work in the interior of Anatolia (Smirne, Isparta, 0.5): outside the coastal Mediterranean climate the value should be taken with caution. A model trained on ERA5 instead of radio surges was worse (AUC 0,67) and is not used.

Use in calculation. The probability is calculated at every point of the grid and along the route. The "Conduit Probability" line of the result shows the average along the route, on the ground and above, and the climatological frequency (34%).

With the «Probability of conduit in gain (try)» in Details the probability also enters the gain, only when the GFS profile does not already have a full or soft duct, which traps the band:

| Probability | Correction |
| --- | --- |
| above 34% | from 0 to +4 dB (100% → +4 dB) |
| under 34% | from 0 to −2 dB (0% → −2 dB) |

Without conduit solved the gain remains however under the roof of yellow (16 dB).

Because the box is switched off. On the decodings FT8 of April 2022 (§ 14) neither the probability alone nor the correction separate the opening days from those of comparison. The average probability along the received routes was lower on opening days than two weeks later: AUC 0.38 for any duct, 0.36 for the above. Added to the gain, the separation is dropped from 0.53 to 0.50–0,52 in all variants tested (+4/−2 dB, +6/−3 dB, only extra, only elevated). The model recognizes the ducts measured by radiosons, almost always low and often above ground, not openings at 144 MHz on hundreds of kilometers of sea. The test on the case at the end of December 2021 remains to be done. Until then the data is only an information.

The study and script that generates trees are in tools/networks (study. py).

## 10. Conducted on the whole route

If the layer traps the band on at least 80% of the fraction used and the stations are not in sight, it is also calculated the loss in the conduit: free space, plus coupling of the antennas (3 dB if they are inside the conduit, more if they are above or below), plus residual attenuation γd = 5·10−5·ae·f^(1/3) dB/mrad of IQTU-R P452. If it is less than loss without trope becomes the expected loss. [6]

A band remains in the conduit only if its wavelength does not exceed λmax = 2√2·(2/3)·√(ΔM·10−6)·d (Kerr, eq. 17 [11]). For this the same layer can trap the 23 cm and 70 cm but not the 2 m. However, the limit is not net: Kerr warns that even waves several times longer suffer a lot of the conduit, and Hepburn and the VHF/UHF DX Book speak of "sphered" edges and "lost" ducts. From 1.3.1 the programme uses a soft conduit: if λmax is between λmax and 3·λmax, the gain gradually passes from 15 dB (λ = 3·λmax) to the full conduit gain (λ = λmax), with the s = (λmax/λ − 1/3)/(2/3). In that case the duct colors are allowed. The log and the Meteo line along the route indicate the points with soft duct.

## 10 bis. Via Monte

When the correspondent is closed behind the horizon, the program seeks the best direction to point the antennas: the illuminated slope spreads the signal as a radar target. It runs the horizon every 5th (except ±15° around the correspondent) and in each direction takes the illuminated horizon point, over 100 m and between 1 and 60 km. A quick estimate (free space, bitactic conversion and 10 dB for each level of horizon from the diffuser to the correspondent) chooses the 4 most promising, at least 15° each from the other; for each:

- treat 1, station → relief, in the free space;
- treats 2, relief → correspondent, calculated as if the relief transmitted from 10 m above the top, with the same prediction (without parabolic equation);
- conversion with bistatic radar equation, with σ = σ0·A, σ0 = −15 dB (mountain in VHF/UHF) and A the area illuminated by the R1 beam (up to 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

The "Recommended Point" line indicates the azimuth of the best route, if it costs less than the direct. At 144 MHz, with a relief at 20 km and a 15° yagi, the mountain road costs about 45 dB more than the 2 route alone: it only happens when the direct is closed by neighboring obstacles. The estimate is gross (±10 dB), especially for σ0.


Without loss to the mountain (option, from 1.3.2). With the "Via monte without loss up to the mountain" the fall between the station and the diffraction point is considered null: it is like carrying the station on the top ( antenna at 10 m above the point, same power, antenna and cable). The horizon round then chooses the point with the most free horizon towards the correspondent (at parity, the highest) and the result shows the route from the point to the correspondent, with signal and S/N, next to the total with the diffusion. It is an optimistic limit: it says if the direction opens when the mountain raises the signal well, or where to go in laptop. Each point is given with the ten-character.

## 10 ter. Entrance to a distant conduit

If the conduit that traps the band begins far, beyond the horizon of the station, the signal must arrive. The program brings the signal to the starting point, in the middle of the conduit, for diffraction: along the Copernicus profile GLO-30 searches the edge with the highest Fresnel parameter (ITU-R P.526), with the swelling of the equivalent land,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

more the attenuation due to the curvature of the top (rounded obstacle, P.526-16 § 4.2), with the R radius estimated from the Copernicus GLO-30 soil to ±1 km from the edge,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(for m·n > 4 is the form 34b of the recommendation). Barsis (NBS, 1963) measured on three long routes over a mountain (Colorado, Alaska, Europe) average losses 10–20 dB higher than the ideal edge of Fresnel-Kirchhoff: the rounding explains a lot (Barsis and Kirby, 1961: Pikes Peak with a radius of about 11.5 km). The result compares with diffraction on smooth spherical soil; it is the worst. Then the signal travels in the conduit: free space on the entire route, residual attenuation of P.452 on the section in the conduit and coupling of the corresponding (3 dB inside, 1 dB every 10 m outside). If this loss is lower than the expected loss it becomes the mechanism ("conduct (input by diffraction)"). It is the premise of the author on the Italian geography: with an obstacle near well under the line, v is negative and the entrance costs little; with a dorsal front costs 15–30 dB.

## 10 quater. ITM (Longley-Rice) and output from duct

From 1.3.2 the program contains the Irregular Terrain Model 1.2.2 of NTIA/ITS (Longley and Rice, ESSA ERL 79-ITS 67, 1968; Hufford, Longley and Kissick, NTIA 82-100, 1982), translated into C# by the official code of the US government, which is free from rights. The translation gives the same numbers as the original: automatic compilation compares it each time with the NTIA C++ code on five test cases (down below 0.01 dB).

The ITM calculates the loss in normal atmosphere on the real profile Copernicus GLO-30: seen with the reflection from the ground, diffraction (spigol and spherical land weighed on the roughness of the soil Δh, that is the difference between the 10th and 90° percentile of the quotas around the straight of the minimum squares) and troposcatter. The soil reactivity is reduced to the average portion of the route, $N_s = N_0\,e^{-h/9460}$, and gives the curvature of the equivalent land,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

The program uses the radio climate of the chosen route as in § 10 sexies (until 1.3.4 always the temperate sea, with N0 320 on the land and 350 on the sea), with N0 from the average reactivity of the place (soil εr 15, σ 0,005 S/m; sea εr 81, σ 5 S/m), horizontal polarization and variability over time without that place (the profile is known). It shows the loss exceeded in 50% of the time and the one that you have in 10% and 1% of the best time. ITM does not model the ducts: its variability over time is statistical, by climate. It serves as a second calculation of the baseline next to P.452; the difference between the two gives an idea of uncertainty.

The second use is the final stretch after a conduit that ends before the corresponding one. At the exit point, a virtual antenna is placed halfway through the conduit and the ITM calculates the tract to the corresponding one, as excess over the free space at 50% of the time. Total loss is

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

where A TX is the coupling of the antenna (3 dB inside, 1 dB every 10 m outside) if the conduit starts near, otherwise the entry diffraction of § 10 ter. It is the limit that the author has given himself: continuity of the layer plus, at most, residual attenuation. If it is lower than the expected loss it becomes the mechanism ("conduct (exit and final stretch ITM)").

## 10 quinquies. Deepening: islands, straits and earth-sea discontinuity

An example from the Gulf of Naples (Anacapri, JN70CN) to the western Mediterranean shows where the routes cross the islands:

| Destination | Azimut | Where it crosses the islands | Obstacle |
| --- | --- | --- | --- |
| Barcelona |  279°  | north of Sardinia (Gallura) to 41,05° N, between 420 and 490 km | about 30 km south of the Bocche di Bonifacio; the Limbara (1359 m) about 20 km from the line |
| Bocche di Bonifacio |  282°  | the narrow to 41,3° N | about 11 km |
| Marseille |  296°  | Central Corsica at 42,2° N | mountains up to 2700 m: a conduit under 2 km there stops |
| Valencia, Balearics |  260–265°  | Central Sardinia | internal reliefs |

For Barcelona it is enough to point to 282° instead of 279° because the axis passes from the mouths: 3rd, inside the beam of a normal yagi.

Is the mouths a strait? For the low ducts, under a few hundred meters, yes: the islands are walled, and above the earth, by day, the heating breaks the inversion. The strait itself is wide enough: about 11 km, against a first zone of Fresnel less than one kilometer to half of a 1000 km route in 144 MHz. The problem is weather. The Mouths are a funnel for the wind: lean and mistral speed up and remove the low layer. Often the passage is open as geometry but disturbed as atmosphere. With a steady anticyclone and little wind can instead be the good passage.

Earth-sea disparity. They count. A conduit formed on the Tyrrhenian coast is interrupted: the signal comes out from the conduit (the section after the exit, § 10 quater) and must return to another conduit on the sea of the Balearics, paying again the coupling. The conduits at altitude, above 1500 m, pass over the Gallura without realizing it; for central Corsica does not apply.

In practice: if the route crosses a mountainous island, try some degree of correction towards the stretch of free sea, but do not count on the passage with strong wind in the narrow.

## 10 sexies. TN101 radio climate and time variability (from 1.3.5)

The TN101 § 10 [25] describes how the loss of a route beyond the horizon varies over the long period around the median, with different curves by climate: the Y(q) function says how many dB the loss drops in the q% of the best time. The ITM contains those curves for seven climates. The climate counts a lot: on the sea in the temperate marine climate, at 144 MHz, in 10% of the time you earn many more dB than on the land in continental climate, because the ducts are more frequent.

The program no longer fixes the climate: it chooses it for every medium point, so it works all over the world and not only in Europe. Download from Open-Meteo [26] three years of daily values of ERA5 reanalysis (temperature, humidity and soil pressure, rain) for the cell of 0.5° of the average point, once only; values remain in Data/CLIMA. Restoration of soil

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

day by day, then the annual average and excursion between monthly averages, average humidity and annual rain. The rules follow the descriptions of the climates of the TN101 § 10.2; the boundaries between one climate and the other are a criterion of the author:

- over 60° of latitude: continental tempered (the TN101 has no curves for the polar climate);
- less than 250 mm rain per year and average humidity below 50%: desert (Ns typical 280);
- within 20° from the equator, Ns of at least 350 and excursion up to 30: equatorial (Ns typical 360);
- within 32° and excursion of at least 60: subtropical continental, that is, monsoons (typical excursion 60–100);
- between 10° and 32° with Ns of at least 340: subtropical marine (Ns typical 370);
- both horizons on the sea, over 20°: temperate sea on the sea (it is the definition of the TN101);
- excursion up to 30 near the sea (sea on the route or average humidity of at least 75%): temperate sea on the earth;
- otherwise temperate continental (typical excursion 20–40).

N0 for ITM is the average reduced to sea level, N0 = Ns·e^(h/9460). Without a network, a reserve rule is used with the latitude alone and the sea fraction, and the line says it.

Tests with data ERA5 2023–2025: Capri Ns 339 with excursion 45 (continental tempered on the earth, sea temperate when both horizons are on the sea); London 327 and 16 (tempered star); Vienna 319 and 24 Abidjan 381 and 11 (equatorial); Miami 365 and 36 (subtropical husband); Delhi 337 and 82 (subtropical concontinental); Riad 278 and 37, 90 mm rain (desert). In Chile: Antofagasta 341 and 19 (subtropical seam: the coast of Atacama, with the almost fixed low Pacific reverse), Calama 232 on the ground, 2257 m, 14 mm of rain (desert), Valparaíso 331 and 11 (tempered seam), Punta Arenas 313 and 5 (tempered seam).

The line "Radio climate ( TN101)" shows the climate, the reason, Ns with half of the excursion and Y: how many dBs earn in 10% and 1% of the time and how many lose in 90%. It is long-term statistics and remains separated from forecast: the expected loss follows the time of today with the GFS profiles, and sum the two things would count twice the same abnormal propagation.

## 10 septies. Reliability of prediction and verification with radiosons (from 1.4)

Radioson check. The GFS sees the ducts less well than it seems: its vertical resolution near the ground is some ten meters, and the layer of a reverse is often thinner. To know how much to trust the model here and these days, the program compares it with the real radio waves of the nearest station, from the archive IGRA v2 of NOAA [27] (public domain):

- takes from the list of stations the nearest active one within 600 km (for Capri, Practice of Mare, ITM00016245);
- download the current year file (it updates every few days) and keeps the launches of 00 and 12 UTC last 15 days;
- for each launch derives the reactivity N level by level (with the moisture or depression of the dew point), the quotas of the levels that do not have them with the ipsometric equation starting from the altitude of the station, the gradient of the first km and the strongest conduit under the 3000 m (M that falls with the quota of at least 2 units);
- download from the service of historical forecasts of Open-Meteo [15] the GFS profiles of the same point at the same hours and analyze them with the same code of forecast;
- counts the observed ducts that the GFS has seen, the missing ones and false alarms, and the average and square discard of the gradient.

The verification runs in the background to the first calculation of a treat, at most every 12 hours; the files remain in Data/IGRA and the numbers in the calculation log. The radiosonde messages coming from the world weather network (TEMP) have only the standard and significant levels: the very thin ducts escape also to them, and the comparison says above all if the GFS is very wrong in one way or another.

Reliability. The "Affidability" line gives a high, medium or low judgement on the expected gain. It is not a calibrated probability, which would require years of comparison with real links (§ 14), but a sum of points on how independent clues (author's code):

| Address | Points |
|---|---|
| Agreement between the models: average deviation between the expected loss and P.452 with the ducts, the parabolic equation, and between the baseline and ITM | up to 3 dB +1; over 8 dB −1 |
| Advance forecast | within 24 hours +1; over 72 hours −1 |
| Continuity of the founding layer on the treatment | at least 70% +1; under 30% −1 |
| Persistence of the layer in the neighboring hours | at least 70% +1 |
| Radiosonde verification | GFS just at least 3 times out of 4 +1; less than one in two −1; wrong gradient of more than 15 N/km −1 (maximum −1 in all) |
| Live confirmation along the route (cluster, PSKReporter, APRS, FM-DX), only for the current time | 1–2 pairs of stations +1; 3 or more +2; openings with a expected gain under 2 dB −1 |

High from 3 points, average from 0 to 2, low below zero. A live confirmation counts as a pair of different stations, in the direction within 20° from that of the route and with the average point within 150 km from its line, in the last hour and a half. In the case of archives (§ 3 ter) there are no radiosons or live confirmations.

## 11. Comparison with ITU-R P.452

The Comparison line P.452 applies the ITU method for ducts and reflection on layers (P.452 § 4.5 [6]) with the ΔN median of the GFS instead of the climatological one and p = 20% as a calibration constant, as in the study CSIRO [10]. It includes the loss of empirical coupling Alf under 0.5 GHz (about 28 dB to 144 MHz, 3.5 It is only a comparison: the expected loss remains that of paragraph 9.

From 1.4: P.452-18 complete and verified. The comparison now uses all the basic method of the P.452-18 [29] (§ 4.1–4.6): free space with gas and multipath, diffraction with the spherical land and Bullington's profile on the correct smooth surface for obstacles, troposcatter, ducts and reflection on layers, and their combination. The ΔN and the N0 come from the GFS and from the place instead of the ITU maps. The code has been verified with the official test cases of the ITU study group 3 (collected in the project Py452 [29]): on the 194 cases up to 2 GHz without engulfing the ground the average deviation on the total loss is 0.06 dB, the maximum 0.54 dB; diffraction 0.10 dB on average, troposcatter 0.002 dB. The verification has corrected two errors of the previous versions: the term of coupling of the ducts used the frequency in MHz instead of in GHz (about 60 dB of too much, offset elsewhere), and the diffraction departed from quotas of the smooth surface already limited, with errors up to 15 dB on certain profiles.

The ITM (§ 10 quater) has also been compared with the test cases of the NTIA [30] code (point-point): the five sections of the official file give the same values per cent of dB.

## 11 bis. Parabolic equation (from 1.3.1)

The Parabolic Equation Line is a fourth calculation, only of comparison, made as professional programs for the ducts (PETOOL; the wave-propagation framework of M. Lytaev, MIT license): instead of estimating the gain from the layers, the wave advances along the route with the split-step method of Fourier within the modified M refractive profile of the GFS, taken from the point of forecast closer to each distance. The GFS levels are added to the estimated jumps of the potential ducts (calculum A, 50 m in half layer). The soil Copernicus GLO-30 enters steps (under the ground the field is null), the soil is conductor and the beam of the antenna is a Gaussian with the estimated opening from the gain. The calculation sees the conduits, the ones that lose, the diffraction and the coupling of the antennae; it does not see the troposcatter, which is added apart. Next is the 'profile match': the same with standard atmosphere less the one with the expected profile.

From 1.3.2:

- the propagator is at wide angle, with the exact phase of the free space:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- the bottom on the sea and on the coastal plain at zero altitude reflects with the coefficient of Fresnel in horizontal polarization, εc = εr − j·60·λ·σ (sea εr = 81 and σ = 5 S/m; country 13 and 0.006 S/m), at the clear angle of the route:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- the roughness of the sea reduces the consistent reflection according to Miller and Brown, with the effective height of the waves from the wind to 10 m (σh = 0,0051·U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- on the sea the profile M includes the evaporation duct (paragraph 9 ter) with the neutral logarithmic profile:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

It tests with the prototype (10 m antenna on the sea, gain on the standard atmosphere at 100–300 km): with δ = 10–30 m the evaporation duct gives 1–3 dB to 144 MHz, 8–37 dB to 432 MHz and 21–66 dB to 1296 MHz. At 144 MHz in horizontal polarization the sea reflects almost as a metal (|η| more than 0,99 to a few tenths of degree) and roughness counts little: the new bottom changes a few tenths of dB; it counts more from 432 MHz up.

Limits: above the earth the vertical profile remains that of the GFS levels, so the thin ducts remain invisible; the ground at steps is approximate; the beam remains within 6th.

## 12. antennas, signal and noise

- Yagi DL6WU: ≈ 9,4 + 7,8·log10(boom/λ) dBd (2,35 dB for double boom, DL6WU measures on VHF Communications 3/1982), plus 2.15 for dBi [12].
- EIRP = power − cable + TX gain.
- Signal received = EIRP − expected loss + RX gain − RX cable. S-meter IARU: S9 = −93 dBm, 6 dB per unit.
- External noise according to ITU-R P.372 [13]: galactic (Fa = 52 − 23 log f) more artificial according to the environment (city, residential, rural, quiet rural) or a handwritten antenna temperature.
- Tsys = Ta + Tpre + [290(Lc − 1) + 290(Fr − 1)·Lc] / Gpre to the terminals of the antenna (Friis formula). From 1.3.5 the receiving station always has a antenna preamp, fixed parameter: noise figure 0.8 dB (Tpre = 59 K) and gain 20 dB. Behind there are the cable (loss Lc) and the radio, with basic Fr noise number 6 dB. With 1 dB cable the cable and radio contribution drops from about 1160 K to 12 K: the noise decides the sky, the environment and the preamp. The gain of 20 dB is a typical value chosen by the program.
- S/N in SSB, CW and FT8 in the band of each way, compared to the threshold set.
- Probability for period (from 1.3.2): evanescence within the hour is a normal distribution of the S/N around the average hourly value. Bray (QST, November 1961, p. 39, on the curves of Norton 1959) gives an amplitude of 13.5 dB over about 100 miles, i.e. about 7 dB below and 7 above the average, which almost falls straight below 100 miles (3,5 dB to 50 miles); for a 'solid' connection it takes 7 dB from the budget. Taken ±7 dB as ±2σ: σ = 3,4 dB over 160 km, proportional to the distance below. The probability that a period exceeds the threshold of the way is

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  with Φ normal distribution function: margin 0 dB = 50%, +3,4 dB = 84%, +7 dB (the 'solid' margin of Bray) = 98%. It does not include the uncertainty of the model, which is larger.
- Digital Ways: S/N in 2500 Hz compared to the thresholds measured at 50% decoding, without prior information (AP). FT8 −21 dB and FT4 −17,5 dB on white noise; when the mechanism is troposcatter, the thresholds are used with evanescence "media latitude disturbed", FT8 −18,6 dB and FT4 −15,2 dB [21]. B and C have tones 2 and 4 times wider and, with the small Doppler enlargement of the 144 MHz troposphere, the same threshold. In aircraft scatter the Doppler can exceed the tones of Q65 -60A (1,7 Hz): there are better 30B or 15C. JT65A −25 dB [22]. The AP decoding (name of the already known or end of QSO) gives about 2 dB extra for FT8 and 1.5 to 2,6 dB for Q65; does not enter the threshold because it is not valid for all QSO. The «−24 dB» values that are often read for FT8 are the limit of WSJT-X relationships or AP decoding, not the threshold at 50%. Q65 Q65 Q65 [24]

## 13. Response and data times

Each calculation measures its own time: GFS profiles (network, analysis, mandatory breaks of 20 s between the batches for the Open-Meteo limit), Copernicus GLO-30 terrain (with the download of the panes, 15–30 MB each, only the first time), calculation. The Response Time line summarizes them; in the register the rows begin with TEMPI. When upgrading the grid, the register also reports the GFS race used, when it became available and how old the data are.

From 1.3.2 you can also choose ICON-2I, the model of the Agency ItaliaMeteo and Arpae on Italy at about 2.2 km, through Open-Meteo (model italia meteo arpae icon 2i, two races per day, 3 days). It covers only Italy and the nearby seas and has less low levels of the GFS (1000, 925, 850, 700, 500 hPa): for the ducts at altitude is not better than the GFS, but the fine grid describes well coasts, islands and sea at 2 m, that is the evaporation duct. The variables that a model does not have (strate limit, temperature of the surface...) remove themselves from the request. From 1.3.2 the automatic source uses only NOMADS; Open-Meteo serves if NOMADS does not respond and for historical cases. With the "Update by itself" box (lighted by fault) the forecast is unclicked: at the opening, at every new GFS race on NOMADS (about 5 hours after the time of the race) and when the visible area comes out for more than a quarter from the grid; at most an attempt every 15 minutes, never with a historical case.

Open-Meteo requests have limits per minute, per hour and per day for each internet address. The downloaded profiles are saved on the disk (Dati/cache-gfs) for each race and each model: with the same race, which changes every 6 hours, the points already downloaded do not ask again. With the automatic source you start from NOMADS and Open-Meteo only serves for missing points; with the Open-Meteo only, at the time or daily limit you stop immediately and says when you try again. Historical cases are not cached.

## 14. Validate the model

The forecast should be compared with real connections. The calculation log keeps each number; the program archive keeps ads and decodings. For 432 and 1296 MHz, where the spots are few, they need reports from the operators: who made the connection, to what time, with what signal. Compare for many hours the expected gain with the measured signal says if the thresholds are to be moved.

Test programs used for P.452 and ITM are in the source code tools folder; ITU test cases must be downloaded separately, because the program does not redistribute ITU data.

## Sources

1. NOAA/NCEP, Global Forecast System (GFS), global model at 0.25°, four races per day.
2. Open-Meteo, forecast API (open-meteo. com), gfs seamless model, variables at pressure levels and racing metadata.
3. Copernicus DEM GLO-30 (ESA; WorldDEM © DLR e.V. 2010–2014 e © Airbus Defence and Space GmbH 2014–2018, supplied as part of Copernicus by European Union and ESA), 1 second arc, GeoTIFF frames on the open register of Amazon Web Services. Reserve: NASA/USGS Copernicus GLO-30 in Terrain Tiles "skadi" of AWS.
4. ITU-R P.453, The radio refractive index: its formula and refractivity date, with digital channel maps (Study Group 3, © ITU, personal and non-commercial use).
5. B. R. Bean, E. J. Dutton, Radio Meteorology, NBS Monograph 92, 1966: Table 6.5 and § 4.4.
6. ITU-R P.452-16, Prediction procedures for the evaluation of interference between stations on the surface of the Earth at frequencies above about 0.1 GHz: § 4.2 (diffration), eq. 45 (troposcatter), § 4.5 and eq. 49 (conducted).
7. ITU-R P.834, Effects of tropospheric refraction on radiowave propagation.
8. ITU-R P.525, Calculation of free-space attenuation.
9. ITU-R P.526, Propagation by diffraction: eq. 31 (cutcheon) and § 3 (spherical land).
10. B. Indermuehle, H. Suzuki, Tropospheric Ducting Prediction based on GFS Model Data at Inyarrimanha Ilgari Bundara, the CSIRO Murchison Radio-astronomy Observatory, Publications of the Astronomical Society of Australia, 2026 (arXiv 2608.12861).
11. D. E. Kerr, Propagation of Short Radio Waves, MIT Radiation Laboratory Series vol. 13, 1951: eq. 17 and 18.
12. G. Hoch DL6WU, «Extremely Long Yagi Antennas», VHF Communications 3/1982, pp. 130 et seq., fig. 1 (measured 432 and 1296 MHz according to the length of the boom).
13. ITU-R P.372, Radio noise: galactic and artificial noise for the environment.
14. NOAA/NCEP, NOMADS, GRIB filter of the GFS 0.25° time (nomads.ncep.noa.gov); WMO GRIB2 format, complex packing with spatial differences.
15. Open-Meteo, Historical Forecast API (model forecast archive from around 2021).
16. LukiBox, TropoLink, design of troposcatter routes with P.617, NBS TN101 and ITM flanked (GitHub, Apache 2.0 license).
17. ITU-R P.617-5, Propagation prediction techniques and data required for the design of trans-horizon radio-relay systems, 2019.
18. RSGB, VHF/UHF Handbook; DL2FZN implementation (andi-f/troposcatter on GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Tropospheric scatter propagation and atmospheric circulations", Journal of Research of the NBS 64D, 1960, doi 10.6028/jres.064d.014: signal beyond the horizon (1365 and 9380 MHz, on the sea) and vertical motion of the air.
20. ARRL Handbook 2022 (99a ed.), § 19.4.3–19.4.4: Troposferical weather and propagation.
21. S. Franke, B. Somerville, J. Taylor, The FT4 and FT8 Communication Protocols, QEX July/August 2020.
22. W3SZ, digital slow mode thresholds ( JT65, JT9, QRA64) and mode choice according to propagation, 2019.
23. QST, "The World Above 50 MHz", November 2022: opening of 14–15 August 2022 between Manitoba and Kansas/Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Quick-Start Guide to Q65, 3 April 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss Predictions for Tropospheric Communication Circuits, NBS Technical Note 101, 1967 magazine edition: § 9 (troposcatter, F(θd), H0), § 10 and Annex III (radio climates and variability over time).
26. Open-Meteo, Historical Weather API (ECMWF ERA5 review since 1940; Copernicus Climate Change Service, CC BY 4.0 license).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), version 2, NOAA National Centers for Environmental Information, doi 10.7289/ V5X63K0Q (public domain): data format igra2-data-format.txt and station list.
28. FM-DX Webserver (NoobishSVK and collaborators, license GPL-3.0) and public list of server servers.fmdx. Org.
29. ITU-R P.452-18, Prediction procedures for the evaluation of interference between stations on the surface of the Earth at frequencies above about 0.1 GHz, 2023; test cases of the study group 3 (validation examples), as collected in I. Stevanovic, Py452 (GitHub).
30. NTIA/ITS, Irregular Terrain Model (ITM) 1.2.2, reference code and point-point test cases (GitHub NTIA/itm).
31. ITU-R M.1371, Technical characteristics for an automatic identification system using time division multiple access in the VHF maritime mobile frequency band.
32. Kystverket (Norwegian Coastal Administration), AIS data open in real time, IEC flow 62320-1 on 153.44.253.27:5631, NLOD license.
