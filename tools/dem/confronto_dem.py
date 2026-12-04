"""Confronto dei modelli del terreno da una stazione: Copernicus GLO-30, SRTM1 (tessere skadi) e TINITALY 1.1 (10 m, solo Italia).
Uso: python confronto_dem.py <locatore> <quota_antenna_slm_m> <raggio_km> <cartella_tinitaly> <cartella_uscita>
Calcola: quota del punto stazione in ogni modello; orizzonte (angolo di elevazione apparente, k = 4/3) ogni grado di azimut;
differenze di quota fra i modelli sui punti di terra dei profili. Scrive un rapporto di testo e un grafico PNG.
"""
import sys, os, math, glob, gzip, io, urllib.request
import numpy as np, rasterio
from rasterio.warp import transform as rtransform

LOC, HANT, RKM, TDIR, OUT = sys.argv[1], float(sys.argv[2]), float(sys.argv[3]), sys.argv[4], sys.argv[5]
os.makedirs(OUT, exist_ok=True)

def loc2ll(l):
    l = l.upper(); lon = (ord(l[0]) - 65) * 20 - 180; lat = (ord(l[1]) - 65) * 10 - 90
    lon += int(l[2]) * 2; lat += int(l[3]); w, h = 2.0, 1.0
    if len(l) >= 6: w /= 24; h /= 24; lon += (ord(l[4]) - 65) * w; lat += (ord(l[5]) - 65) * h
    if len(l) >= 8: w /= 10; h /= 10; lon += int(l[6]) * w; lat += int(l[7]) * h
    if len(l) >= 10: w /= 24; h /= 24; lon += (ord(l[8]) - 65) * w; lat += (ord(l[9]) - 65) * h
    return lat + h / 2, lon + w / 2

LAT0, LON0 = loc2ll(LOC)
R = 6371000.0; KE = 4 / 3
print(f"stazione {LOC}: {LAT0:.5f} N, {LON0:.5f} E, antenna {HANT:.0f} m s.l.m.")

def get(url):
    with urllib.request.urlopen(urllib.request.Request(url, headers={"User-Agent": "LIVETROPOVHF-dem/1.0"}), timeout=300) as r: return r.read()

# ---- tessere geografiche (1°) da Copernicus e SRTM ----
tiles = sorted({(math.floor(LAT0 + dy), math.floor(LON0 + dx)) for dy in np.linspace(-RKM / 111, RKM / 111, 5)
                for dx in np.linspace(-RKM / 85, RKM / 85, 5)})
cop, srtm = {}, {}
for la, lo in tiles:
    ns, ew = ("N" if la >= 0 else "S") + f"{abs(la):02d}", ("E" if lo >= 0 else "W") + f"{abs(lo):03d}"
    name = f"Copernicus_DSM_COG_10_{ns}_00_{ew}_00_DEM"
    try:
        p = os.path.join(OUT, name + ".tif")
        if not os.path.exists(p): open(p, "wb").write(get(f"https://copernicus-dem-30m.s3.amazonaws.com/{name}/{name}.tif"))
        cop[(la, lo)] = rasterio.open(p)
    except Exception as e: print("Copernicus", name, "assente (mare?)", str(e)[:60])
    try:
        raw = gzip.decompress(get(f"https://s3.amazonaws.com/elevation-tiles-prod/skadi/{ns}/{ns}{ew}.hgt.gz"))
        srtm[(la, lo)] = np.frombuffer(raw, ">i2").reshape(3601, 3601).astype(float)
    except Exception as e: print("SRTM", ns + ew, "assente (mare?)", str(e)[:60])

_arr = {}
def z_cop(lat, lon):
    out = np.full(len(lat), np.nan)
    for (la, lo), ds in cop.items():
        m = (np.floor(lat) == la) & (np.floor(lon) == lo)
        if not m.any(): continue
        if (la, lo) not in _arr: _arr[(la, lo)] = ds.read(1, masked=True).filled(np.nan).astype(float)
        cc, rr = ~ds.transform * (lon[m], lat[m])            # indici frazionari (angolo del pixel)
        out[m] = bil(_arr[(la, lo)], np.array(rr) - 0.5, np.array(cc) - 0.5)
    return out

def z_srtm(lat, lon):
    out = np.full(len(lat), np.nan)
    for (la, lo), a in srtm.items():
        m = (np.floor(lat) == la) & (np.floor(lon) == lo)
        if not m.any(): continue
        r = (la + 1 - lat[m]) * 3600; c = (lon[m] - lo) * 3600
        v = bil(a, r, c); v[v < -1000] = np.nan; out[m] = v
    return out

def bil(a, r, c):
    r0 = np.clip(np.floor(r).astype(int), 0, a.shape[0] - 2); c0 = np.clip(np.floor(c).astype(int), 0, a.shape[1] - 2)
    fr, fc = np.clip(r - r0, 0, 1), np.clip(c - c0, 0, 1)
    return (a[r0, c0] * (1 - fr) * (1 - fc) + a[r0 + 1, c0] * fr * (1 - fc) + a[r0, c0 + 1] * (1 - fr) * fc + a[r0 + 1, c0 + 1] * fr * fc)

# ---- TINITALY (GeoTIFF UTM 32 WGS84, 10 m) ----
tin = []
for p in glob.glob(os.path.join(TDIR, "**", "*.tif"), recursive=True):
    ds = rasterio.open(p); tin.append((ds, ds.read(1, masked=True).filled(np.nan)))
print("tessere TINITALY:", len(tin), "Copernicus:", len(cop), "SRTM:", len(srtm))

def z_tin(lat, lon):
    out = np.full(len(lat), np.nan)
    if not tin: return out
    xs, ys = rtransform("EPSG:4326", tin[0][0].crs, list(lon), list(lat))
    xs, ys = np.array(xs), np.array(ys)
    for ds, a in tin:
        b = ds.bounds; m = (xs >= b.left) & (xs < b.right) & (ys > b.bottom) & (ys <= b.top) & np.isnan(out)
        if not m.any(): continue
        inv = ~ds.transform
        c, r = inv * (xs[m], ys[m])
        v = bil(a, np.array(r) - 0.5, np.array(c) - 0.5); v[v < -100] = np.nan; out[m] = v
    return out

def dest(lat, lon, az, d):
    la1, lo1, az, dd = math.radians(lat), math.radians(lon), math.radians(az), d / R
    la2 = np.arcsin(math.sin(la1) * np.cos(dd) + math.cos(la1) * np.sin(dd) * math.cos(az))
    lo2 = lo1 + np.arctan2(math.sin(az) * np.sin(dd) * math.cos(la1), np.cos(dd) - math.sin(la1) * np.sin(la2))
    return np.degrees(la2), np.degrees(lo2)

MOD = {"Copernicus": z_cop, "SRTM1": z_srtm, "TINITALY": z_tin}
rep = []
w = lambda s: (print(s), rep.append(s))
for k, f in MOD.items():
    z = f(np.array([LAT0]), np.array([LON0]))[0]
    w(f"quota del terreno nel punto stazione, {k}: {z:.1f} m")
d = np.arange(50.0, RKM * 1000 + 1, 20.0)
hor = {k: np.zeros(360) for k in MOD}; dif = {("Copernicus", "TINITALY"): [], ("SRTM1", "TINITALY"): [], ("Copernicus", "SRTM1"): []}
for az in range(360):
    la, lo = dest(LAT0, LON0, az, d)
    zz = {k: f(la, lo) for k, f in MOD.items()}
    for k, z in zz.items():
        z = np.where(np.isnan(z), 0.0, z)       # mare o fuori copertura: livello del mare
        ang = np.degrees(np.arctan((z - HANT) / d - d / (2 * KE * R)))
        hor[k][az] = ang.max()
    land = (zz["TINITALY"] > 2) | (zz["Copernicus"] > 2)
    for (a, b) in dif:
        m = land & np.isfinite(zz[a]) & np.isfinite(zz[b])
        dif[(a, b)].append(zz[a][m] - zz[b][m])
w("")
w(f"differenze di quota sui punti di terra entro {RKM:.0f} km (m): media / mediana / scarto quadratico / 95° percentile assoluto")
for (a, b), L in dif.items():
    x = np.concatenate(L) if L else np.array([])
    if len(x): w(f"  {a} − {b}: {x.mean():+.1f} / {np.median(x):+.1f} / {math.sqrt((x ** 2).mean()):.1f} / {np.percentile(abs(x), 95):.1f}  ({len(x)} punti)")
w("")
w("orizzonte (gradi, k = 4/3): differenza rispetto a TINITALY")
for k in ("Copernicus", "SRTM1"):
    dd_ = hor[k] - hor["TINITALY"]
    w(f"  {k}: media {dd_.mean():+.2f}°, scarto quadratico {math.sqrt((dd_ ** 2).mean()):.2f}°, massimo {abs(dd_).max():.2f}° (azimut {int(np.argmax(abs(dd_)))}°)")
w("")
w("orizzonte per settori di 30° (gradi): azimut  TINITALY  Copernicus  SRTM1")
for s in range(0, 360, 30):
    sl = slice(s, s + 30)
    w(f"  {s:3d}-{s + 29:3d}°  {hor['TINITALY'][sl].max():6.2f}  {hor['Copernicus'][sl].max():6.2f}  {hor['SRTM1'][sl].max():6.2f}")
open(os.path.join(OUT, "confronto_dem.txt"), "w").write("\n".join(rep) + "\n")
np.savetxt(os.path.join(OUT, "orizzonte.csv"), np.column_stack([np.arange(360), hor["TINITALY"], hor["Copernicus"], hor["SRTM1"]]),
           delimiter=",", header="azimut,tinitaly,copernicus,srtm1", fmt="%.3f", comments="")
import matplotlib; matplotlib.use("Agg"); import matplotlib.pyplot as plt
fig, ax = plt.subplots(figsize=(11, 4.2), dpi=130)
for k, c in (("TINITALY", "#2a7f62"), ("Copernicus", "#c0392b"), ("SRTM1", "#2c5aa0")):
    ax.plot(np.arange(360), hor[k], color=c, lw=1.2, label=k)
ax.set_xlim(0, 359); ax.set_xticks(range(0, 361, 30)); ax.set_xlabel("azimut (°)"); ax.set_ylabel("orizzonte (°)")
ax.set_title(f"Orizzonte da {LOC} ({HANT:.0f} m s.l.m.), entro {RKM:.0f} km, k = 4/3"); ax.grid(alpha=.3); ax.legend()
fig.tight_layout(); fig.savefig(os.path.join(OUT, "orizzonte.png"))
