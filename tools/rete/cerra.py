"""LIVETROPOVHF — rete per il profilo fine: CERRA (Copernicus, licenza CC-BY) sui livelli di altezza 15-500 m.
Uso: python cerra.py <AAAA-MM-GG[,AAAA-MM-GG...]> <cartella_luoghi> <out.csv.gz>
Per ogni giorno una richiesta (3 variabili × 11 livelli × 8 analisi = 264 campi, sotto il limite del CDS),
poi si estraggono i profili nei luoghi già usati per WRF e GFS e su una griglia di 0,5° sul Mediterraneo; il GRIB si cancella.
"""
import sys, os, csv, gzip, glob, time, math
import numpy as np, cdsapi, eccodes
dates, pdir, outp = sys.argv[1].split(","), sys.argv[2], sys.argv[3]
LEVS = [15, 30, 50, 75, 100, 150, 200, 250, 300, 400, 500]
pts = []
for p in glob.glob(os.path.join(pdir, "luoghi*.csv")):
    for r in csv.DictReader(open(p)): pts.append((r["id"], float(r["lat"]), float(r["lon"])))
for la in np.arange(30.0, 46.01, 0.5):
    for lo in np.arange(-6.0, 36.01, 0.5):
        pts.append((f"g{la:.1f}_{lo:.1f}", float(la), float(lo)))
seen = set(); pts = [p for p in pts if not (p[0] in seen or seen.add(p[0]))]
print("punti", len(pts), flush=True)
cli = cdsapi.Client(quiet=True)
idx = None
with gzip.open(outp, "wt", newline="") as f:
    w = csv.writer(f)
    w.writerow(["id", "time", "lsm_lat", "lsm_lon"] + [f"{v}{z}" for z in LEVS for v in ("t", "r", "p")])
    for ds in dates:
        y, m, dd = ds.split("-"); day = int(dd)
        g = f"cerra_{y}{m}{day:02d}.grib"
        for k in range(40):
            try:
                t0 = time.time()
                cli.retrieve("reanalysis-cerra-height-levels", {
                    "variable": ["pressure", "relative_humidity", "temperature"],
                    "height_level": [f"{z}_m" for z in LEVS], "data_type": ["reanalysis"], "product_type": ["analysis"],
                    "year": [y], "month": [m], "day": [f"{day:02d}"],
                    "time": ["00:00", "03:00", "06:00", "09:00", "12:00", "15:00", "18:00", "21:00"], "data_format": "grib"}).download(g)
                print(f"giorno {day}: scaricato {os.path.getsize(g) / 1e6:.0f} MB in {time.time() - t0:.0f} s", flush=True)
                break
            except Exception as e:
                msg = str(e)
                print("CDS errore", day, msg[:200], flush=True)
                # coda piena (troppe richieste in attesa per questo dataset): si aspetta il proprio turno
                if "queued requests" in msg or "Maximum number" in msg: time.sleep(180); continue
                if k >= 2: break
                time.sleep(60 * (k + 1))
        if not os.path.exists(g): continue
        data = {}
        with open(g, "rb") as fh:
            while True:
                h = eccodes.codes_grib_new_from_file(fh)
                if h is None: break
                if idx is None:
                    lat = eccodes.codes_get_array(h, "latitudes"); lon = eccodes.codes_get_array(h, "longitudes")
                    lon = np.where(lon > 180, lon - 360, lon)
                    idx = []
                    for pid, la, lo in pts:
                        c = math.cos(math.radians(la))
                        i = int(np.argmin((lat - la) ** 2 + ((lon - lo) * c) ** 2))
                        idx.append((pid, i, float(lat[i]), float(lon[i])))
                    print("indici pronti", flush=True)
                key = (eccodes.codes_get(h, "dataTime"), eccodes.codes_get(h, "level"), eccodes.codes_get(h, "shortName"))
                vals = eccodes.codes_get_values(h)
                data[key] = vals[[i for _, i, _, _ in idx]]
                eccodes.codes_release(h)
        os.remove(g)
        for tt in sorted({k[0] for k in data}):
            ts = f"{y}-{m}-{day:02d}T{tt // 100:02d}:00"
            cols = []
            for z in LEVS:
                for v in ("t", "r", "pres"):
                    cols.append(data.get((tt, z, v)))
            for j, (pid, i, la, lo) in enumerate(idx):
                row = [pid, ts, f"{la:.3f}", f"{lo:.3f}"]
                for c, (z, v) in zip(cols, [(z, v) for z in LEVS for v in ("t", "r", "pres")]):
                    if c is None: row.append("")
                    elif v == "t": row.append(f"{c[j] - 273.15:.2f}")
                    elif v == "r": row.append(f"{c[j]:.1f}")
                    else: row.append(f"{c[j] / 100:.2f}")
                w.writerow(row)
        f.flush()
print("fine", flush=True)
