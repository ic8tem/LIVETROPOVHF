"""LIVETROPOVHF — rete per il profilo fine: scaricamento di prova di un mese (gira sulla CI di GitHub).

Fonti:
  - WRF meteo@uniparthenope (Università di Napoli Parthenope), API pubblica, Italian Open Data License v2.0;
    corsa delle 00 UTC di ogni giorno, prime 24 ore: T e UR a 2 m e a 1000/975/950/925/850 hPa, pressione al mare.
  - GFS d'archivio da Open-Meteo (historical forecast API, CC BY 4.0): stesse grandezze negli stessi luoghi.
  - Radiosondaggi IGRA v2 (NOAA NCEI): Pratica di Mare, Brindisi, Trapani, Cagliari, Ajaccio.
Uso: python scarica.py AAAA-MM cartella [numero_luoghi]
I dati restano negli artifact della CI: non si mettono nel repository.
"""
import sys, os, json, time, math, random, gzip, io, zipfile, csv, urllib.request, urllib.error, datetime as dt

month, out = sys.argv[1], sys.argv[2]
nplaces = int(sys.argv[3]) if len(sys.argv) > 3 else 160
os.makedirs(out, exist_ok=True)
UA = {"User-Agent": "LIVETROPOVHF-rete/0.1 (+https://github.com/ic8tem/LIVETROPOVHF; prova non commerciale)"}
API = "https://api.meteo.uniparthenope.it"
LEV = [1000, 975, 950, 925, 850]

def get(url, tries=3, timeout=120):
    for k in range(tries):
        try:
            with urllib.request.urlopen(urllib.request.Request(url, headers=UA), timeout=timeout) as r:
                return r.read()
        except Exception as e:
            err = e
            time.sleep(5 * (k + 1))
    raise err

def log(*a): print(*a, flush=True)

resume = len(sys.argv) > 4 and sys.argv[4] == "riprendi"
if resume:
    # wrf.csv.gz troncato da un run interrotto: si recupera quello che c'è e si scaricano solo GFS e IGRA
    import zlib
    rawz = open(os.path.join(out, "wrf.csv.gz"), "rb").read()
    txt = zlib.decompressobj(16 + zlib.MAX_WBITS).decompress(rawz).decode("utf-8", "replace")
    lines = txt.split("\n")[:-1]
    ids = {l.split(",")[0] for l in lines[1:]}
    with gzip.open(os.path.join(out, "wrf.csv.gz"), "wt") as f: f.write("\n".join(lines) + "\n")
    sel = [tuple(r.values()) for r in csv.DictReader(open(os.path.join(out, "luoghi.csv"))) if r["id"] in ids]
    sel = [(a, b, float(c), float(d), e) for a, b, c, d, e in sel]
    with open(os.path.join(out, "luoghi.csv"), "w", newline="") as f:
        w = csv.writer(f); w.writerow(["id", "tipo", "lat", "lon", "nome"]); w.writerows(sel)
    log("ripresa: righe WRF", len(lines) - 1, "luoghi", len(sel))
# ---------- luoghi ----------
raw = [] if resume else json.loads(get(API + "/places", timeout=300))
items = raw if isinstance(raw, list) else (raw.get("places") or list(raw.values()))
pl = []
for x in items:
    if not isinstance(x, dict) or "id" not in x: continue
    try: lon, lat = x["pos"]["coordinates"][:2]
    except Exception: continue
    pid = x["id"]; kind = "".join(c for c in pid if c.isalpha())
    pl.append((pid, kind, float(lat), float(lon), (x.get("name") or {}).get("it", "")))
log("luoghi totali", len(pl))
from collections import Counter
log("tipi", Counter(p[1] for p in pl).most_common(25))
sea = [p for p in pl if p[1] in ("ca", "med", "IIM")]
com = [p for p in pl if p[1] == "com"]
random.seed(20220401)
if resume: com = sea = []
# comuni: un campione distribuito, uno per cella di 0,5° quando possibile
cells = {}
for p in com:
    cells.setdefault((round(p[2] * 2), round(p[3] * 2)), []).append(p)
comsel = [random.choice(v) for v in cells.values()]
random.shuffle(comsel)
seasel = sea[:]
random.shuffle(seasel)
if not resume:
    sel = seasel[: nplaces // 3] + comsel[: nplaces - min(len(seasel), nplaces // 3)]
    with open(os.path.join(out, "luoghi.csv"), "w", newline="") as f:
        w = csv.writer(f); w.writerow(["id", "tipo", "lat", "lon", "nome"]); w.writerows(sel)
log("scelti", len(sel), "di cui mare", sum(1 for p in sel if p[1] != "com"))

# ---------- WRF ----------
y, m = map(int, month.split("-"))
d0 = dt.date(y, m, 1); d1 = (d0.replace(day=28) + dt.timedelta(days=4)).replace(day=1)
days = [d0 + dt.timedelta(days=i) for i in range((d1 - d0).days)]
fields = ["t2c", "rh2", "slp", "u10m", "v10m"] + [f"tc{l}" for l in LEV] + [f"rh{l}" for l in LEV] + [f"u{l}" for l in LEV] + [f"v{l}" for l in LEV]
wf = open(os.devnull, "w") if resume else gzip.open(os.path.join(out, "wrf.csv.gz"), "wt", newline="")
ww = csv.writer(wf); ww.writerow(["id", "time"] + fields)
calls = ok = 0; t0 = time.time()
for p in ([] if resume else sel):
    for d in days:
        url = f"{API}/products/wrf5/timeseries/{p[0]}?date={d:%Y%m%d}Z0000"
        calls += 1
        try:
            j = json.loads(get(url))
            ts = j.get("timeseries", [])[:24]
            for r in ts:
                ww.writerow([p[0], r.get("dateTime")] + [r.get(k, "") for k in fields])
            ok += 1 if ts else 0
        except Exception as e:
            log("WRF errore", p[0], d, e)
        time.sleep(0.4)
    log(f"WRF {p[0]} {p[4]} ok {ok}/{calls} in {time.time() - t0:.0f} s")
    wf.flush()
wf.close()

# ---------- GFS (Open-Meteo, archivio delle previsioni) ----------
hv = ["temperature_2m", "relative_humidity_2m", "surface_pressure", "pressure_msl", "surface_temperature", "wind_speed_10m"]
for l in LEV: hv += [f"temperature_{l}hPa", f"relative_humidity_{l}hPa", f"geopotential_height_{l}hPa"]
gf = gzip.open(os.path.join(out, "gfs.csv.gz"), "wt", newline="")
gw = csv.writer(gf); gw.writerow(["id", "time", "elev"] + hv)
for i in range(0, len(sel), 40):
    chunk = sel[i:i + 40]
    url = ("https://historical-forecast-api.open-meteo.com/v1/forecast?latitude=" + ",".join(f"{p[2]:.4f}" for p in chunk) +
           "&longitude=" + ",".join(f"{p[3]:.4f}" for p in chunk) + "&models=gfs_seamless&hourly=" + ",".join(hv) +
           f"&start_date={d0}&end_date={d1 - dt.timedelta(days=1)}&timezone=GMT")
    j = json.loads(get(url, timeout=300))
    j = j if isinstance(j, list) else [j]
    for p, r in zip(chunk, j):
        h = r["hourly"]
        for k, t in enumerate(h["time"]):
            gw.writerow([p[0], t, r.get("elevation", "")] + [h.get(v, [None] * len(h["time"]))[k] for v in hv])
    log("GFS", i + len(chunk), "luoghi")
    time.sleep(10)
gf.close()

# ---------- IGRA ----------
st = {"ITM00016245": "Pratica di Mare", "ITM00016320": "Brindisi", "ITM00016429": "Trapani", "ITM00016560": "Cagliari", "FRM00007761": "Ajaccio"}
igf = gzip.open(os.path.join(out, "igra.csv.gz"), "wt", newline="")
iw = csv.writer(igf); iw.writerow(["station", "time", "p_hPa", "z_m", "t_C", "rh", "dpd_C"])
for sid in st:
    try:
        z = zipfile.ZipFile(io.BytesIO(get(f"https://www.ncei.noaa.gov/data/integrated-global-radiosonde-archive/access/data-por/{sid}-data.txt.zip", timeout=600)))
        txt = z.read(z.namelist()[0]).decode("ascii", "replace").splitlines()
        cur = None; n = 0
        for line in txt:
            if line.startswith("#"):
                yy, mm, dd, hh = int(line[13:17]), int(line[18:20]), int(line[21:23]), int(line[24:26])
                cur = f"{yy:04d}-{mm:02d}-{dd:02d}T{hh:02d}:00" if (yy, mm) == (y, m) and hh != 99 else None
                if cur: n += 1
                continue
            if not cur: continue
            p = int(line[9:15]); gph = int(line[16:21]); t = int(line[22:27]); rh = int(line[28:33]); dpd = int(line[34:39])
            if p < 0 or p > 110000 or p < 70000: continue
            iw.writerow([sid, cur, p / 100, gph if gph > -8888 else "", t / 10 if t > -8888 else "", rh / 10 if rh > -8888 else "", dpd / 10 if dpd > -8888 else ""])
        log("IGRA", sid, st[sid], n, "sondaggi")
    except Exception as e:
        log("IGRA errore", sid, e)
igf.close()
log("fine")
