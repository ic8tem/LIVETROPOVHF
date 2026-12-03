"""LIVETROPOVHF — studio dei dati per la rete del profilo fine (un anno, Mediterraneo).
Uso: python studio.py <cartella_dati>
La cartella contiene era5_*.csv.gz (livelli di modello), gfs_*.csv.gz (Open-Meteo), igra_*.csv.gz (radiosondaggi) e luoghi_*.csv.
Domande:
  1. cosa valgono i parametri di condotto di ECMWF (base del condotto, strato di intrappolamento, gradiente minimo);
  2. quanto ERA5 vede i condotti dei radiosondaggi, per stagione, ora e stazione, e con quale soglia va tarato;
  3. se un modello addestrato su GFS (il dato disponibile in diretta) migliora quando impara da ERA5 su tutti i luoghi
     invece che dai soli radiosondaggi: è il modello che potrà entrare nel programma.
Si stampa solo un rapporto di numeri aggregati.
"""
import sys, os, csv, gzip, glob, math, statistics as S
from collections import defaultdict
import numpy as np
d = sys.argv[1]
SUP, DUCT = -79.0, -157.0
BANDS = [(0, 100), (100, 300), (300, 500)]
f = lambda x: (float(x) if x not in ("", None, "None", "nan") else None)
def es(t): return 6.112 * math.exp(17.62 * t / (243.12 + t))
def N(p, t, rh): T = t + 273.15; return 77.6 / T * (p + 4810 * rh / 100 * es(t) / T)
def grads(pts):
    out = []
    for a, b in BANDS:
        sel = [q for q in pts if a - 1 <= q[0] <= b + 150]
        if len(sel) < 2: out.append(None); continue
        lo = min(sel, key=lambda q: abs(q[0] - max(a, 2))); hi = min(sel, key=lambda q: abs(q[0] - b))
        out.append((hi[1] - lo[1]) / (hi[0] - lo[0]) * 1000 if hi[0] > lo[0] + 20 else None)
    return out
def strongest(pts, top=520):
    """gradiente più negativo tra livelli consecutivi nei primi 500 m e quota della sua base"""
    v = [((b[1] - a[1]) / (b[0] - a[0]) * 1000, a[0]) for a, b in zip(pts, pts[1:]) if b[0] > a[0] + 5 and b[0] <= top]
    return min(v) if v else (None, None)
def season(t): return {12: "DJF", 1: "DJF", 2: "DJF", 3: "MAM", 4: "MAM", 5: "MAM", 6: "JJA", 7: "JJA", 8: "JJA"}.get(int(t[5:7]), "SON")
def rd(pattern):
    for p in sorted(glob.glob(os.path.join(d, pattern))):
        try:
            for r in csv.DictReader(gzip.open(p, "rt")): yield r
        except EOFError: print("troncato", p)

# ---------- luoghi ----------
places, st = {}, {}
for p in glob.glob(os.path.join(d, "luoghi*.csv")):
    for r in csv.DictReader(open(p)):
        places.setdefault(r["id"], r)
        if r["tipo"].startswith("staz:"): st[r["tipo"][5:]] = r["id"]
# ---------- radiosondaggi ----------
snd = defaultdict(list)
for r in rd("igra*.csv.gz"): snd[(r["station"], r["time"])].append(r)
RS = {}
for (sid, t), rows in snd.items():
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
    g, zb = strongest(pts)
    if g is None: continue
    RS[(sid, t)] = dict(g=g, zb=zb, b=grads(pts), duct=g <= DUCT)
print(f"radiosondaggi utili: {len(RS)} in {len({k[0] for k in RS})} stazioni; con condotto {sum(v['duct'] for v in RS.values())}")

# ---------- ERA5 ----------
ECV = ["duct_base_height", "trapping_layer_base_height", "trapping_layer_top_height",
       "mean_vertical_gradient_of_refractivity_inside_trapping_layer", "minimum_vertical_gradient_of_refractivity_inside_trapping_layer"]
E, ecraw = {}, defaultdict(list)
for p in sorted(glob.glob(os.path.join(d, "era5*.csv.gz"))):
    try:
        rdr = csv.DictReader(gzip.open(p, "rt"))
        LV = sorted({int(c[1:]) for c in rdr.fieldnames if c[0] == "z" and c[1:].isdigit()})
        for r in rdr:
            if r["id"].startswith("g"): continue
            sp, t2, d2 = f(r["sp"]), f(r["t2"]), f(r["d2"])
            if None in (sp, t2, d2): continue
            rh2 = min(100.0, 100 * es(d2) / es(t2))
            pts = [(2.0, N(sp, t2, rh2))]; prof = {}
            for L in LV:
                z, pp, t, rh = f(r[f"z{L}"]), f(r[f"p{L}"]), f(r[f"t{L}"]), f(r[f"r{L}"])
                if None in (z, pp, t, rh) or z <= 2.5: continue
                pts.append((z, N(pp, t, rh))); prof[z] = (t, rh)
            pts.sort()
            if len(pts) < 6: continue
            g, zb = strongest(pts)
            ec = [f(r.get(v)) for v in ECV]
            ec = [None if x is None or x != x or x <= -0.999 else x for x in ec]  # ECMWF scrive −1 quando non c'è strato
            for v, x in zip(ECV, ec): ecraw[v].append(x)
            zz = sorted(prof); t100 = prof[min(zz, key=lambda z: abs(z - 100))][0]; t300 = prof[min(zz, key=lambda z: abs(z - 300))][0]
            rh300 = prof[min(zz, key=lambda z: abs(z - 300))][1]
            E[(r["id"], r["time"])] = dict(g=g, zb=zb, b=grads(pts), ec=ec, inv1=t100 - t2, inv3=t300 - t2, drh=rh300 - rh2,
                                          t2=t2, rh2=rh2, duct=g is not None and g <= DUCT)
    except EOFError: print("troncato", p)
print(f"profili ERA5 nei luoghi: {len(E)}")

# ---------- GFS ----------
# Variabili calcolate esattamente come nel programma (OwnForecast): pressione al suolo, quote dei livelli per via
# ipsometrica dal suolo con la temperatura media dello strato (niente geopotenziale, che il programma non scarica).
LEVP = [1000, 975, 950, 925, 850]
def gfs_features(sp, t2, rh2, levels, tsk, ws):
    """levels: lista (hPa, T °C, UR %); restituisce le 10 variabili del modello o None"""
    pts = [(2.0, N(sp, t2, rh2))]; tl = {}
    for l, tt, rr in levels:
        if l > sp - 1 or tt is None or rr is None: continue
        z = 287.05 * ((t2 + tt) / 2 + 273.15) / 9.80665 * math.log(sp / l)
        if z > 2: pts.append((z, N(l, tt, rr))); tl[l] = (tt, rr, z)
    pts.sort()
    b = [x if x is not None else 0.0 for x in grads(pts)]
    lo = tl.get(975) or tl.get(950) or tl.get(925)
    return b + [t2, rh2, ws if ws is not None else 0.0, (t2 - tsk) if tsk is not None else 0.0,
                (lo[0] - t2) if lo else 0.0, (lo[1] - rh2) if lo else 0.0, lo[2] if lo else 0.0]
G = {}
for r in rd("gfs*.csv.gz"):
    try:
        sp, t2, rh2 = f(r["surface_pressure"]), f(r["temperature_2m"]), f(r["relative_humidity_2m"])
        if None in (sp, t2, rh2): continue
        lev = [(l, f(r[f"temperature_{l}hPa"]), f(r[f"relative_humidity_{l}hPa"])) for l in LEVP]
        G[(r["id"], r["time"])] = gfs_features(sp, t2, rh2, lev, f(r.get("surface_temperature")), f(r.get("wind_speed_10m")))
    except Exception: pass
print(f"righe GFS: {len(G)}")

# ---------- 1. parametri ECMWF ----------
print("\n== 1. Parametri di condotto di ECMWF (tutti i profili ERA5 nei luoghi)")
for v in ECV:
    x = np.array([q for q in ecraw[v] if q is not None])
    if len(x) == 0: print(f"  {v}: mai definito"); continue
    print(f"  {v}: definito {len(x)}/{len(ecraw[v])}, quantili 5/25/50/75/95%: " + " / ".join(f"{q:.4g}" for q in np.percentile(x, [5, 25, 50, 75, 95])))
pr = [(E[(st[s], t)], v) for (s, t), v in RS.items() if (st.get(s), t) in E]
def tab(lbl, pairs):
    a = sum(1 for p, o in pairs if p and o); b = sum(1 for p, o in pairs if p and not o); c = sum(1 for p, o in pairs if not p and o)
    n = len(pairs); pod = a / (a + c) if a + c else float("nan"); far = b / (a + b) if a + b else float("nan"); csi = a / (a + b + c) if a + b + c else float("nan")
    bias = (a + b) / (a + c) if a + c else float("nan")
    print(f"  {lbl}: n {n}, POD {pod:.0%}, FAR {far:.0%}, CSI {csi:.2f}, bias {bias:.2f}")
    return csi
if pr:
    print("  (confronto con il condotto del radiosondaggio; POD = condotti RS visti, FAR = falsi allarmi, bias = condotti previsti / osservati)")
    tb = ECV.index("trapping_layer_base_height"); mg = ECV.index("minimum_vertical_gradient_of_refractivity_inside_trapping_layer")
    tab("strato di intrappolamento ECMWF presente", [(e["ec"][tb] is not None, o["duct"]) for e, o in pr])
    tab("strato ECMWF presente con base sotto 500 m", [(e["ec"][tb] is not None and e["ec"][tb] < 500, o["duct"]) for e, o in pr])
    mgv = [e["ec"][mg] for e, _ in pr if e["ec"][mg] is not None]
    if mgv:
        for q in np.percentile(mgv, [25, 50, 75]):
            tab(f"gradiente minimo ECMWF ≤ {q:.3g}", [(e["ec"][mg] is not None and e["ec"][mg] <= q, o["duct"]) for e, o in pr])
    zz = [(e["ec"][tb], o["zb"]) for e, o in pr if e["ec"][tb] is not None and o["duct"]]
    if len(zz) > 5: print(f"  base dello strato ECMWF contro base del condotto RS: mediane {S.median(a for a, _ in zz):.0f} m / {S.median(b for _, b in zz):.0f} m")

# ---------- 2. ERA5 contro radiosondaggi ----------
print("\n== 2. ERA5 ricostruito contro radiosondaggi: condotto nei primi 500 m")
if pr:
    tab("soglia fisica −157 N/km", [(e["duct"], o["duct"]) for e, o in pr])
    best = max(((tab(f"soglia ERA5 {thr} N/km", [(e["g"] <= thr, o["duct"]) for e, o in pr]), thr) for thr in range(-160, -420, -20)))
    print(f"  → soglia ERA5 con il CSI migliore: {best[1]} N/km (CSI {best[0]:.2f})")
    thr = best[1]
    for lbl, key in (("stagione", lambda t, s: season(t)), ("ora", lambda t, s: t[11:13] + " UTC"), ("stazione", lambda t, s: s)):
        print(f"  per {lbl} (soglia {thr}):")
        grp = defaultdict(list)
        for (s, t), v in RS.items():
            e = E.get((st.get(s), t))
            if e: grp[key(t, s)].append((e["g"] <= thr, v["duct"]))
        for k in sorted(grp):
            if len(grp[k]) >= 20: tab(f"    {k}", grp[k])
    zz = [(e["zb"], o["zb"]) for e, o in pr if e["duct"] and o["duct"]]
    if len(zz) > 5: print(f"  quota della base del condotto quando entrambi lo vedono: ERA5 mediana {S.median(a for a, _ in zz):.0f} m, RS {S.median(b for _, b in zz):.0f} m, scarto mediano {S.median(a - b for a, b in zz):+.0f} m")

# ---------- 3. modelli ----------
print("\n== 3. Modelli: cosa si può prevedere con GFS (il dato disponibile in diretta)")
try:
    from sklearn.ensemble import HistGradientBoostingClassifier
    from sklearn.linear_model import LogisticRegression
    from sklearn.metrics import roc_auc_score, brier_score_loss
except ImportError:
    print("  scikit-learn mancante"); sys.exit()
def addh(X, keys): return np.column_stack([X, [int(k[1][11:13]) in (21, 0, 3) for k in keys]])
def gfeat(g): return g
GN = ["grad0-100", "grad100-300", "grad300-500", "T2", "UR2", "vento10", "T2-Tsuolo", "inversione", "salto UR", "quota livello"]
def tipo(pid): return places.get(pid, {}).get("tipo", "?").split(":")[0]
# insiemi: (luogo, ora) con GFS; bersagli RS (stazioni) ed ERA5 (tutti i luoghi)
rsX, rsY, rsM, rsS, rsH, rsZ = [], [], [], [], [], []
for (s, t), v in RS.items():
    g = G.get((st.get(s), t))
    if g: rsX.append(gfeat(g)); rsY.append(v["duct"]); rsM.append(int(t[5:7])); rsS.append(s); rsH.append(int(t[11:13])); rsZ.append(v["zb"])
e5X, e5Y, e5M, e5K = [], [], [], []
for k, e in E.items():
    g = G.get(k)
    if g and e["g"] is not None: e5X.append(gfeat(g)); e5Y.append(e["g"]); e5M.append(int(k[1][5:7])); e5K.append(k)
rsX, rsY, rsM, e5X, e5Y, e5M, rsS, rsH, rsZ = map(np.array, (rsX, rsY, rsM, e5X, e5Y, e5M, rsS, rsH, rsZ))
rsX = np.column_stack([rsX, rsH == 0])
e5X = addh(e5X, e5K)  # ora: 00 o 12 UTC
GN = GN + ["notte (00 UTC)"]
print(f"  esempi GFS+RS: {len(rsY)} (condotti {int(rsY.sum()) if len(rsY) else 0}); esempi GFS+ERA5: {len(e5Y)}")
if len(rsY) < 100 or rsY.sum() < 10: print("  troppo pochi esempi con radiosondaggio"); sys.exit()
def evaluate(lbl, fitpred):
    """due pieghe per mese (pari/dispari): si addestra su una metà dei mesi e si valuta sull'altra"""
    ps, ys = [], []
    for fold in (0, 1):
        te = (rsM % 2) == fold
        ps.append(fitpred(fold)(rsX[te])); ys.append(rsY[te])
    p, y = np.concatenate(ps), np.concatenate(ys)
    csi = max(((a := ((p >= q) & y).sum()) / max(1, a + ((p >= q) & ~y).sum() + ((p < q) & y).sum()), q) for q in np.linspace(0.05, 0.95, 19))
    print(f"  {lbl}: AUC {roc_auc_score(y, p):.3f}, Brier {brier_score_loss(y, p):.3f} (clima {brier_score_loss(y, np.full_like(p, y.mean())):.3f}), CSI migliore {csi[0]:.2f} a p ≥ {csi[1]:.2f}")
    return p
# A: soglia sul solo gradiente 0-100 m di GFS (come fa oggi il programma)
def fpA(fold):
    tr = (rsM % 2) != fold
    m = LogisticRegression(max_iter=1000).fit(rsX[tr][:, :1], rsY[tr])
    return lambda X: m.predict_proba(X[:, :1])[:, 1]
evaluate("A. solo gradiente GFS 0-100 m", fpA)
# B: GFS completo → condotto RS (pochi esempi)
def fpB(fold):
    tr = (rsM % 2) != fold
    m = HistGradientBoostingClassifier(max_iter=200, learning_rate=0.05, max_depth=3).fit(rsX[tr], rsY[tr])
    return lambda X: m.predict_proba(X)[:, 1]
evaluate("B. GFS completo addestrato sui radiosondaggi", fpB)
# C: GFS completo → condotto ERA5 tarato (tutti i luoghi), poi valutato sui radiosondaggi
thr = best[1] if pr else DUCT
def fpC(fold, thr=thr):
    tr = (e5M % 2) != fold
    m = HistGradientBoostingClassifier(max_iter=300, learning_rate=0.05, max_depth=4).fit(e5X[tr], e5Y[tr] <= thr)
    return lambda X: m.predict_proba(X)[:, 1]
pC = evaluate(f"C. GFS completo addestrato su ERA5 (soglia {thr}) in tutti i luoghi", fpC)
# D: come C, poi ritarato sui radiosondaggi con una logistica sulla probabilità (pochi parametri)
def fpD(fold):
    mC = fpC(fold); tr = (rsM % 2) != fold
    lr = LogisticRegression().fit(mC(rsX[tr]).reshape(-1, 1), rsY[tr])
    return lambda X: lr.predict_proba(mC(X).reshape(-1, 1))[:, 1]
evaluate("D. come C, con taratura finale sui radiosondaggi", fpD)
# E: logistica sulle stesse variabili (facile da portare nel programma)
from sklearn.preprocessing import StandardScaler
from sklearn.pipeline import make_pipeline
def fpE(fold):
    tr = (rsM % 2) != fold
    m = make_pipeline(StandardScaler(), LogisticRegression(max_iter=2000)).fit(rsX[tr], rsY[tr])
    return lambda X: m.predict_proba(X)[:, 1]
evaluate("E. logistica GFS sui radiosondaggi (formula semplice)", fpE)
# validazione lasciando fuori una stazione intera: vale anche dove non ci sono radiosondaggi?
print("  validazione lasciando fuori una stazione alla volta (B ed E): ")
from sklearn.metrics import roc_auc_score as AUC
for sname in sorted(set(rsS)):
    te = rsS == sname
    if te.sum() < 100 or rsY[te].sum() < 10 or (~rsY[te]).sum() < 10: continue
    mb = HistGradientBoostingClassifier(max_iter=200, learning_rate=0.05, max_depth=3).fit(rsX[~te], rsY[~te])
    me = make_pipeline(StandardScaler(), LogisticRegression(max_iter=2000)).fit(rsX[~te], rsY[~te])
    ma = LogisticRegression(max_iter=1000).fit(rsX[~te][:, :1], rsY[~te])
    print(f"    {sname}: n {te.sum()}, condotti {rsY[te].mean():.0%}, AUC A {AUC(rsY[te], ma.predict_proba(rsX[te][:, :1])[:, 1]):.2f}, "
          f"B {AUC(rsY[te], mb.predict_proba(rsX[te])[:, 1]):.2f}, E {AUC(rsY[te], me.predict_proba(rsX[te])[:, 1]):.2f}")
# condotti al suolo (base < 50 m) e sopraelevati (base ≥ 50 m): il modello B li distingue?
for lbl, sel in (("al suolo (base < 50 m)", rsZ < 50), ("sopraelevati (base ≥ 50 m)", rsZ >= 50)):
    y2 = rsY & sel
    if y2.sum() < 30: print(f"  condotti {lbl}: pochi ({int(y2.sum())})"); continue
    ps = []
    for fold in (0, 1):
        tr = (rsM % 2) != fold; te = ~tr
        m = HistGradientBoostingClassifier(max_iter=200, learning_rate=0.05, max_depth=3).fit(rsX[tr], y2[tr])
        ps.append((m.predict_proba(rsX[te])[:, 1], y2[te]))
    p = np.concatenate([a for a, _ in ps]); yy = np.concatenate([b for _, b in ps])
    print(f"  condotti {lbl}: {int(y2.sum())} casi ({y2.mean():.0%}), AUC modello B {AUC(yy, p):.3f}")
# importanza delle variabili del modello B (quello migliore)
mB = HistGradientBoostingClassifier(max_iter=200, learning_rate=0.05, max_depth=3).fit(rsX, rsY)
from sklearn.inspection import permutation_importance as PI
piB = PI(mB, rsX, rsY, scoring="roc_auc", n_repeats=5, random_state=0)
print("  variabili più utili per il modello B:")
for i in np.argsort(-piB.importances_mean)[:8]: print(f"    {GN[i]}: {piB.importances_mean[i]:+.3f}")
# importanza delle variabili del modello C (permutazione sui radiosondaggi)
from sklearn.inspection import permutation_importance
m = HistGradientBoostingClassifier(max_iter=300, learning_rate=0.05, max_depth=4).fit(e5X, e5Y <= thr)
pi = permutation_importance(m, rsX, rsY, scoring="roc_auc", n_repeats=5, random_state=0)
print("  variabili più utili (calo di AUC sui radiosondaggi se mescolate):")
for i in np.argsort(-pi.importances_mean)[:8]: print(f"    {GN[i]}: {pi.importances_mean[i]:+.3f}")
# per tipo di luogo: quanto spesso il modello C vede condotti (mare, terra, stazioni)
cnt = defaultdict(lambda: [0, 0])
for k, e in E.items():
    if k in G and e["g"] is not None: c = cnt[tipo(k[0])]; c[0] += e["g"] <= thr; c[1] += 1
print("  frequenza dei condotti ERA5 tarati per tipo di luogo: " + ", ".join(f"{k} {a / b:.0%} ({b})" for k, (a, b) in sorted(cnt.items())))

# ---------- 4. esportazione dei modelli finali (tutti i radiosondaggi) ----------
out = os.environ.get("ESPORTA")
if out:
    def trees(m):
        T = []
        for it in m._predictors:
            nd = it[0].nodes
            T.append([(int(n["feature_idx"]), float(n["num_threshold"]), int(n["left"]), int(n["right"]), bool(n["is_leaf"]),
                       float(n["value"]), bool(n["missing_go_to_left"])) for n in nd])
        return float(np.ravel(m._baseline_prediction)[0]), T
    def raw(base, T, x):
        s = base
        for t in T:
            i = 0
            while not t[i][4]:
                fi, th, l, r_, _, _, ml = t[i]
                v = x[fi]; i = (l if ml else r_) if v != v else (l if v <= th else r_)
            s += t[i][5]
        return s
    mods = {}
    targets = {"Totale": rsY, "Suolo": rsY & (rsZ < 50), "Sopraelevato": rsY & (rsZ >= 50)}
    for name, y in targets.items():
        m = HistGradientBoostingClassifier(max_iter=200, learning_rate=0.05, max_depth=3, random_state=0).fit(rsX, y)
        base, T = trees(m)
        chk = max(abs(1 / (1 + math.exp(-raw(base, T, x))) - p) for x, p in zip(rsX[:300], m.predict_proba(rsX[:300])[:, 1]))
        print(f"  modello «{name}»: {len(T)} alberi, {sum(len(t) for t in T)} nodi, frequenza {y.mean():.0%}, scarto massimo della copia {chk:.1e}")
        mods[name] = (base, T, float(y.mean()))
    L = ["// <auto-generated> da tools/rete/studio.py: non modificare a mano.", "// Modello di probabilità di condotto (0-500 m) da GFS, addestrato su radiosondaggi IGRA del Mediterraneo",
         f"// ({len(rsY)} sondaggi, {len(set(rsS))} stazioni, dicembre 2021 - novembre 2022). Variabili: " + ", ".join(GN) + ".",
         "namespace TropoVHF.Forecast;", "", "internal static partial class DuctModel", "{", f"    public const int Features = {len(GN)};"]
    for name, (base, T, freq) in mods.items():
        fe, th, le, ri, va, ml = [], [], [], [], [], []; off = []
        for t in T:
            off.append(len(fe))
            for (fi, thr, l, r_, leaf, v, m_) in t:
                fe.append(-1 if leaf else fi); th.append(thr if not leaf else 0.0); le.append(l); ri.append(r_); va.append(v if leaf else 0.0); ml.append(1 if m_ else 0)
        def arr(t, xs, fmt): return f"    static readonly {t}[] {name}_{{}} = {{{{ " + ", ".join(fmt(x) for x in xs) + " }};"
        L.append(f"    const double {name}_Base = {base!r};")
        L.append(f"    public const double {name}_Clima = {freq!r};")
        L.append(arr("int", off, str).format("Off"))
        L.append(arr("sbyte", fe, str).format("F"))
        L.append(arr("double", th, lambda x: repr(float(x)).replace("inf", "double.PositiveInfinity").replace("nan", "double.NaN")).format("T"))
        L.append(arr("short", le, str).format("L"))
        L.append(arr("short", ri, str).format("R"))
        L.append(arr("double", va, lambda x: repr(float(x))).format("V"))
        L.append(arr("byte", ml, str).format("M"))
        L.append(f"    public static double {name}(double[] x) => Eval({name}_Base, {name}_Off, {name}_F, {name}_T, {name}_L, {name}_R, {name}_V, {name}_M, x);")
    L.append("}")
    open(out, "w").write("\n".join(L) + "\n")
    # casi di prova per il controllo in C#
    with open(out + ".test.csv", "w") as tf:
        for x in rsX[:50]:
            tf.write(",".join(repr(float(v)) for v in x) + "," + ",".join(repr(1 / (1 + math.exp(-raw(b, T, x)))) for (b, T, _) in mods.values()) + "\n")
    print("  esportato", out)
