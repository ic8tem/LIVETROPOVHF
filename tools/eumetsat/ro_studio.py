"""LIVETROPOVHF — occultazioni Sentinel-6 contro le aperture dei QSO di validazione.
Uso: python ro_studio.py <cartella con ro_*.csv.gz> <validazione-2022-04.txt> <validazione-2021-12-29.txt>
Per ogni caso di validazione: profili con punto tangente (media 0-2 km) entro 150 km da una tratta e ±6 ore da un QSO
nei giorni dell'evento, contro gli stessi criteri con le stesse tratte e ore 14 giorni dopo (come la validazione del programma).
Stampa solo numeri aggregati.
"""
import sys, os, csv, gzip, glob, math, datetime as dt, statistics as S
SHIFT = 14
R = 6371.0

def loc2ll(l):
    l = l.strip().upper()
    lon = (ord(l[0]) - 65) * 20 - 180; lat = (ord(l[1]) - 65) * 10 - 90
    lon += int(l[2]) * 2; lat += int(l[3])
    if len(l) >= 6:
        lon += (ord(l[4]) - 65) / 12 + 1 / 24; lat += (ord(l[5]) - 65) / 24 + 1 / 48
    else:
        lon += 1; lat += 0.5
    return lat, lon

def xyz(lat, lon):
    la, lo = math.radians(lat), math.radians(lon)
    return (math.cos(la) * math.cos(lo), math.cos(la) * math.sin(lo), math.sin(la))

def dist_seg(p, a, b):
    """distanza (km) dal punto p all'arco di cerchio massimo a-b"""
    P, A, B = xyz(*p), xyz(*a), xyz(*b)
    def ang(u, v): return math.acos(max(-1, min(1, sum(x * y for x, y in zip(u, v)))))
    n = (A[1] * B[2] - A[2] * B[1], A[2] * B[0] - A[0] * B[2], A[0] * B[1] - A[1] * B[0])
    nn = math.sqrt(sum(x * x for x in n))
    if nn < 1e-12: return ang(P, A) * R
    n = tuple(x / nn for x in n)
    s = sum(x * y for x, y in zip(P, n))
    C = tuple(x - s * y for x, y in zip(P, n)); cn = math.sqrt(sum(x * x for x in C))
    if cn > 1e-12:
        C = tuple(x / cn for x in C)
        if abs(ang(A, C) + ang(C, B) - ang(A, B)) < 1e-6: return math.asin(min(1, abs(s))) * R
    return min(ang(P, A), ang(P, B)) * R

def qsos(path):
    out = []
    for line in open(path, encoding="utf-8"):
        if line.startswith("#") or not line.strip(): continue
        p = line.strip().split(";")
        try: t = dt.datetime.strptime(p[0], "%Y-%m-%dT%H:%M")
        except ValueError: continue
        out.append((t, loc2ll(p[1]), loc2ll(p[2]), p[4] if len(p) > 4 else "tropo"))
    return out

prof = []
for p in glob.glob(os.path.join(sys.argv[1], "ro_*.csv.gz")):
    for r in csv.DictReader(gzip.open(p, "rt")):
        try:
            g = float(r["gmin"]) if r["gmin"] else float("nan")
            prof.append(dict(thin="thinned" in r.get("gnss", ""), t=dt.datetime.strptime(r["time"], "%Y-%m-%dT%H:%M"), p=(float(r["lat2"]), float(r["lon2"])),
                             g=g, z=float(r["zmin"]) if r["zmin"] else float("nan"), hmin=float(r["hmin"])))
        except (ValueError, KeyError): pass
print(f"profili Sentinel-6 invertiti: {len(prof)} (di cui {sum(x['thin'] for x in prof)} solo diradati)")
if prof:
    hm = sorted(x["hmin"] for x in prof)
    print(f"quota più bassa raggiunta: mediana {S.median(hm):.0f} m; sotto 500 m nel {sum(h < 500 for h in hm) / len(hm):.0%} dei profili, sotto 1000 m nel {sum(h < 1000 for h in hm) / len(hm):.0%}")
    gs = [x["g"] for x in prof if x["g"] == x["g"]]
    print(f"gradiente più forte entro 3 km: mediana {S.median(gs):.0f} N/km; ≤ −100 nel {sum(g <= -100 for g in gs) / len(gs):.0%}, ≤ −157 nel {sum(g <= -157 for g in gs) / len(gs):.0%}")

def auc(e, c):
    if not e or not c: return float("nan")
    w = sum((1 if x < y else 0.5 if x == y else 0) for x in e for y in c)   # gradiente più negativo = più condotto
    return w / (len(e) * len(c))

for vf in sys.argv[2:]:
    qs = [q for q in qsos(vf) if q[3] == "tropo"]
    if not qs: continue
    print(f"\n== {os.path.basename(vf)}: {len(qs)} QSO tropo")
    for maxkm, maxh in ((150, 6), (300, 12)):
        ev, ct = [], []
        for x in prof:
            if x["g"] != x["g"]: continue
            near_e = any(abs((x["t"] - q[0]).total_seconds()) <= maxh * 3600 and dist_seg(x["p"], q[1], q[2]) <= maxkm for q in qs)
            near_c = any(abs((x["t"] - q[0] - dt.timedelta(days=SHIFT)).total_seconds()) <= maxh * 3600 and dist_seg(x["p"], q[1], q[2]) <= maxkm for q in qs)
            if near_e: ev.append(x)
            if near_c: ct.append(x)
        def rate(L, thr): return sum(x["g"] <= thr for x in L) / len(L) if L else float("nan")
        ge, gc = [x["g"] for x in ev], [x["g"] for x in ct]
        print(f"  entro {maxkm} km e ±{maxh} h: evento {len(ev)} profili, confronto {len(ct)}")
        if ev and ct:
            print(f"    gradiente più forte, mediana: evento {S.median(ge):.0f} N/km, confronto {S.median(gc):.0f} N/km; separazione (AUC) {auc(ge, gc):.2f}")
            print(f"    profili con gradiente ≤ −100 N/km: evento {rate(ev, -100):.0%}, confronto {rate(ct, -100):.0%}; ≤ −157: evento {rate(ev, -157):.0%}, confronto {rate(ct, -157):.0%}")
            ze = [x["z"] for x in ev if x["g"] <= -100 and x["z"] == x["z"]]
            if ze: print(f"    quota dello strato (gradiente ≤ −100) nei giorni di apertura: mediana {S.median(ze):.0f} m")
