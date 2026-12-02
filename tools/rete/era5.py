"""LIVETROPOVHF — rete per il profilo fine: ERA5 dall'archivio pubblico ARCO (Google Cloud, accesso anonimo, licenza Copernicus).
Uso: python era5.py sonda
     python era5.py <AAAA-MM-GG[,...]> <cartella_luoghi> <out.csv.gz>
"""
import sys, os, json
import gcsfs, xarray as xr
B = "gcp-public-data-arco-era5"
fs = gcsfs.GCSFileSystem(token="anon")
if sys.argv[1] == "sonda":
    for p in fs.ls(f"{B}/ar"):
        print("==", p, flush=True)
        try:
            ds = xr.open_zarr(fs.get_mapper(p), chunks=None, consolidated=None)
            print(" dims", dict(ds.sizes))
            for k in ("level", "hybrid", "model_level"):
                if k in ds.coords: print(" ", k, ds[k].values[:5], "...", ds[k].values[-12:])
            print(" tempo", str(ds.time.values[0])[:10], "→", str(ds.time.values[-1])[:10])
            print(" var", sorted(ds.data_vars)[:80])
            v = next(iter(ds.data_vars)); print(" chunks", v, ds[v].encoding.get("chunks"))
        except Exception as e: print(" errore", str(e)[:200])
    sys.exit()
