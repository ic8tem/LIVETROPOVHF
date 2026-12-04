"""LIVETROPOVHF — occultazioni GNSS di Sentinel-6 (EUMETSAT Data Store, collezione EO:EUM:DAT:0853) sul Mediterraneo.
Scarica i profili di angolo di curvatura di un intervallo di giorni, li inverte con la trasformata di Abel e salva per
ogni profilo la rifrattività N(h) da 0 a 3000 m (passo 25 m) e alcuni indicatori di condotto. I file grezzi si cancellano.
Uso: python ro_scarica.py <AAAA-MM-GG> <AAAA-MM-GG> <out.csv.gz>      (credenziali in EUMDAC_USER / EUMDAC_PW)
"""
import sys, os, csv, gzip, glob, shutil, subprocess, tempfile, zipfile, datetime as dt
import numpy as np, netCDF4

BBOX = ["-6", "30", "36", "46"]          # O S E N
COLL = "EO:EUM:DAT:0853"
HGRID = np.arange(0, 3001, 25.0)         # quote sul livello del mare (m)
_trap = getattr(np, "trapezoid", None) or np.trapz

def sh(*a):
    return subprocess.run(list(a), capture_output=True, text=True)

def abel(a, alpha):
    """n(a) = exp( 1/π ∫_a^∞ α(x) / sqrt(x² − a²) dx ), con u = sqrt(x² − a²) l'integrando α/x non è singolare."""
    n = np.empty_like(a)
    for i in range(len(a)):
        x = a[i:]; u = np.sqrt(np.maximum(x * x - a[i] * a[i], 0.0)); f = alpha[i:] / x
        n[i] = np.exp(_trap(f, u) / np.pi) if len(x) > 1 else 1.0
    return n

def profilo(path):
    d = netCDF4.Dataset(path)
    oc = d["data/occultation"]
    l1b = d["data/level_1b"]
    # alcuni prodotti hanno solo il profilo diradato ("thinned"): si usa quello, segnandolo
    grp = "high_resolution" if "high_resolution" in l1b.groups else "thinned"
    hr = l1b[grp]
    a = np.ma.filled(hr["impact"][:].astype(float), np.nan)
    al = np.ma.filled(hr["bangle"][:].astype(float), np.nan)
    lat = np.ma.filled(hr["lat_tp"][:].astype(float), np.nan); lon = np.ma.filled(hr["lon_tp"][:].astype(float), np.nan)
    rc = float(oc["r_curve"][:]); und = float(oc["undulation"][:])
    t0 = dt.datetime(2000, 1, 1) + dt.timedelta(days=float(oc["utc_georef_absdate"][:]), seconds=float(oc["utc_georef_abstime"][:]))
    gnss = str(oc["gnss_system"][:]) if "gnss_system" in oc.variables else ""
    d.close()
    ok = np.isfinite(a) & np.isfinite(al) & (al > -0.01) & (al < 0.1) & (a > 6.2e6)
    a, al, lat, lon = a[ok], al[ok], lat[ok], lon[ok]
    if len(a) < 30: return None
    o = np.argsort(a); a, al, lat, lon = a[o], al[o], lat[o], lon[o]
    top = a <= rc + 60_000   # fino a ~60 km di parametro d'impatto
    a, al, lat, lon = a[top], al[top], lat[top], lon[top]
    if len(a) < 30: return None
    n = abel(a, al)
    h = a / n - rc - und      # quota sul livello medio del mare (EGM96)
    N = (n - 1) * 1e6
    low = h < 3200
    if low.sum() < 5: return None
    hmin = float(np.nanmin(h))
    # profilo sulla griglia: solo dove le quote crescono (sotto un condotto la quota può tornare indietro)
    hh, NN = h[low], N[low]; o = np.argsort(hh); hh, NN = hh[o], NN[o]
    grid = np.where((HGRID >= hh[0]) & (HGRID <= hh[-1]), np.interp(HGRID, hh, NN), np.nan)
    g = np.diff(grid) / 25 * 1000      # N/km su strati di 25 m
    g2 = (grid[2:] - grid[:-2]) / 50 * 1000   # su 50 m, meno rumoroso
    i = int(np.nanargmin(g2)) if np.isfinite(g2).any() else -1
    gmin = float(g2[i]) if i >= 0 else np.nan
    zmin = float(HGRID[i]) if i >= 0 else np.nan
    # punto tangente più basso
    j = int(np.argmin(h))
    return dict(time=t0.strftime("%Y-%m-%dT%H:%M"), lat=float(lat[j]), lon=float(lon[j]), hmin=hmin,
                gmin=gmin, zmin=zmin, gnss=gnss + ("" if grp == "high_resolution" else " thinned"),
                lat2=float(np.nanmean(lat[(h > 0) & (h < 2000)])) if ((h > 0) & (h < 2000)).any() else float(lat[j]),
                lon2=float(np.nanmean(lon[(h > 0) & (h < 2000)])) if ((h > 0) & (h < 2000)).any() else float(lon[j]),
                N=grid)

def main():
    d0, d1, outp = sys.argv[1], sys.argv[2], sys.argv[3]
    r = sh("eumdac", "auth")
    if r.returncode: raise SystemExit("autenticazione EUMETSAT non riuscita")
    tmp = tempfile.mkdtemp()
    righe, giorno = [], dt.date.fromisoformat(d0)
    while giorno <= dt.date.fromisoformat(d1):
        s = sh("eumdac", "search", "-c", COLL, "-s", f"{giorno}T00:00", "-e", f"{giorno}T23:59:59", "--bbox", *BBOX, "--limit", "500")
        prods = [p.strip() for p in s.stdout.splitlines() if p.strip().startswith("S6")]
        ok = 0
        for k in range(0, len(prods), 20):
            dd = os.path.join(tmp, "dl"); os.makedirs(dd, exist_ok=True)
            sh("eumdac", "download", "-c", COLL, "-p", *prods[k:k + 20], "-o", dd, "-y")
            for z in glob.glob(os.path.join(dd, "**", "*.zip"), recursive=True):
                try: zipfile.ZipFile(z).extractall(os.path.join(dd, "x"))
                except Exception: pass
            for nc in glob.glob(os.path.join(dd, "**", "*.nc"), recursive=True):
                try:
                    p = profilo(nc)
                    if p: righe.append(p); ok += 1
                except Exception as e:
                    print("errore", os.path.basename(nc)[:60], e, flush=True)
            shutil.rmtree(dd, ignore_errors=True)
        print(f"{giorno}: {len(prods)} prodotti, {ok} profili invertiti", flush=True)
        giorno += dt.timedelta(days=1)
    with gzip.open(outp, "wt", newline="") as f:
        w = csv.writer(f)
        w.writerow(["time", "lat", "lon", "lat2", "lon2", "hmin", "gmin", "zmin", "gnss"] + [f"N{int(h)}" for h in HGRID])
        for p in righe:
            w.writerow([p["time"], f"{p['lat']:.3f}", f"{p['lon']:.3f}", f"{p['lat2']:.3f}", f"{p['lon2']:.3f}", f"{p['hmin']:.0f}",
                        f"{p['gmin']:.1f}", f"{p['zmin']:.0f}", p["gnss"]] + ["" if not np.isfinite(x) else f"{x:.2f}" for x in p["N"]])
    print("profili:", len(righe), flush=True)

if __name__ == "__main__":
    main()
