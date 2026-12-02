"""Confronto GFS ↔ WRF ↔ radiosondaggi IGRA sul gradiente di rifrattività per fasce (secondo giro)."""
import sys, os, csv, gzip, math, statistics as S, glob
d = sys.argv[1]
LEV = [1000, 975, 950, 925, 850]
BANDS = [(0, 300), (300, 700), (700, 1500)]
def es(t): return 6.112 * math.exp(17.62 * t / (243.12 + t))
def N(p, t, rh): T = t + 273.15; return 77.6 / T * (p + 4810 * rh / 100 * es(t) / T)
f = lambda x: float(x) if x not in ("", None, "None") else None
def grads(pts):
    out = []
    for a, b in BANDS:
        sel = [q for q in pts if a - 1 <= q[0] <= b + 250]
        if len(sel) < 2: out.append(None); continue
        lo = min(sel, key=lambda q: abs(q[0] - max(a, 2))); hi = min(sel, key=lambda q: abs(q[0] - b))
        out.append((hi[1] - lo[1]) / (hi[0] - lo[0]) * 1000 if hi[0] > lo[0] + 30 else None)
    return out
def prof(slp, t2, rh2, tl, rhl, zl=None):
    pts = [(2.0, N(slp, t2, rh2))]
    for i, l in enumerate(LEV):
        if l > slp - 1 or tl[i] is None or rhl[i] is None: continue
        z = zl[i] if zl and zl[i] is not None else 287.05 * ((t2 + tl[i]) / 2 + 273.15) / 9.80665 * math.log(slp / l)
        if z > 2: pts.append((z, N(l, tl[i], rhl[i])))
    return sorted(pts)
places = {}
for p in glob.glob(os.path.join(d, "luoghi*.csv")):
    for r in csv.DictReader(open(p)): places.setdefault(r["id"], r)
wrf = {}
for p in glob.glob(os.path.join(d, "wrf*.csv.gz")):
    try:
        for r in csv.DictReader(gzip.open(p, "rt")):
            t = r["time"]; key = (r["id"], f"{t[0:4]}-{t[4:6]}-{t[6:8]}T{t[9:11]}:00")
            try: wrf[key] = grads(prof(f(r["slp"]), f(r["t2c"]), f(r["rh2"]), [f(r[f"tc{l}"]) for l in LEV], [f(r[f"rh{l}"]) for l in LEV]))
            except Exception: pass
    except EOFError: print("troncato:", p)
gfs = {}
for p in glob.glob(os.path.join(d, "gfs*.csv.gz")):
    for r in csv.DictReader(gzip.open(p, "rt")):
        try:
            el = f(r["elev"]) or 0
            zl = [None if f(r[f"geopotential_height_{l}hPa"]) is None else f(r[f"geopotential_height_{l}hPa"]) - el for l in LEV]
            gfs[(r["id"], r["time"])] = grads(prof(f(r["pressure_msl"]), f(r["temperature_2m"]), f(r["relative_humidity_2m"]), [f(r[f"temperature_{l}hPa"]) for l in LEV], [f(r[f"relative_humidity_{l}hPa"]) for l in LEV], zl))
        except Exception: pass
SUP = -79
def table(title, pairs, la, lb):
    print(f"\n== {title}")
    for bi, (a, b) in enumerate(BANDS):
        pr = [(x[bi], y[bi]) for x, y in pairs if x[bi] is not None and y[bi] is not None]
        if len(pr) < 8: print(f"  {a}-{b} m: pochi dati ({len(pr)})"); continue
        xs, ys = [p[0] for p in pr], [p[1] for p in pr]
        sx, sy = sum(v <= SUP for v in xs), sum(v <= SUP for v in ys); both = sum(1 for x, y in pr if x <= SUP and y <= SUP)
        print(f"  {a}-{b} m: n {len(pr)}, media {la} {S.mean(xs):.0f} / {lb} {S.mean(ys):.0f} N/km, scarto {S.mean(x - y for x, y in pr):+.0f}, "
              f"corr {S.correlation(xs, ys):.2f}, MAE {S.mean(abs(x - y) for x, y in pr):.0f}; super-rifr. {la} {sx}, {lb} {sy}, entrambi {both}"
              + (f", {lb} visti da {la} {both / sy:.0%}" if sy else "") + (f", {la} confermati {both / sx:.0%}" if sx else ""))
both = [(k, gfs[k], wrf[k]) for k in wrf if k in gfs]
for kind, test in (("mare", lambda t: t not in ("com",) and not t.startswith("staz")), ("terra", lambda t: t == "com")):
    sub = [(g, w) for k, g, w in both if test(places.get(k[0], {}).get("tipo", ""))]
    if sub: table(f"GFS contro WRF, {kind} ({len({k[0] for k, g, w in both if test(places.get(k[0], {}).get('tipo', ''))})} luoghi)", sub, "GFS", "WRF")
# radiosondaggi
snd = {}
p = os.path.join(d, "igra.csv.gz")
if os.path.exists(p):
    for r in csv.DictReader(gzip.open(p, "rt")): snd.setdefault((r["station"], r["time"]), []).append(r)
igra, igmin = {}, {}
for (sid, t), rows in snd.items():
    # quote ricavate dalla pressione (ipsometrica) a partire dal livello più basso: l'altezza geopotenziale manca spesso al suolo
    lev = []
    for r in rows:
        pp, tc, rh, dpd = f(r["p_hPa"]), f(r["t_C"]), f(r["rh"]), f(r["dpd_C"])
        if pp is None or tc is None: continue
        if rh is None and dpd is not None: rh = 100 * es(tc - dpd) / es(tc)
        if rh is None: continue
        lev.append((pp, tc, min(100.0, rh)))
    lev = sorted(set(lev), key=lambda x: -x[0])
    if len(lev) < 3: continue
    pts, z = [(2.0, N(*lev[0]))], 2.0
    for (p1, t1, _), (p2, t2, rh2) in zip(lev, lev[1:]):
        z += 287.05 * ((t1 + t2) / 2 + 273.15) / 9.80665 * math.log(p1 / p2)
        pts.append((z, N(p2, t2, rh2)))
    igra[(sid, t)] = grads(pts)
    try: igmin[(sid, t)] = mindn(pts)
    except NameError: pass

st = {}
for p in glob.glob(os.path.join(d, "luoghi*.csv")):
    for r in csv.DictReader(open(p)):
        if r["tipo"].startswith("staz:"): st[r["tipo"][5:]] = r["id"]
print("WRF nelle stazioni:", sum(1 for k in wrf if k[0] in set(st.values())), "GFS nelle stazioni:", sum(1 for k in gfs if k[0] in set(st.values())))
print("stazioni con luogo:", len(st), "sondaggi:", len(igra), "di cui con luogo:", sum(1 for k in igra if k[0] in st))
pg, pw, gw3 = [], [], []
for (sid, t), gi in igra.items():
    pid = st.get(sid)
    if not pid: continue
    g = gfs.get((pid, t)); w = wrf.get((pid, t))
    if g: pg.append((g, gi))
    if w: pw.append((w, gi))
table("GFS contro radiosondaggi", pg, "GFS", "RS")
table("WRF contro radiosondaggi", pw, "WRF", "RS")
