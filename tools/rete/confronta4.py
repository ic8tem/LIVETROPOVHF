"""ERA5 sui livelli di modello (10 m - 1 km) contro radiosondaggi, GFS e WRF: gradiente di rifrattività nelle fasce 0-100, 100-300, 300-500 m."""
import sys, os, csv, gzip, glob, math, statistics as S
d = sys.argv[1]
LEVS = [15, 30, 50, 75, 100, 150, 200, 250, 300, 400, 500]
BANDS = [(0, 100), (100, 300), (300, 500)]
SUP = -79
def es(t): return 6.112 * math.exp(17.62 * t / (243.12 + t))
def N(p, t, rh): T = t + 273.15; return 77.6 / T * (p + 4810 * rh / 100 * es(t) / T)
f = lambda x: float(x) if x not in ("", None, "None") else None
def grads(pts):
    out = []
    for a, b in BANDS:
        sel = [q for q in pts if a - 1 <= q[0] <= b + 150]
        if len(sel) < 2: out.append(None); continue
        lo = min(sel, key=lambda q: abs(q[0] - max(a, 2))); hi = min(sel, key=lambda q: abs(q[0] - b))
        out.append((hi[1] - lo[1]) / (hi[0] - lo[0]) * 1000 if hi[0] > lo[0] + 20 else None)
    return out
def mindn(pts):
    v = [(b[1] - a[1]) / (b[0] - a[0]) * 1000 for a, b in zip(pts, pts[1:]) if b[0] > a[0] and b[0] <= 520]
    return min(v) if v else None
places = {}
for p in glob.glob(os.path.join(d, "luoghi*.csv")):
    for r in csv.DictReader(open(p)): places.setdefault(r["id"], r)
cer, cermin, ecd = {}, {}, {}
for p in glob.glob(os.path.join(d, "era5*.csv.gz")):
    try:
        rd = csv.DictReader(gzip.open(p, "rt"))
        LV = sorted({int(c[1:]) for c in rd.fieldnames if c[0] == "z" and c[1:].isdigit()})
        for r in rd:
            if r["id"].startswith("g"): continue
            pts = []
            sp, t2, d2 = f(r["sp"]), f(r["t2"]), f(r["d2"])
            if None not in (sp, t2, d2): pts.append((2.0, N(sp, t2, min(100.0, 100 * es(d2) / es(t2)))))
            for L in LV:
                z, pp, t, rh = f(r[f"z{L}"]), f(r[f"p{L}"]), f(r[f"t{L}"]), f(r[f"r{L}"])
                if None not in (z, pp, t, rh) and z > 2.5: pts.append((z, N(pp, t, rh)))
            pts.sort()
            if len(pts) > 3:
                k = (r["id"], r["time"]); cer[k] = grads(pts); cermin[k] = mindn(pts)
                if "duct_base_height" in r: ecd[k] = f(r["duct_base_height"])
    except EOFError: print("troncato", p)
print("profili ERA5 nei luoghi:", len(cer))
# GFS e WRF (livelli di pressione) con le stesse fasce
LEVP = [1000, 975, 950, 925, 850]
def profp(slp, t2, rh2, tl, rhl, zl=None):
    pts = [(2.0, N(slp, t2, rh2))]
    for i, l in enumerate(LEVP):
        if l > slp - 1 or tl[i] is None or rhl[i] is None: continue
        z = zl[i] if zl and zl[i] is not None else 287.05 * ((t2 + tl[i]) / 2 + 273.15) / 9.80665 * math.log(slp / l)
        if z > 2: pts.append((z, N(l, tl[i], rhl[i])))
    return sorted(pts)
gfs, wrf = {}, {}
for p in glob.glob(os.path.join(d, "gfs*.csv.gz")):
    for r in csv.DictReader(gzip.open(p, "rt")):
        try:
            el = f(r["elev"]) or 0
            zl = [None if f(r[f"geopotential_height_{l}hPa"]) is None else f(r[f"geopotential_height_{l}hPa"]) - el for l in LEVP]
            gfs[(r["id"], r["time"])] = grads(profp(f(r["pressure_msl"]), f(r["temperature_2m"]), f(r["relative_humidity_2m"]), [f(r[f"temperature_{l}hPa"]) for l in LEVP], [f(r[f"relative_humidity_{l}hPa"]) for l in LEVP], zl))
        except Exception: pass
for p in glob.glob(os.path.join(d, "wrf*.csv.gz")):
    try:
        for r in csv.DictReader(gzip.open(p, "rt")):
            t = r["time"]; key = (r["id"], f"{t[0:4]}-{t[4:6]}-{t[6:8]}T{t[9:11]}:00")
            try: wrf[key] = grads(profp(f(r["slp"]), f(r["t2c"]), f(r["rh2"]), [f(r[f"tc{l}"]) for l in LEVP], [f(r[f"rh{l}"]) for l in LEVP]))
            except Exception: pass
    except EOFError: print("troncato", p)
# radiosondaggi
snd = {}
for p in glob.glob(os.path.join(d, "igra*.csv.gz")):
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
print("stazioni con luogo:", len(st), "sondaggi:", len(igra), "di cui con luogo:", sum(1 for k in igra if k[0] in st))
def table(title, pairs, la, lb):
    print(f"\n== {title}")
    for bi, (a, b) in enumerate(BANDS):
        pr = [(x[bi], y[bi]) for x, y in pairs if x and y and x[bi] is not None and y[bi] is not None]
        if len(pr) < 8: print(f"  {a}-{b} m: pochi dati ({len(pr)})"); continue
        xs, ys = [p[0] for p in pr], [p[1] for p in pr]
        sx, sy = sum(v <= SUP for v in xs), sum(v <= SUP for v in ys); both = sum(1 for x, y in pr if x <= SUP and y <= SUP)
        print(f"  {a}-{b} m: n {len(pr)}, media {la} {S.mean(xs):.0f} / {lb} {S.mean(ys):.0f} N/km, scarto {S.mean(x - y for x, y in pr):+.0f}, corr {S.correlation(xs, ys):.2f}, MAE {S.mean(abs(x - y) for x, y in pr):.0f}; "
              f"super-rifr. {la} {sx}, {lb} {sy}, entrambi {both}" + (f", {lb} visti da {la} {both / sy:.0%}" if sy else "") + (f", {la} confermati {both / sx:.0%}" if sx else ""))
for name, src in (("ERA5", cer), ("GFS", gfs), ("WRF", wrf)):
    pr = [(src.get((st.get(sid), t)), gi) for (sid, t), gi in igra.items() if st.get(sid)]
    table(f"{name} contro radiosondaggi", [x for x in pr if x[0]], name, "RS")
# strato più forte nei primi 500 m: ERA5 contro radiosondaggio
pr = [(cermin.get((st.get(sid), t)), v) for (sid, t), v in igmin.items() if st.get(sid) and cermin.get((st.get(sid), t)) is not None and v is not None]
if pr:
    hit = sum(1 for c, r in pr if c <= -157 and r <= -157); cs = sum(1 for c, r in pr if c <= -157); rs = sum(1 for c, r in pr if r <= -157)
    print(f"\n== condotti (strato con dN/dh ≤ −157 nei primi 500 m): radiosondaggi {rs}, ERA5 {cs}, entrambi {hit}, n {len(pr)}")
both = [(k, cer[k], gfs[k]) for k in cer if k in gfs]
table("ERA5 contro GFS (tutti i luoghi, ore comuni)", [(c, g) for k, c, g in both], "ERA5", "GFS")
both = [(k, cer[k], wrf[k]) for k in cer if k in wrf]
table("ERA5 contro WRF (ore comuni)", [(c, w) for k, c, w in both], "ERA5", "WRF")

from collections import defaultdict
day = defaultdict(lambda: [0, 0])
for k, v in cermin.items():
    if v is None: continue
    dd = k[1][:10]; day[dd][1] += 1; day[dd][0] += v <= -157
print("\n== ERA5 nei luoghi: profili con condotto (dN/dh ≤ −157 nei primi 500 m) per giorno")
for dd in sorted(day): print(f"  {dd}: {day[dd][0]}/{day[dd][1]} ({day[dd][0] / day[dd][1]:.0%})")

if ecd:
    have = [(k, v) for k, v in ecd.items() if v is not None and v == v]
    print(f"\n== parametro ECMWF «duct_base_height»: definito in {len(have)} profili su {len(ecd)}")
    agree = sum(1 for k, v in have if cermin.get(k) is not None and cermin[k] <= -157)
    if have: print(f"  di questi, con condotto anche nel profilo ricostruito: {agree} ({agree / len(have):.0%})")
