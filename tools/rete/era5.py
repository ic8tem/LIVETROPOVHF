"""LIVETROPOVHF — rete per il profilo fine: ERA5 sui livelli di modello dall'archivio pubblico ARCO
(Google Cloud, accesso anonimo, dati Copernicus C3S/ECMWF). Nessuna coda: si leggono direttamente i blocchi Zarr.
Uso: python era5.py sonda
     python era5.py <AAAA-MM-GG[,...]> <cartella_luoghi> <out.csv.gz>
Per ogni ora sinottica (ogni 3 h) si leggono temperatura, umidità specifica e geopotenziale sui livelli 115-137
(da circa 10 m a circa 1 km), più pressione al suolo, T e Td a 2 m e, se presenti, i parametri di condotto di ECMWF.
Le quote sono sopra il suolo del modello; la pressione dei livelli si ricava per via idrostatica dalla pressione al suolo.
"""
import sys, os, csv, gzip, glob, math, time
import numpy as np, gcsfs, xarray as xr
B = "gcp-public-data-arco-era5"
ML = f"{B}/ar/model-level-1h-0p25deg.zarr-v1"
SL = f"{B}/ar/full_37-1h-0p25deg-chunk-1.zarr-v3"
fs = gcsfs.GCSFileSystem(token="anon")
op = lambda p: xr.open_zarr(fs.get_mapper(p), chunks=None, consolidated=True)
DUCT = ["duct_base_height", "trapping_layer_base_height", "trapping_layer_top_height",
        "mean_vertical_gradient_of_refractivity_inside_trapping_layer",
        "minimum_vertical_gradient_of_refractivity_inside_trapping_layer"]
if sys.argv[1] == "sonda":
    s = op(SL); print([v for v in s.data_vars if any(k in v for k in ("duct", "trapping", "refract", "surface_pressure", "dewpoint", "geopotential_at"))])
    for v in DUCT + ["surface_pressure", "geopotential_at_surface"]:
        if v in s: print(v, s[v].dims, s[v].attrs.get("units"))
    m = op(ML); t = m["temperature"].sel(time="2022-04-13T00:00")
    print("ML ok", t.dims, float(t.isel(hybrid=-1, latitude=200, longitude=57).values))
    sys.exit()
import datetime as dt
dates, pdir, outp = sys.argv[1].split(","), sys.argv[2], sys.argv[3]
if len(dates) == 1 and len(dates[0]) == 7:  # un mese intero AAAA-MM
    d0 = dt.date(*map(int, dates[0].split("-")), 1); d1 = (d0.replace(day=28) + dt.timedelta(days=4)).replace(day=1)
    dates = [str(d0 + dt.timedelta(days=i)) for i in range((d1 - d0).days)]
GRID = float(os.environ.get("ERA5_GRID", "0.5"))  # passo della griglia mediterranea (0 = nessuna griglia)
L0 = 115  # livello di modello più alto letto (≈ 1 km)
G, R = 9.80665, 287.05
pts = []
for p in glob.glob(os.path.join(pdir, "luoghi*.csv")):
    for r in csv.DictReader(open(p)): pts.append((r["id"], float(r["lat"]), float(r["lon"])))
for la in (np.arange(30.0, 46.01, GRID) if GRID > 0 else []):
    for lo in np.arange(-6.0, 36.01, GRID):
        pts.append((f"g{la:.1f}_{lo:.1f}", float(la), float(lo)))
seen = set(); pts = [p for p in pts if not (p[0] in seen or seen.add(p[0]))]
pts = [p for p in pts if 29.0 <= p[1] <= 47.5 and -7.0 <= p[2] <= 37.5]
print("punti", len(pts), flush=True)
ml, sl = op(ML), op(SL)
lat = ml.latitude.values; lon = ml.longitude.values
ila = np.where((lat >= 29.0) & (lat <= 47.75))[0]
ilo = np.where((lon >= 352.0) | (lon <= 37.75))[0]
sla, slo = lat[ila], np.where(lon[ilo] > 180, lon[ilo] - 360, lon[ilo])
idx = []
for pid, la, lo in pts:
    i = int(np.argmin(np.abs(sla - la))); j = int(np.argmin(np.abs(slo - lo)))
    idx.append((pid, i, j, float(sla[i]), float(slo[j])))
II = np.array([q[1] for q in idx]); JJ = np.array([q[2] for q in idx])
hy = ml.hybrid.values; ih = np.where(hy >= L0)[0]; LEV = [int(h) for h in hy[ih]]
duct = [v for v in DUCT if v in sl]
print("livelli", LEV[0], "-", LEV[-1], "parametri di condotto:", duct, flush=True)
zs = sl["geopotential_at_surface"]
# campo costante, ma nell'archivio ha l'asse dei tempi (vuoto prima del 1940): si legge alla prima data richiesta
zs = (zs.sel(time=f"{dates[0]}T00:00") if "time" in zs.dims else zs).isel(latitude=ila, longitude=ilo).values[II, JJ] / G
print("quota del suolo: valide", int(np.isfinite(zs).sum()), "su", zs.size, flush=True)
if not np.isfinite(zs).all(): raise SystemExit("quota del suolo non valida")
def get(ds, v, ts, lev=None):
    a = ds[v].sel(time=ts)
    if lev is not None: a = a.isel(hybrid=lev)
    for k in range(4):
        try: return a.isel(latitude=ila, longitude=ilo).values
        except Exception as e:
            print("lettura ripetuta", v, ts, str(e)[:120], flush=True); time.sleep(20 * (k + 1))
    raise RuntimeError(f"lettura fallita {v} {ts}")
with gzip.open(outp, "wt", newline="") as f:
    w = csv.writer(f)
    w.writerow(["id", "time", "lsm_lat", "lsm_lon", "zs", "sp", "t2", "d2"] + duct +
               [f"{v}{L}" for L in LEV for v in ("z", "p", "t", "r")])
    for ds in dates:
        for hh in range(0, 24, 3):
            ts = f"{ds}T{hh:02d}:00"; t0 = time.time()
            T = get(ml, "temperature", ts, ih)[:, II, JJ]          # (lev, punti) K
            Q = get(ml, "specific_humidity", ts, ih)[:, II, JJ]
            Z = get(ml, "geopotential", ts, ih)[:, II, JJ] / G - zs  # m sopra il suolo
            sp = get(sl, "surface_pressure", ts)[II, JJ] / 100
            t2 = get(sl, "2m_temperature", ts)[II, JJ] - 273.15
            d2 = get(sl, "2m_dewpoint_temperature", ts)[II, JJ] - 273.15
            dv = [get(sl, v, ts)[II, JJ] for v in duct]
            # pressione dei livelli: integrazione idrostatica dal suolo verso l'alto (livelli dal basso)
            Tv = T * (1 + 0.608 * Q)
            P = np.empty_like(T); n = T.shape[0]
            P[n - 1] = sp * np.exp(-G * Z[n - 1] / (R * Tv[n - 1]))
            for k in range(n - 2, -1, -1):
                P[k] = P[k + 1] * np.exp(-G * (Z[k] - Z[k + 1]) / (R * (Tv[k] + Tv[k + 1]) / 2))
            Tc = T - 273.15
            e = Q * P / (0.622 + 0.378 * Q)
            es = 6.112 * np.exp(17.62 * Tc / (243.12 + Tc))
            RH = np.clip(100 * e / es, 0, 100)
            for j, (pid, _, _, la, lo) in enumerate(idx):
                row = [pid, ts, f"{la:.2f}", f"{lo:.2f}", f"{zs[j]:.0f}", f"{sp[j]:.2f}", f"{t2[j]:.2f}", f"{d2[j]:.2f}"]
                row += ["" if not np.isfinite(a[j]) else f"{a[j]:.4g}" for a in dv]
                for k in range(n):
                    row += [f"{Z[k, j]:.1f}", f"{P[k, j]:.2f}", f"{Tc[k, j]:.2f}", f"{RH[k, j]:.1f}"]
                w.writerow(row)
            f.flush()
            print(f"{ts}: {time.time() - t0:.0f} s", flush=True)
print("fine", flush=True)
