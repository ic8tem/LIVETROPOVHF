# Modello statistico delle aperture tropo sui 2 m — prova per regioni lasciate fuori

Righe: 2721131 (1428533 aperture, 1292598 non aperture campionate al 15%).

| Regione di prova | Righe | Aperture | AUC modello | AUC solo condotto/gradiente | Brier |
|---|---|---|---|---|---|
| EU | 555275 | 273560 | 0.800 | 0.467 | 0.202 |
| AM | 14210 | 8571 | 0.856 | 0.491 | 0.146 |
| AS | 1 | 0 | — | — | — |
| OC | 2151645 | 1146402 | 0.843 | 0.551 | 0.158 |

AUC 0,5 = a caso, 1 = perfetto. «Solo condotto/gradiente» usa il solo gradiente più negativo lungo la tratta: il modello serve se lo batte nella regione che non ha mai visto.

Grandezze: Km, LocalHour, MonthSin, MonthCos, AbsLat, Ns_mean, Ns_ext, DN1km_mean, DN1km_ext, MaxGrad_mean, MaxGrad_ext, Duct_mean, Duct_ext, DuctBaseAgl_mean, DuctBaseAgl_ext, DuctThick_mean, DuctThick_ext, DuctDef_mean, DuctDef_ext, SurfDuct_mean, SurfDuct_ext, LayerDb_mean, LayerDb_ext, Blh_mean, Blh_ext, Wind10_mean, Wind10_ext, Cape_mean, Cape_ext, StabDb_mean, StabDb_ext, KDrop_mean, KDrop_ext, Sea_mean, Sea_ext, SeaAirDb_mean, SeaAirDb_ext, W850_mean, W850_ext, VertDb_mean, VertDb_ext.
