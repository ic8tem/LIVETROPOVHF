# Manuel des prévisions

> Traduction automatique par italien: en cas de doute, le guide italien est valide.

L'onglet Prévisions calcule par elle-même la propagation du troposfer: une carte de l'index sur la zone visible et le signal fourni entre sa station et un correspondant. Ce manuel décrit toutes les données, comment elles sont calculées et d'où elles proviennent. Les chiffres entre crochets renvoient aux sources en bas; dans le programme, chaque donnée des résultats a une bande dessinée (simbolo i) avec la même source et la référence au paragraphe.

## 1. Ce qu'il fait et ce qu'il fait

La prédiction des profils verticaux de température et d'humidité du modèle GFS [1, 2] dérive la réactivité de la couche d'air par couche et évalue la quantité de gains de signal par rapport à une atmosphère normale. Sur le chemin ajoute le sol réel (Copernicus GLO-30 [3]), la diffraction, le troposcatter, les conduits et le bruit du récepteur.

Ce n'est pas une mesure: c'est une estimation faite sur un modèle météorologique avec des niveaux éloignés de centaines de mètres. Il sert à comparer les situations (aujourd'hui mieux qu'hier, 70 cm mieux que 2 m, ce traitement mieux que cela), pas pour garantir une connexion. Le paragraphe 14 explique comment recueillir des éléments de preuve pour les valider.


> "L'interdiction ne peut pas être généralisée, mais étudiée par rapport à la morphologie locale."
> — Volker Grassmann, DF5AI, rapportée par Flavio Egano, IK3XTV (Propagation sur 2 mètres)

C'est le principe qui guide le calcul point-point: chaque itinéraire est calculé sur son sol, avec ses horizons, sa mer et ses reliefs; la carte donne l'image générale, traite la réponse.

## 2. Commandes linguistiques

- Bande: 144, 222, 432, 1296 ou 2320 MHz (222 et 2320 à partir de 1.5.0). La carte et le calcul utilisent la bande choisie. Les 222 MHz sont une bande de la seule Région 2 (Amérique). Sur 2320 MHz, le gain d'antenne est celui d'un yagi aussi longtemps que le boom indiqué (formule DL6WU): pour une parabole vous mettez le boom qui donne le même gain.
- Maintenant: le curseur déplace la prévision à partir de maintenant jusqu'à 72 heures d'avance, dans les 3 heures.
- Mettre à jour les prévisions (zone visible): télécharger les profils GFS sur une grille d'au plus 240 points couvrant la carte visible. La hauteur de la grille (0,5° ou plus) dépend du grossissement.
- Arrêt: interrompre un téléchargement ou un calcul.
- Détails à afficher (à droite de la carte): trois niveaux, Essentiel, normal et complet, allumez un groupe de boîtes; chaque boîte peut ensuite changer à la main. Les boîtes sont en trois groupes:
  - Sur la carte: isolinee del Gain, aussi 3-7 dB (rétractation), isobare, inversion thermique, signes météorologiques S ↑, gain/pression de corrélation, zone de vue directe (paragraphes 4, 5, 7 et 9 bis). Les couleurs restent toujours.
  - Dans le calcul du signal: toutes les lignes du calcul, profil Terre plat, journal de calcul et journal de fichier détaillé.
  - Corrections et données en direct: corrections météorologiques (Misme, subsidence), contraste air-mer, temps en profondeur (ICON/AROME, METAR), probabilité de gain de gain (prova), médias avec des taches (corridoi), APRS 2 m sauts et LoRa, au-delà de la montagne sans pertes (paragraphes 4 bis, 9 bis, 9 quater, 9 quinquies, 9 sexies et 10 bis).
  - Retenues essentielles seulement les isolinées, la météo et les corrections médias avec des spots; Normal ajoute isobare, inversion, signes météorologiques, vue directe, terre plate, air-mer et APRS; Complete l'allume. Le niveau ne change que ce que vous voyez et quelles corrections entrent: les calculs restent les mêmes.
- Source de données et cas historique: d'où viennent les profils et quel jour vous regardez (paragraphes 3 bis et 3 ter).
- Ma station et le correspondant: localisateur, antennes, puissance, câbles, bruit (paragraphes 7 et 12).
- Calculer le signal et le couvercle en optique: les deux calculs au sol (paragraphes 8-13).
- Log des calculs: chaque étape avec les nombres utilisés, également dans le fichier Data/ forecast-calcoli.log.

## 3. Des données GFS au profil

Pour chaque point de la grille et chaque heure, nous lisons la pression sur le sol, la température et l'humidité à 2 m, le vent à 10 m, la hauteur de la couche limite, le CAPE et la température et l'humidité par rapport à 1000, 975, 950, 925, 900, 850, 800, 700, 600 et 500 hPa. À partir de 1.3.0 vous pouvez également lire le vent à 850 hPa et la vitesse verticale à 850 et 700 hPa (paragraphe 9 bis).

Les niveaux sont calculés avec la formule ipsométrique et la température virtuelle; les niveaux sous le sol sont rares. Pour chaque niveau:

- N = 77,6/T · (P + 4810·e/T), avec T en kelvin, P et en hPa, et par la pression de saturation de l'UIT-R P.453-14, eq. 9, avec le facteur de correction EF (recommandé sur le texte officiel) [4].
- M = N + 157·h, avec h en km: la réactivité modifiée. Là où M monte, il y a un conduit.

## 3 bis. Source des données

Le menu Source de données choisit d'où proviennent les profils:

- Automatique (recommandé): GFS d'abord de NOMADS [14], le service NOAA qui distribue le modèle: pour chaque moment le programme demande deux découpes de la zone au format GRIB2 et les lit de lui-même; NOMADS n'a pas de limite quotidienne, seulement une par minute que le programme respecte. Avec des grilles larges (de 0,5° à jusqu'à) utilisez des fichiers à 0,5° ou 1er toutes les 3 heures, beaucoup plus léger. Les points que NOMADS ne donne pas, ou tous si NOMADS ne répond pas, demandez Open-Meteo [2]. Les deux sources donnent le même modèle et la même course, de sorte que vous pouvez mélanger dans la même grille.
- GFS de Open-Meteo: seulement Open-Meteo, comme dans 1.2 (à la limite par minute est attendue).
- GFS de NOAA NOMADS: seulement NOMADS. Plus lentement à télécharger (deux fichiers par heure, une demi-seconde entre une requête et l'autre pour ne pas dépasser la limite NOAA), mais ne consomme pas la limite Open-Meteo.
- ICON-EU (DWD) et ECMWF IFS 0,25°, d'Open-Meteo: modèles autres que le GFS, qui s'appliquent sur toute la grille et pour les itinéraires. Ils ne se mélangent pas avec le GFS: comparer deux modèles en même temps est une façon simple de voir comment la prévision est incertaine. ICON-UE couvre uniquement l'Europe; ECMWF n'a pas tous les niveaux de pression GFS (les niveaux manquants sautent) et peut ne pas avoir la couche limite.

La source utilisée est écrite dans la ligne d'état et dans la première ligne des résultats (Source de données), avec combien de points proviennent de chaque service et combien proviennent du cache. Le cache disque est séparé par le modèle.

## 3 ter. Cas historiques

Le menu Historical Case examine une ouverture documentée avec l'archive Open-Meteo [15] GFS prévisions: la carte se déplace vers la zone de l'affaire, la bande se définit et le curseur d'heure part du premier jour de l'affaire. En appuyant sur Mise à jour des prévisions vous téléchargez les profils de ces jours; le calcul du signal fonctionne comme pour les prévisions actuelles. Il sert à comparer le modèle avec ce qui s'est réellement passé.

Le premier cas est celui du 14 au 15 août 2022 raconté dans QST (novembre 2022, « Le monde au-dessus de 50 MHz » [23]): une ouverture sous haute pression entre le Manitoba et le Kansas/Missouri, de 144 à 1296 MHz presque tous dans FT8, avec le record canadien à 10 GHz de 1228,56 km dans Q65 et des signaux jusqu'à 1941 km. La seconde est l'ouverture entre le 29 décembre 2021 et le 2 janvier 2022 sur la Tyrrhénienne et la Méditerranée occidentale à 144 MHz, à partir des rapports de IC8TEM: premières ouvertures sur 29 (jusqu'à 737 km), plus larges sur 31 ( IT9GSF – EB5EA 1217 km), grande ouverture le 1er janvier entre l'Italie, la Sicile et l'Espagne. Pour les cas plus anciens (p. ex. septembre 2000), les archives Open-Meteo ne contiennent aucune donnée. Dans l'archive manque la hauteur du calque limite: là sa correction ne s'applique pas.

## 4. Indice et couleurs

Pour chaque couche entre deux niveaux, le programme compare la chute de N avec les seuils du tableau 6.5 de Bean et Dutton [5]: par exemple entre 1000 et 850 hPa une diminution jusqu'à 60 N/km est normale, plus de 100 N/km est super-réfraction. Une couche super-réfractive vaut de 10 à 15 dB de gain; un conduit qui piège la bande de 20 à 25 dB, selon le déficit de M. Vent fort au sol, couche limite élevée et CAPE élevée réduisent le gain, parce qu'ils enlèvent ou brisent les couches [5, § 4.4].

La couleur est le gain estimé en dB, avec une échelle fixe égale dans tous les thèmes:

| Gain | Couleur | Signification |
| Moins de 7 dB | Personne. | atmosphère presque normale |
| 7-10 dB | bleu | gradient par rapport à la normale |
| 10-13 dB | vert | couche super-réfractive |
| 13-16 dB | jaune | couche forte, mais sans conduit pour bande |
| 16-18.5 dB | orange | couche très forte ou conduit trop mince |
| 18,5-21 dB | rouge | Bande de piégeage des conduits |
| à partir de 21 dB | Pourpre | Voie forte et profonde |

Avec la boîte d'affichage aussi 3-7 dB zones entre 3 et 7 dB, où quelque chose se forme mais reste sous l'échelle, vous pouvez voir avec une légère restriction grise; les couleurs ne changent pas. Un panneau pointillé délimite la zone couverte par ses propres prévisions et montre le gain visible maximum: si sous 7 dB la carte reste sans couleurs parce que l'atmosphère est presque normale, pas parce que les données sont manquantes. Lors du téléchargement d'un nouveau clic sur les prévisions de mise à jour ne l'interrompt pas; pour l'arrêter il y a Stop.

Les couleurs sont opaques à 82%, donc le fond du thème les change. La grille de localisation et les noms carrés sont conçus sur les couleurs. Lorsque votre prédiction n'est pas là mais Hepburn ou F5LEN donner 5 cartes d'échecs ou plus apparaissent avec la couleur de cette source.

La carte juge tout seul. Le calcul du signal contrôle plutôt que la couche est continue le long de la route (paragraphe 9): une route qui traverse très jaune peut donner moins que la carte vous fait penser.

## 4 bis. Prévisions moyennes pour les publicités: corridors (à partir du 1.3.3)

Critères de l'auteur: un lien à lui seul ne doit jamais dessiner un conduit. Une réception isolée et courte peut être la dispersion d'un plan de transit (le paquet APRS est très court), une ouverture de quelques minutes ou une erreur, et donner "drop-conduct" ils trompent. Le programme reconnaît un corridor lorsque, dans la même bande:

- au moins 3 paires de stations indépendantes (pas de station partagée) travaillent sur des routes d'au moins 300 km;
- les itinéraires sont parallèles: azimut à ±15°, points moyens à moins de 150 km de l'axe commun;
- toutes au cours des 30 dernières minutes, le faisceau répétant à une distance d'au moins 10 minutes (persistance);
- pour l'ARS, un saut ne compte que si le même saut est répété;
- à partir de 1.3.4, les itinéraires de plus de 1500 km ne sont comptés que si le faisceau provient d'au moins deux sources différentes (par exemple PSKReporter et un amas): d'une source unique, à ces distances en 2 m, sont plus souvent EME, météorites dispersant ou mal localisés que tropo.
- à partir de 1.3.4, ils ne comptent pas les stations "aux rayons": qui dans la dernière heure a au moins 5 correspondants sur 1000 km répartis sur un ventilateur d'au moins 150°. En 2 m le trope est directionnel; un récepteur qui "libre" ensemble Israël, Portugal, Angleterre et Italie de 2000 à 3700 km, souvent avec des signaux positifs, a presque certainement la fréquence mal configurée. Dans les archives 17–22/11/2026 I5MZY 72% des logements en 2 m sur 1000 km provenaient de stations; le 22/11 à 10:53 UTC étaient OH6HLH, OZ1ITS, F4LUK, OM8ABC et SP2JLR, et avec le filtre le corridor le plus long descend de 2175 km (régole 1.3.3) à 615 km.

Sources: spots de regroupement (pas ceux marqués AS/ACS), PSKReporter via MQTT, leurs QSO et WSJT-X/JTDX/MSHV, et sauts APRS en 2 m et en LoRa 433/868 MHz.

2 m et LoRa. Le programme en lecture seule APRS-IS (rotation. aprs2.net, filtre sur l'Europe) et extrait des sauts radio entre stations connues (sorgente → digipeater → IGate), comme la carte VHF de DXView et APRS PropView (RF-YVY, Apache 2.0). Trois bandes valent: 2 m, LoRa 433 MHz (correspondants de bande 432) et LoRa 868 MHz (corridoi qui compte pour 1296: un conduit qui apporte les 868 MHz aussi les fréquences les plus élevées). La bande vient de la LoRa tocall (liste aprs-deviceid) et des fréquences ou des mots dans le commentaire; un saut n'est valable qu'entre deux stations de la même bande.

Le point délicat est les répéteurs actifs: un signal reçu à 500 km peut être obtenu avec deux ou trois relais digipeater. Un saut ne compte donc que s'il se situe entre deux émetteurs réels et consécutifs:

- le chemin doit être tracé: chaque digipeater qui a retransmis a mis son nom, et le saut est mesuré entre un et le suivant; un alias utilisé sans nominatif (WIDE1*, WIDE2*, alias régional) brise la chaîne et ce tronçon ne compte pas;
- retransmissions cachées: le programme rappelle le chemin que chaque source demande habituellement (par exemple WIDE2-2). Si un paquet est livré avec un saut en moins (WIDE2-1) et qu'aucun nominatif ne l'explique, un digipeater l'a retransmis sans suivi et le paquet est jeté; les sources jamais vues auparavant ne comptent pas;
- digipeater au milieu de la route: si entre les deux stations, plus ou moins sur la route, il y a un digipeater de la même bande active dans les trois dernières heures, le saut est rejeté, car il aurait pu être retransmis (c'est surtout pour le digipeater LoRa qui retransmet sans changer le chemin);
- les paquets non radio (qAC, qAX, TCPIP), ceux exploités par Internet à partir d'un IGate (tiers), HF et différentes fréquences, les stations à une altitude de plus de 1500 m (palloni, avion) et saute sur 1500 km.

Effet sur la carte (à partir du 1.3.4). Elle n'attire que la zone où le minimum est garanti: une bande de ±60 km autour de la partie centrale de chaque route (de 15 à 85 % de sa longueur), pas sur les stations aux extrémités, où le conduit peut ne pas être là. Les bandes de tous les couloirs sont tracées ensemble, dans une couleur neutre (le texte) et semi-transparente: les chevauchements ne sont pas ajoutés, et la couleur n'est pas confondue avec le pourpre de l'échelle (21 dB et au-delà). Les étiquettes (caractères, distance moyenne, gain minimum) sont scannées l'une avec l'autre; en passant avec la souris sur une étiquette apparaissent les itinéraires du couloir.

Dans la région, et seulement à proximité de l'heure actuelle (± 90 minutes), les prévisions ne sont pas inférieures à un minimum. Le raisonnement est: si les stations passent vraiment, la propagation est là, quoi que le modèle météorologique dit.

Parce que les routes courtes valent peu (à partir de 1.3.4). En 2 m, entre 300 et 600 km, deux bonnes stations (une centaine de watts, antennes, FT8 ou CW) relient presque tous les jours même à l'atmosphère normale, pour le troposcatter: le signal diffusé par les petites irrégularités de l'air dans le volume commun des deux faisceaux. Trois ou quatre spots à 500 km disent que la bande fonctionne comme d'habitude, et non qu'il y a une ouverture: GEKO Magazine n. 69 ( IU3QEZ) estime pour le troposcatter avec 2×10 éléments fluides d'environ 440 km dans SSB QRP, 510 km dans SSB avec 50 W, 600 km dans CW QRP et 640 km dans SSB avec 500 W (sources, onze tours). Seulement plus de 600 à 700 km le troposcatter n'est plus suffisant et une série de connexions parallèles indique vraiment un conduit ou une couche. Jusqu'à 13,3 un corridor de 450 à 600 km a augmenté les prévisions à 9–12 dB, et la carte a montré une amélioration qui n'était pas là.

La valeur de départ va alors avec la distance moyenne des itinéraires:

- jusqu'à 400 km: 3 dB;
- de 400 à 700 km: sel linéaire de 3 à 10 dB (500 km → 5,4 dB; 600 km → 7,7 dB);
- de 700 à 900 km: de 10 à 16 dB; plus de 900 km restent à 16 dB.

Sous le 7 dB, c'est-à-dire sous le début de l'échelle, le minimum reste que: le couloir est dessiné avec son étiquette, on voit que la bande fonctionne, mais les couleurs de la carte ne changent pas (avec la case Afficher aussi 3-7 dB le détachement gris apparaît). Au-dessus de 7 dB la valeur est pesée, moitié et moitié, avec le nombre d'itinéraires indépendants (3 routes → 0,25; 6 ou plus → 1) et avec le S/N médian des relations (−20 dB → 0,5; 0 dB ou plus → 1; non connu, comme dans les taches des amas, → 0,75), à partir de 7 dB.

La distance minimale reste de 300 km: le porter à 500 km aurait également enlevé les vraies ouvertures à courte portée (par exemple un conduit sur le Tyrrhénien à 400 km, qui est reconnu par les prévisions météorologiques et des signaux très forts plus que de la seule distance). Dans l'archive I5MZY, le 22/11/2026 à 10:53 UTC, avec cette règle et le filtre à rayons les plus longs couloirs étaient 615 km (7,7 dB) et 540 km (6,3 dB); avec les règles de 1.3.3 il a atteint 2175 km et 16 dB.

Jusqu'à 1.3.3 le minimum était valable sur tout le rectangle du couloir et dépendait seulement de la distance (de 10 dB à 300 km à 16 dB à 900 km): avec de nombreux longs couloirs ensemble (par exemple 22/11/2026, douze couloirs jusqu'à 2620 km) a soulevé presque toute l'Europe à 16 dB.

Les courbes de gain ne dessinent plus «gocce»: les petites îles de 220 km dans les deux directions restent colorées mais sans courbe fermée, à moins qu'un corridor ne les confirme. Elle s'éteint avec la "Prévision médiée par les spots".

## 4 ter. Capteurs en direct: serveur web FM-DX et récepteur AIS (à partir de 1.4)

Deux autres sources d'observations réelles, qui entrent dans les couloirs de la bande de 2 m et le jugement de fiabilité (§ 10 septies). Ils s'allument et s'éteignent dans l'onglet Détails.

Webserver FM-DX. De nombreux amateurs de réception à distance en FM (88–108 MHz) maintiennent un récepteur connecté à Internet avec le programme gratuit FM-DX Webserver (GPL-3.0); la liste publique est servers.fmdx.org [28]. Chaque serveur indique, sur la page /api, la fréquence d'écoute, le signal en dBf et, s'il décode le RDS, l'émetteur reconnu par sa base de données. Le programme:

- Téléchargez la liste toutes les 30 minutes et gardez les 60 serveurs en ligne les plus proches à moins de 1500 km de QTH;
- les interroge une à la fois, répartie sur 3 minutes, avec un temps maximum de 8 secondes (aucun serveur ne reçoit plus d'une requête toutes les 3 minutes);
- garde une réception lorsque l'émetteur est de 150 km ou plus et que le signal est d'au moins 10 dBf; la position de l'émetteur est dérivée de celle du serveur, de l'azimut et de la distance.

La bande FM est inférieure à 2 m, et les canaux qui la transportent ne transportent pas toujours la 144 MHz; mais une réception FM à 300-600 km en dehors de l'horizon est presque toujours tropo (ou, en été, E sporadique, qu'à 100 MHz vient sur 900 km: pour cela au-delà de 1500 km la règle des corridors demande deux sources différentes, § 4 bis). Sur la carte les réceptions sont des lignes violettes "FM n km"; dans la barre de statut le compte, avec la liste dans la bande dessinée.

AIS de votre récepteur. Les navires transmettent leur position à 161,975 et 162,025 MHz (UIT-R M.1371 [31]), presque la même fréquence que 2 m. Un récepteur AIS (AIS-catcher, rtl-ais, un récepteur dédié) qui transmet les phrases NMEA! AIVDM en UDP sur le port 10110 transforme chaque navire en capteur de conduit: le programme décode les messages de position (types 1, 2, 3, 4, 18, 19 et 21, même sur plusieurs fragments) et compare la distance avec l'horizon radio normal

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

avec la hauteur de l'antenne du navire estimée à partir du type (20 m pour les cargos, 30 m pour les passagers, 6 m pour la pêche et le plaisir, 10 m pour les autres) et celle de l'antenne de l'ensemble récepteur (base 10 m). Un bateau plus de 1,5 fois l'horizon et plus de 50 km est une réception par conduit: il apparaît sur la carte comme une ligne bleue de la QTH avec un rugissement «AIS n km». C'est la même idée que l'étude CSIRO [10], qui a utilisé les réceptions AIS de 162 MHz pour vérifier la prédiction des pipelines GFS. Il est éteint de base: il sert un récepteur approprié.

AIS des stations côtières norvégiennes. Ceux qui n'ont pas de récepteur peuvent utiliser le flux ouvert de la Norwegian Coastal Administration (Kystverket [32], licence NLOD, sans enregistrement): les phrases brutes de plus de 50 stations de base le long de la côte, seulement réception du sol (le satellite est dans la partie fermée du réseau). Le programme rejette les messages retransmis par les répéteurs (indicateur de répétition différent de zéro) et apprend l'emplacement des stations de base à partir de leurs messages de type 4. Si l'expression porte l'identité de la station de réception, la distance est mesurée à partir de celle-ci; autrement, à partir de la station de base la plus proche du navire, qui est une limite inférieure sécuritaire: qui a reçu le navire était au moins cette distance. Avec l'antenne des bases estimée à 300 m (beaucoup sont en hauteur), un navire de plus de 150 km et plus de 1,5 fois l'horizon est une réception par conduit; les paires base-bateau entrent dans les couloirs comme les autres sources. Couvrez la mer du Nord et la mer de Norvège; pour la Méditerranée il n'y a pas de source ouverte avec le récepteur connu. Il est éteint parce que c'est un débit continu d'environ 3 kB/s.

## 5. Lignes optionnelles et comparaison avec la pression et l'inversion

Courbes de gain: lignes à 7, 10, 13, 16, 18,5 et 21 dB, les bords de l'échelle, tracés sur le champ lissés avec la méthode des carrés de marche, avec l'étiquette en dB.

Isobare: pression au niveau de la mer tous les 4 hPa du même GFS, à l'heure de prévision, avec les centres H et L.

Inversion thermique: courbes recouvertes de la quantité d'air à 925 ou 850 hPa est plus chaude que celle à 2 m, à +1, +3, +5 et +8 °C.

Sous les contrôles une ligne donne l'accord de gain avec la pression et avec l'inverse sur la zone visible: le coefficient de corrélation de Pearson, de −1 à +1. Les conduits naissent souvent dans les anticyclones (l'air qui tombe chauffe et forme l'inverse), donc un accord positif avec la pression est normal; mais dans le même anticyclone, le gain change beaucoup entre la mer, la côte et les montagnes. L'inverse seul ne suffit pas: plier les ondes seulement si au-dessus de l'air est également sèche [5]. La ligne sert à voir, maintenant pour l'instant, qui des deux meilleurs explique les zones colorées. La même comparaison est écrite dans le registre.

## 6. Pipelines potentielles: double calcul

Les niveaux de GFS varient de 200 à 1000 m: une inversion fine est répandue et le modèle ne voit pas le conduit. Si, entre deux niveaux, la diminution de N dépasse la normale (40 N/km), l'air est stable ( gradient thermique inférieur à 3 K/km) et plus sec (rapport d'humidité spécifique inférieur à 0,8), le programme considère un conduit potentiel et le calcule de deux façons:

- Calcul A: toute la chute de l'excédent concentré de 50 m.
- Calcul B: la même diminution répartie sur l'épaisseur typique des pipelines de cette zone, tirée des cartes climatiques de l'UIT-R P.453 [4] (sol ou hauteur).

Pour le déficit et pour la longueur d'onde maximale piégée, la valeur la plus basse est retenue: c'est une estimation prudente.

Les données de l'UIT-R P.453 sont © UIT et peuvent être utilisées à des fins personnelles et non commerciales en citant la source, mais ne peuvent pas être redistribuées: pour cette raison, elles ne sont pas dans le paquet programme. Pour activer le calcul B, il suffit de télécharger les cartes P.453 de l'UIT dans l'onglet: le programme, après avoir montré les conditions d'utilisation, télécharger l'archive des pipelines du site de l'UIT (levelated and surface duct.zip) pour l'usage personnel de l'utilisateur, extraire les fichiers dans Data/ P453 et activer le calcul sans redémarrer. Alternativement, ils téléchargent à partir de la page de produit numérique du Groupe d'étude 3 de l'UIT-R (itu.int, Groupe d'étude 3 de l'UIT-R, Produits numériques, P.453, Données de surface et données de conduit élevées) et mettent les sept fichiers S OCCUR. TXT, S THICK. TXT, ça va. TXT, E OCCUR. TXT, base E. TXT, E THICK. TXT et E STREEN. TXT dans le dossier Data/ P453 à côté du programme, puis redémarrer. Sans les fichiers, le programme utilise seulement le calcul A et l'écrit dans l'onglet et dans le registre. Le rapport entre le déficit A et l'intensité typique P.453 est anomalie: combien de fois le pipeline actuel est plus fort que la normale.

## 7. Stations et points de repère

Le propriétaire peut avoir 4, 6, 8 ou 10 caractères. Avec 8 ou 10 caractères, la position est précise et la part du sol provient de Copernic GLO-30: la hauteur de l'antenne est suffisante du sol. Avec 4 ou 6 caractères le carré est trop grand: il vaut mieux écrire le quota de l'antenne sur la mer; si le programme reste 0 l'estimation avec le sol SRTM au centre du carré plus la hauteur du sol et le signale dans les résultats. Pour la hauteur par défaut correspondante est de 3 m du sol; avec l'altitude sur la mer 0 le sol SRTM est utilisé plus la hauteur.

## 8. Terre, diffraction et troposcatter

Le profil de l'itinéraire est échantillonné sur Copernic GLO-30 tous les 30 m (plus de 120 km de large). L'équivalent du rayon de la Terre est k = 157/(157 + ΔN), avec ΔN le déclin de N au premier km des profils GFS le long de la route [6, 7].

Reliefs proches des stations (à partir de 1.3.2, critère de l'auteur). P.452 paie l'angle d'horizon linéairement, 0.573 dB par mrad: un relief de quelques dizaines de mètres à quelques centaines de mètres de l'antenne coûte des dizaines de dB, beaucoup plus que ce qui est observé. Pour cette raison, les reliefs à moins de 20 km de chaque station peuvent s'additionner jusqu'à 6 dB: l'angle d'horizon qui leur est dû est limité à celui des reliefs les plus éloignés plus 10,5 mrad. Il est valable pour votre station et pour le correspondant. La ligne «Near reliefs» indique combien de dBs ont décollé.

Source des terres (à partir de 1.3.2). Les quotas proviennent de Copernicus DEM GLO-30 [3]: 1 seconde arc, la mer est 0 et la côte est claire. Jusqu'au 1.3.1, le programme utilisait les Tuiles de terrain "skadi" de AWS. Près de la côte, ces places mélangent la SSRTM avec des données de fond à basse résolution et diffusent la part de l'île sur la mer: autour de Capri elles créent un anneau fantôme de 80 à 100 m entre 0,5 et 1 km de la côte. Le 21 novembre 2026, IC8TEM a signalé un horizon inexistant au nord-ouest; la comparaison point par point avec Copernicus l'a confirmé (94 m en mer au nord-ouest de Marina Grande contre 0). Ce faux horizon, de +2,6°, coûte environ 26 dB de troposcatter aux stations côtières. Les panneaux skadi restent seulement comme réserve lorsque Copernicus ne répond pas. Les cadres de Copernicus pèsent de 15 à 30 Mo et ne déchargent qu'une seule fois; ceux de la mer seulement n'existent pas et sont 0.

- Espace libre: Lfs = 92,44 + 20 log f(GHz) + 20 log d(km) [8].
- Diffraction: méthode de Bullington sur le profil réel plus UIT-R P.452-16 § 4.2 [6] delta-Bullington correction des terres sphériques, avec UIT-R P.526 [9] perte sphérique.
- Première zone Fresnel: rayon √(λ·d1·d2/d); libre si le sol laisse au moins 0,6 du rayon. Pour chaque obstacle, vous verrez le paramètre v et la perte J(ν) du bord du couteau [9].
- Dans la conception du profil le rayon direct est vert en vue optique et rouge s'il passe sous le sol ou sous la courbure de la terre; les points rouges sont les obstacles qui envahissent la 1ère zone de Fresnel (ligne travio). Sur la mer, le point rouge à 0 m d'altitude n'est pas une montagne: c'est la mer qui monte pour la courbure. Passer avec la souris sur le rayon ou sur un point apparaît une bande dessinée avec explication et des valeurs.
- Lorsqu'un relief près de l'antenne ferme la direction (par exemple un horizon de dizaines de degrés), la diffraction et le troposcatter donnent des pertes de centaines de dB: au-dessus de 300 dB le programme écrit "> 300 dB" et "direction fermée par un obstacle voisin", le signal "<−230 dB" et les rapports S/N "−60 dB". Dans ce cas, il est conseillé d'examiner «usine recommandée» et «Via monte».
- Troposcatter: ITU-R P.452-16 eq. 45 à 50% du temps [6], avec une distance angulaire des horizons et N0 des profils.
- Sans tropo: somme des pouvoirs de diffraction et de troposcatter, jamais sous l'espace libre.

## 8 bis. Troposcatter: quatre modèles et incertitude

À côté de P.452, le programme calcule le troposcatter avec trois autres modèles, tout comme le programme TropoLink [16], et montre leur différence comme incertitude:

- NBS TN101 § 9 [25] (à partir de 1.3.5), médiane: L = 30 log f − 20 log d + F(γd) − F0 + H0 + Lgp. F(γd) est la fonction d'atténuation de l'annexe III dans ses formes analytiques (Ns 301) avec la correction pour Ns, H0 la fonction de gain de fréquence de § 9,2: à 144 MHz, avec des antennes basses en longueur d'onde, la réflexion du sol efface partiellement le champ dans la partie inférieure du volume commun et la perte de sel de 3 à 10 dB. Ns est celui des profils GFS de l'heure, les horizons et les hauteurs effectifs proviennent du profil Copernic, Lgp = 0,07·e^(0,055(Gt+Gr))) est la perte de couplage d'ouverture. C'est la même forme que l'IMT utilise dans son intérieur, mais avec la réactivité d'aujourd'hui au lieu de celle du climat. Il teste sur des sections plates à 144 MHz avec des antennes à 20 m: dans les 2–4 dB de ITM entre 150 et 900 km et environ 2 dB dans la forme simplifiée 9,2b de TN101, qui n'a pas H0.

- UIT-R P.617-5 [17], médiane: L = F + 22 log f + 35 log Φ + 17 log d + Lc, avec f en MHz, Φ en mrad, d en km, F = 0,18· N0 ·e^(−hs/7,35) − 0,23·ΔN et Lc = 0,07·e^(0,055(Gt+Gr)). Habituellement, N0 et ΔN sont tirés des cartes climatiques de l'UIT; ici, nous utilisons chaque heure les profils GFS ( N0 ·e^(-hs/7,35) est la réactivité au sol, ΔN le déclin au premier km), ainsi aussi le troposcatter suit le temps.
- RSGB VHF/UHF Manuel Formule, DL2FZN [18]: L = Lfs + 24,44 + 4 283 ln f + 0,06656 d. La pente avec la distance est presque égale à celle de PROPBER (0,067 dB/km).

Volume commun (à partir de 1.3.1): c'est le point où les rayons des deux stations se rencontrent, chacune inclinée à son angle d'horizon, sur une Terre de rayon équivalent ae = k·6371 km. A partir du TX on obtient la distance x = (hRX − hTX + d·γr + d2/(2·ae)) / φ, avec d/ae + φt + φr. Avec des horizons plats et des antennes à la même altitude, la base vaut d2/(8·ae): environ 1,3 km à 300 km, 3,7 km à 500 km, 9,4 km à 800 km. Plus le volume est élevé, plus l'air est sec et rare et moins il s'étend: pour cette raison plus de 800 à 1000 km le troposcatter s'épuise. Dans les résultats sont la part et la position de la base, la réactivité, le gradient et l'humidité du GFS à cette altitude, et la distance équivalente de Bray (QST, novembre 1961): chaque degré d'horizon dans plus ou moins 111 km. Référence: présentation « Over the horizon in VHF » par IU3QEZ (GEKO Magazine n. 69).

La ligne Troposcatter, d'autres modèles montrent les deux pertes et l'incertitude comme la moitié de la différence entre le modèle le plus optimiste et le plus pessimiste. Ce ne sont que des comparaisons: la perte sans tropo reste celle de P.452.

## 8 ter. l'après-midi sur les reliefs (à partir de 1.3.4)

IK3XTV, de Thiene ( JN55, avec les Alpes à 10 km), travaille en été après-midi dans le sud de l'Allemagne à 400-500 km, sans visuels, avec des signaux forts mais avec une évanescence rapide et profonde; l'auteur les attribuait aux "cellules convectifs alignées comme un train lent". L'observation est confirmée; l'explication adoptée dans le programme est une autre, physiquement plus solide.

L'après-midi, le soleil remue l'air au-dessus des reliefs et la couche limite atteint 2–3 km. À son sommet l'air humide en dessous rencontre l'air sec au-dessus: là la turbulence de l'indice de réfraction (la taille qui gouverne le troposcatter) est maximale. Lorsque ce sommet atteint le volume commun de la route, qui sur 400–500 km est d'environ 2–3 km, le troposcatter est renforcé. Cela explique l'heure de l'après-midi, la haute pression (cylindrique silencieuse, chauffage fort) et l'évanescence rapide, typique de la diffusion et non des conduits. Les cellules convectives n'agissent pas comme des lentilles: elles produisent des turbulences, et c'est la turbulence au sommet de la couche rééditée qui propage le signal.

Conséquences pour la lecture des prévisions:

- sur la terre le premier après-midi est le pire moment pour les canaux bas et les couches, mais pas pour le troposcatter au-delà des montagnes: les deux choses sont lues séparément;
- le programme a déjà les deux données qui servent, la hauteur de la couche limite fournie par le modèle et la part du volume commun de la route (registre "Volume commun" dans les résultats): quand ils sont proches, une route de montagne de l'après-midi peut aller mieux que le calcul dans l'atmosphère normale;
- à partir de 1.3.4 le calcul point-point prend en compte: si le volume commun est sur la terre, le long de la route il y a des reliefs d'au moins 800 m, le soleil est de plus de 15° et la couche limite dépasse 800 m, et le sommet de la couche remodelant (taux de sol modèle + hauteur limite de la couche) est à moins de 500 m de la base du volume commun, le troposcatter gagne 3 dB; entre 500 et 1000 m le gain linéaire tombe à zéro. La ligne "Troposcatter après-midi". Avec la neige le long de la route (au moins 10 cm sur le sol selon le modèle, la profondeur de neige variable de Open-Meteo ou SNOD du GFS de NOMADS) le renfort ne s'applique pas: sur la neige le sol reste froid et la couche reformée ne pousse pas. La valeur de 3 dB est temporaire et doit être calibrée avec des connexions réelles; elle s'éteint avec des corrections météorologiques.

Sources: observations de F. Egano IK3XTV (Radio Rivista e www.qsl.net/ik3xtv, «Propagazione sulle 2 metri», «Celle convettive», «Troposcatter sur les Alpes», sources § 13.

## 9. La couche fondatrice le long de la route

C'est le cœur du calcul du signal. Le long de la route, les profils GFS sont pris tous les environ 25 km. Pour chaque couche de pression, l'étirement le plus long dans lequel la même couche est présente sur des points consécutifs; compter comme conduit seulement les couches épaisses au moins 40 m [10]. Ils mesurent:

- continuité: de quel km à quel km, et la fraction de la route;
- le haut et la base, et l'inclinaison en m/km;
- sol à l'intérieur de la couche: le km où les montagnes s'élèvent au-dessus de la base;
- terrain couvert: sur la mer le conduit est presque toujours, décide le tronçon de terrain [10]. Si le terrain dépasse 10 % de la route, la fraction utilisée est le minimum entre la continuité et le couvert terrestre.

Le gain de trompe est le gain de la couche pour la fraction utilisée. Si plus de la moitié des profils sont sous-réfractifs, le gain est négatif.

## 9 bis. Corrections météorologiques: stabilité, subsidence, grève

A partir de 1.3.0 le profil donne également trois informations météorologiques, qui peuvent être vus dans le registre (régister la «stabilité (Misme)»), dans la ligne Meteo le long de la route des résultats et, avec la boîte Segni meteo, sur la carte.

- Stabilité du misme [5, chapitre 6]. Misme lie le champ au-delà de l'horizon à un paramètre composé: M = a· (âge − 40 + b·ΔW), avec a = 0,5 dB par N/km, le gradient équivalent et la stabilité thermique ΔW, les travaux pour élever l'air de 1 km. Le programme calcule ΔW = g·γ(-------)/-0 dz entre le sol et 1 km au-dessus, avec une température potentielle de -; l'atmosphère standard est d'environ 56 J/kg. Le terme ajouté au gain est de 0,07 dB pour J/kg au-delà de la norme, limité entre −4 et +6 dB, et compte seulement là où aucun conduit ne piège la bande (le gradient est déjà dans l'indice Bean et Dutton). L'étalonnage est temporaire: il doit être vérifié avec les rapports (par. 14).
- Subsidence et vol en montée [19]. Moler et Holden, sur des routes allant de 125 à 305 km jusqu'à la mer à 1365 et 9380 MHz, ont trouvé le signal le plus élevé d'environ 2,5 dB en moyenne avec l'air qui descend avec l'air qui monte, et dans un cas un renforcement d'environ 20 dB pendant 3 heures au début de la subsidence, suivie d'une diminution de 22 dB lorsque l'air est revenu pour converger. Le GFS donne la vitesse verticale à 850 et 700 hPa. Si, à ces deux niveaux, l'air baisse de plus de 1 cm/s et qu'il y a une baisse inverse ou forte de l'indice de réfraction potentiel K (N rapporté adiabatiquement à 1000 hPa, qui souligne l'air sec et chaud tombé du haut [5]), 1,5 dB est ajouté; si l'air augmente de plus de 5 cm/s, ils décollent 2.
- Scirocco [20]. L'air chaud et sec du Sahara sur l'air marin frais donne des inversions très fortes de la Méditerranée orientale à Gibraltar. Le panneau S apparaît où à 850 hPa le vent vient de 100 à 200° avec au moins 7 m/s et la température est d'au moins 16 °C, sur la Méditerranée. Ce n'est qu'une indication: le gain décide des couches du profil.

Sans un conduit qui piège la bande le gain total ne dépasse pas 16 dB, l'extrémité du jaune: les corrections rendent plus évidentes les couches fortes mais ne les passent pas par les conduits (rouge et violet restent aux conduits).

- Persistance (à partir de 1.3.1). Les plus grandes ouvertures viennent après de bonnes journées de haute pression (VHF/UHF DX Book; Biancomano et Leyshon 1998, règle de 12 heures; les rapports du 29/12/2021–2/1/2022 grandissent du premier au quatrième jour). Pour chaque cellule, le programme compte les heures des 24 précédentes avec un gain d'au moins 13 dB et additionne jusqu'à 2 dB en proportion, seulement lorsque le gain est déjà d'au moins 10 dB. Le calcul du signal utilise la moyenne le long de la route.

Comment lire les signes sur la carte (Modifier les signes météorologiques; à partir de 1.3.2 le symbole est grand double et passer avec la souris sur un signe apparaît une bande dessinée avec l'explication et les valeurs de la cellule):

| Signe | Couleur | Ça veut dire quoi? | Effet sur la trompe |
|---|---|---|---|
|  ↓  | vert | subsidence: gouttes d'air (anticyclone), chaleurs pour la compression et sèche, renforce l'inverse et maintient ferme | favorable, +1,5 dB |
|  ↑  | rouge | air de montée (avant, basse pression, convection): mélange les couches basses et casse les inversions et les conduits | −2 dB |
|  S  | orange | Sirop: air chaud et sec du Sahara sur air frais | indice favorable, aucune correction: décider les couches |

Une zone pleine de vert ▼ sous un anticyclone est le signe classique d'une ouverture dure; flèches rouges ↑ le long de la route disent que les couches se brisent, bien que la couleur de la cellule est encore bonne.

La boîte Corrections météo éteint ces corrections pour voir le modèle de 1.2.

Validation (paragraphe 14): sur les 593 connexions à 144 MHz entre le 29 décembre 2021 et le 2 janvier 2022, comparé aux mêmes routes et deux semaines plus tard, l'indice de séparation (0,5 = zéro, 1 = parfait) est de 0,79 sans corrections et 0,91 avec corrections (avant le toit à 16 dB). La même comparaison montre la limite principale: le conduit sur la mer à basse altitude, qui à l'époque apportait les signaux entre la Campanie et la Ligurie, n'est pas visible au niveau du GFS.

## 9 ter. Nouvelles 1.3.2: deux estimations, plafond, haute pression, mer, stations, crêtes

une estimation prudente et agressive. Le gain du gradient passe de 0 dB à la limite de la normale jusqu'à 10 dB au seuil de super-réfraction. Dans la couche 1000–850, le seuil prudent est Bean et Dutton (100 N/km); le seuil agressif est le seuil classique de la super-réfraction de 79 N/km (k 2; P.453 utilise −100 N/km dans les 100 premiers m), ce qui avec k50 = 157/(157 - ΔN) est de 2 (k = 2,5 correspond à environ 94 N/km). Le calcul point montre les deux pertes flanquées; avec un conduit qui piège la bande coïncide. La carte utilise la prudence.

Le grenier de 2500 m. Les routes et les conduits ne sont fouillés que jusqu'à 2500 m au-dessus du sol: plus les antennes des radios amateurs ne les exploitent pas. Avec 1500 m la validation a perdu un point de séparation et 4% des connexions au-dessus de 16 dB, car en hiver les inversions de subsidence se situent souvent entre 1500 et 2500 m.

Haute pression étendue. +1 dB où au moins 7 des 9 cellules autour ont réduit la pression à la mer de 1020 hPa ou plus et le vent est faible dans les couches basses (10 m sous 5 m/s, 850 hPa sous 8 m/s), sauf pour les mouvements ascendants.

Poids en mer. Dans le calcul point-point, le gain des couches est multiplié par 0,8 + 0,4·μ1, où μ1 est le facteur de l'UIT-R P.452 (eq. 51) sur la plus longue partie continue de la terre: 1 sur la haute mer, petite avec de longues étendues de terre.

Stations et conduites. Lorsqu'un conduit qui piège la bande ne couvre qu'une partie du tube, la part de chaque antenne est comparée à la base et au sommet du conduit au début et à l'extrémité de la section couverte; le gain est multiplié par 0,5 + 0,5 · √(−ΔhTX/300)·e^(−ΔhRX/300)), avec Δh la distance en mètres hors du conduit. Avec le conduit sur presque toute la route est le couplage de § 10.

Calque et crêtes. Si le sommet de la couche limite de la GFS (taux de sol du modèle de hauteur de la couche la plus limite) dépasse les crêtes de la route (maximum local de plus de 300 m, si le plus haut dépasse 500 m), la couche passe au-dessus des montagnes sans casser: +1,5 dB pour la fraction des crêtes couvertes. C'est l'observation de IT9GSF sur les ouvertures de la Sicile à l'Allemagne avec Tyrrhénien favorable.

Niveaux proches du sol sur la mer. Avec la source NOMADS le programme télécharge également la température de surface (sur la mer est le SST), la température et l'humidité à 80 m et dans la couche 30–0 hPa au-dessus du sol. Sur les points de mer (taux modèle inférieur à 5 m), ces niveaux sont ajoutés au profil, sous le premier niveau de pression, pour voir le conduit à 100–200 m que les niveaux de pression ne résolvent pas. Sur la terre ne sont pas utilisés: les couches de nuit et de jour ne sont pas encore valides. Open-Meteo ne donne que la température de surface.

Tuyau d'évaporation. De SST, de la température et de l'humidité à 2 m est estimée la hauteur de la conduite d'évaporation avec le profil logarithmique neutre (comme dans le modèle de Paulus et Jeske, sans correction de stabilité): l'air aux cheveux de l'eau est saturé à la SST (98% pour le sel), donc

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Limité entre 0 et 40 m. Pour piéger 144 MHz, il faudrait environ 180 m (Kerr), puis à 144 MHz, le canal d'évaporation se renforce peu; de 432 MHz vers le haut, avec des antennes basses sur la mer, beaucoup (paragraphe 11 bis). Saisissez l'équation parabolique et dans la ligne Corrections 1.3.2.

Heure de la journée (visite). Le programme calcule la hauteur du soleil sur chaque point. De jour en jour sur la terre, avec le soleil de plus de 15° et la couche limite de plus de 800 m ou le vent de plus de 5 m/s, avertit que les conduits de terre sont remodelés; la nuit, avec le soleil de moins de -3°, le vent de moins de 3 m/s et la couche limite de moins de 300 m, avertit qu'avec le ciel serein sont possibles par irradiation, qui tombent après le lever du soleil. Pas sur la mer. Pour l'instant, ils sont repérés, pas les nombres: la validation de décembre n'a pas assez de jours d'été pour les calibrer. Ce sont deux points que l'auteur considère importants, à partir de l'observation quotidienne.

Profil normal CRPL (alternative). Au lieu de 40 N/km fixés, la diminution normale suit l'atmosphère de référence exponentielle CRPL: N(h) = Ns·e^(-c·h), avec −ΔN au premier km = 7,32·e^(0,00577·Ns) (Bean et Thayer 1959). Avec l'air humide (Ns haute) la normale est plus raide et sert un gradient plus fort pour donner du gain; à l'altitude il est plus doux. Il s'avère mauvais jusqu'à ce que la validation dit que ça aide.

## 9 quater. Contraste air-mer et basse mer: l'Adriatique (à partir du 1.3.3)

Les ondes radio ne sentent pas le fond marin: elles ressentent le contraste entre l'air et la surface de l'eau. La profondeur compte parce qu'elle décide à quelle vitesse la température de la mer suit celle de l'air.

L'Adriatique est une mer basse. La profondeur moyenne est d'environ 250 m, mais le bassin nord dépasse rarement 100 m et le golfe de Trieste reste inférieur à 25 m; seulement au sud descend plus de 1200 m. Une couche d'eau si fine se réchauffe et se refroidit en quelques jours, le Tyrrhénien en quelques semaines. Il existe trois situations typiques:

1. Printemps et début d'été, favorable. La mer est encore froide, même pour l'eau douce des rivières Alpine et Po; elle arrive à l'air chaud et sec de la plaine ou des Balkans. L'air chaud au-dessus de l'eau froide forme un renversement sur la mer (oléoduc d'advection): c'est l'état classique des ouvertures entre l'Italie, la Slovénie et la Croatie.
2. Automne et hiver avec bora, défavorable. Air froid au-dessus d'une mer plus chaude: la couche basse devient instable, se mélange et le conduit se brise.
3. Après un bora, peut-être. Juste parce que la mer est basse, un bora refroidit quelques degrés en quelques jours. Si vous entrez dans un anticyclone à air chaud, le contraste air-mer est fort et le conduit est plus robuste que d'habitude.

L'Adriatique est également un canal fermé entre Apennins et Dynastie, de moins de 200 km de large: la couche de mer reste confinée, et les itinéraires le long de l'axe (Apulia–Venise–Trieste, environ 700 km) restent tous sur la mer, la meilleure condition pour un long conduit.

Ce que le programme calcule. Sur les points de mer, avec les corrections météorologiques et la boîte «Contrasto aria-mare»:

| État | Correction |
| --- | --- |
| température potentielle à 925 hPa (ou 950) sur la SST de 4 K |  |
| au-delà du SST de 7 K | +2 dB |
| avec humidité de l'air à 925 hPa (plus de 80%) | −0,5 dB sur ces primes |
| mer refroidie à 1,5 °C ou plus en 72 heures avant, avec un contraste favorable |  |
| mer d'air plus chaude à 2 m de 2 °C (mélange) | −1,5 dB |
| mer plus chaude de 4 °C | −3 dB |

La correction totale reste entre -3 et +3 dB et, sans conduit, le gain reste sous le toit jaune. Les seuils sont temporaires: dans l'atmosphère standard, la température potentielle à 925 hPa dépasse celle de la mer d'environ 2–3 K, alors 4 K indique déjà un inverse.

La mémoire du SST. Les modèles maintiennent la température de la mer presque stable pendant la prédiction. La diminution récente est dérivée de l'analyse des trois jours précédents (Open-Meteo, seulement la température de surface, seulement les cellules marines): maximum 72 heures avant moins la valeur actuelle. Si le service ne répond pas, le bonus mémoire ne s'applique pas.

Limites. La SST des modèles sous la côte et dans la haute Adriatique est grossière; le stylo froid du Po, par exemple, est mal résolu. La batimétrie n'entre pas dans le calcul: les sources donnent toujours le SST, qui résume déjà l'effet du fond marin. Le contraste air-mer se chevauche en partie à la fin de la stabilité de Misme (§ 9 bis); c'est pourquoi les primes sont faibles. Les seuils seront tarés avec les couloirs des publicités et le QSO à travers l'Adriatique.

## Neuf quinquies. Temps en profondeur: air froid au sol, mer chaude et crochet aux couches à l'altitude (à partir de 1.6.0)

Le GFS a des cellules d'environ 25 km et peu de niveaux près du sol: il ne voit pas l'air froid qui se forme dans une nuit sereine et calme autour de la station, ni la vraie différence entre air et mer le long de la côte. Avec la case « Méthode approfondie (ICON/AROME, METAR) », le calcul de l'itinéraire demande quelque chose de plus.

Données. Aux deux extrêmes et en 2–4 points intermédiaires (selon la longueur) le programme demande à Open-Meteo les motifs de maille fine, du plus fin au plus large: AROME HD di Météo-France (1,3 km, France et Corse), ICON-2I di ItaliaMeteo-ARPAE (2,2 km, Italie), ICON-EU del DWD (7 km, Europe). Il prend la température à 2, 80, 120 et 180 m, la rosée, le vent à 10 m, la température de surface (sur la mer est SST) et la pression. L'aéroport le plus proche est METAR (avionweather.gov, NOAA), s'il se trouve à moins de 40 km et avec moins de 200 m de différence d'altitude: température et rosée observées, à la part de la station (−6,5 K/km et −2 K/km), remplacer le modèle à 2 m. Les données sont conservées pendant 30 minutes; dans les cas historiques ils ne demandent pas.

L'air froid au sol à l'extrême. Avec l'humidité spécifique de la constante de 2 m, le programme calcule le gradient de réfraction entre 2 m et le plus haut niveau disponible (180, 120 ou 80 m) et, si M baisse, le déficit et la longueur d'onde maximale piégée (Kerr).

| État extrême (antenne à l'intérieur de la couche) | Correction |
| --- | --- |
| inversion (air chaud au moins 1 K) avec conduit au sol qui piège la bande | +3 |
| Inversion avec super-réfraction (dN/dh ≤ −79 N/km) |  |
| antenne au-dessus de l'inverse, ou pas d'inverse |  0  |

Le total des deux extrêmes est au plus +4 dB. À 144 MHz, un retournement de 100 à 200 m piège rarement la bande (il faudrait un fort déficit): il ne fait généralement que renforcer la réfraction. Valeurs provisoires, à étalonner avec des taches.

La mer la plus chaude dans l'air. En hiver, sur une côte comme la côte Tyrrhénienne, la mer (16–17 °C) est souvent plus chaude que l'air (10–12 °C). L'air froid au-dessus de l'eau chaude se réchauffe du fond, devient instable et se mélange: sur le canal marin, les conduits disparaissent au sol et ceux de l'évaporation. Il reste une couche à l'altitude (p. ex. un renversement de la subsidence à 950-925 hPa). Pour cette raison, à partir de 1.6.0, la pénalité air-mer de § 9 quater (−1,5 et −3 dB) n'est valable que pour les couches proches du sol; pour une couche avec la base à plus de 150 m du sol, rien n'est enlevé, tant sur la carte que dans le calcul de l'itinéraire. Dans le calcul de la route, les déchets air-mer proviennent des modèles fins, et le résultat dit clairement: «la mer plus chaude de l'air de 6 °C: sur le tractus maritime l'air est agité, pas conduit au sol ou à l'évaporation; il ne compte que la couche à l'altitude».

Je me fixe à une couche en hauteur (angle critique). Une couche élevée n'apporte que le signal qui peut entrer. Un rayon horizontal de partie d'une antenne atteint Δ mètres plus haut avec un angle d'environ √(2Δ/ae), avec ae 8500 km; le conduit le maintient si l'angle ne dépasse pas l'angle critique √(2·deficit·10−6). Le détachement maximal entre l'antenne et la couche:

Δmax = ae · déficit · 10−6 φ 8,5 m par unité de déficit M

Avec un déficit de 20 M, le signal entre si l'antenne se trouve à moins de 170 m de la base de la couche. Le calcul utilise Δmax en deux points: dans le conduit sur l'ensemble de la section (§ 10), le couplage ne compte que le détachement au-delà de Δmax (3 dB + 1 dB par 10 m de plus); dans le conduit partiel, le facteur sur les stations est de 0,3 + 0,7· √(fT·fR), avec f = e^(−(distacco − Δmax)/200 m). Si aucune des deux antennes n'arrive à la couche, le résultat le signale: faible couplage, ouverture improbable à moins que la couche descende vers la côte ou avec une antenne à altitude (voir "route de montagne", § 10 bis).

La ligne "méthode locale" du résultat indique les modèles utilisés, le METAR, l'inversion vers les deux extrêmes, le rejet air-mer et le crochet. La boîte peut être désactivée pour revenir au calcul de 1.5.

## 9 rapports sexuels. Probabilité d'inondation radio (à partir de 1.7.0)

Le GFS a peu de niveaux près du sol (2 m, puis 1000, 975, 950, 925 hPa): un conduit de 30 à 100 m se situe souvent entre deux niveaux et le profil ne le résout pas. Comparativement à une année d'onde radio avec l'archive GFS, on a constaté que le gradient de réfraction GFS entre le sol et 100 m seulement reconnaît les pipelines juste mieux que le cas (AUC 0.58). Beaucoup mieux ils font d'autres tailles que le GFS donne bien.

Données de formation. 13 297 ondes radio (00 et 12 UTC) de 22 stations de la Méditerranée (IGRA v2 archives de NOAA, décembre 2021 – novembre 2022): Pratique de la mer, Trapani, Decimannu, Grottaglie, Udine, San Pietro Capofiume, Cuneo, Ajaccio, Nîmes, Madrid, Murcia, Palma de Majorque, Zadar, Athènes, Thessalonique, Heraklion, Chypre, Smyrna, Isparte, Alger, Tunis, Marsa Matruh. Pour chaque enquête, un conduit est recherché dans les 500 premiers m (dN/dh ≤ −157 N/km entre deux niveaux): il y a dans 34 % des cas, au sol (base inférieure à 50 m) dans 23 %, surélevé dans 11 %. Le GFS du même point et du même temps vient d'Open-Meteo, avec les mêmes variables que le programme télécharge.

Variable. Le modèle porte sur: les gradients de N en 0–100, 100–300 et 300–500 m (quote calculée à partir du sol comme dans le reste du programme); la température et l'humidité à 2 m; le vent à 10 m; la différence entre l'air à 2 m et la surface (sur la mer le SST); le retour et le saut d'humidité entre 2 m et le premier niveau au-dessus du sol entre 975, 950 et 925 hPa, et l'altitude de ce niveau; Les plus utiles sont le saut d'humidité, la température à 2 m, l'air plus chaud ou plus froid de la surface et l'inverse.

Modèle. Un ensemble de 200 arbres de décision peu profonds (renforcement des gradients) pour chacun des trois cas: mené n'importe quel, au sol, élevé. Les arbres sont écrits dans le programme comme des tables (pas de bibliothèque externe, il fonctionne également sur Windows 7). Vérifiez la moitié des mois laissés en dehors de la formation:

| Méthode | ASC | Meilleure CSI |
| --- | --- | --- |
| seulement gradient GFS 0–100 m (comme précédemment) |  0,58  |  0,34  |
| modèle d'onde radio, réalisé |  0,78  |  0,45  |
| modèle, seulement conduits au sol |  0,73  |  —  |
| modèle, seulement conduits surélevés |  0,83  |  —  |

En laissant une station entière à la fois (le cas d'un endroit sans radiosons), l'ASC reste entre 0,68 et 0,89 presque partout: îles et côtes 0,68–0,75 (Ajaccio, Chypre, Héraklion, Palma), Italie et Adriatique 0,79–0,85. Il ne fonctionne pas à l'intérieur de l'Anatolie (Smirne, Isparte, 0.5): en dehors du climat méditerranéen côtier, la valeur doit être prise avec prudence. Un modèle formé sur ERA5 au lieu de surtensions radio était pire (AUC 0,67) et n'est pas utilisé.

Utilisation dans le calcul. La probabilité est calculée à chaque point de la grille et le long de la route. La ligne "Probabilité des conduits" du résultat indique la moyenne le long de la route, au sol et au-dessus, et la fréquence climatologique (34%).

Avec la «Probabilité de gain de gain» dans Détails, la probabilité entre également dans le gain, seulement lorsque le profil GFS n'a pas déjà un canal plein ou mou, qui piège la bande:

| probabilité | Correction |
| --- | --- |
| supérieur à 34% | de 0 à +4 dB (100 % → +4 dB) |
| moins de 34% | de 0 à −2 dB (0% → −2 dB) |

Sans conduit résolu le gain reste cependant sous le toit de jaune (16 dB).

Parce que la boîte est éteinte. Sur les décodages FT8 d'avril 2022 (§ 14), ni la probabilité seule ni la correction ne séparent les jours d'ouverture de ceux de comparaison. La probabilité moyenne le long des voies reçues était plus faible les jours d'ouverture que deux semaines plus tard: ASC 0,38 pour n'importe quel canal, 0,36 pour le précédent. En plus du gain, la séparation est réduite de 0,53 à 0,50–0,52 dans toutes les variantes testées (+4/−2 dB, +6/−3 dB, seulement extra, seulement surélevé). Le modèle reconnaît les conduits mesurés par des radiosons, presque toujours bas et souvent au-dessus du sol, et non les ouvertures à 144 MHz sur des centaines de kilomètres de mer. Le test sur le cas à la fin de décembre 2021 reste à faire. D'ici là, les données ne sont qu'une information.

L'étude et le script qui génère les arbres sont dans les outils/réseaux (étude. py).

## 10. Conduite sur l'ensemble du parcours

Si la couche piège la bande sur au moins 80% de la fraction utilisée et que les stations ne sont pas en vue, on calcule également la perte dans le conduit: espace libre, plus couplage des antennes (3 dB s'ils sont à l'intérieur du conduit, plus s'ils sont au-dessus ou au-dessous), plus atténuation résiduelle γd = 5·10−5·ae·f^(1/3) dB/mrad de IQTU-R P452. Si elle est inférieure à la perte sans trope devient la perte attendue. [6]

Une bande ne reste dans le conduit que si sa longueur d'onde n'excède pas λmax = 2 √2·(2/3)· √(ΔM·10−6)·d (Kerr, eq. 17 [11]). Pour cela, la même couche peut piéger les 23 cm et 70 cm mais pas les 2 m. Cependant, la limite n'est pas nette: Kerr avertit que même les vagues souffrent plusieurs fois plus du conduit, et Hepburn et le livre VHF/UHF DX parlent de bords "sphérés" et de conduits "perdus". A partir de 1.3.1, le programme utilise un conduit souple: si λmax est compris entre λmax et 3·λmax, le gain passe progressivement de 15 dB (λ = 3·λmax) à le gain total du conduit (λ = λmax), avec le s = (λmax/λ − 1/3)/(2/3). Dans ce cas, les couleurs du conduit sont autorisées. Le log et la ligne Meteo le long de la route indiquent les points avec canal mou.

## 10 bis. Via Monte

Lorsque le correspondant est fermé derrière l'horizon, le programme cherche la meilleure direction pour pointer les antennes: la pente éclairée étend le signal comme cible radar. Il tourne l'horizon tous les 5 ans (sauf ±15° autour du correspondant) et dans chaque direction prend le point d'horizon éclairé, sur 100 m et entre 1 et 60 km. Une estimation rapide (espace libre, conversion bitactique et 10 dB pour chaque niveau d'horizon du diffuseur au correspondant) choisit les 4 plus prometteurs, au moins 15° l'un de l'autre; pour chacun:

- traiter 1, station → relief, dans l'espace libre;
- traite 2, relief → correspondant, calculé comme si le relief transmis à partir de 10 m au-dessus du sommet, avec la même prédiction (sans équation parabolique);
- conversion avec équation radar bistatique, avec ε = ε0·A, ε0 = −15 dB (montagne en VHF/UHF) et A la zone éclairée par le faisceau R1 (jusqu'à 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

La ligne "Point recommandé" indique l'azimut de la meilleure route, si elle coûte moins que le direct. À 144 MHz, avec un relief à 20 km et à 15° yagi, la route de montagne coûte environ 45 dB de plus que la seule 2 route: elle ne se produit que lorsque le direct est fermé par des obstacles voisins. L'estimation est brute (±10 dB), en particulier pour ε0.


Sans perte à la montagne (option, à partir de 1.3.2). Avec le "Via monte sans perte jusqu'à la montagne" la chute entre la station et le point de diffraction est considérée comme nulle: c'est comme porter la station sur le dessus (antenne à 10 m au-dessus du point, même puissance, antenne et câble). L'horizon rond choisit alors le point avec l'horizon le plus libre vers le correspondant (à parité, le plus élevé) et le résultat montre la route du point vers le correspondant, avec signal et S/N, à côté du total avec la diffusion. C'est une limite optimiste: il est dit si la direction s'ouvre lorsque la montagne élève bien le signal, ou où aller dans l'ordinateur portable. Chaque point est donné avec le dix caractères.

## 10 ter. Entrée d'un conduit éloigné

Si le conduit qui piège la bande commence loin, au-delà de l'horizon de la station, le signal doit arriver. Le programme amène le signal au point de départ, au milieu du conduit, pour la diffraction: le long du profil Copernic GLO-30 recherche le bord avec le paramètre Fresnel le plus élevé (UIT-R P.526), avec le gonflement de la terre équivalente,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

plus l'atténuation due à la courbure du sommet (obstacle arrondi, P.526-16 § 4.2), avec le rayon R estimé à ±1 km du bord du sol Copernicus GLO-30,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(pour m·n > 4 est le formulaire 34b de la recommandation). Barsis (NBS, 1963) mesurée sur trois longues routes au-dessus d'une montagne (Colorado, Alaska, Europe) pertes moyennes 10–20 dB plus haut que le bord idéal de Fresnel-Kirchhoff: l'arrondi explique beaucoup (Barsis et Kirby, 1961: Pikes Peak avec un rayon d'environ 11,5 km). Le résultat se compare à la diffraction sur un sol sphérique lisse; c'est le pire. Puis le signal se déplace dans le conduit: espace libre sur toute la route, atténuation résiduelle de P.452 sur la section dans le conduit et couplage du correspondant (3 dB à l'intérieur, 1 dB tous les 10 m à l'extérieur). Si cette perte est inférieure à la perte attendue, elle devient le mécanisme ("conduit (input by diffraction)"). C'est la prémisse de l'auteur sur la géographie italienne: avec un obstacle près bien sous la ligne, v est négatif et l'entrée coûte peu; avec un front dorsale coûte 15-30 dB.

## 10 quater. ITM (Longley-Rice) et sortie du conduit

De 1.3.2 le programme contient le modèle de terrain irrégulier 1.2.2 de NTIA/ITS (Longley and Rice, ESSA ERL 79-ITS 67, 1968; Hufford, Longley et Kissick, NTIA 82-100, 1982), traduit en C# par le code officiel du gouvernement américain, qui est exempt de droits. La traduction donne les mêmes numéros que l'original: compilation automatique le compare à chaque fois avec le code NTIA C++ sur cinq cas de test (en dessous de 0,01 dB).

L'IMC calcule la perte en atmosphère normale sur le profil réel Copernic GLO-30: vu avec la réflexion du sol, diffraction (spigol et terre sphérique pesée sur la rugosité du sol Δh, c'est-à-dire la différence entre le 10ème et 90° percentile des quotas autour de la droite des carrés minimums) et le troposcatter. La réactivité du sol est réduite à la portion moyenne de la route, $N_s = N_0\,e^{-h/9460}$, et donne la courbure de la terre équivalente,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

Le programme utilise le climat radio de la route choisie comme dans § 10 sexies (jusqu'à 1.3.4 toujours la mer tempérée, avec N0 320 sur la terre et 350 sur la mer), avec N0 de la réactivité moyenne du lieu (sol εr 15, ε 0,005 S/m; mer εr 81, ε 5 S/m), polarisation horizontale et variabilité au fil du temps sans ce lieu (le profil est connu). Il montre la perte dépassée dans 50% du temps et celui que vous avez dans 10% et 1% du meilleur temps. ITM ne modélise pas les conduits: sa variabilité dans le temps est statistique, par climat. Il sert de deuxième calcul de la base de référence à côté de la P.452; la différence entre les deux donne une idée d'incertitude.

La deuxième utilisation est l'étirement final après un conduit qui se termine avant celui correspondant. Au point de sortie, une antenne virtuelle est placée à mi-chemin du conduit et l'IMT calcule le tube à celui correspondant, en excès sur l'espace libre à 50% du temps. La perte totale est

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

où A TX est le couplage de l'antenne (3 dB à l'intérieur, 1 dB tous les 10 m à l'extérieur) si le conduit commence près, sinon la diffraction d'entrée du § 10 ter. C'est la limite que l'auteur s'est donnée: continuité de la couche plus, au maximum, atténuation résiduelle. Si elle est inférieure à la perte attendue, elle devient le mécanisme ("conduite (sortie et étirement final ITM)").

## 10 quinquies. Approfondissement: îles, détroits et discontinuité terre-mer

Un exemple du golfe de Naples (Anacapri, JN70CN) à la Méditerranée occidentale montre où les routes traversent les îles:

| Destination | Azimut | Où il traverse les îles | Obstacle |
| --- | --- | --- | --- |
| Barcelone |  279°  | au nord de la Sardaigne (Gallura) à 41,05° N, entre 420 et 490 km | à environ 30 km au sud de la Bocche di Bonifacio; la Limbara (1359 m) à environ 20 km de la ligne |
| Bocche di Bonifacio |  282°  | la limite à 41,3° N | environ 11 km |
| Marseille |  296°  | Corse centrale à 42,2° N | montagnes jusqu'à 2700 m: un conduit de moins de 2 km s'arrête |
| Valence, Baléares |  260–265°  | Centre de la Sardaigne | des secours internes |

Pour Barcelone, il suffit de pointer à 282° au lieu de 279° parce que l'axe passe de la bouche: 3ème, à l'intérieur du faisceau d'un yagi normal.

La bouche est un trait? Pour les conduits bas, sous quelques centaines de mètres, oui: les îles sont fortifiées, et au-dessus de la terre, de jour, le chauffage brise l'inversion. Le détroit lui-même est assez large: environ 11 km, contre une première zone de Fresnel de moins d'un kilomètre à la moitié d'une route de 1000 km en 144 MHz. Le problème, c'est la météo. Les bouches sont un entonnoir pour le vent: la vitesse maigre et mistral vers le haut et enlever la couche basse. Souvent le passage est ouvert comme géométrie mais perturbé comme atmosphère. Avec un anticyclone stable et peu de vent peut plutôt être le bon passage.

Disparité Terre-mer. Ils comptent. Un conduit formé sur la côte Tyrrhénienne est interrompu: le signal sort du conduit (la section après la sortie, § 10 quater) et doit retourner à un autre conduit sur la mer des Baléares, payant à nouveau le couplage. Les conduits à altitude supérieure à 1500 m passent au-dessus de la Gallura sans s'en rendre compte; car la Corse centrale ne s'applique pas.

En pratique: si le parcours traverse une île montagneuse, essayez un certain degré de correction vers l'étendue de la mer libre, mais ne comptez pas sur le passage avec un vent fort dans l'étroit.

## 10 sexies. TN101 radio climat et variabilité du temps (à partir de 1.3.5)

Le TN101 § 10 [25] décrit comment la perte d'une route au-delà de l'horizon varie sur la longue période autour de la médiane, avec différentes courbes par climat: la fonction Y(q) indique combien de dB la perte diminue dans le q% du meilleur temps. L'IMC contient ces courbes pour sept climats. Le climat compte beaucoup: sur la mer dans le climat marin tempéré, à 144 MHz, dans 10% du temps vous gagnez beaucoup plus de dB que sur la terre dans le climat continental, parce que les canaux sont plus fréquents.

Le programme ne fixe plus le climat: il le choisit pour chaque point moyen, donc il fonctionne partout dans le monde et pas seulement en Europe. Télécharger depuis Open-Meteo [26] trois ans de valeurs quotidiennes de la réanalyse ERA5 (température, humidité et pression du sol, pluie) pour la cellule de 0,5° du point moyen, une seule fois; les valeurs demeurent dans Data/CLIMA. Restauration des sols

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

jour par jour, puis la moyenne annuelle et l'excursion entre les moyennes mensuelles, l'humidité moyenne et la pluie annuelle. Les règles suivent les descriptions des climats du TN101 § 10.2; les limites entre un climat et l'autre sont un critère de l'auteur:

- plus de 60° de latitude: tempéré continental (le TN101 n'a pas de courbes pour le climat polaire);
- moins de 250 mm de pluie par an et humidité moyenne inférieure à 50%: désert (Ns typique 280);
- à 20° de l'équateur, Ns d'au moins 350 et excursion jusqu'à 30: équatoriale (Ns typique 360);
- dans les 32° et excursion d'au moins 60: continental subtropical, c'est-à-dire moussons (excursion typique 60–100);
- entre 10° et 32° avec des Ns d'au moins 340: marine subtropicale (Ns typique 370);
- les deux horizons sur la mer, à plus de 20°: mer tempérée sur la mer (c'est la définition du TN101);
- excursion jusqu'à 30 près de la mer (mer sur la route ou humidité moyenne d'au moins 75%): mer tempérée sur la terre;
- Par ailleurs, le continent est tempéré (excursion typique 20–40).

N0 pour ITM est la moyenne réduite au niveau de la mer, N0 = Ns·e^(h/9460). Sans réseau, une règle de réserve est utilisée avec la seule latitude et la fraction de la mer, et la ligne le dit.

Essais avec données ERA5 2023-2025: Capri Ns 339 avec excursion 45 (continental tempéré sur terre, mer tempérée lorsque les deux horizons sont sur la mer); Londres 327 et 16 (étoile tempérée); Vienne 319 et 24 Abidjan 381 et 11 (équatoriale); Miami 365 et 36 (mari subtropical); Delhi 337 et 82 (concontinental subtropical); Riad 278 et 37, pluie de 90 mm (désert). Au Chili: Antofagasta 341 et 19 (semelle subtropicale: la côte d'Atacama, avec l'inverse presque fixe du Pacifique), Calama 232 au sol, 2257 m, 14 mm de pluie (désert), Valparaíso 331 et 11 (semelle trempée), Punta Arenas 313 et 5 (semelle trempée).

La ligne « Radio climat ( TN101) » montre le climat, la raison, Ns avec la moitié de l'excursion et Y: combien de dB gagnent en 10% et 1% du temps et combien perdent en 90%. Il s'agit de statistiques à long terme et reste séparé des prévisions: la perte attendue suit le temps d'aujourd'hui avec les profils GFS, et la somme des deux choses compterait deux fois la même propagation anormale.

## 10 septies. Fiabilité de la prévision et de la vérification avec les radiosons (à partir de 1,4)

Contrôle radioson. Le GFS voit les conduits moins bien qu'il ne semble: sa résolution verticale près du sol est d'une dizaine de mètres, et la couche d'un inverse est souvent plus mince. Pour savoir combien faire confiance au modèle ici et ces jours-ci, l'émission le compare avec les ondes radio réelles de la station la plus proche, à partir de l'archive IGRA v2 de NOAA [27] (domaine public):

- tire de la liste des stations actives les plus proches à moins de 600 km (pour Capri, Pratique de Mare, ITM00016245);
- télécharger le fichier de l'année en cours (il est mis à jour tous les quelques jours) et garder les lancements de 00 et 12 UTC les 15 derniers jours;
- pour chaque lancement dérive le niveau de réactivité N par niveau (avec l'humidité ou la dépression du point de rosée), les quotas des niveaux qui ne les ont pas avec l'équation ipsométrique à partir de l'altitude de la station, le gradient du premier km et le conduit le plus fort sous les 3000 m (M qui tombe avec le quota d'au moins 2 unités);
- télécharger au service des prévisions historiques d'Open-Meteo [15] les profils GFS du même point aux mêmes heures et les analyser avec le même code de prévision;
- compte les conduits observés que le GFS a vu, ceux manquants et les fausses alarmes, ainsi que le rejet moyen et carré du gradient.

La vérification se déroule en arrière-plan du premier calcul d'un traitement, au plus toutes les 12 heures; les fichiers restent dans Data/IGRA et les numéros dans le journal de calcul. Les messages radiosondes provenant du réseau météorologique mondial (TEMP) n'ont que les niveaux standard et significatifs: les canaux très minces s'échappent aussi à eux, et la comparaison dit surtout si le GFS est très mal d'une manière ou d'une autre.

Fiabilité. La ligne "Affidabilité" donne un jugement élevé, moyen ou faible sur le gain attendu. Ce n'est pas une probabilité étalonnée, qui nécessiterait des années de comparaison avec des liens réels (§ 14), mais une somme de points sur la façon dont des indices indépendants (code de l'auteur):

| Adresse | Paragraphes |
|---|---|
| Accord entre les modèles: écart moyen entre la perte attendue et P.452 avec les conduits, l'équation parabolique, et entre le niveau de référence et ITM | jusqu'à 3 dB +1; plus de 8 dB −1 |
| Prévisions | dans les 24 heures +1; plus de 72 heures −1 |
| Continuité de la couche fondatrice sur le traitement | au moins 70 % +1; moins de 30 % −1 |
| Persistance de la couche dans les heures voisines | au moins 70 % +1 |
| Vérification par radiosonde | GFS au moins 3 fois sur 4 +1; moins d'un sur deux −1; mauvais gradient de plus de 15 N/km −1 (maximum −1 au total) |
| Confirmation en direct le long de la route (cluster, PSKReporter, APRS, FM-DX), uniquement pour le temps actuel | 1–2 paires de stations +1; 3 ou plus +2; ouvertures avec un gain attendu inférieur à 2 dB −1 |

Élevée de 3 points, moyenne de 0 à 2, inférieure à zéro. Une confirmation en direct compte comme une paire de stations différentes, dans la direction à moins de 20° de celle de la route et avec le point moyen à moins de 150 km de sa ligne, dans la dernière heure et demie. Dans le cas des archives (§ 3 ter), il n'y a ni radios ni confirmations en direct.

## 11. Comparaison avec l'UIT-R P.452

La ligne de comparaison P.452 applique la méthode de l'UIT pour les conduits et la réflexion sur les couches (P.452 § 4.5 [6]) avec la médiane ΔN du GFS au lieu du climatologique et p = 20% comme constante d'étalonnage, comme dans l'étude CSIRO [10]. Il comprend la perte d'Alf de couplage empirique sous 0,5 GHz (environ 28 dB à 144 MHz, 3,5 Il ne s'agit que d'une comparaison: la perte attendue reste celle du paragraphe 9.

A partir de 1.4: P.452-18 complet et vérifié. La comparaison utilise maintenant toute la méthode de base du P.452-18 [29] (§ 4.1-4.6): espace libre avec gaz et multipathe, diffraction avec la terre sphérique et profil de Bullington sur la surface lisse correcte pour les obstacles, le troposcatter, les conduits et la réflexion sur les couches, et leur combinaison. Le ΔN et le N0 proviennent du GFS et du lieu au lieu des cartes de l'UIT. Le code a été vérifié avec les cas d'essai officiels du groupe d'étude 3 de l'UIT (collecté dans le projet Py452 [29]): sur les 194 cas jusqu'à 2 GHz sans engloutir le sol, l'écart moyen sur la perte totale est de 0,06 dB, le maximum de 0,54 dB; diffraction 0,10 dB en moyenne, troposcatter 0,002 dB. La vérification a corrigé deux erreurs des versions précédentes: le terme de couplage des conduits utilisait la fréquence en MHz plutôt qu'en GHz (environ 60 dB de trop, décalé ailleurs), et la diffraction s'écartait des quotas de la surface lisse déjà limités, avec des erreurs allant jusqu'à 15 dB sur certains profils.

L'IMT (§ 10 quater) a également été comparé aux cas de test du code NTIA [30] (point-point): les cinq sections du fichier officiel donnent les mêmes valeurs pour cent de dB.

## 11 bis. équation parabolique (à partir de 1.3.1)

La ligne d'équation parabolique est un quatrième calcul, seulement de comparaison, fait comme des programmes professionnels pour les conduits (PETOOL; le cadre de propagation d'onde de M. Lytaev, licence MIT): au lieu d'estimer le gain des couches, l'onde avance le long de la route avec la méthode en deux étapes de Fourier dans le profil réfractaire M modifié de la GFS, pris du point de prévision plus près de chaque distance. Les niveaux de GFS sont ajoutés aux sauts estimés des conduits potentiels (calculum A, 50 m en demi-couche). Le sol Copernicus GLO-30 entre en marche (sous le sol le champ est nul), le sol est conducteur et le faisceau de l'antenne est un gaussien avec l'ouverture estimée du gain. Le calcul voit les conduits, ceux qui perdent, la diffraction et le couplage des antennes; il ne voit pas le troposcatter, qui est ajouté à part. Ensuite, le « match de profil »: le même avec l'atmosphère standard moins celui avec le profil attendu.

À partir de 1.3.2:

- le propulseur est à large angle, avec la phase exacte de l'espace libre:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- le fond de la mer et de la plaine côtière à zéro altitude se reflète avec le coefficient de Fresnel en polarisation horizontale, εc = εr - j·60·λ·ε (mer εr = 81 et ε = 5 S/m; pays 13 et 0,006 S/m), à l'angle clair de la route:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- la rugosité de la mer réduit la réflexion constante selon Miller et Brown, avec la hauteur effective des vagues du vent à 10 m (εh = 0,0051·U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- sur la mer le profil M comprend le conduit d'évaporation (paragraphe 9 ter) avec le profil logarithmique neutre:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Il teste avec le prototype (10 m d'antenne sur la mer, gain sur l'atmosphère standard à 100–300 km): avec γ = 10–30 m le conduit d'évaporation donne 1–3 dB à 144 MHz, 8–37 dB à 432 MHz et 21–66 dB à 1296 MHz. À 144 MHz en polarisation horizontale, la mer se reflète presque comme un métal (= 0,99 à quelques dixièmes de degré) et la rugosité compte peu: le nouveau fond change quelques dixièmes de dB; il compte davantage de 432 MHz en hausse.

Limites: au-dessus de la terre, le profil vertical reste celui des niveaux GFS, de sorte que les conduits minces restent invisibles; le sol aux marches est approximatif; le faisceau reste dans la 6ème.

## 12. Antennes, signal et bruit

- Yagi DL6WU: -9,4 + 7,8·log10(boom/λ) dBd (2,35 dB pour double boom, mesures DL6WU sur les communications VHF 3/1982), plus 2,15 pour dBi [12].
- EIRP = puissance − câble + gain TX.
- Signal reçu = PREI − perte attendue + gain RX − câble RX. IARU S-mètre: S9 = −93 dBm, 6 dB par unité.
- Bruit externe selon UIT-R P.372 [13]: galactique (Fa = 52 - 23 log f) plus artificiel selon l'environnement (ville, résidentiel, rural, rural calme) ou une température d'antenne manuscrite.
- Tsys = Ta + Tpre + [290(Lc − 1) + 290(Fr − 1)·Lc] / Gpre aux bornes de l'antenne (formule Friis). A partir de 1.3.5 la station de réception a toujours un préampli d'antenne, paramètre fixe: chiffre de bruit 0,8 dB (Tpre = 59 K) et gagne 20 dB. Derrière il y a le câble (perte Lc) et la radio, avec le bruit de base Fr numéro 6 dB. Avec 1 câble dB, la contribution du câble et de la radio passe d'environ 1160 K à 12 K: le bruit décide du ciel, de l'environnement et du préampli. Le gain de 20 dB est une valeur typique choisie par le programme.
- S/N dans SSB, CW et FT8 dans la bande de chaque façon, par rapport au seuil fixé.
- Probabilité pour la période (à partir de 1.3.2): l'évanescence dans l'heure est une distribution normale du S/N autour de la valeur horaire moyenne. Bray (QST, novembre 1961, p. 39, sur les courbes de Norton 1959) donne une amplitude de 13,5 dB sur environ 100 milles, soit environ 7 dB en dessous et 7 au-dessus de la moyenne, qui tombe presque directement sous 100 milles (3,5 dB à 50 milles); pour une connexion 'solide' il faut 7 dB du budget. Prise ±7 dB comme ±2ε: ε = 3,4 dB sur 160 km, proportionnelle à la distance ci-dessous. La probabilité qu'une période dépasse le seuil de la voie est

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  avec fonction de distribution normale: marge 0 dB = 50 %, +3,4 dB = 84 %, +7 dB (la marge 'solide' de Bray) = 98 %. Il n'inclut pas l'incertitude du modèle, qui est plus grand.
- Voies numériques: S/N en 2500 Hz par rapport aux seuils mesurés à 50 % de décodage, sans information préalable (AP). FT8 −21 dB et FT4 −17,5 dB sur le bruit blanc; lorsque le mécanisme est troposcatter, les seuils sont utilisés avec évanescence "moyen latitude perturbée", FT8 −18,6 dB et FT4 −15,2 dB [21]. B et C ont des tons 2 et 4 fois plus larges et, avec le petit élargissement Doppler de la troposphère 144 MHz, le même seuil. Dans les avions, le Doppler peut dépasser les tons de Q65 -60A (1,7 Hz): il y a mieux 30B ou 15C. JT65A −25 dB [22]. Le décodage AP (nom du déjà connu ou de la fin de QSO) donne environ 2 dB supplémentaires pour FT8 et 1,5 à 2,6 dB pour Q65; n'entre pas le seuil parce qu'il n'est pas valide pour tous les QSO. Les valeurs «−24 dB» qui sont souvent lues pour FT8 sont la limite des relations WSJT-X ou du décodage AP, et non le seuil à 50%. Q65 Q65 Q65 [24]

## 13. Temps de réponse et de données

Chaque calcul mesure son propre temps: profils GFS (réseau, analyse, ruptures obligatoires de 20 s entre les lots pour la limite Open-Meteo), Copernic GLO-30 terrain (avec le téléchargement des vitres, 15-30 Mo chacun, seulement la première fois), calcul. La ligne de temps de réponse les résume; dans le registre, les lignes commencent par TEMPI. Lors de la mise à niveau de la grille, le registre signale également la course GFS utilisée, quand elle est devenue disponible et l'âge des données.

A partir de 1.3.2 vous pouvez également choisir ICON-2I, le modèle de l'Agence ItaliaMeteo et Arpae sur l'Italie à environ 2,2 km, via Open-Meteo (modèle italia meteo arpae icon 2i, deux courses par jour, 3 jours). Il ne couvre que l'Italie et les mers voisines et a des niveaux moins bas de la GFS (1000, 925, 850, 700, 500 hPa): pour les conduits à altitude n'est pas mieux que la GFS, mais la fine grille décrit les côtes de puits, les îles et la mer à 2 m, c'est-à-dire le conduit d'évaporation. Les variables qu'un modèle n'a pas (limite de strate, température de la surface...) se retirent de la demande. A partir de 1.3.2, la source automatique utilise uniquement NOMADS; Open-Meteo sert si NOMADS ne répond pas et pour les cas historiques. Avec la boîte "Mise à jour par elle-même" (éclairée par défaut), la prévision n'est pas cliqué: à l'ouverture, à chaque nouvelle course GFS sur NOMADS (environ 5 heures après l'heure de la course) et lorsque la zone visible sort pour plus d'un quart de la grille; au plus une tentative toutes les 15 minutes, jamais avec un cas historique.

Les demandes Open-Meteo ont des limites par minute, par heure et par jour pour chaque adresse Internet. Les profils téléchargés sont enregistrés sur le disque (Dati/cache-gfs) pour chaque course et chaque modèle: avec la même course, qui change toutes les 6 heures, les points déjà téléchargés ne redemandent pas. Avec la source automatique, vous démarrez à partir de NOMADS et Open-Meteo ne sert que pour les points manquants; avec l'Open-Meteo seulement, à l'heure ou à la limite quotidienne, vous arrêtez immédiatement et dites quand vous essayez à nouveau. Les cas historiques ne sont pas mis en cache.

## 14. Valider le modèle

Les prévisions devraient être comparées aux connexions réelles. Le journal de calcul conserve chaque numéro; l'archive du programme conserve les annonces et les décodages. Pour 432 et 1296 MHz, où les spots sont peu nombreux, ils ont besoin de rapports des opérateurs: qui a fait la connexion, à quelle heure, avec quel signal. Comparez pendant plusieurs heures le gain attendu avec le signal mesuré indique si les seuils doivent être déplacés.

Les programmes d'essai utilisés pour P.452 et ITM sont dans le dossier des outils de code source; les cas d'essai de l'UIT doivent être téléchargés séparément, car le programme ne redistribue pas les données de l'UIT.

## Sources

1. NOAA/NCEP, Global Forecast System (GFS), modèle mondial à 0,25°, quatre courses par jour.
2. Open-Meteo, API de prévision (open-meteo. com), modèle sans faille gfs, variables aux niveaux de pression et métadonnées de course.
3. Copernicus DEM GLO-30 (ESA; WorldDEM © DLR e.V. 2010-2014 e © Airbus Defence and Space GmbH 2014-2018, fourni dans le cadre de Copernicus par l'Union européenne et l'ESA), 1 deuxième arc, cadres GeoTIFF sur le registre ouvert des services web Amazon. Réserve: NASA/USGS Copernicus GLO-30 en Terrain Tiles "skadi" de l'AWS.
4. ITU-R P.453, L'indice de réfraction radio: sa formule et sa date de réfraction, avec des cartes de canaux numériques (groupe d'étude 3, © UIT, utilisation personnelle et non commerciale).
5. B. R. Bean, E. J. Dutton, Radio Météorologie, NBS Monographie 92, 1966: Tableau 6.5 et § 4.4.
6. UIT-R P.452-16, Procédures de prévision pour l'évaluation des interférences entre stations à la surface de la Terre à des fréquences supérieures à 0,1 GHz environ: § 4.2 (différation), eq. 45 (troposcatter), § 4.5 et eq. 49 (conduit).
7. UIT-R P.834, Effets de la réfraction troposphérique sur la propagation des ondes radio.
8. UIT-R P.525, Calcul de l'atténuation de l'espace libre.
9. UIT-R P.526, Propagation par diffraction: eq. 31 (cutcheon) et § 3 (terre sphérique).
10. B. Indermuehle, H. Suzuki, Prédiction de ductage troposphérique basée sur les données du modèle GFS à Inyarrimanha Ilgari Bundara, l'Observatoire de radioastronomie de Murchison CSIRO, Publications de la Société astronomique d'Australie, 2026 (arXiv 2608.12861).
11. D. E. Kerr, Propagation of Short Radio Waves, MIT Radiation Laboratory Series vol. 13, 1951: eq. 17 and 18.
12. G. Hoch DL6WU, «Extremely Long Yagi Antennas», VHF Communications 3/1982, p. 130 et suiv., fig. 1 (mesurée 432 et 1296 MHz en fonction de la longueur de la flèche).
13. UIT-R P.372, Bruit radio: bruit galactique et artificiel pour l'environnement.
14. NOAA/NCEP, NOMADS, filtre GRIB du GFS 0.25° temps (nomads.ncep.noa.gov); format GRIB2 de l'OMM, emballage complexe avec des différences spatiales.
15. Open-Meteo, API de prévisions historiques (archive de prévisions modèles d'environ 2021).
16. LukiBox, TropoLink, conception de routes de troposcatter avec P.617, NBS TN101 et ITM flanqué (GitHub, licence Apache 2.0).
17. UIT-R P.617-5, Techniques de prévision de propagation et données nécessaires à la conception des systèmes de relais radio transhorizontaux, 2019.
18. RSGB, Manuel VHF/UHF; mise en œuvre DL2FZN (Andi-f/troposcatter sur GitHub, 2013).
19. W. F. Moler, D. B. Holden, «Trapospheric scatter propagation and atmospheric circulations», Journal of Research of the NBS 64D, 1960, doi 10.6028/jres.064d.014: signal au-delà de l'horizon (1365 et 9380 MHz, sur la mer) et mouvement vertical de l'air.
20. ARRL Handbook 2022 (99a ed.), § 19.4.3-19.4.4: Temps troposphérique et propagation.
21. S. Franke, B. Somerville, J. Taylor, Les protocoles de communication FT4 et FT8, QEX Juillet/août 2020.
22. W3SZ, seuils numériques en mode lent ( JT65, JT9, QRA64) et choix du mode selon la propagation, 2019.
23. QST, « Le monde au-dessus de 50 MHz », novembre 2022: ouverture du 14 au 15 août 2022 entre le Manitoba et le Kansas/Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palerme IV3NWV, Guide de démarrage rapide de Q65, 3 avril 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss Predictions for Tropospheric Communication Circuits, NBS Technical Note 101, 1967 édition du magazine: § 9 (troposcatter, F(γd), H0), § 10 et Annexe III (climats radio et variabilité dans le temps).
26. Open-Meteo, Historical Weather API (ECMWF ERA5 review depuis 1940; Copernicus Climate Change Service, CC BY 4.0 licence).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), version 2, NOAA National Centers for Environmental Information, doi 10.7289/ V5X63K0Q (domaine public): format de données igra2-data-format.txt et liste des stations.
28. FM-DX Webserver (NoobishSVK et collaborateurs, licence GPL-3.0) et liste publique des serveurs.fmdx. Org.
29. UIT-R P.452-18, Procédures de prévision pour l'évaluation du brouillage entre stations à la surface de la Terre à des fréquences supérieures à 0,1 GHz environ, 2023; cas d'essai du groupe d'étude 3 (exemples de validation), tels que recueillis dans I. Stevanovic, Py452 (GitHub).
30. NTIA/ITS, modèle de terrain irrégulier (IMT) 1.2.2, code de référence et cas d'essai point-point (GitHub NTIA/itm).
31. UIT-R M.1371, Caractéristiques techniques d'un système d'identification automatique utilisant un accès multiple par division de temps dans la bande de fréquences mobiles maritimes VHF.
32. Kystverket (Administration côtière norvégienne), données AIS ouvertes en temps réel, flux CEI 62320-1 sur 153.4.253.27:5631, licence NLOD.
