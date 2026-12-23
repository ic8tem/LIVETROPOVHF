# LIVETROPOVHF web server

A small web server that puts the LIVETROPOVHF tropo forecast on a map in the browser, with the
point-to-point calculation of the program and the data of a tropo collector (radiosonde duct layers
and heard paths). It was written as a gift for Ondřej OK1CDJ and his collector at tropo.ok1cdj.com,
but it runs anywhere.

It is the normal LIVETROPOVHF program started without a window:

```
LIVETROPOVHF --server server.json
```

No database, no web framework, no other service: one process, one port. The page loads Leaflet
and the OpenStreetMap tiles from the internet.

## What it shows

- **Tropo gain**: the gain over a normal day that LIVETROPOVHF predicts on its own GFS grid (layers,
  ducts, sea–air contrast, subsidence…), the same numbers as the «Own» forecast tab, for each band and
  hour of the run (up to 72 hours ahead).
- **Ducts**: cells where the profile has a duct, outlined; click a cell for base, top, ΔM, Ns and ΔN.
- **Soundings** (±6 h around the chosen hour) and **heard paths** (the hours before it), read from the
  collector's files.
- **Point to point**: the full calculation of the «Own» tab between two locators (terrain from the
  Copernicus 30 m DEM, layers and ducts along the path, coupling of each antenna to the duct, ITU-R
  P.452, Longley-Rice), with optional antenna heights above sea level. The parabolic equation can be
  switched on (slower).

## Configuration (`server.json`)

| Key | Meaning |
|---|---|
| `Port` | HTTP port (put a reverse proxy with HTTPS in front of it for the public). |
| `LatMin`…`LonMax` | Area of the forecast. |
| `TilesLat`, `TilesLon` | The area is split into tiles; each tile has its own grid of at most 240 points, so more tiles give a finer grid (and more downloads). 2 × 3 over Europe gives about 1°. |
| `Freqs` | Bands in MHz. |
| `RefreshMinutes` | How often the grids are downloaded again (new GFS runs every 6 hours). |
| `SoundingFiles` | Duct layers of the soundings, in the format of `sounding_layers.csv`: `utc;source;wmo;name;lat;lon;duct_0_3km;base_m_asl;top_m_asl;dM;…` (header line required; extra columns are ignored). |
| `PathFiles` | Heard paths in the format of the LIVETROPOVHF validator: `time;locator_A;locator_B;MHz;category;snr;…` (lines starting with `#` are skipped). |
| `PathHours`, `PathMinKm` | Which paths are drawn: the last hours before the chosen hour, longer than this. |
| `ReplayStart`, `ReplayDays` | Look at a past event instead of the live forecast, e.g. `"2026-12-05"`: the grids then come from the Open-Meteo archive of past forecasts, as in the validator. |

File names may contain `*`. Both formats are the ones the collector already wrote for the validation
of December 2026, so an export of those two files every hour is enough.

## API

All JSON, all with an optional `t` (UTC time, ISO 8601; default now):

- `/api/status` — version, GFS run, hours available, tiles.
- `/api/grid?f=144.3&t=…` — grid cells: `la`, `lo`, step `s`, gain `g` (dB), duct `d`, base `b`, top `tp`.
- `/api/point?lat=…&lon=…&f=…&t=…` — profile analysis of one point.
- `/api/link?a=JO70&b=IO91&f=144.3&t=…&asla=…&aslb=…&pe=1` — point-to-point calculation.
- `/api/soundings?t=…`, `/api/paths?t=…&f=…` — the collector data used by the map.

## Install

**Docker** (from the root of the repository):

```
docker build -f server/Dockerfile -t livetropovhf-server .
docker run -d --name livetropo -p 8080:8080 -v /path/to/collector/export:/data/export:ro livetropovhf-server
```

**Without Docker**: take the Linux build from the releases (or `dotnet publish TropoVHF/TropoVHF.csproj -c Release -r linux-x64 --self-contained true -o /opt/livetropovhf`),
copy `server.json` to `/etc/livetropovhf/`, and use `livetropovhf-server.service` with systemd.
The first start downloads the grids (a few minutes) and, for the point-to-point calculation, the DEM
tiles it needs (they stay on disk).

## Data and credits

- Model: LIVETROPOVHF by Costantino Cerrotta IC8TEM — GFS profiles (NOAA NOMADS, Open-Meteo), Copernicus DEM GLO-30, ITU-R P.452-18, ITS Longley-Rice.
- Collector data: OK1CDJ. PSK Reporter by Philip Gladstone; live spots from mqtt.pskreporter.info by Tom Fanning M0LTE. Soundings: DWD open data, NOAA NCEI IGRA v2.
- Map: Leaflet, © OpenStreetMap contributors.

It is a forecast, not a guarantee.
