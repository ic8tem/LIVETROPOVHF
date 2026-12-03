# Manual forecast

> Terjemahan otomatis oleh Italia: dalam kasus keraguan panduan Italia valid.

Tab Forecast menghitung penyebaran troposfer dengan sendirinya: peta indeks pada area yang terlihat dan sinyal yang tersedia antara stasiun dan koresponden. Manual ini menjelaskan setiap data, bagaimana dihitung dan darimana asalnya. Angka-angka dalam kurung persegi mengacu ke sumber di bagian bawah; dalam program setiap data hasil memiliki komik (simbollo i) dengan sumber yang sama dan referensi ke paragraf.

## 1. Apa yang dia lakukan dan apa yang dia lakukan

Prediksi model GFS [1, 2] vertikal suhu dan profil kelembaban menghasilkan reaktivitas lapisan udara dengan lapisan dan memperkirakan berapa banyak sinyal yang diperoleh dibandingkan dengan atmosfer normal. Di jalan menambahkan tanah nyata (Copernicus GLO-30 [3]), diffraction, troposcatter, saluran dan penerima kebisingan.

Ini bukan ukuran: ini adalah perkiraan yang dibuat pada model cuaca dengan tingkat jauh ratusan meter. Ini berfungsi untuk membandingkan situasi (hari ini lebih baik dari kemarin, 70 cm lebih baik dari 2 m, ini memperlakukan lebih baik dari itu), tidak menjamin koneksi. Paragraf 14 menjelaskan bagaimana mengumpulkan bukti untuk memvalidasinya.


> "Larangan tidak dapat digeneralisasi, tetapi dipelajari dalam kaitannya dengan morfologi lokal".
> - Volker Grassmann, DF5AI, dilaporkan oleh Flavio Egano, IK3XTV (Propagasi pada 2 meter)

Ini adalah prinsip yang membimbing perhitungan titik titik titik titik: setiap rute dihitung di tanah, dengan horizon, laut dan anunya; peta memberikan gambaran umum, memperlakukan jawabannya.

## 2. Perintah bahasa

- Band: 144, 222, 432, 1296 atau 2320 MHz (222 dan 2320 dari 1.5,0). Peta dan perhitungan menggunakan band yang dipilih. The 222 MHz adalah sebuah band dari daerah 2 (Americs). Pada 2320 MHz keuntungan antena adalah bahwa dari yagi selama boom yang diindikasikan (formula DL6WU): untuk perumpamaan Anda meletakkan boom yang memberikan keuntungan yang sama.
- Sekarang: kursor bergerak perkiraan dari sekarang sampai 72 jam ke depan, dalam waktu 3 jam.
- Mutakhirkan ramalan (zona tampak): unduh profil GFS pada kisi paling banyak 240 poin yang meliputi peta yang terlihat. Pitch kisi (0,5 ° atau lebih) tergantung pada pembesaran.
- Stop: mengganggu download atau perhitungan.
- Detail untuk ditampilkan (panel kanan dari peta): tiga tingkat, eskripsi, normal dan Lengkap, nyalakan sekelompok kotak; tiap kotak kemudian dapat berubah dengan tangan. Kotak-kotak dalam tiga kelompok:
  - Pada peta: Isoinee del Gain, juga 3-7 dB (traktor), isobare, inversi termal, cuaca tanda-tanda S Genevieve, peningkatan hubungan, zona tampilan langsung (paragraf 4, 5, 7 dan 9 bis). Warna selalu tinggal.
  - Dalam perhitungan dari sinyal: semua baris dari perhitungan, profil bumi rata, catatan perhitungan dan catatan berkas rinci.
  - Koreksi dan data langsung: Pembenaran cuaca (Prova), kontras udara, cuaca dalam-kedalaman (ICON / AROME, METAR), kemungkinan saluran dalam memperoleh (prova), media dengan bintik-bintik (riddoi), APRS 2 m melompat dan Lora, di luar gunung tanpa kerugian (parograf 4 bis, 9 quaters, 9 quaveises, 9 sexies dan 10).
  - Esensial hanya mengandung isolasi, cuaca, dan media koreksi dengan bintik-bintik; normal menambahkan isobar, inversi, tanda-tanda cuaca, pandangan langsung, bumi datar, laut, dan APRS; sepenuhnya menyalakannya. Tingkat hanya mengubah apa yang Anda lihat dan apa yang masuk: perhitungan tetap sama.
- Sumber kasus data dan sejarah: dari mana profil datang dan hari mana Anda melihat (paragraf 3 bis dan 3 meter).
- Stasiun saya dan lokasi yang berhubungan: locator, antena, daya, kabel, kebisingan (paragraf 7 dan 12).
- Hitung sinyal dan Sampul dalam optik: dua perhitungan di tanah (paragraf 8-13).
- Catatan perhitungan: setiap langkah dengan angka yang dipakai, juga dalam berkas Data / forecast- calcoli.log.

## 3. Dari data GFS ke profil

Untuk setiap titik grid dan setiap jam kita membaca tekanan pada tanah, suhu dan kelembaban pada 2 m, angin pada 10 m, tinggi lapisan batas, CAPE dan suhu dan kelembaban relatif terhadap 1000, 975, 925, 950, 850, 800, 600, dan 500 hPa.

Tingkat dihitung dengan rumus ipsometric dan suhu virtual; tingkat di bawah tanah langka. Untuk setiap tingkat:

- N = 77,6 / T [4]
- M = N + 157, dengan h di km: reaktivitas yang diubah. Di mana M naik ada saluran.

## 3 bis. Sumber data

Menu Sumber Data memilih dari mana profil berasal:

- Otomatis (disarankan): GFS pertama dari NOMADS [14], layanan NOAA yang mendistribusikan model: untuk setiap saat program meminta dua cutoots dari daerah dalam format GRIB2 dan membacanya dari dirinya sendiri; NOMADS tidak memiliki batas harian, hanya satu per menit bahwa program menghormati. Dengan grid lebar (dari 0.5 ° ke atas) menggunakan file ke 0.5 ° atau 1 setiap 3 jam, jauh lebih ringan. Poin yang tak diberikan NOMADS, atau semua jika NOMADS tak merespon, tanyakan Open- Meteo [2]. Kedua sumber memberikan model yang sama dan run yang sama, sehingga Anda dapat mencampur dalam grid yang sama.
- GFS dari Open- Meteo: hanya Open- Meteo, seperti dalam 1.2 (pada batas per menit yang diharapkan).
- GFS dari NOAA NOMADS: hanya NOMADS. Lebih lambat untuk mengunduh (dua berkas per jam, setengah detik antara satu permintaan dan yang lain tidak melebihi batas NOAA), tetapi tidak mengkonsumsi batas Open- Meteo.
- ICON- EU (DWD) dan ECMWF IFS 0.25 °, dari Open- Meteo: model selain GFS, yang diterapkan di seluruh grid dan untuk rute. Mereka tidak bercampur dengan GFS: membandingkan dua model pada saat yang sama adalah cara sederhana untuk melihat bagaimana ramalan cuaca tidak pasti. ICON- EU hanya meliputi Eropa; ECMWF tidak memiliki semua tingkat tekanan GFS (lompatan tingkat hilang) dan mungkin tidak memiliki lapisan limit.

Sumber yang digunakan ditulis dalam baris status dan dalam baris pertama hasil (Sumber Data), dengan berapa banyak poin yang datang dari setiap layanan dan berapa banyak dari cache. Cache disk dipisahkan oleh model.

## 3 meter. Kasus historis

Review menu Kasus Historical dan pembukaan dokumen dengan arsip GFS Open- Meteo [15]: peta bergerak ke area kasus, band menetapkan sendiri dan kursor waktu meninggalkan dari hari pertama dari kasus ini. Dengan menekan pembaruan perkiraan Anda mengunduh profil hari-hari itu; perhitungan sinyal bekerja sebagaimana untuk perkiraan saat ini. Ini berfungsi untuk membandingkan model dengan apa yang sebenarnya terjadi.

Kasus pertama adalah sekitar 14- 15 Agustus 2022 yang diceritakan di QST (November 2022), "Dunia di atas 50 MHz" [23]: pembukaan di bawah tekanan tinggi antara Manitoba dan Kansas / Missouri, dari 144 sampai 1296 MHz hampir semua di FT8, dengan rekor Kanada pada 10 GHz dari 128.56 km di Q65 dan sinyal sampai 1941 km. Yang kedua adalah pembukaan antara 29 Desember 2021 dan 2 Januari 2022 di Tyrrhenian dan Mediterania Barat di 144 MHz, dari laporan IC8TEM: pembukaan pertama pada 29 (sampai 737 km), lebih lebar pada 31 ( IT9GSF - EB5EA 1217 km), pembukaan besar pada 1 Januari antara Italia, Sisilia dan Spanyol. Untuk kasus yang lebih tua (misalnya September 2000) arsip Open- Meteo tidak memiliki data. Dalam arsip kurang tinggi dari lapisan batas: ada koreksi yang tidak berlaku.

## 4. Indeks dan warna

Untuk setiap lapisan antara dua tingkat Program membandingkan N drop dengan ambang tabel 6.5 dari Bean dan Dutton [5]: misalnya antara 1000 dan 850 hPa penurunan sampai 60 N / km adalah normal, lebih dari 100 N / km adalah refraksi. Sebuah lapisan super- refractive bernilai 10 sampai 15 dB keuntungan; sebuah saluran yang menjebak band dari 20 sampai 25 dB, menurut defisit M. Kuat angin di tanah, lapisan batas tinggi dan CAPE tinggi mengurangi keuntungan, karena mereka menghapus atau memecahkan lapisan [5, 4.4].

Warna adalah perkiraan keuntungan di dB, dengan skala tetap sama dalam semua tema:

| Gain | Warna | Artinya |
| Di bawah 7 dB | Tidak ada. | atmosfer hampir normal |
| 7- 10 dB | biru | gradien atas normal |
| 10-13 dB | hijau | layer super- refractive |
| 13- 16 dB | kuning | lapis kuat, tetapi tanpa saluran untuk band |
| 16- 18,5 dB | oranye | lapisan yang sangat kuat atau terlalu tipis |
| 18,5-21 dB | merah | Conduit Trapping Band |
| dari 21 dB | Ungu | Kuat dan dalam saluran |

Dengan kotak layar juga 3-7 zona dB antara 3 dan 7 dB, di mana sesuatu sedang dibentuk tetapi tetap di bawah skala, Anda dapat melihat dengan menahan diri abu-abu ringan; warna tidak berubah. Sebuah elemit panel bertitik daerah yang ditutupi oleh perkiraan sendiri dan menunjukkan hasil maksimum terlihat: jika di bawah 7 dB peta tetap tanpa warna karena atmosfer hampir normal, bukan karena data hilang. Selama mengunduh klik baru pada perkiraan pemutakhiran tidak mengganggu; untuk menghentikannya ada Stop.

Warnanya buram sampai 82%, jadi latar belakang tema hanya mengubahnya. Locator grid dan nama persegi dirancang di atas warna. Mana prediksi Anda tidak ada tapi Hepburn atau F5LEN memberikan 5 atau lebih kartu catur muncul dengan warna sumber itu.

Peta menilai setiap titik saja. Perhitungan sinyal sebaliknya mengontrol bahwa lapisan terus menerus sepanjang rute (paragraf 9): rute yang melintasi sangat kuning dapat memberikan kurang dari peta membuat Anda berpikir.

## 4 bis. Perkiraan rata-rata untuk iklan: koridor (dari 1.3.3)

Penulis 's Kriteria: sebuah link saja tidak boleh menggambar saluran. Sebuah penerimaan yang terisolasi dan singkat dapat menjadi penyebaran dari pesawat yang transisi (paket APRS sangat pendek), pembukaan beberapa menit atau kesalahan, dan akan memberikan "drop-conduct" mereka menipu. Program ini mengakui koridor ketika, dalam band yang sama:

- setidaknya 3 pasang stasiun independen (tidak berbagi stasiun) bekerja pada rute setidaknya 300 km;
- rute paralel: azmut dalam = 15 °, rata-rata titik dalam 150 km dari sumbu umum;
- semua dalam 30 menit terakhir, dengan balok mengulangi pada jarak setidaknya 10 menit (ketekunan);
- untuk ARS, lompatan menghitung hanya jika melompat sama diulang;
- dari 1.3.4, rute yang lebih dari 1500 km hanya jika balok berasal dari setidaknya dua sumber (misalnya PSKReporter dan cluster): dari satu sumber, ke jarak tersebut dalam 2 m, sering EME, menyebarkan meteor atau locator yang salah daripada tropo.
- dari 1.3.4, mereka tidak menghitung stasiun "untuk sinar": yang pada jam terakhir memiliki setidaknya 5 koresponden lebih dari 1000 km tersebar atas penggemar setidaknya 150 °. Dalam 2 m trope adalah arah; penerima yang "bebas" bersama-sama Israel, Portugal, Inggris dan Italia dari 2000- 3700 km, sering dengan sinyal positif, telah hampir pasti frekuensi dikonfigurasi buruk. Pada 1722 / 11 / 2026 I5MZY arsip 72% akomodasi dalam 2 m / 1000 km berasal dari stasiun jadi, pada 22 / 11 di 10: 53 UTC adalah X1, OZ1ITS, F4LUK, OM8ABC dan SP2JLR, dan dengan filter koridor terpanjang turun dari 2175 km (regole 1.3.3) ke 615 km. OH6HLH

Sumber: bintik cluster (bukan yang ditandai AS / ACS), PSKReporter melalui MQTT, QSOs mereka dan WSJT-X / JTDX / MSHV decoding, dan APRS melompat dalam 2 m dan Lora 433 / 868 MHz.

APRS: 2 m dan LoRa. APRS-IS baca program hanya (rotas. aprs2.net, filter di Eropa) dan mengekstrak lompatan radio antara stasiun lokasi yang dikenal (sorgente hallo digipeater Gate), seperti peta VHF DXView dan APRS PropView (RF- YVY, Apache 2.0). Tiga band bernilai: 2 m, LoRa 433 MHz (band koridor 432) dan LoRa 868 MHz (koridor berarti 1296: saluran yang membawa frekuensi tertinggi juga 868 MHz). Band ini berasal dari LoRa tocall (aprs-deviceid list) dan dari frekuensi atau kata-kata dalam komentar; melompat hanya valid antara dua stasiun dari band yang sama.

Titik halus adalah repeater aktif: sinyal yang diterima pada 500 km dapat tiba dengan dua atau tiga digipeater relay. Sebuah lompatan dihitung oleh karena itu hanya jika antara dua transmitter nyata dan berturut-turut:

- jalan harus ditelusuri: setiap penyimpangan yang telah menularkan kembali telah menempatkan namanya, dan lompatan diukur antara satu dan berikutnya; alias yang digunakan tanpa nominasi (WIDE1 *, WIDE2 *, alias regional) istirahat rantai dan yang peregangan tidak masuk hitungan;
- retransmisi tersembunyi: program mengingat jalan yang setiap sumber biasanya tanyakan (misalnya WIDE2-2). Jika paket datang dengan lompatan kurang (WIDE2-1) dan tidak ada nominasi menjelaskan itu, digipeater dikirim kembali tanpa pelacakan dan paket dibuang; sumber belum pernah melihat sebelum tidak dihitung;
- digipeater di tengah jalan: jika antara dua stasiun, lebih atau kurang di jalan, ada sebuah digipeater dari band aktif yang sama dalam tiga jam terakhir, lompatan dibuang, karena bisa telah ditularkan kembali (itu khususnya untuk digipeater Lora yang rewarn tanpa mengubah jalur);
- paket-paket radio (qAC, qAX, TCPIP), mereka yang dioperasikan melalui internet dari IGate (pihak ketiga), HF dan frekuensi berbeda, stasiun di ketinggian lebih dari 1500 m (paloni, pesawat terbang) dan melompat lebih dari 1500 km.

Efek pada peta (dari 1.3.4). Ini hanya menarik daerah di mana minimum dijamin: sebuah band dari tahun 60 km sekitar bagian tengah dari setiap rute (dari 15% sampai 85% panjang), tidak di stasiun di ujung, di mana saluran mungkin tidak ada. Band-band dari semua koridor digambar bersama-sama, dalam warna netral (teks) dan semi- transparan: tumpang tindih tidak ditambahkan, dan warna tidak bingung dengan ungu skala (21 dB dan seterusnya). Label (ciri, jarak rata-rata, keuntungan minimum) dipindai satu sama lain; lewat dengan mouse pada label rute koridor muncul.

Di daerah, dan hanya dekat waktu saat ini (± 90 menit), perkiraan tidak jatuh di bawah minimum. Alasannya adalah: jika stasiun benar-benar lulus, penyebaran ada, apa pun model cuaca mengatakan.

Karena rute pendek bernilai sedikit (dari 1.3,4). Dalam 2 m, antara 300 dan 600 km, dua stasiun yang baik (beberapa watt, antena, FT8 atau CW) terhubung hampir setiap hari bahkan dengan atmosfer normal, untuk troposcatter: sinyal difusi oleh ketidakaturan kecil udara dalam volume umum dua bundel. Tiga atau empat tempat di 500 km mengatakan bahwa band bekerja seperti biasa, tidak ada pembukaan: GEKO Magazine n. 69 ( IU3QEZ) memperkirakan troposcatter dengan 2 x 10 elemen yang mengalir sekitar 440 km di SSB QRP, 510 km di SSB dengan 50 W, 600 km di CW QRP dan 640 km di SSB dengan 500 W (sumber, 11 lap). Hanya lebih dari 6700 km troposcatter tidak lagi dan serangkaian koneksi paralel benar-benar menunjukkan saluran atau lapisan. Sampai 1.3.3 koridor dari 450- 600 km meningkatkan perkiraan sampai 9- 12 dB, dan peta menunjukkan peningkatan yang tidak ada.

Nilai awal kemudian berjalan dengan jarak rata-rata dari rute:

- hingga 400 km: 3 dB;
- dari 400 sampai 700 km: garam dengan cara linear dari 3 sampai 10 dB (500 km 5,3 dB; 600 km 7.7 dB);
- dari 700 sampai 900 km: dari 10 sampai 16 dB; lebih dari 900 km tetap di 16 dB.

Di bawah 7 dB, yaitu, di bawah awal skala, minimum tetap bahwa: koridor digambar dengan label, terlihat bahwa band bekerja, tetapi warna peta tidak berubah (dengan menunjukkan juga 3- 7 dB kotak detasemen abu-abu muncul). Di atas 7 dB nilai ditimbang, setengah dan setengah, dengan jumlah rute independen (3 rute 0.25; 6 atau lebih Aver1) dan dengan median S / N dari hubungan (120 dB Atten5; 0 dB atau lebih Pulse; tidak diketahui, seperti di tempat-tempat cluster, Schu0.75), dimulai dari 7 dB.

Jarak minimum tetap 300 km: menaikkan ke 500 km akan juga dihapus nyata bukaan jarak pendek (misalnya saluran pada Tyrrhenian di 400 km, yang diakui oleh cuaca ramalan dan sinyal yang sangat kuat lebih dari jarak saja). Dalam arsip I5MZY, pada 22 / 11 / 2026 pada 10: 53 UTC, dengan aturan ini dan filter sinar yang terpanjang koridor adalah 615 km (7.7 dB) dan 540 km (6.3 dB); dengan aturan 1.3.3 itu mencapai 2175 km dan 16 dB.

Sampai 1,3.3 minimal berlaku pada semua persegi panjang koridor dan hanya tergantung pada jarak (dari 10 dB sampai 300 km sampai 16 dB sampai 900 km): dengan banyak koridor panjang bersama-sama (misalnya 22 / 11 / 2026, 12 koridor sampai 2620 km) mengangkat hampir semua Eropa ke 16 dB.

Kurva tidak lagi menggambar "gocce": pulau-pulau kecil dengan 220 km di semua arah tetap berwarna tapi tanpa kurva tertutup, kecuali koridor menegaskan mereka. Ini switch off dengan "Prevision mediated by the spot".

## 4 meter. Sensor langsung: FM-DX webserver dan penerima AIS (dari 1.4)

Dua sumber lebih dari pengamatan nyata, yang memasuki koridor dari band 2 m dan penghakiman dari ketergantungan (fix 10 septies). Mereka menyalakan dan mematikan dalam tab Detail tab tab.

Webserver FM-DX. Banyak penggemar penerimaan remote dalam FM (88-108 MHz) menyimpan penerima tersambung ke internet dengan program FM- DX Webserver gratis (GPL-3.0); daftar publik adalah servers. fmdx.org [28]. Setiap server mengatakan, pada halaman / api, frekuensi yang tersetel, sinyal dalam dBF dan, jika diterjemahkan RDS, pemancar diakui oleh database nya. Program:

- download daftar setiap 30 menit dan menjaga 60 terdekat server online dalam jarak 1500 km dari QTH;
- menginterogasi mereka satu per satu, menyebar lebih dari 3 menit, dengan waktu maksimum dari 8 detik (tidak ada server menerima lebih dari satu permintaan setiap 3 menit);
- membuat penerimaan ketika pemancar adalah 150 km atau lebih dan sinyal minimal 10 dBf; posisi pemancar berasal dari server, azimoth dan jarak.

Band FM lebih rendah dari 2 m, dan saluran yang membawanya tidak selalu membawa 144 MHz, tetapi sebuah FM penerimaan di 300- 600 km di luar cakrawala hampir selalu tropo (atau, di musim panas, E sporadic, bahwa pada 100 MHz datang lebih dari 900 km: karena ini di luar 1500 km aturan koridor meminta dua sumber yang berbeda, SHE 4 bis). Pada peta resepsinya adalah garis ungu "FM n km"; dalam baris status hitungan, dengan daftar dalam buku komik.

AIS dari penerimanya. Kapal mengirimkan posisi mereka pada 161.975 dan 162,025 MHz (ITU- R M.1371 [31]), frekuensi hampir sama dengan 2 m. Sebuah penerima AIS (AIS - catcher, rtly - ais, penerima yang berdedikasi) yang meneruskan frase NMEA! AIVDM di UDP di pelabuhan 10110 mengubah setiap kapal ke sensor saluran: program mendekode pesan posisi (tipe 1, 2, 3, 4, 18, 19 dan 21, bahkan pada beberapa fragmen) dan membandingkan jarak dengan cakrawala radio normal

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

dengan tinggi antena dari kapal diperkirakan dari tipe (20 m untuk kapal kargo, 30 m untuk penumpang, 6 m untuk memancing dan kesenangan, 10 m untuk yang lain) dan dari antena penerima ditetapkan (dasar 10 m). Sebuah kapal lebih dari 1,5 kali cakrawala dan lebih dari 50 km adalah penerimaan oleh saluran: muncul di peta sebagai garis biru dari QTH dengan raungan "AIS n km". Ini adalah ide yang sama seperti penelitian CSIRO [10], yang menggunakan 162 MHz AIS penerimaan untuk memverifikasi prediksi dari pipa GFS. Hal ini mematikan dasar: melayani penerima yang tepat.

AIS dari stasiun pantai Norwegia. Mereka yang tidak memiliki penerima dapat menggunakan aliran terbuka dari Administrasi Coastal Norwegia (Kystverket [32], NLOD lisensi, tanpa registrasi): frasa mentah lebih dari 50 stasiun dasar di sepanjang pantai, hanya penerimaan dari tanah (satelit di bagian tertutup dari jaringan). Program ini membuang pesan-pesan yang dikirim ulang oleh repeaters (indikator ulang berbeda dari nol) dan mempelajari lokasi stasiun dasar dari tipe 4 pesan mereka. Jika frasa membawa identitas stasiun penerima, jarak diukur dari itu; jika tidak dari stasiun dasar terdekat ke kapal, yang merupakan batas yang lebih rendah yang aman: yang menerima kapal setidaknya jarak itu. Dengan antena basis diperkirakan pada 300 m (banyak pada ketinggian), kapal lebih dari 150 km dan lebih dari 1,5 kali cakrawala adalah penerimaan dengan saluran; kapal bawah tanah pasangan memasuki koridor seperti sumber lain. Tutup Laut Utara dan Laut Norwegia, karena Mediterania tidak ada sumber terbuka dengan penerima diketahui. Dimatikan karena aliran terus menerus sekitar 3 kB / s.

## 5. Baris opsional dan perbandingan dengan tekanan dan inversi

Kurva Gain: garis di 7, 10, 13, 16, 18,5 dan 21 dB, tepi skala, ditarik di lapangan halus dengan metode marching square, dengan label di dB.

Isobare: tekanan di permukaan laut setiap 4 hPa dari GFS yang sama, sampai jam ramalan, dengan pusat H dan L

Inversi Thermal: kurva ditutupi dengan berapa banyak udara pada 925 atau 850 hPa lebih hangat daripada itu pada 2 m, di + 1, + 3, + 5 dan + 8 ° C

Di bawah kontrol garis memberikan perjanjian laba dengan tekanan dan dengan terbalik pada daerah yang terlihat: korelasi koefisien Pearson, dari September 1 ke + 1. Saluran-saluran sering lahir dalam antisiklon (udara yang menjatuhkan pemanas dan bentuk sebaliknya), karena itu perjanjian positif dengan tekanan normal, tetapi dalam antisiklon yang sama banyak perubahan keuntungan antara laut, pantai dan pegunungan. Kebalikan saja tidak cukup: tekuk gelombang hanya jika di atas udara juga pengering [5]. Garis berfungsi untuk melihat, sekarang, yang kedua terbaik menjelaskan daerah berwarna. Perbandingan yang sama ditulis dalam register.

## 6. Potensi jaringan pipa: perhitungan ganda

Tingkat GFS berkisar dari 200 sampai 1000 m: inversi tipis menyebar dan model tidak melihat saluran. Jika antara dua tingkat N melebihi normal (40 N / km), udara stabil (gradien termal di bawah 3 K / km) dan di atas kering (rasio kelembaban tertentu di bawah 0.8), program mempertimbangkan kemungkinan saluran dan menghitungnya dalam dua cara:

- Perhitungan A: semua kelebihan terkonsentrasi menurun dalam 50 m.
- Kalkulasi B: pengurangan yang sama didistribusikan pada ketebalan tipisan dari daerah tersebut, diambil dari peta iklim ITU- R P.453 [4] (ground atau tinggi).

Untuk defisit dan untuk maksimum terjebak panjang gelombang nilai terendah diadakan: itu adalah estimasi bijaksana.

ITU-R P.453 data adalah © ITU dan dapat digunakan untuk tujuan pribadi dan non- komersial dengan mengutip sumber, tetapi tidak dapat didistribusikan kembali: karena alasan ini mereka tidak dalam paket program. Untuk mengaktifkan perhitungan B, hanya download peta P.453 dari ITU dalam tab: program, setelah menunjukkan kondisi penggunaan, download arsip jaringan pipa dari situs ITU (tinggi dan permukaan duct.zip) untuk penggunaan pribadi pengguna, ekstrak file dalam Data / P453 dan menghidupkan perhitungan tanpa reboot. Alternatif, mereka mengunduh dari laman produk digital ITUR Study Group 3 (itu.int, ITUR Studi Grup 3, Produk Digital, P.453, Data Surface, dan data draft) dan taruh tujuh file S OCCUR. TXT, S THICK. TXT, S STREN. TXT, E OCCUR. TXT, markas E. TXT, E THICK. TXT dan E STREN. TXT dalam folder Data / P453 di samping program, kemudian restart. Tanpa berkas program hanya menggunakan perhitungan A dan menulisnya di tab dan di registry. Perbandingan antara defisit A dan intensitas khas P.453 adalah anomali: berapa kali jalur pipa hari ini lebih kuat dari biasanya.

## 7. Stasiun dan Pemuat

Pemilik dapat memiliki 4, 6, 8 atau 10 karakter. Dengan 8 atau 10 karakter posisi akurat dan saham tanah berasal dari Copernicus GLO-30: tinggi antena cukup dari tanah. Dengan 4 atau 6 karakter persegi terlalu besar: lebih baik untuk menulis kuota dari antena di laut; jika program tetap 0 estimasi dengan tanah SRTM di pusat persegi ditambah tinggi dari tanah dan sinyal itu dalam hasil. Untuk yang sesuai ketinggian baku adalah 3 m dari tanah, dengan ketinggian di laut 0 tanah SRTM digunakan ditambah tinggi.

## 8. Tanah, difraksi dan troposcatter

Profil dari rute ini adalah sampel pada Copernicus GLO-30 setiap 30 m (lebih dari 120 km lebar). Radius Bumi sama dengan k = 157 / (157 + NIN), dengan penurunan dari N dalam km pertama dari profil GFS sepanjang rute [6, 7].

Agama dekat dengan stasiun (dari 1.3.2, kriteria penulis). P.452 membayar sudut cakrawala linear, 0.573 dB per mrad: bantuan dari beberapa puluhan meter beberapa ratus meter dari biaya antena puluhan dB, jauh lebih dari yang diamati. Untuk alasan ini, dalam radius 20 km dari setiap stasiun dapat menambahkan hingga 6 dB: sudut cakrawala karena mereka terbatas dengan yang paling jauh antrean ditambah 10,5 mrad. Hal ini berlaku untuk stasiun Anda dan untuk koresponden. Garis "Near reliefs" mengatakan berapa banyak DB telah lepas landas.

Sumber tanah (dari 1.3.2). Kuota ini datang dari Copernicus DEM GLO- 30 [3]: 1 busur kedua, laut adalah 0 dan pantai jelas. Sampai 1.3.1, program ini menggunakan Terrain Tiles "skadi" dari AWS. Dekat pantai, kotak-kotak itu mencampur SSRTM dengan sedikit resolusi data dasar laut dan menyebar bagian pulau di laut: sekitar Capri mereka membuat cincin hantu 80- 100 m antara 0.5 dan 1 km dari pantai. Pada 21 November 2026 IC8TEM melaporkan cakrawala yang tidak ada ke utara-barat; titik - oleh perbandingan dengan Copernicus dikonfirmasi (94 m di laut ke utara - barat Marina Grande melawan 0). Bahwa cakrawala palsu, dari + 2.6 °, biaya sekitar 26 dB troposcatter ke stasiun pesisir. Panes skadi tetap sebagai cadangan ketika Copernicus tidak menanggapi. Frame Copernicus beratnya 15-30 MB dan debit sekali saja; mereka dari hanya laut tidak ada dan adalah 0.

- Ruang kosong: Lfs = 92.44 + 20 log f (GHz) + 20 log d (km) [8].
- Diffraction: Metode Bullington pada profil nyata plus ITU-R P.452-16 = 4.2 [6] delta- Bullington tanah koreksi, dengan ITUR P.526 [9] kehilangan bola.
- Zona Fresnel pertama: radius 1f; jika tanah meninggalkan setidaknya 0,6 radius. Untuk setiap hambatan Anda akan melihat parameter v dan kehilangan J (Averal) dari tepi pisau [9].
- Dalam desain profil radius langsung hijau dalam pandangan optik dan merah jika melewati bawah tanah atau di bawah kelengkungan bumi; titik-titik merah adalah hambatan yang menyerang pertama daerah Fresnel (garis travio). Di laut "titik merah" di ketinggian 0 m bukan gunung: itu adalah laut naik untuk kelengkungan. Melewati dengan mouse pada radius atau pada titik muncul komik dengan penjelasan dan nilai.
- Ketika bantuan di dekat antena menutup arah (misalnya cakrawala puluhan derajat), diffraction dan troposcatter memberikan kerugian ratusan dB: di atas 300 dB aplikasi menulis "> 300 dB" dan "arah ditutup oleh hambatan tetangga", sinyal "< 230 dB" dan Ras S / N "MESIN 60 dB". Dalam hal ini dianjurkan untuk melihat "tanaman direkomendasikan" dan "Via monte".
- Troposcatter: ITUR P.452- 16 eq. 45 sampai 50% dari waktu [6], dengan jarak sudut dari horizon dan N0 dari profil.
- Tanpa tropo: jumlah kekuatan difraksi dan troposcatter, tidak pernah di bawah ruang kosong.

## 8 bis. Troposcatter: empat model dan ketidakpastian

Di samping P.452 program menghitung troposcater dengan tiga model lain, seperti halnya program TropoLink [16], dan menunjukkan perbedaan mereka sebagai ketidakpastian:

- NBS TN101 [25] 9 X1Q (dari 1.3.5), Median: L = 30 log f analytical 20 log d + F (FED) ex2Q + H0 + LgP. F (AFD) adalah fungsi perhatian dari Annex III dalam bentuk analitis (Ns 301) dengan koreksi untuk Ns, H0 fungsi frekuensi memperoleh kurang dari 5.2: di 144 Hz, dengan antena rendah dalam daerah tersebut. Ns adalah bahwa dari profil GFS jam, cakrawala efektif dan ketinggian berasal dari profil Copernicus, Lgp = 0.07 Ini adalah bentuk yang sama bahwa ITM menggunakan di interior, tetapi dengan reaktivitas dari hari ini bukan iklim. Ini menguji pada bagian datar di 144 MHz dengan antena pada 20 m: dalam 2-4 dB dari ITM antara 150 dan 900 km dan sekitar 2 dB dalam bentuk yang disederhanakan 9.2b dari TN101, yang tidak memiliki H0. F0

- ITUR P.617-5 [17], median: L = F + 22 log f + 35 log + 17 log d + Lc, dengan f dalam MHz, bakunya mrad, d dalam km, F = 0.018 Biasanya N0 dan AVN diambil dari peta iklim ITU; di sini kita menggunakan setiap jam profil GFS ( N0) ^ (Tequhs / 7.35) adalah reaktivitas ke tanah, NON penurunan di km pertama), juga troposcatter berikut waktu. N0
- Buku Panduan RSGB VHF / UHF Formula, DL2FZN [18]: L = Lfs + 24.44 + 4.283 ln f + 0.06656 d. Lekukan dengan jarak hampir sama dengan PROPBER (0.067 dB / km).

Volume umum (dari 1.3.1): ini adalah titik di mana sinar dari dua stasiun bertemu, masing-masing cenderung ke sudut horizon nya, pada Bumi radius ekuivalen = k Dari radius TX naik sebagai z = hRX + x Semakin tinggi volume, semakin udara kering dan langka dan sedikit menyebar: karena alasan ini lebih dari 800- 1000 km troposcater habis. Dalam hasil adalah bagian dan posisi dasar, reaktivitas, gradien dan kelembaban GFS pada ketinggian itu, dan jarak yang setara dengan Bray (QST, November 1961): setiap derajat cakrawala di lebih atau kurang adalah sekitar 111 km jauhnya. Referensi: presentasi "Selama cakrawala di VHF" oleh IU3QEZ (GEKO Magazine n 69).

Garis Troposcatter, model lain menunjukkan dua kerugian dan ketidakpastian sebagai setengah perbedaan antara model yang paling optimis dan paling pesimis. Mereka hanya perbandingan: kehilangan tanpa tropo tetap yang P.452.

## 8 ter. sore troposcatter atas reliefs (dari 1.3.4)

IK3XTV, dari Thiene ( JN55, dengan Alpen di 10 km), bekerja di sore hari musim panas Jerman selatan pada 400- 500 km, tanpa visual, dengan sinyal yang kuat tetapi dengan cepat dan mendalam evanescence; penulis dikaitkan mereka untuk "sel-sel konverktif selaras sebagai kereta lambat". Pengamatan dikonfirmasi; penjelasan yang diadopsi dalam program ini adalah hal lain, secara fisik lebih solid.

Pada sore hari matahari membangkitkan udara di atas antek-antek dan lapisan batas naik ke 2- 3 km. Pada puncaknya udara lembab di bawah ini memenuhi udara kering di atas: ada turbulensi dari indeks refractif (ukuran yang mengatur troposcater) maksimum. Ketika atas mencapai volume umum rute, yang pada 400-500 km adalah sekitar 2- 3 km, troposcater diperkuat. Hal ini menjelaskan waktu sore, tekanan tinggi (diam silinder, pemanas yang kuat) dan evanescence cepat, khas difusi dan bukan dari saluran. Sel-sel konverktif tidak berfungsi sebagai lensa: mereka menghasilkan turbulensi, dan itu adalah turbulensi di bagian atas lapisan yang diterbitkan kembali yang menyebarkan sinyal.

Konsekuensi untuk membaca prakiraan:

- Di bumi pada sore pertama adalah waktu terburuk bagi saluran-saluran rendah dan lapisan-lapisan, tetapi tidak untuk troposcater luar gunung: dua hal dibaca secara terpisah
- aplikasi telah memiliki dua data yang melayani, tinggi lapisan batas yang disediakan oleh model dan berbagi volume umum rute (register "Common Volume" di hasil): ketika mereka dekat, rute gunung sore dapat pergi lebih baik daripada perhitungan di atmosfer normal;
- dari 1.3,4 titik perhitungan mengambil ke account: jika volume umum adalah di bumi, sepanjang rute ada antrean setidaknya 800 m, matahari adalah lebih dari 15 ° dan lapisan batas melebihi 800 m, dan puncak lapisan membentuk ulang (model tingkat tanah + batas tinggi batas) adalah dalam 500 m dari dasar volume umum, troposcatter keuntungan 3 dB; antara 500 dan 1000 m keuntungan linear nol. Garis "Troposcatter sore". Dengan salju sepanjang rute (setidaknya 10 cm di tanah menurut model, kedalaman salju variabel Open- Meteo atau SNOD dari NOMADS) penguatan tidak berlaku: di salju tanah tetap dingin dan lapisan bentuk kembali tidak tumbuh. Nilai dari 3 dB adalah sementara dan harus dikalibrasi dengan koneksi nyata; mematikan dengan koreksi cuaca.

Sumber: pengamatan oleh F. Egano IK3XTV (Radio Rivista e www.qsl.net / ik3xtv, "Propagazione sulle 2 metri", "celle convecttive", "Troposcatter over the Alps"), sumber # 13.

## 9. Lapisan pendiri sepanjang rute

Ini adalah jantung perhitungan sinyal. Sepanjang rute, profil GFS diambil setiap sekitar 25 km. Untuk setiap lapisan tekanan, peregangan terpanjang di mana lapisan yang sama hadir pada titik-titik berturut-turut; menghitung sebagai dratonly lapisan tebal setidaknya 40 m [10]. Mereka mengukur:

- kontinitas: dari apa km ke apa km, dan fraksi rute;
- Atas dan dasar, dan kecenderungan dalam m / km;
- tanah di dalam lapisan: km di mana pegunungan naik di atas dasar;
- tanah tertutup: di laut saluran hampir selalu, memutuskan peregangan tanah [10]. Jika tanah melebihi 10% dari rute, fraksi yang digunakan adalah minimum antara kontinuitas dan penutup tanah.

Keuntungan trope adalah keuntungan lapisan untuk pecahan yang digunakan. Jika lebih dari setengah profil sub- refractive keuntungan negatif.

## 9 bis. Pembenaran cuaca: stabilitas, subsidence, pemogokan

Dari 1.3.0 profil juga memberikan tiga informasi meteorologi, yang dapat dilihat di register (diberikan kembali "stabilitas (Misme)"), dalam garis Meteo sepanjang rute hasil dan, dengan kotak meteor Segni, di peta.

- Stabilitas Misme [5, Bab 6]. Misme mengikat medan di luar cakrawala ke parameter senyawa: M = a (ge metro40 + b), dengan sebuah = 0,5 dB per N / km, gradien yang setara dengan dan stabilitas termal, pekerjaan untuk meningkatkan udara 1 km. Program ini menghitung PRAW = g Istilah ditambahkan ke hasil adalah 0.07 dB untuk J / kg di luar standar, terbatas antara September 4 dan + 6 dB, dan hanya menghitung di mana tidak ada konduksi perangkap band (gradien sudah dalam indeks Bean dan Dutton). Kalibrasi bersifat sementara: itu harus diverifikasi dengan rasio (paragraf 14).
- Subsidence and uphill air [19]. Moler dan Holden, pada rute 125-305 km ke laut pada 1365 dan 9380 MHz, menemukan sinyal tertinggi sekitar 2,5 dB rata-rata dengan udara turun yang dengan kenaikan udara, dan dalam kasus penguatan sekitar 20 dB selama 3 jam di awal subsidensi, diikuti dengan penurunan 22 dB ketika udara kembali ke konverge. GFS memberikan kecepatan vertikal ke 850 dan 700 hPa. Jika pada kedua tingkat udara turun lebih dari 1 cm / s dan ada terbalik atau penurunan tajam dalam indeks refractive potensial K (N dilaporkan diabocally ke 1000 hPa, yang menyoroti udara kering dan hangat turun dari atas [5]), 1.5 dB ditambahkan; jika udara naik lebih dari 5 cm / s, mereka melepas 2.
- Scirocco [20]. Udara panas dan kering dari Sahara lebih segar udara laut memberikan sangat kuat inversi dari Mediterania timur ke Gibraltar. Tanda S muncul di mana pada 850 hPa angin berasal dari 100- 200 ° dengan setidaknya 7 m / s dan suhu setidaknya 16 ° C, di Mediterania. Ini hanya sebuah indikasi: hasil yang menentukan lapisan profil.

Tanpa saluran yang menjebak band ini keuntungan total tidak melebihi 16 dB, akhir dari kuning: koreksi membuat lapisan yang kuat lebih jelas tetapi tidak melewatinya dengan saluran (merah dan ungu tetap ke saluran).

- Ketekunan (dari 1.3,1). Pembukaan terbesar datang setelah hari tinggi (VHF / UHF DX Book; Biecoano dan Leyshon 1998, aturan 12 jam; laporan 29 / 12 / 2021-2 / 1 / 2022 tumbuh dari pertama sampai hari keempat). Untuk setiap sel program menghitung jam dari 24 sebelumnya dengan keuntungan setidaknya 13 dB dan menambahkan hingga 2 dB secara proporsi, hanya di mana keuntungan sudah setidaknya 10 dB. Perhitungan sinyal menggunakan rata-rata sepanjang rute.

Bagaimana membaca tanda-tanda di peta (Ubah Tanda Cuaca; dari 1.3.2 simbol adalah dua kali lebih besar dan melewati dengan mouse atas tanda muncul komik dengan penjelasan dan nilai-nilai sel):

| Tandatangani | Warna | Apa artinya? | Efek pada trope |
|---|---|---|---|
|  ↓  | hijau | subsidence: air tetes (antisiklon), panas untuk kompresi dan kering, memperkuat mundur dan tetap kuat | menguntungkan, + 1.5 dB |
|  ↑  | merah | udara atas (depan, tekanan rendah, konveksi): mencampur lapisan rendah dan istirahat inversi dan saluran | tidak menguntungkan, _ BAR _ dB |
|  S  | oranye | Syrup: udara panas dan kering dari Sahara atas udara laut segar | Petunjuk menguntungkan, tidak ada koreksi: memutuskan lapisan |

Sebuah area yang penuh dengan warna hijau di bawah antisiklon adalah tanda klasik dari pembukaan yang keras; panah merah sepanjang rute mengatakan bahwa lapisan-lapisan yang melanggar, meskipun warna sel masih baik.

The Weather Corrections box mematikan koreksi ini untuk melihat model dari 1,2.

Validasi (paragraf 14): pada 593 koneksi ke 144 MHz antara 29 Desember 2021 dan 2 Januari 2022, dibandingkan dengan rute yang sama dan dua minggu kemudian, indeks pemisahan (0,5 = sempurna) adalah 0,79 tanpa koreksi dan 0,91 dengan koreksi (sebelum atap di 16 dB). Perbandingan yang sama menunjukkan batas utama: saluran di laut pada ketinggian rendah, yang pada masa itu membawa sinyal antara Campania dan Liguria, tidak terlihat pada tingkat GFS.

## 9 meter. Berita 1.3.2: dua perkiraan, langit-langit, tekanan tinggi, laut, stasiun, pegunungan

Estimasi bijaksana dan agresif. Keuntungan dari gradien tumbuh dari 0 dB ke batas normal hingga 10 dB ke ambang dari refraksi super. Dalam lapisan 1000- 850, ambang batas yang bijaksana adalah Bean dan Dutton (100 N / km); ambang agresif adalah batas klasik Super- Refraksi dari 79 N / km (k = 2.53 menggunakan Kore100 N / km di 100 m pertama), yang dengan k50 = 157 / (157 JUMN) adalah 155 (k = 2.5 sesuai dengan sekitar 94 N / km). Titik perhitungan menunjukkan dua kerugian diapit; dengan saluran yang menjebak band bertepatan. Peta ini menggunakan hati-hati.

Attic 2500 m. Jalan dan saluran hanya dicari sampai 2500 m di atas tanah: semakin tinggi antena radio amatir tidak mengeksploitasi mereka. Dengan 1500 m validasi kehilangan titik pemisahan dan 4% dari koneksi di atas 16 dB, karena pada musim dingin reversays sering antara 1500 dan 2500 m.

Tekanan tinggi diperpanjang. + 1 dB di mana setidaknya 7 dari 9 sel sekitar telah mengurangi tekanan ke laut 1020 hPa atau lebih dan angin lemah dalam lapisan rendah (10 m di bawah 5 m / s, 850 hPa di bawah 8 m / s), kecuali gerakan meningkat.

Berat laut. Dalam titik perhitungan kenaikan lapisan dikalikan 0,8 + 0.4, di mana Abdullah 1 adalah faktor dari ITU- R P.452 (eq. 51) pada peregangan lahan yang terus menerus: 1 di laut terbuka, kecil dengan panjang peregangan tanah.

Stasiun dan dilakukan. Ketika saluran bahwa perangkap band hanya mencakup bagian dari saluran, bagian dari setiap antena dibandingkan dengan dasar dan atas saluran pada awal dan akhir bagian tertutup; keuntungan dikalikan dengan 0.5 + 0.5 Dengan saluran di hampir semua rute adalah kopling dari £10.

Lapisan dan pegunungan. Jika lapisan batas atas GFS (tingkat tanah dari model tinggi lapisan paling batas) melebihi celah rute (maksimum lokal lebih dari 300 m, jika tertinggi melebihi 500 m), lapisan melewati pegunungan tanpa melanggar: + 1.5 dB untuk fraksi tertutup. Ini adalah pengamatan IT9GSF pada bukaan dari Sisilia ke Jerman dengan menguntungkan Tyrrhenian.

Levels dekat dengan tanah di laut. Dengan sumber NOMADS program ini juga mengunduh suhu permukaan (di laut adalah SST), suhu dan kelembaban pada suhu 80 m dan pada lapisan 30- 0 hPa di atas tanah. Pada titik laut (kecepatan model di bawah 5 m) tingkat ini ditambahkan ke profil, di bawah tingkat pertama tekanan, untuk melihat saluran pada 100-200 m bahwa tingkat tekanan tidak memecahkan. Di bumi ini tidak ada seorang pun yang dapat bekerja, baik malam maupun siang hari. Buka Meteo hanya memberikan suhu permukaan.

Jalur pembuangan. Dari SST, dari suhu dan kelembaban sampai 2 m diperkirakan tinggi dari saluran penguapan dengan profil logaritma netral (seperti dalam model Paulus dan Jeske, tanpa koreksi stabilitas): udara untuk rambut air jenuh ke SST (98% untuk garam), karena itu

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

terbatas antara 0 dan 40 m. Masukkan persamaan parabola dan dalam garis Corrections 1.3.2.

Sesungguhnya kamu, pada gilirannya, akan mendapatkan kemenangan seperti para nabi terdahulu. Program menghitung tinggi matahari pada setiap titik. Dari hari ke hari di bumi, dengan matahari lebih dari 15 ° dan lapisan batas lebih dari 800 m atau angin lebih dari 5 m / s, memperingatkan bahwa saluran tanah terbentuk kembali; pada malam hari, dengan matahari di bawah 13,°, angin di bawah 3 m / s dan lapisan batas di bawah 300 m, memperingatkan bahwa dengan langit tenang mungkin dilakukan oleh irradiation, yang jatuh setelah matahari terbit. Tidak di laut. Untuk sekarang mereka terlihat, bukan angka: validasi Desember tidak memiliki cukup hari musim panas untuk mengkalibrasi mereka. Ini adalah dua poin yang menurut penulis penting, dari pengamatan sehari-hari.

Profil normal CRPL (alternatif). Alih-alih 40 N / km tetap penurunan normal mengikuti referensi atmosfer eksponensial CRPL: N (h) = Ns ^ (prestac), dengan soctorn di km pertama = 7.32 Dengan udara basah (Ns tinggi) normal adalah curam dan melayani gradien yang lebih kuat untuk memberikan keuntungan; pada ketinggian itu lebih manis. Ternyata buruk sampai validasi mengatakan itu membantu.

## 9 quater. Kontras udara - laut dan laut rendah: Adriatic (dari 1.3.3)

Gelombang radio tidak merasakan dasar laut: mereka merasakan kontras antara udara dan permukaan air. Kedalaman penting karena memutuskan seberapa cepat suhu laut berikut yang udara.

The Adriatic adalah laut rendah. Kedalaman rata-rata adalah sekitar 250 m, tapi cekungan utara jarang melebihi 100 m dan Teluk Trieste tetap di bawah 25 m; hanya ke selatan turun lebih dari 1200 m. Lapisan air begitu tipis menghangatkan dan dingin dalam beberapa hari, yang Tyrrhenian dalam beberapa minggu. Ada tiga situasi khas:

1. Musim semi dan awal musim panas, menguntungkan. Laut masih dingin, bahkan untuk air segar Sungai Alpine dan Po; itu tiba panas dan kering udara dari dataran atau Balkan. Udara panas di atas air dingin membentuk pembalikan di laut (pipa advoksi): itu adalah kondisi klasik dari pembukaan antara Italia, Slovenia dan Kroasia.
2. Musim gugur dan musim dingin dengan bora, tidak menguntungkan. Udara dingin di atas laut yang lebih hangat: lapisan yang rendah menjadi tidak stabil, bercampur dan saluran rusak.
3. Setelah bora, kesempatan. Hanya karena laut rendah, sebuah bora mendingin beberapa derajat dalam beberapa hari. Jika Anda memasukkan antisiklon dengan udara panas, kontras udara laut kuat dan saluran lebih kuat dari biasanya.

The Adriatic juga merupakan saluran tertutup antara Apennines dan Dinasti, kurang dari 200 km: lapisan laut tetap terbatas, dan rute sepanjang sumbu (Apuice- Veniceste, sekitar 700 km) tetap berada di laut, kondisi terbaik untuk saluran panjang.

Apa yang dikalkulasi program. Di titik laut, dengan koreksi cuaca dan kotak "Contrasto aria- mare":

| Kondisi | Koreksi |
| --- | --- |
| suhu potensial pada 925 hPa (atau 950) selama SST 4 K |  |
| di luar SST dari 7 K | + 2 dB |
| dengan udara lembab di 925 hPa (lebih dari 80%) | Kore0,5 dB pada bonus ini |
| Laut dingin dari 1,5 ° C atau lebih dalam 72 jam sebelumnya, dengan kontras menguntungkan |  |
| laut udara hangat di 2 m dari 2 ° C (pencampuran) | 1.5 dB |
| laut hangat 4 ° C | 3 dB |

Koreksi total tetap antara September 3 dan + 3 dB dan, tanpa saluran, keuntungan tetap di bawah atap kuning. Palet ini bersifat sementara: di atmosfer standar suhu potensial hingga 925 hPa melebihi dari laut sekitar 2- 3 K, maka 4 K sudah menunjukkan sebaliknya.

Ingatan SST. Model menjaga suhu laut hampir stabil selama prediksi. Penurunan terbaru berasal dari analisis tiga hari sebelumnya (Open-Meteo, hanya suhu permukaan, hanya sel laut): maksimum 72 jam sebelum dikurangi nilai saat ini. Jika layanan tidak merespon, bonus memori tidak berlaku.

Batas. SST model di bawah pantai dan di atas Adriatic adalah kasar; pena dingin dari Po, misalnya, diselesaikan dengan buruk. Batas waktu tidak memasukkan perhitungan: sumber-sumber selalu memberikan SST, yang telah merangkum efek dasar laut. Perbedaan udara-laut tumpang tindih sebagian pada akhir Stabilitas Misme (ffin9 bis); karena alasan ini bonus kecil. Palet akan bergaris dengan koridor iklan dan QSO melalui Adriatic.

## Sembilan pertanyaan. Cuaca dalam-kedalaman: udara dingin di tanah, laut hangat dan kait ke lapisan di ketinggian (dari 1.6,0)

GFS memiliki sel sekitar 25 km dan beberapa tingkat di dekat tanah: ia tidak melihat udara dingin yang terbentuk di malam yang tenang dan tenang di sekitar stasiun, atau perbedaan yang benar antara udara dan laut di sepanjang pantai. Dengan "Metode In- mendalam (ICON / AROME, METAR)" kotak, perhitungan rute meminta sesuatu yang lebih.

Data. Pada dua ekstrim dan dalam 2-4 titik menengah (menurut panjang) program tersebut meminta Open- Meteo pola merajut yang halus, dari ujung paling lebar ke paling luas: AROME HD di Méteo- Perancis (1.3 km, Prancis dan Corsica), ICON- 2I di Italocally Meteo- ARPAE (2.2 km, Italia), ICON- EU del DWD (7). Dibutuhkan suhu untuk 2, 80, 120 dan 180 m, embun, angin untuk 10 m, suhu permukaan (di laut adalah SST) dan tekanan. Bandara terdekat adalah METAR (tenaga penerbangan), NOAA, jika berada dalam 40 km dan dengan kurang dari 200 m perbedaan ketinggian: suhu dan embun diamati, di stasiun saham (176,5 K / km), pengganti untuk model di 2 m. Data disimpan selama 30 menit, dalam kasus-kasus sejarah mereka tidak meminta.

Udara dingin ke tanah di ekstrem. Dengan kelembaban spesifik dari 2 m konstan (hipotesis bijaksana), program menghitung gradien refractive antara 2 m dan tingkat tertinggi yang tersedia (180, 120 atau 80 m) dan, jika M jatuh, defisit dan maksimum terjebak panjang gelombang (Kerr).

| Kondisi Extreme (antena di dalam lapisan) | Koreksi |
| --- | --- |
| inversi (udara panas setidaknya 1 K) dengan saluran tanah yang menjebak band | + 3 |
| inversi dengan super- refraksi (dN / dh expect 79 N / km) |  |
| antena atas terbalik, atau tidak ada terbalik |  0  |

Total dua ekstrem adalah paling banyak + 4 dB. Pada 144 MHz pembalikan 100- 200 m jarang perangkap band (butuh defisit yang kuat): biasanya hanya memperkuat pembiasan. Nilai sementara, untuk dikalibrasi dengan bintik-bintik.

Laut panas di udara. Di musim dingin, di pantai seperti pantai Tyrrhenian, laut (16- 17 ° C) sering lebih hangat daripada udara (10- 12 ° C). Udara dingin di atas air panas memanas dari bawah, menjadi tidak stabil dan bercampur: di saluran laut saluran saluran menghilang ke tanah dan mereka penguapan. Lapisan pada ketinggian (misalnya subsidence reversal di 950- 925 hPa) tetap. Untuk alasan ini, dari 1.6,0, penalti air dari quater # 9 (1.5 dan 13,3 dB) hanya valid untuk lapisan dekat dengan tanah; untuk lapisan dengan basis lebih dari 150 m dari tanah tidak ada yang dihapus, baik pada peta dan dalam perhitungan rute. Dalam perhitungan rute, limbah laut berasal dari model halus, dan hasilnya mengatakan dengan jelas: "laut hangat dari udara 6 ° C: pada saluran laut udara diaduk, tidak ada mengarah ke tanah atau penguapan; itu hanya menghitung lapisan pada ketinggian".

Saya melampirkan ke lapis pada tinggi (sudut kritis). Lapisan tinggi hanya membawa sinyal yang dapat masuk. Sebuah radius partai horizontal dari antena yang mencapai timeters lebih tinggi dengan sudut sekitar Az (22.8500 km), dengan jarak ae 8500 km; saluran ini menahannya jika sudutnya tidak melebihi sudut kritis (2 tahun). Detasemen maksimum antara antena dan lapis:

Approfisit

Dengan defisit 20 M sinyal masuk jika antena dalam sekitar 170 m dari dasar lapisan. Perhitungan ini menggunakan kemudahan dalam dua titik: dalam saluran pada seluruh seksi (# 10) kopling hanya menghitung detasemen di luar kemudahan (3 dB + 1 dB setiap 10 m lebih); dalam saluran parsial faktor pada stasiun adalah 0.3 + 0.7 (fT), dengan f = e ^ (partco restacomax) / 200 m). Jika tidak ada dari dua antena tiba di lapisan, hasilnya sinyal itu: kopling lemah, terbuka mustahil kecuali lapisan turun ke pantai atau dengan antena di ketinggian (lihat "jalan pegunungan", adalah 10 bis).

Garis "metode lokal" hasil menunjukkan model yang digunakan, METAR, pembalikan ke dua ekstrim, membuang udara-laut dan hook. Kotak itu bisa dimatikan untuk kembali ke perhitungan 1,5.

## 9 Sexy. Kemungkinan banjir radio (dari 1.7,0)

GFS memiliki beberapa tingkat dekat dengan tanah (2 m, kemudian 1000, 975, 950, 925 hPa): saluran 30- 100 m sering jatuh antara dua tingkat dan profil tidak memecahkannya. Dibandingkan dengan satu tahun gelombang radio dengan GFS arsip, telah terlihat bahwa gradien GFS refractive antara tanah dan 100 m saja mengakui jaringan pipa hanya lebih baik daripada kasus (AUC 0.58). Jauh lebih baik mereka membuat ukuran lain bahwa GFS memberikan yang baik.

Pelatihan data. Untuk setiap survey, sebuah saluran dicari dalam 500 m pertama (dN / dh 147 N / km di antara dua tingkat): ada dalam 34% dari kasus, di tanah (base di bawah 50 m) dalam 23%, meningkat 11%. GFS dari titik yang sama dan dari waktu yang sama berasal dari Open-Meteo, dengan variabel yang sama yang unduhan program.

Variabel. Model terlihat: gradien N dalam 0- 100, 100- 300 dan 300- 500 m (dihitung dari tanah sebagai dalam sisa program); suhu dan kelembaban di 2 m; angin di 10 m; perbedaan antara udara di 2 m dan permukaan (di laut SST); sebaliknya dan melompat kelembaban antara 2 m dan tingkat pertama di atas tanah antara 975 dan 925, dan ketinggian; Yang paling berguna adalah lompatan kelembaban, suhu pada 2 m, udara yang lebih hangat atau dingin dari permukaan dan sebaliknya.

Model. Sebuah set dari 200 pohon keputusan dangkal (gradien) untuk setiap tiga kasus: dilakukan apapun, di tanah, tinggi. Pohon ditulis dalam program sebagai tabel (tidak ada perpustakaan eksternal, juga bekerja pada Windows 7). Periksa setengah bulan yang tersisa dari pelatihan:

| Metode | AUC | CSI Terbaik |
| --- | --- | --- |
| hanya gradien GFS 0- 100 m (seperti sebelumnya) |  0,58  |  0,34  |
| model gelombang radio, dilakukan apapun |  0,78  |  0,45  |
| model, hanya tanah saluran |  0,73  |  —  |
| model, hanya tingkat tinggi |  0,83  |  —  |

Meninggalkan seluruh stasiun pada suatu waktu (kasus tanpa radioson) ABC tetap antara 0,68 dan 0,89 hampir dimana-mana: pulau dan pantai 0,68- 0,75 (Ajaccio, Siprus, Heraklion, Palma), Italia dan Adriatic 0,79- 0,85. Ini tidak bekerja di interior Anatolia (Smirne, Isparta, 0.5): di luar iklim pesisir Mediterania nilainya harus diambil dengan hati-hati. Sebuah model yang dilatih di ERA5 bukannya gelombang radio lebih buruk (AUC 0,67) dan tidak digunakan.

Gunakan dalam perhitungan. Probabilitas dihitung di setiap titik grid dan sepanjang rute. Garis "Konduit Probabilitas" dari hasil menunjukkan rata-rata sepanjang rute, di tanah dan di atas, dan frekuensi iklim (34%).

Dengan "Probabilitas saluran dalam gain (mencoba)" dalam Detail probabilitas juga memasuki keuntungan, hanya ketika profil GFS belum memiliki saluran penuh atau lembut, yang menjebak band:

| Probabilitas | Koreksi |
| --- | --- |
| di atas 34% | dari 0 ke + 4 dB (100% 1f + 4 dB) |
| di bawah 34% | dari 0 ke September 2 dB (0% aguner 2 dB) |

Tanpa saluran dipecahkan tetap hasil Namun di bawah atap kuning (16 dB).

Karena kotak dimatikan. Pada decoding FT8 April 2022 (# 14) tidak hanya probabilitas maupun koreksi memisahkan hari pembukaan dari orang-orang perbandingan. Kemungkinan rata-rata sepanjang rute yang diterima lebih rendah pada hari pembukaan dari dua minggu kemudian: ABC 0.38 untuk setiap saluran, 0.36 untuk di atas. Ditambahkan dengan keuntungan, pemisahan menurun dari 0.53 ke 0.50- 0,52 dalam semua varians diuji (+ 4 / 112 dB, + 6 / 1x3 dB, hanya ekstra, hanya ditinggikan). Model ini mengakui saluran diukur oleh radioson, hampir selalu rendah dan sering di atas tanah, tidak bukaan di 144 MHz pada ratusan kilometer laut. Tes pada kasus di akhir Desember 2021 masih harus dilakukan. Sampai saat itu data hanya informasi.

Studi dan naskah yang menghasilkan pohon berada dalam alat / jaringan (study. py).

## 10. Dilakukan di seluruh rute

Jika lapisan perangkap band pada setidaknya 80% dari fraksi yang digunakan dan stasiun-stasiun tidak terlihat, juga dihitung kerugian dalam saluran: ruang bebas, ditambah kopling antena (3 dB) jika mereka berada di dalam saluran, lebih jika mereka berada di atas atau di bawah), ditambah residual peserta PTUR = 5 Jika kurang dari kehilangan tanpa trope menjadi kerugian yang diharapkan. [6]

Sebuah band tetap berada di saluran hanya jika panjang gelombang tidak melebihi azas = 2 = 2 / 3) Untuk ini lapisan yang sama dapat perangkap 23 cm dan 70 cm tapi tidak 2 m. Namun, batasnya bukan bersih: Kerr memperingatkan bahwa gelombang-gelombang beberapa kali lebih lama menderita banyak saluran, dan Hepburn dan VHF / UHF DX Book berbicara tentang "spried" tepi dan "hilang" saluran. Dari 1.3.1 program ini menggunakan saluran lunak: jika Idmax adalah antara lemmax dan 3 Dalam hal ini warna saluran diperbolehkan. Log dan garis Meteo sepanjang rute menunjukkan titik-titik dengan saluran lunak. [11]

## 10 bis. Via Monte

Ketika koresponden ditutup di belakang cakrawala, program mencari arah terbaik untuk menunjuk antena: lereng diterangi menyebarkan sinyal sebagai target radar. Ini menjalankan cakrawala setiap 5 (kecuali 15 ° di sekitar koresponden) dan dalam setiap arah mengambil titik cakrawala diterangi, lebih dari 100 m dan antara 1 dan 60 km. Sebuah estimasi cepat (ruang bebas, konversi bit dan 10 dB untuk setiap tingkat cakrawala dari difusi ke koresponden) memilih 4 yang paling menjanjikan, setidaknya 15 ° satu sama lain; untuk masing-masing:

- Perlakukan 1, station Affillian, di ruang kosong;
- memperlakukan 2, lega coresponden, dihitung seolah-olah lega ditransmisikan dari 10 m di atas, dengan prediksi yang sama (tanpa persamaan parabola);
- konversi dengan persamaan radar bistatic, dengan suhu R1

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

Baris "Titik Disarankan" mengindikasikan azimuth dari rute terbaik, jika biaya kurang dari langsung. Pada 144 MHz, dengan bantuan pada 20 km dan 15 ° yagi, jalan pegunungan biaya sekitar 45 dB lebih dari 2 rute saja: itu hanya terjadi ketika langsung ditutup oleh hambatan tetangga. Estimasi ini kotor (} 10 dB), terutama untuk £0.


Tanpa kehilangan gunung (pilihan, dari 1.3.2). Dengan "Via monte tanpa kehilangan sampai ke gunung" penurunan antara stasiun dan titik difraksi dianggap kosong: itu seperti membawa stasiun di atas (antena di atas titik, kekuatan yang sama, antena dan kabel). Putaran cakrawala kemudian memilih titik dengan cakrawala yang paling bebas menuju koresponden (pada parity, tertinggi) dan hasilnya menunjukkan rute dari titik ke koresponden, dengan sinyal dan S / N, di samping total dengan difusi. Ini adalah batas optimis. Dikatakan jika arah terbuka ketika gunung menimbulkan sinyal dengan baik, atau ke mana harus pergi dalam laptop. Setiap titik diberikan dengan karakter sepuluh.

## 10 meter. Masuk ke saluran jauh

Jika saluran bahwa perangkap band dimulai jauh, di luar cakrawala stasiun, sinyal harus tiba. Program ini membawa sinyal ke titik awal, di tengah saluran, untuk difraksi: sepanjang profil Copernicus GLO-30 pencarian tepi dengan parameter tertinggi Fresnel (ITUR P.526), dengan pembengkakan lahan ekuivalen,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

lebih banyak perhatian karena kelengkungan atas (batas bulat, P.526-16 '4.2), dengan radius R diperkirakan dari tanah Copernicus GLO-30 ke 5.1 km dari tepi,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(untuk m > 4 adalah bentuk 34b rekomendasi). Barsis (NBS, 1963) mengukur tiga rute panjang di atas gunung (Colorado, Alaska, Eropa) rata-rata kerugian 10-20 dB lebih tinggi dari tepi ideal Fresnel- Kirchhoff: pembulatan menjelaskan banyak (Barsis dan Kirby, 1961: Pikes Peak dengan radius sekitar 11,5 km). Hasilnya dibandingkan dengan difraksi pada tanah halus bulat; itu adalah yang terburuk. Kemudian sinyal bergerak di saluran: ruang bebas di seluruh rute, residu perhatian P.452 di bagian dalam saluran dan kopling dari yang sesuai (3 dB dalam, 1 dB setiap 10 meter di luar). Jika kerugian ini lebih rendah daripada kehilangan yang diharapkan itu menjadi mekanisme ("conduct (input by diffraction)"). Ini adalah premis penulis pada geografi Italia: dengan hambatan dekat baik di bawah garis, v negatif dan masuk biaya sedikit; dengan biaya depan dorsal 15-30 dB.

## 10 quater. ITM (Longley-Rice) dan keluaran dari saluran

Dari 1.3.2 program berisi Irregular Terrain Model 1.2.2 NTIA / ITS (Longley dan Rice, ESSA ERL 67, 1968; Hufford, Longley dan Kissick, NTIA 82- 100, 1982), diterjemahkan ke C # oleh kode resmi pemerintah AS, yang bebas dari hak-hak. Terjemahan memberikan nomor yang sama dengan aslinya: kompilasi otomatis dibandingkan setiap kali dengan kode NTIA C + + pada lima kasus uji (dibawah 0.01 dB).

ITM menghitung kerugian di atmosfer normal pada profil nyata Copernicus GLO-30: terlihat dengan refleksi dari tanah, diffration (spigol dan lahan bulat yang ditimbang pada kekejaman tanah Schurah, itu adalah perbedaan antara 10 dan 90 ° percentil dari kuota di sekitar lurus kotak minimum) dan troposcatter. Reaktivitas tanah berkurang rata-rata ke bagian rata-rata dari rute, $N_s = N_0\,e^{-h/9460}$, dan memberikan kelengkungan tanah yang setara,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

Program ini menggunakan iklim radio dari rute yang dipilih seperti dalam ™ 10 sexcies (sampai 1.3.4 selalu temperatur laut, dengan N0 320 di darat dan 350 di laut), dengan N0 dari reaktivitas rata-rata tempat (tanah Averzr 15, 1305 S / m; sea Averr 81, 9.5 S / m), polarisasi horisontal dan variabilitas dari waktu ke waktu (profil diketahui). Ini menunjukkan kerugian melebihi 50% dari waktu dan satu yang Anda miliki dalam 10% dan 1% dari waktu terbaik. ITM tidak model saluran: nya variabilitas dari waktu ke waktu adalah statistik, oleh iklim. Ini berfungsi sebagai perhitungan kedua dari dasar di sebelah P.452; perbedaan antara keduanya memberikan ide ketidakpastian.

Penggunaan kedua adalah peregangan akhir setelah saluran yang berakhir sebelum yang sesuai. Pada titik keluar, antena virtual ditempatkan setengah melalui saluran dan ITM menghitung saluran ke yang sesuai, sebagai kelebihan atas ruang bebas di 50% dari waktu. Kehilangan total adalah

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

di mana A TX adalah kopling dari antena (3 dB di dalam, 1 dB setiap 10 m di luar) jika saluran mulai dekat, jika tidak difraksi entry dari Diffraction dari Wex10 meter. Ini adalah batas yang penulis telah berikan sendiri: kelanjutan lapisan ditambah, paling banyak, residual attenuation. Jika lebih rendah daripada kerugian yang diharapkan Itu menjadi mekanisme ("conduct stretch ITM").

## 10 pertanyaan. Deepening: pulau, selat dan bumi-laut discontinuitas

Sebuah contoh dari Teluk Napoli (Anacapri, JN70CN) ke acara Mediterania barat di mana rute melintasi pulau-pulau:

| Tujuan | Azmut | Dimana melintasi pulau-pulau | Halangan |
| --- | --- | --- | --- |
| Barcelona |  279°  | utara Sardinia (Gallura) menjadi 41.05 ° N, antara 420 dan 490 km | sekitar 30 km selatan Bocche di Bonifacio; Limbara (1359 m) sekitar 20 km dari garis |
| Bocche di Bonifacho |  282°  | sempit ke 41,3 ° N | sekitar 11 km |
| Marseille |  296°  | Corsica Pusat pada 42.2 ° N | Gunung sampai 2700 m: saluran bawah 2 km ada berhenti |
| Valencia, Balearics |  260–265°  | Sardinia Tengah | reliefs internal |

Untuk Barcelona itu cukup untuk menunjuk ke 282 ° bukannya 279 ° karena sumbu melewati dari mulut: 3, di dalam balok yagi normal.

Apakah mulut selat? Untuk saluran rendah, di bawah beberapa ratus meter, ya: pulau-pulau yang berdinding, dan di atas bumi, pada siang hari, pemanasan istirahat terbalik. Selat itu sendiri cukup lebar: sekitar 11 km, melawan zona pertama Fresnel kurang dari satu kilometer sampai setengah dari 1000 km rute di 144 MHz. Masalahnya adalah cuaca. Mouths adalah saluran angin: ramping dan Mistral mempercepat dan menghapus lapisan rendah. Seringkali bagian terbuka sebagai geometri tetapi terganggu sebagai atmosfer. Dengan antisiklon yang stabil dan sedikit angin bisa menjadi bagian yang baik.

Bumi-laut disparitas. Mereka menghitung. Sebuah saluran terbentuk di pantai Tyrrhenian terganggu: sinyal keluar dari saluran (bagian setelah keluar, t10 quater) dan harus kembali ke saluran lain di laut Balearik, membayar lagi kopling. Saluran di ketinggian, di atas 1500 m, melewati Gallura tanpa disadari; untuk pusat Corsica tidak berlaku.

Dalam praktek: jika rute melintasi sebuah pulau pegunungan, mencoba beberapa derajat koreksi terhadap peregangan laut bebas, tapi jangan mengandalkan pada bagian itu dengan angin kuat di sempit.

## 10 Sexy. TN101 iklim radio dan waktu variabilitas (dari 1.3.5)

TN101 = 10 [25] menjelaskan bagaimana hilangnya rute di luar cakrawala bervariasi selama jangka panjang di seluruh median, dengan kurva yang berbeda dengan iklim: fungsi Y (q) mengatakan berapa banyak dB yang hilang jatuh di dalam Q% dari waktu terbaik. The ITM berisi mereka kurva untuk tujuh iklim. Iklim menghitung banyak: di laut dalam iklim laut beriklim iklim beriklim, pada 144 MHz, dalam 10% dari waktu Anda mendapatkan lebih banyak dB daripada pada lahan iklim benua, karena saluran lebih sering.

Program ini tidak lagi memperbaiki iklim: ia memilih untuk setiap titik medium, sehingga ia bekerja di seluruh dunia dan tidak hanya di Eropa. Unduh dari Open- Meteo [26] tiga tahun nilai harian dari reanalisis ERA5 (suhu, kelembaban dan tekanan tanah, hujan) untuk sel 0.5 ° dari titik rata-rata, hanya sekali; nilai tetap dalam Data / CLIMA. Restorasi tanah

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

hari demi hari, maka rata-rata tahunan dan ekskursi antara rata-rata bulanan, kelembaban rata-rata dan hujan tahunan. Aturan-aturan mengikuti deskripsi iklim dari TN101 10,2; batas-batas antara satu iklim dan lainnya adalah kriteria penulis:

- Lebih dari 60 ° lintang: temperatur benua ( TN101 tidak memiliki kurva untuk iklim kutub);
- kurang dari 250 mm hujan per tahun dan kelembaban rata-rata di bawah 50%: gurun (Ns khas 280);
- dalam 20 ° dari khatulistiwa, ns dari setidaknya 350 dan ekskursi sampai dengan 30: khatulistiwa (Ns khas 360);
- dalam 32 ° dan ekskursi setidaknya 60: benua subtropis, yaitu, monsoons (ekskursi khas 60- 100);
- antara 10 ° dan 32 ° dengan ns setidaknya 340: laut subtropis (Ns tipikal 370);
- Kedua cakrawala di laut, lebih dari 20 °: beriklim laut di laut (itu adalah definisi TN101);
- Ekskursi hingga 30 dekat laut (laut di rute atau rata-rata kelembaban setidaknya 75%): Temperatur laut di bumi;
- jika tidak beriklim benua (ekskursi khas 20- 40).

N0 untuk ITM adalah rata-rata berkurang ke permukaan laut, N0 = Ns Tanpa jaringan, aturan cadangan digunakan dengan garis lintang saja dan pecahan laut, dan garis mengatakan itu.

Tes dengan data ERA5 203- 2025: Capri Ns 339 dengan excursion 45 (benua temperatur di bumi, laut temperatur ketika kedua horizon berada di laut); London 327 dan 16 (bintang marah); Vienna 319 dan 24 Abidjan 381 dan 11 (equatorial); Miami 365 dan 36 (suami subtropis); Delhi 337 dan 82 (sub benua); Riad 278). Di Chili: Antofagasta 341 dan 19 (padang rumput subtropis: pantai Atacama, dengan punggung Pasifik yang hampir tetap rendah), Calama 232 di tanah, 2257 m, 14 mm hujan (gurun pasir), Valparíso 331 dan 11 (seam marah), Punta Arena 313 dan 5 (seam marah).

Garis "iklim radio ( TN101)" menunjukkan iklim, alasannya, Ns dengan setengah dari ekskursi dan Y: berapa banyak dB yang mendapatkan 10% dan 1% dari waktu dan berapa banyak kerugian dalam 90%. Ini adalah statistik jangka panjang dan tetap terpisah dari perkiraan: kehilangan yang diharapkan berikut waktu hari ini dengan profil GFS, dan jumlah dua hal akan dihitung dua kali dari penyebaran abnormal yang sama.

## 10 septies. Kebajikan prediksi dan verifikasi dengan radioson (dari 1.4)

Cek radio. GFS melihat saluran yang kurang baik dari kelihatannya: resolusi vertikal di dekat tanah adalah sekitar sepuluh meter, dan lapisan terbalik sering lebih tipis. Untuk mengetahui berapa banyak untuk mempercayai model di sini dan hari ini, program membandingkan dengan gelombang radio nyata stasiun terdekat, dari arsip IGRA v2 dari NOAA [27] (domain publik):

- mengambil dari daftar stasiun yang aktif terdekat dalam 600 km (untuk Capri, Praktek Mare, ITM00016245);
- mengunduh berkas tahun sekarang (diperbarui setiap beberapa hari) dan menyimpan peluncuran dari 00 dan 12 UTC 15 hari terakhir;
- untuk setiap peluncuran menghasilkan tingkat reaktivitas N tingkat (dengan kelembaban atau depresi dari titik embun), kuota dari tingkat yang tidak memiliki mereka dengan persamaan ipsometric dimulai dari ketinggian stasiun, gradien dari km pertama dan konduksi terkuat di bawah 3000 m (M yang jatuh dengan kuota setidaknya 2 unit);
- unduh dari layanan prakiraan sejarah Open- Meteo [15] profil GFS dari titik yang sama pada jam yang sama dan menganalisis mereka dengan kode yang sama dari prakiraan;
- jumlah saluran diamati bahwa GFS telah melihat, yang hilang dan alarm palsu, dan rata-rata dan persegi membuang gradien.

Verifikasi berjalan di latar belakang untuk perhitungan pertama dari memperlakukan, paling banyak setiap 12 jam; file tetap dalam data / IGRA dan angka-angka dalam log perhitungan. Pesan-pesan radiosonde yang datang dari jaringan cuaca dunia (TEMP) hanya memiliki standar dan tingkat yang signifikan: saluran yang sangat tipis untuk melarikan diri juga, dan perbandingan mengatakan di atas semua jika GFS sangat salah dalam satu cara atau lainnya.

Kebajikan. Baris "Affidability" memberikan penilaian tinggi, sedang atau rendah atas keuntungan yang diharapkan. Ini bukan probabilitas yang dikalibrasi, yang akan membutuhkan bertahun-tahun perbandingan dengan link nyata (file14), tetapi jumlah poin tentang bagaimana petunjuk independen (kode penulis):

| Alamat | Titik |
|---|---|
| Persetujuan antara model: rata-rata penyimpangan antara kerugian yang diharapkan dan P.452 dengan saluran, persamaan parabola, dan antara baseline dan ITM | naik ke 3 dB + 1; lebih dari 8 dB per 1 |
| Prakiraan lanjutan | dalam waktu 24 jam + 1; lebih dari 72 jam per 1 |
| Kelangsungan lapisan pendiri pada pengobatan | paling tidak 70% + 1; dibawah 30% 1f |
| Kegigihan lapisan di jam tetangga | paling tidak 70% + 1 |
| Verifikasi radiosonde | GFS setidaknya 3 kali dari 4 + 1; kurang dari satu dari dua per satu; gradien salah dari lebih dari 15 N / km ember1 (maksimum 1x1 dalam semua) |
| Konfirmasi langsung sepanjang rute (cluster, PSKReporter, APRS, FM-DX), hanya untuk saat ini | 1-2 pasang stasiun + 1; 3 atau lebih + 2; pembukaan dengan hasil yang diharapkan di bawah 2 dB 1st |

Tinggi dari 3 poin, rata-rata dari 0 ke 2, rendah di bawah nol. Konfirmasi langsung dianggap sebagai sepasang stasiun yang berbeda, dalam arah 20 ° dari rute dan dengan rata-rata titik dalam 150 km dari garisnya, dalam satu setengah jam terakhir. Dalam kasus arsip tidak ada radioson atau konfirmasi langsung.

## 11. Perbandingan dengan ITUR P.452

Garis perbandingan P.452 berlaku metode ITU untuk saluran dan refleksi pada lapisan (P.452 = 4.5 [6]) dengan Median NN dari GFS bukan satu iklim dan P = 20% sebagai konstanta kalibrasi, seperti dalam studi CSIRO [10]. Ini termasuk kerugian empiris kopling Alf di bawah 0.5 GHz (sekitar 28 dB sampai 144 MHz, 3.5 Ini hanya perbandingan: kerugian yang diharapkan tetap yang dari paragraf 9.

Dari 1,4: P.452- 18 selesai dan diverifikasi. Perbandingan sekarang menggunakan semua metode dasar dari P.452- 18 [29] (= 4.1-4.6): ruang bebas dengan gas dan multipath, diffraction dengan tanah bola dan profil Bullington pada permukaan halus yang benar untuk hambatan, troposcatter, saluran dan refleksi pada lapisan, dan kombinasi mereka. The NY dan N0 berasal dari GFS dan dari tempat bukan peta ITU. Kode tersebut telah diverifikasi dengan kasus uji resmi dari kelompok studi ITU 3 (dikumpulkan dalam proyek Py452 [29]): pada 194 kasus hingga 2 GHz tanpa menelan tanah rata-rata deviasi atas kerugian total adalah 0.06 dB, 0.54 dB; diffration 0.10 dB rata-rata, troposcatter 0.002 dB. Verifikasi telah dikoreksi dua kesalahan dari versi sebelumnya: istilah kopling dari saluran yang digunakan frekuensi di MHz bukan di GHz (sekitar 60 dB dari terlalu banyak, offset di tempat lain), dan diffraction berangkat dari quotas permukaan halus sudah terbatas, dengan kesalahan hingga 15 dB pada profil tertentu.

ITM (quater 10) juga telah dibandingkan dengan kasus tes kode NTIA [30] (titik titik): lima bagian dari berkas resmi memberikan nilai yang sama per sen dari dB.

## 11 bis.

Garis Equasi Parabola adalah perhitungan keempat, hanya perbandingan, dibuat sebagai program profesional untuk saluran (PETOL; kerangka penyebaran gelombang dari M. Lytaev, lisensi MIT): alih-alih memperkirakan hasil dari lapisan, kemajuan gelombang sepanjang rute dengan metode split- langkah Fourier dalam perubahan M refractive profile dari GFS, diambil dari titik perkiraan lebih dekat ke setiap jarak. Tingkat GFS ditambahkan ke perkiraan lompatan dari saluran potensial (kalkulum A, 50 m dalam setengah lapis). Tanah Copernicus GLO-30 memasuki langkah (di bawah tanah lapangan adalah kosong), tanah adalah konduktor dan balok antena adalah Gaussian dengan perkiraan pembukaan dari keuntungan. Perhitungan melihat saluran, yang kehilangan, difraksi dan kopling antena, tidak melihat troposcater, yang ditambahkan terpisah. Berikutnya adalah 'profile match': sama dengan suasana standar kurang satu dengan profil yang diharapkan.

Dari 1.3.2:

- Properator berada pada sudut lebar, dengan fase yang tepat dari ruang bebas:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- dasar laut dan dataran pantai di dataran nol mencerminkan dengan koefisien dari Fresnel dalam polarisasi horizontal, Orac = Pelanch = 60

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- kekasaran laut mengurangi refleksi konsisten menurut Miller dan Brown, dengan ketinggian efektif gelombang dari angin ke 10 m (Achrah = 00051):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- di laut profil M termasuk saluran penguapan (paragraf 9) dengan profil logaritma netral:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Ini diuji dengan prototipe (10 m antena di laut, memperoleh pada atmosfer standar pada 100- 300 km): dengan engkau = 1030 m saluran penguapan memberikan 1-3 dB ke 144 MHz, 8- 37 dB ke 432 MHz dan 21-66 dB ke 126 MHz. Pada 144 MHz dalam polarisasi horizontal laut mencerminkan hampir sebagai logam (level124; Engkau 124; lebih dari 0,99 untuk beberapa derajat) dan kasar menghitung sedikit: dasar baru perubahan beberapa puluhan dB; itu menghitung lebih dari 432 MHz up.

Batas: di atas bumi profil vertikal tetap bahwa tingkat GFS, sehingga saluran tipis tetap tidak terlihat; tanah di langkah-langkah adalah perkiraan, balok tetap dalam 6.

## 12. antena, sinyal dan kebisingan

- Yagi DL6WU: 9.4 + 7,8 DL6WU [12]
- EIRP = power procecable + TX gain.
- Sinyal diterima = EIRP merosot diperkirakan kehilangan + RX gain kabel RX. S9 = bet93 dBm, 6 dB per unit.
- Suara eksternal menurut ITUR P.372 [13]: galaksi (Fa = 52 log f) lebih buatan menurut lingkungan (kota, perumahan, pedesaan, pedesaan tenang) atau suhu antena ditulis tangan.
- Tsys = Ta + Tpre + [290 (Lc person 1) + 290 (Fr 1x1) Dari 1.3.5 stasiun penerima selalu memiliki preamp antena, parameter tetap: angka kebisingan 0.8 dB (Tpre = 59 K) dan mendapatkan 20 dB. Di belakang ada kabel (kehilangan Lc) dan radio, dengan suara Fr dasar nomor 6 dB. Dengan 1 dB kabel dan kontribusi radio tetes dari sekitar 1160 K sampai 12 K: kebisingan memutuskan langit, lingkungan dan preamp tersebut. Keuntungan dari 20 dB adalah nilai khas yang dipilih oleh program.
- S / N dalam SSB, CW dan FT8 dalam band dari setiap cara, dibandingkan dengan threshold set.
- Probabilitas untuk periode (dari 1.3.2): evanescence dalam satu jam adalah distribusi normal dari S / N sekitar nilai rata-rata per jam. Bray (QST, November 1961, P. 39, pada kurva Norton 1959) memberikan amplitudo dari 13,5 dB selama sekitar 100 mil, yaitu sekitar 7 dB di bawah dan 7 di atas rata-rata, yang hampir jatuh lurus di bawah 100 mil (3,5 dB sampai 50 mil); untuk koneksi 'solid' dibutuhkan 7 dB dari anggaran. Diambil SS7 DB sebagai: Kemungkinan bahwa sebuah periode melebihi ambang batas jalan adalah

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  dengan fungsi distribusi normal: margin 0 dB = 50%, + 3.4 dB = 84%, + 7 dB ('solid' margin of Bray) = 98%. Ini tidak termasuk ketidakpastian model, yang lebih besar.
- Digital Ways: S / N dalam 2500 Hz dibandingkan dengan ambang batas diukur pada 50% decoding, tanpa informasi sebelumnya (AP). FT8 1x21 dB dan FT4 17,5 dB pada kebisingan putih; ketika mekanisme adalah troposcatter, ambang batas digunakan dengan evanescence "media terganggu," FT8 x2Q 18,6 dB dan FT4 200,2 dB [21]. B dan C memiliki nada 2 dan 4 kali lebih lebar dan, dengan kecil Doppler pembesaran dari 144 MHz troposfer, ambang yang sama. Dalam penyebaran pesawat, Doppler dapat melampaui nada Q65 -60A (1.7 Hz): ada lebih baik 30B atau 15C. Decoding AP (nama yang sudah dikenal atau akhir dari QSO) memberikan sekitar 2 dB ekstra untuk FT8 dan 1.5 sampai 2.6 dB untuk Q65; tidak memasuki ambang pintu karena tidak valid untuk semua QSO. Nilai "mex24 dB" yang sering dibaca untuk FT8 adalah batas dari hubungan WSJT-X atau decoding AP, bukan ambang batas pada 50%. Q65 Q65 Q65 [24] JT65A [22]

## 13. Respon dan waktu data

Setiap perhitungan mengukur waktunya sendiri: GFS profil (jaringan, analisis, istirahat wajib dari 20 s antara batch antara batas Open-Meteo), medan Copernicus GLO-30 (dengan download panel, 15- 30 MB masing-masing, hanya untuk pertama kalinya), perhitungan. Garis Waktu Response meringkas mereka, dalam register baris-baris dimulai dengan TEMPI. Ketika meningkatkan grid, register juga melaporkan ras GFS yang digunakan, ketika menjadi tersedia dan berapa umur data tersebut.

Dari 1.3.2 Anda juga dapat memilih ICON-2I, model Badan Italious Meteo dan Arpae di Italia sekitar 2.2 km, melalui Open- Meteo (model itu tokoh arpae 2i, dua balapan per hari, 3 hari). Ini mencakup hanya Italia dan laut terdekat dan memiliki tingkat yang lebih rendah dari GFS (1000, 925, 850, 500, 500 hPa): karena saluran di ketinggian tidak lebih baik daripada GFS, tetapi jaringan halus menggambarkan baik pantai, pulau dan laut pada 2 m, yaitu saluran penguapan. Variabel bahwa model tidak memiliki (batas struktur, suhu permukaan...) menghapus diri dari permintaan. Dari 1.3.2 sumber otomatis hanya menggunakan NOMADS; Open- Meteo melayani jika NOMADS tidak menanggapi dan untuk kasus sejarah. Dengan "Update by itself box (lightly by fault) prakiraan terbuka: di pembukaan, di setiap GFS ras baru di NOMADS (sekitar 5 jam setelah waktu perlombaan) dan ketika area terlihat keluar untuk lebih dari seperempat dari grid; di sebagian besar upaya setiap 15 menit, tidak pernah dengan kasus sejarah.

Permintaan -Meteo memiliki batas per menit, per jam dan per hari untuk setiap alamat internet. Profil yang diunduh disimpan pada disk (Dati / cache-gfs) untuk setiap ras dan setiap model: dengan ras yang sama, yang berubah setiap 6 jam, poin yang telah diunduh tidak meminta lagi. Dengan sumber otomatis Anda mulai dari NOMADS dan Open-Meteo hanya berfungsi untuk titik hilang; dengan Open-Meteo saja, pada saat atau sehari-hari batas Anda berhenti segera dan mengatakan ketika Anda mencoba lagi. Kasus bersejarah tidak di cache.

## 14. Validasi model

Perkiraan harus dibandingkan dengan koneksi nyata. Catatan perhitungan menyimpan setiap nomor; arsip program menyimpan iklan dan decoding. Untuk 432 dan 1296 MHz, di mana bintik-bintik adalah sedikit, mereka membutuhkan laporan dari operator: yang membuat koneksi, untuk apa waktu, dengan sinyal apa. Bandingkan selama berjam-jam keuntungan yang diharapkan dengan sinyal diukur mengatakan jika ambang batas harus dipindahkan.

Program tes yang digunakan untuk P.452 dan ITM berada dalam folder perangkat kode sumber; kasus tes ITU harus diunduh secara terpisah, karena program tidak mendistribusikan ulang data ITU.

## Sumber

1. NOAA / NCEP, Global Forecast System (GFS), model global pada 0,25 °, empat balapan per hari.
2. Buka -Meteo, prediksi API (buka-meteor com), model gfs seamless, variabel pada tingkat tekanan dan metadata balap.
3. Copernicus DEM GLO-30 (ESA; WorlDEM © DLR E.V. 2010- 2014 e © Airbus Detation and Space GMBH 2018, disediakan sebagai bagian dari Copernicus oleh Uni Eropa dan ESA), 1 detik busur, frame GeoTIFF pada register terbuka Amazon Web Services. Cadangan: NASA / USGS Copernicus GLO- 30 di Terrain Tiles "skadi" AWS.
4. ITUR P.453, Indeks refraf radio: formulanya dan tanggal refractivity, dengan peta saluran digital (Studi Group 3, © ITU, penggunaan pribadi dan non- komersial).
5. B. R. Bean, E. J. Dutton, Radio Meteorology, NBS Monograph 92, 1966: Tabel 6.5 dan 404.
6. ITUR P.452-16, Prosedur Prediksi untuk evaluasi interferensi antara stasiun-stasiun di permukaan Bumi pada frekuensi di atas 0.1 GHz:
7. ITU- R P.834, Efek refraksi troposfir pada penyebaran gelombang radio.
8. ITUR P.525, Kalkulasi perhatian ruang bebas.
9. ITUR P.526, Propagasi oleh diffraction: eq. 31 (cutcheon) dan # 3 (tanah bulat).
10. B. Indermuehle, H. Suzuki, Tropospheric Ducting Prediction berdasarkan GFS Model Data di Inyarrimanha Ilgari Bungara, CSIRO Murchison Radio- astronomi Observatorium, Penerbitan dari Komunitas Astronomical Australia, 2026 (arXiv 2608.12861).
11. D. E. Kerr, Propagation of Short Radio Waves, MIT Radiasi Lab Series vol. 13, 1951: eq. 17 dan 18.
12. G. Hoch DL6WU, "Extremely Long Yagi Antennas", VHF Communications 3 / 1982, p.130 et seq., 1 (diukur 432 dan 1296 MHz menurut panjang boom).
13. ITU- R P.372, Radio noise: galaksi dan buatan kebisingan untuk lingkungan.
14. NOAA / NCEP, NOMADS, filter GRIB dari GFS 0.25 ° time (nomads.ncea.noa.gov); format WMO GRIB2, kompleks kemasan dengan perbedaan spasial.
15. Open- Meteo, Historical Forecast API (model memprediksikan archive dari sekitar 2021).
16. LukiBox, TropoLink, desain rute troposcatter dengan P.617, NBS TN101 dan ITM diapit (GitHub, Apache 2.0 lisensi).
17. ITUR P.617-5, Teknik prediksi Propagasi dan data diperlukan untuk desain sistem transhorizon radiorelay, 2019.
18. RSGB, Buku Panduan VHF / UHF; implementasi DL2FZN (andi- f / troposcatter di GitHub, 2013).
19. WF Moler, D. B. Holden, "penyebaran penyebaran angin troposfir dan sirkuit atmosfer," Journal of Research of the NBS 64D, 1960, doi 10.628 / jres.064.014: sinyal di luar cakrawala (1365 dan 9380 MHz, di laut) dan gerakan vertikal udara.
20. Buku Panduan ARRL 2022 (99a ed.), 194.3- 19.4.4: Cuaca dan penyebaran Troposferical.
21. S. Franke, B. Somerville, J. Taylor, The FT4 dan Protokol Komunikasi FT8, QEX Juli / Agustus 2020.
22. W3SZ, jalur mode lambat digital ( JT65, JT9, QRA64) dan pilihan mode menurut penyebaran, 2019.
23. QST, "Dunia di atas 50 MHz", November 2022: pembukaan 14-15 Agustus 2022 antara Manitoba dan Kansas / Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Quick- Mulai Panduan ke Q65, 3 April 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss Predictions for Tropospherical Communication Circuits, NBS Technical Note 101, 1967 magazine Edition: H0
26. Open-Meteo, Laporan Cuaca Sejarah API (ECMWF ERA5 tinjauan sejak 1940; Layanan Perubahan Iklim Copernicus, CC BY 4.0).
27. I Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), versi 2, NOAA National Centers for Environmental Information, doi 10.7289 / V5X63K0Q (public domain): format data igra2- format-txt dan daftar stasiun.
28. FM-DX Webserver (NoobishSVK dan kolaborator, lisensi GPL-3.0) dan daftar publik server seriver.fmdx. Org.
29. ITUR P.452- 18, Prosedur Prediksi untuk evaluasi interferensi antara stasiun-stasiun di permukaan Bumi pada frekuensi di atas sekitar 0.1 GHz, 2023; tes kasus dari kelompok belajar 3 (validasi contoh), seperti dikumpulkan dalam I. Stesanovic, Py452 (GitHub).
30. NTIA / ITS, Model Terrain Irregular (ITM) 1.2.2, kode referensi dan titik-titik tes kasus (GitHub NTIA / itm).
31. ITU- R M.1371, karakteristik teknis untuk sistem identifikasi otomatis menggunakan pembagian waktu banyak akses dalam VHF frekuensi maritim mobile band.
32. Kystverket (Norwegia Coastal Administration), AIS data terbuka secara langsung, IEC flow 62320- 1 pada 153.44.253.27: 5631, lisensi NLOD.
