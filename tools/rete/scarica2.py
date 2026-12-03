"""LIVETROPOVHF — rete per il profilo fine, secondo giro (CI di GitHub).
  luoghi <cartella> <n_terra>                  comuni sparsi (uno per cella di 0,5°) + luogo WRF più vicino a ogni radiosondaggio
  wrf <luoghi.csv> <AAAA-MM> <out.csv.gz> <i> <n>   WRF Parthenope (corsa 00 UTC, prime 24 h) per la parte i di n
  gfs <luoghi.csv> <AAAA-MM> <out.csv.gz>      GFS d'archivio (Open-Meteo)
  igra <AAAA-MM[,AAAA-MM...]> <out.csv.gz>     radiosondaggi IGRA v2 dei mesi (con tipo di livello)
Fonti: meteo@uniparthenope (IODL 2.0), Open-Meteo (CC BY 4.0), NOAA NCEI IGRA v2. I dati restano negli artifact.
"""
import sys, os, json, time, random, gzip, io, zipfile, csv, urllib.request, datetime as dt
UA = {"User-Agent": "LIVETROPOVHF-rete/0.2 (+https://github.com/ic8tem/LIVETROPOVHF; ricerca non commerciale)"}
API = "https://api.meteo.uniparthenope.it"
LEV = [1000, 975, 950, 925, 850]
STAZ = {  # IGRA v2: id, nome, lat, lon
    "ITM00016245": ("Pratica di Mare", 41.65, 12.43), "ITM00016320": ("Brindisi", 40.65, 17.95),
    "ITM00016429": ("Trapani", 37.92, 12.50), "ITM00016560": ("Cagliari", 39.25, 9.06),
    "ITM00016546": ("Decimomannu", 39.35, 8.97), "FRM00007761": ("Ajaccio", 41.92, 8.80),
    "ITM00016080": ("Milano Linate", 45.43, 9.28), "ITM00016045": ("Udine Rivolto", 45.98, 13.05),
    "ITM00016144": ("San Pietro Capofiume", 44.65, 11.62), "ITM00016113": ("Cuneo Levaldigi", 44.55, 7.62),
    "ITM00016332": ("Grottaglie", 40.52, 17.40), "ITM00016310": ("Capo Colonna", 39.03, 17.13),
}
if os.environ.get("STAZ_EXTRA"):  # stazioni in più da un CSV sid,nome,lat,lon
    for r in csv.DictReader(open(os.environ["STAZ_EXTRA"])): STAZ[r["sid"]] = (r["nome"], float(r["lat"]), float(r["lon"]))
if os.environ.get("STAZ_SOLO"):  # solo queste stazioni (job in parallelo)
    _solo = set(os.environ["STAZ_SOLO"].split(",")); STAZ = {k: v for k, v in STAZ.items() if k in _solo}
def log(*a): print(*a, flush=True)
def get(url, tries=3, timeout=120):
    err = None
    for k in range(tries):
        try:
            with urllib.request.urlopen(urllib.request.Request(url, headers=UA), timeout=timeout) as r: return r.read()
        except Exception as e:
            err = e; time.sleep(5 * (k + 1))
    raise err
def days_of(month):
    y, m = map(int, month.split("-")); d0 = dt.date(y, m, 1); d1 = (d0.replace(day=28) + dt.timedelta(days=4)).replace(day=1)
    return [d0 + dt.timedelta(days=i) for i in range((d1 - d0).days)]
def read_places(p): return [(r["id"], r["tipo"], float(r["lat"]), float(r["lon"]), r["nome"]) for r in csv.DictReader(open(p))]
def write_places(p, rows):
    with open(p, "w", newline="") as f:
        w = csv.writer(f); w.writerow(["id", "tipo", "lat", "lon", "nome"]); w.writerows(rows)

cmd = sys.argv[1]
if cmd == "luoghi":
    out, n = sys.argv[2], int(sys.argv[3]); os.makedirs(out, exist_ok=True)
    raw = json.loads(get(API + "/places", timeout=300))
    items = raw if isinstance(raw, list) else (raw.get("places") or list(raw.values()))
    com = []
    for x in items:
        if not isinstance(x, dict) or not str(x.get("id", "")).startswith("com"): continue
        try: lon, lat = x["pos"]["coordinates"][:2]
        except Exception: continue
        com.append((x["id"], "com", float(lat), float(lon), (x.get("name") or {}).get("it", "")))
    random.seed(20221202); cells = {}
    for p in com: cells.setdefault((round(p[2] * 2), round(p[3] * 2)), []).append(p)
    sel = [random.choice(v) for v in cells.values()]; random.shuffle(sel)
    write_places(os.path.join(out, "luoghi_terra.csv"), sel[:n])
    st = []
    for sid, (nome, la, lo) in STAZ.items():
        try:
            j = json.loads(get(f"{API}/places/search/bycoords/{la}/{lo}"))
            st.append((j["id"], "staz:" + sid, j["pos"]["coordinates"][1], j["pos"]["coordinates"][0], nome))
        except Exception as e: log("luogo per", sid, e)
    write_places(os.path.join(out, "luoghi_staz.csv"), st)
    log("terra", len(sel[:n]), "di", len(sel), "celle; stazioni", st)
elif cmd == "wrf":
    pl, month, outp, i, n = sys.argv[2], sys.argv[3], sys.argv[4], int(sys.argv[5]), int(sys.argv[6])
    places = read_places(pl)[i::n]
    fields = ["t2c", "rh2", "slp", "u10m", "v10m"] + [f"tc{l}" for l in LEV] + [f"rh{l}" for l in LEV]
    with gzip.open(outp, "wt", newline="") as wf:
        w = csv.writer(wf); w.writerow(["id", "time"] + fields); t0 = time.time(); ok = calls = 0
        for p in places:
            for d in days_of(month):
                calls += 1
                try:
                    ts = json.loads(get(f"{API}/products/wrf5/timeseries/{p[0]}?date={d:%Y%m%d}Z0000")).get("timeseries", [])[:24]
                    for r in ts: w.writerow([p[0], r.get("dateTime")] + [r.get(k, "") for k in fields])
                    ok += 1 if ts else 0
                except Exception as e: log("WRF errore", p[0], d, e)
                time.sleep(0.3)
            wf.flush(); log(f"WRF {p[0]} {p[4]} ok {ok}/{calls} in {time.time() - t0:.0f} s")
elif cmd == "gfs":
    pl, month, outp = sys.argv[2], sys.argv[3], sys.argv[4]
    sel = read_places(pl); days = days_of(month)
    hv = ["temperature_2m", "relative_humidity_2m", "surface_pressure", "pressure_msl", "surface_temperature", "wind_speed_10m"]
    for l in LEV: hv += [f"temperature_{l}hPa", f"relative_humidity_{l}hPa", f"geopotential_height_{l}hPa"]
    with gzip.open(outp, "wt", newline="") as gf:
        gw = csv.writer(gf); gw.writerow(["id", "time", "elev"] + hv)
        for k in range(0, len(sel), 40):
            chunk = sel[k:k + 40]
            url = ("https://historical-forecast-api.open-meteo.com/v1/forecast?latitude=" + ",".join(f"{p[2]:.4f}" for p in chunk) +
                   "&longitude=" + ",".join(f"{p[3]:.4f}" for p in chunk) + "&models=gfs_seamless&hourly=" + ",".join(hv) +
                   f"&start_date={days[0]}&end_date={days[-1]}&timezone=GMT")
            j = json.loads(get(url, timeout=300)); j = j if isinstance(j, list) else [j]
            for p, r in zip(chunk, j):
                h = r["hourly"]
                for q, t in enumerate(h["time"]): gw.writerow([p[0], t, r.get("elevation", "")] + [h.get(v, [None] * len(h["time"]))[q] for v in hv])
            log("GFS", k + len(chunk), "luoghi"); time.sleep(10)
elif cmd == "igra":
    month, outp = sys.argv[2], sys.argv[3]
    mesi = {tuple(map(int, x.split("-"))) for x in month.split(",")}  # uno o più mesi AAAA-MM separati da virgole
    with gzip.open(outp, "wt", newline="") as igf:
        iw = csv.writer(igf); iw.writerow(["station", "time", "lvl", "p_hPa", "z_m", "t_C", "rh", "dpd_C"])
        for sid, (nome, _, _) in STAZ.items():
            try:
                raw, err = None, None
                for k in range(6):  # due indirizzi dello stesso archivio NCEI; il server risponde a volte 503
                    for base in ("ftp://ftp.ncei.noaa.gov/pub/data/igra/data/data-por/",
                                 "https://www.ncei.noaa.gov/data/integrated-global-radiosonde-archive/access/data-por/",
                                 "https://www.ncei.noaa.gov/pub/data/igra/data/data-por/"):
                        try: raw = get(base + f"{sid}-data.txt.zip", tries=1, timeout=600); break
                        except Exception as e: err = e; log("IGRA nuovo tentativo", sid, base.split("/")[3], e)
                    if raw: break
                    time.sleep(20 * (k + 1) + random.random() * 10)
                if raw is None: raise err
                z = zipfile.ZipFile(io.BytesIO(raw))
                cur = None; n = 0
                for line in z.read(z.namelist()[0]).decode("ascii", "replace").splitlines():
                    if line.startswith("#"):
                        yy, mm, dd, hh = int(line[13:17]), int(line[18:20]), int(line[21:23]), int(line[24:26])
                        cur = f"{yy:04d}-{mm:02d}-{dd:02d}T{hh:02d}:00" if (yy, mm) in mesi and hh != 99 else None
                        n += 1 if cur else 0; continue
                    if not cur: continue
                    p = int(line[9:15]); gph = int(line[16:21]); t = int(line[22:27]); rh = int(line[28:33]); dpd = int(line[34:39])
                    if p < 70000 or p > 110000: continue
                    iw.writerow([sid, cur, line[0:2], p / 100, gph if gph > -8888 else "", t / 10 if t > -8888 else "",
                                 rh / 10 if rh > -8888 else "", dpd / 10 if dpd > -8888 else ""])
                log("IGRA", sid, nome, n, "sondaggi")
            except Exception as e: log("IGRA errore", sid, nome, e)
