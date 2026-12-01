"""Primo confronto GFS ↔ WRF Parthenope ↔ radiosondaggi: gradiente di rifrattività per fasce (scaricamento di prova)."""
import sys, os, csv, gzip, math, statistics as S
from collections import defaultdict
d = sys.argv[1]
def es(t): return 6.112 * math.exp(17.62 * t / (243.12 + t))
def N(p, t, rh): T = t + 273.15; return 77.6 / T * (p + 4810 * rh / 100 * es(t) / T)
LEV = [1000, 975, 950, 925, 850]
def prof(slp, t2, rh2, tl, rhl, zl=None):
    """punti (z, N) dal suolo (2 m, mare a 0 m) ai livelli di pressione sopra il suolo."""
    pts = [(2.0, N(slp, t2, rh2))]
    for i, l in enumerate(LEV):
        if l > slp - 1 or tl[i] is None or rhl[i] is None: continue
        z = zl[i] if zl and zl[i] is not None else 287.05 * ((t2 + tl[i]) / 2 + 273.15) / 9.80665 * math.log(slp / l)
        if z > 2: pts.append((z, N(l, tl[i], rhl[i])))
    return sorted(pts)
BANDS = [(0, 300), (300, 700), (700, 1500)]
def grads(pts):
    out = []
    for a, b in BANDS:
        sel = [q for q in pts if a - 1 <= q[0] <= b + 250]
        if len(sel) < 2: out.append(None); continue
        lo = min(sel, key=lambda q: abs(q[0] - max(a, 2))); hi = min(sel, key=lambda q: abs(q[0] - b))
        out.append((hi[1] - lo[1]) / (hi[0] - lo[0]) * 1000 if hi[0] > lo[0] else None)
    return out
f = lambda x: float(x) if x not in ("", None, "None") else None
places = {r["id"]: r for r in csv.DictReader(open(os.path.join(d, "luoghi.csv")))}
wrf = {}
for r in csv.DictReader(gzip.open(os.path.join(d, "wrf.csv.gz"), "rt")):
    t = r["time"]; key = (r["id"], f"{t[0:4]}-{t[4:6]}-{t[6:8]}T{t[9:11]}:00")
    try: wrf[key] = grads(prof(f(r["slp"]), f(r["t2c"]), f(r["rh2"]), [f(r[f"tc{l}"]) for l in LEV], [f(r[f"rh{l}"]) for l in LEV]))
    except Exception: pass
gfs = {}
for r in csv.DictReader(gzip.open(os.path.join(d, "gfs.csv.gz"), "rt")):
    key = (r["id"], r["time"])
    try:
        el = f(r["elev"]) or 0
        zl = [None if f(r[f"geopotential_height_{l}hPa"]) is None else f(r[f"geopotential_height_{l}hPa"]) - el for l in LEV]
        gfs[key] = grads(prof(f(r["pressure_msl"]), f(r["temperature_2m"]), f(r["relative_humidity_2m"]), [f(r[f"temperature_{l}hPa"]) for l in LEV], [f(r[f"relative_humidity_{l}hPa"]) for l in LEV], zl))
    except Exception: pass
both = [(k, gfs[k], wrf[k]) for k in wrf if k in gfs]
print(f"coppie GFS-WRF: {len(both)} (luoghi {len(places)})")
for bi, (a, b) in enumerate(BANDS):
    pr = [(g[bi], w[bi]) for _, g, w in both if g[bi] is not None and w[bi] is not None]
    if len(pr) < 10: continue
    gg, wv = [x for x, _ in pr], [y for _, y in pr]
    r = S.correlation(gg, wv)
    sup = lambda v: v <= -79
    tp = sum(1 for x, y in pr if sup(x) and sup(y)); fp = sum(1 for x, y in pr if sup(x) and not sup(y)); fn = sum(1 for x, y in pr if not sup(x) and sup(y))
    print(f"fascia {a}-{b} m: n {len(pr)}, GFS media {S.mean(gg):.0f}, WRF media {S.mean(wv):.0f} N/km, correlazione {r:.2f}; "
          f"super-rifrazione (≤ −79): GFS {sum(map(sup, gg))}, WRF {sum(map(sup, wv))}, entrambi {tp}, solo GFS {fp}, solo WRF {fn}")
    for kind in ("mare", "terra"):
        sub = [(x, y) for (k, x0, y0) in both for x, y in [(x0[bi], y0[bi])] if x is not None and y is not None and ((places[k[0]]["tipo"] != "com") == (kind == "mare"))]
        if len(sub) > 10: print(f"   {kind}: n {len(sub)}, scarto medio GFS−WRF {S.mean(x - y for x, y in sub):+.0f} N/km, correlazione {S.correlation([x for x,_ in sub],[y for _,y in sub]):.2f}")
