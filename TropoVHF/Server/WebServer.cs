using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using TropoVHF.Core;
using TropoVHF.Forecast;

namespace TropoVHF.Server;

/// <summary>
/// 1.8.1 — Server web senza interfaccia («LIVETROPOVHF --server server.json»), pensato come regalo per OK1CDJ:
/// la previsione propria di LIVETROPOVHF (GFS, strati e condotti, guadagno troposferico per banda) su una mappa web,
/// il calcolo da punto a punto con le altezze delle antenne, e i dati del suo «tropo collector» (tropo.ok1cdj.com):
/// strati dei radiosondaggi e tratte di PSK Reporter, letti da file nei formati che ha già usato per la validazione.
/// Un solo eseguibile, nessuna dipendenza: HttpListener di .NET e Leaflet dal CDN nella pagina.
/// Testi della pagina in inglese (è per lui); commenti in italiano come il resto del programma.
/// </summary>
public static class WebServer
{
    public sealed class Config
    {
        public int Port { get; set; } = 8080;
        public string Title { get; set; } = "Tropo forecast — LIVETROPOVHF";
        public string Home { get; set; } = "JO70";
        public double LatMin { get; set; } = 44;
        public double LatMax { get; set; } = 62;
        public double LonMin { get; set; } = -4;
        public double LonMax { get; set; } = 32;
        /// <summary>Riquadri in cui si divide la zona: ognuno ha la sua griglia di al massimo 240 punti (più riquadri = passo più fine).</summary>
        public int TilesLat { get; set; } = 2;
        public int TilesLon { get; set; } = 3;
        public double[] Freqs { get; set; } = { 144.3, 432.2, 1296.2 };
        public int RefreshMinutes { get; set; } = 60;
        /// <summary>Strati dei radiosondaggi, formato «utc;source;wmo;name;lat;lon;duct_0_3km;base_m_asl;top_m_asl;dM;…» (sounding_layers.csv).</summary>
        public string[] SoundingFiles { get; set; } = Array.Empty<string>();
        /// <summary>Tratte ascoltate, formato del validatore «time;locator_A;locator_B;MHz;category;snr;…» (anche con * nel nome del file).</summary>
        public string[] PathFiles { get; set; } = Array.Empty<string>();
        public int PathHours { get; set; } = 6;
        public double PathMinKm { get; set; } = 500;
        /// <summary>Rivedere un giorno passato invece della previsione: data d'inizio (es. "2026-12-05") e numero di giorni.
        /// Le griglie vengono dall'archivio delle previsioni di Open-Meteo, come nel validatore; vuoto = previsione dal vivo.</summary>
        public string ReplayStart { get; set; } = "";
        public int ReplayDays { get; set; } = 2;
    }

    static HistCase Replay(double la1, double la2, double lo1, double lo2)
    {
        if (string.IsNullOrWhiteSpace(_cfg.ReplayStart) || !DateTime.TryParse(_cfg.ReplayStart, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var d)) return null;
        return new HistCase { Name = "replay", StartUtc = DateTime.SpecifyKind(d.Date, DateTimeKind.Utc), Days = Math.Max(1, Math.Min(7, _cfg.ReplayDays)), LatMin = la1, LatMax = la2, LonMin = lo1, LonMax = lo2 };
    }

    static Config _cfg = new();
    static readonly List<OwnForecast> _tiles = new();
    static readonly object _lock = new();
    static readonly SemaphoreSlim _calc = new(1);        // un calcolo da punto a punto alla volta: la cache del terreno non è condivisibile
    static HttpClient _http;
    static Srtm _srtm;
    static string _status = "starting";
    static DateTime _updated;

    public static int Run(string cfgPath)
    {
        var ci = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentCulture = ci; CultureInfo.CurrentCulture = ci;
        if (cfgPath != null && File.Exists(cfgPath))
            _cfg = JsonSerializer.Deserialize<Config>(File.ReadAllText(cfgPath), new JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true }) ?? new Config();
        else if (cfgPath != null)
        {
            File.WriteAllText(cfgPath, JsonSerializer.Serialize(_cfg, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine($"Written a default configuration to {cfgPath}: edit it and start again.");
        }
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(300) };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("LIVETROPOVHF-server/" + ErrorLog.Version);
        _srtm = new Srtm(_http);
        CalcLog.Enabled = false;

        // riquadri della zona
        double dLa = (_cfg.LatMax - _cfg.LatMin) / Math.Max(1, _cfg.TilesLat), dLo = (_cfg.LonMax - _cfg.LonMin) / Math.Max(1, _cfg.TilesLon);
        for (int i = 0; i < Math.Max(1, _cfg.TilesLat); i++)
            for (int j = 0; j < Math.Max(1, _cfg.TilesLon); j++)
                _tiles.Add(new OwnForecast { LatMin = _cfg.LatMin + i * dLa, LatMax = _cfg.LatMin + (i + 1) * dLa, LonMin = _cfg.LonMin + j * dLo, LonMax = _cfg.LonMin + (j + 1) * dLo });
        var boxes = _tiles.Select(t => (t.LatMin, t.LatMax, t.LonMin, t.LonMax)).ToList();

        _ = Task.Run(async () =>
        {
            while (true)
            {
                try
                {
                    for (int k = 0; k < _tiles.Count; k++)
                    {
                        _status = $"updating tile {k + 1}/{_tiles.Count}";
                        var b = boxes[k];
                        var fresh = new OwnForecast { Hist = Replay(b.LatMin, b.LatMax, b.LonMin, b.LonMax) };
                        bool ok = await fresh.UpdateAsync(_http, b.LatMin, b.LatMax, b.LonMin, b.LonMax, null, CancellationToken.None);
                        if (ok) lock (_lock) _tiles[k] = fresh;
                        Console.WriteLine($"{DateTime.UtcNow:HH:mm} tile {k + 1}: {(ok ? "ok" : "failed")} — {fresh.Status}");
                    }
                    _updated = DateTime.UtcNow;
                    _status = "ok";
                }
                catch (Exception ex) { _status = "error: " + ex.Message; Console.WriteLine(_status); }
                if (Replay(0, 1, 0, 1) != null && _tiles.All(t => t.HasData)) { _status = "replay " + _cfg.ReplayStart; break; }   // un giorno passato non cambia
                await Task.Delay(TimeSpan.FromMinutes(Math.Max(15, _cfg.RefreshMinutes)));
            }
        });

        var hl = new HttpListener();
        hl.Prefixes.Add($"http://*:{_cfg.Port}/");
        hl.Start();
        Console.WriteLine($"LIVETROPOVHF server {ErrorLog.Version} on port {_cfg.Port}");
        while (true)
        {
            var ctx = hl.GetContext();
            _ = Task.Run(() => Handle(ctx));
        }
    }

    static void Handle(HttpListenerContext ctx)
    {
        var req = ctx.Request; var res = ctx.Response;
        try
        {
            string path = req.Url?.AbsolutePath ?? "/";
            var q = req.QueryString;
            object body = null; string html = null;
            switch (path)
            {
                case "/": case "/index.html": html = Page.Html.Replace("{{TITLE}}", WebUtility.HtmlEncode(_cfg.Title)).Replace("{{HOME}}", _cfg.Home); break;
                case "/api/status": body = Status(); break;
                case "/api/grid": body = Grid(D(q["f"], _cfg.Freqs[0]), T(q["t"])); break;
                case "/api/point": body = Point(D(q["lat"], double.NaN), D(q["lon"], double.NaN), T(q["t"]), D(q["f"], _cfg.Freqs[0])); break;
                case "/api/link": body = Link(q["a"], q["b"], D(q["f"], _cfg.Freqs[0]), T(q["t"]), D(q["asla"], double.NaN), D(q["aslb"], double.NaN), D(q["agla"], 10), D(q["aglb"], 10), q["pe"] == "1"); break;
                case "/api/soundings": body = Soundings(T(q["t"])); break;
                case "/api/paths": body = Paths(T(q["t"]), D(q["f"], 0)); break;
                default: res.StatusCode = 404; break;
            }
            byte[] bytes = html != null ? Encoding.UTF8.GetBytes(html) : body != null ? JsonSerializer.SerializeToUtf8Bytes(body, Json) : Array.Empty<byte>();
            res.ContentType = html != null ? "text/html; charset=utf-8" : "application/json; charset=utf-8";
            res.AddHeader("Cache-Control", "no-store");
            res.OutputStream.Write(bytes, 0, bytes.Length);
        }
        catch (Exception ex)
        {
            try { res.StatusCode = 500; var b = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { error = ex.Message })); res.OutputStream.Write(b, 0, b.Length); } catch { }
        }
        finally { try { res.Close(); } catch { } }
    }

    /// <summary>NaN e infiniti diventano null: il JSON non li ammette (i radiosondaggi senza condotto non hanno base né cima).</summary>
    sealed class NanNull : System.Text.Json.Serialization.JsonConverter<double>
    {
        public override double Read(ref Utf8JsonReader r, Type t, JsonSerializerOptions o) => r.TokenType == JsonTokenType.Null ? double.NaN : r.GetDouble();
        public override void Write(Utf8JsonWriter w, double v, JsonSerializerOptions o) { if (double.IsNaN(v) || double.IsInfinity(v)) w.WriteNullValue(); else w.WriteNumberValue(v); }
    }
    static readonly JsonSerializerOptions Json = new() { Converters = { new NanNull() } };

    static double D(string s, double def) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : def;
    static DateTime T(string s) => DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var t) ? DateTime.SpecifyKind(t, DateTimeKind.Utc) : DateTime.UtcNow;

    static OwnForecast TileFor(double lat, double lon)
    {
        lock (_lock) return _tiles.FirstOrDefault(t => t.HasData && lat >= t.LatMin && lat <= t.LatMax && lon >= t.LonMin && lon <= t.LonMax);
    }

    static ProfileResult AtAny(double lat, double lon, DateTime t) => TileFor(lat, lon)?.At(lat, lon, t);

    static object Status()
    {
        List<OwnForecast> tiles; lock (_lock) tiles = _tiles.ToList();
        var times = tiles.Where(t => t.HasData).SelectMany(t => t.Times).Distinct().OrderBy(x => x).ToList();
        return new
        {
            version = ErrorLog.Version, status = _status, updated = _updated, title = _cfg.Title, home = _cfg.Home, freqs = _cfg.Freqs,
            bbox = new[] { _cfg.LatMin, _cfg.LatMax, _cfg.LonMin, _cfg.LonMax },
            run = tiles.Where(t => t.HasData).Select(t => t.RunUtc).DefaultIfEmpty().Max(),
            source = string.Join(", ", tiles.Where(t => t.HasData).Select(t => t.UsedDetail).Distinct()),
            replay = _cfg.ReplayStart,
            hours = (Replay(0, 1, 0, 1) != null ? times : times.Where(x => x >= DateTime.UtcNow.AddHours(-3))).Take(Replay(0, 1, 0, 1) != null ? 24 * 7 : 72).ToList(),
            tiles = tiles.Select(t => new { t.LatMin, t.LatMax, t.LonMin, t.LonMax, ok = t.HasData, step = t.Step, status = t.Status })
        };
    }

    /// <summary>Celle della griglia all'ora più vicina: guadagno troposferico previsto (dB, come nella linguetta «Propria») e condotto.</summary>
    static object Grid(double f, DateTime t)
    {
        List<OwnForecast> tiles; lock (_lock) tiles = _tiles.Where(x => x.HasData).ToList();
        var cells = new List<object>();
        foreach (var g in tiles)
            for (int r = 0; r < g.Rows; r++)
                for (int c = 0; c < g.Cols; c++)
                {
                    double la = g.LatMin + r * g.Step, lo = g.LonMin + c * g.Step;
                    double idx = g.Index(la, lo, t, f);
                    if (double.IsNaN(idx)) continue;
                    var p = g.At(la, lo, t);
                    cells.Add(new { la, lo, s = g.Step, g = Math.Round(idx * 2.5, 1), d = p?.HasDuct == true ? 1 : 0, b = p?.HasDuct == true ? Math.Round(p.DuctBase) : 0, tp = p?.HasDuct == true ? Math.Round(p.DuctTop) : 0 });
                }
        return new { t, f, cells };
    }

    static object Point(double lat, double lon, DateTime t, double f)
    {
        var g = TileFor(lat, lon);
        var p = g?.At(lat, lon, t);
        if (p == null) return new { ok = false };
        return new
        {
            ok = true, loc = LocatorX.From(new LatLon(lat, lon), 6), gainDb = Math.Round(g.Index(lat, lon, t, f) * 2.5, 1),
            ns = Math.Round(p.Ns), dn1km = Math.Round(p.DN1km, 1), layer = p.LayerName, layerGainDb = Math.Round(p.LayerGainDb, 1), maxGrad = Math.Round(p.MaxGrad),
            duct = p.HasDuct, ductBase = Math.Round(p.DuctBase), ductTop = Math.Round(p.DuctTop), deficitM = Math.Round(p.DuctDeficit, 1), surface = p.SurfaceDuct,
            sea = p.Sea, blh = Math.Round(p.Blh), subsidence = p.Subsidence, persist = Math.Round(g.PersistAt(lat, lon, t, f), 2)
        };
    }

    /// <summary>Calcolo da punto a punto del programma, come la linguetta «Propria»: perdita prevista, base senza strati, meccanismo, accoppiamento.</summary>
    static object Link(string a, string b, double f, DateTime t, double aslA, double aslB, double aglA, double aglB, bool pe)
    {
        if (!LocatorX.TryParse(a ?? "", out var pa) || !LocatorX.TryParse(b ?? "", out var pb)) return new { ok = false, error = "invalid locator" };
        Station St(string loc, LatLon p, double asl, double agl)
        {
            var s = new Station { Loc = loc.ToUpperInvariant(), Pos = p, Precise = loc.Length >= 8, AglM = Math.Max(1, agl), PowerW = 100, CableDb = 1 };
            if (!double.IsNaN(asl) && asl > 0) { s.Precise = false; s.AslM = asl; }
            return s;
        }
        double km = Geo.DistKm(pa, pb);
        int n = Math.Max(2, Math.Min(40, (int)Math.Ceiling(km / 25) + 1));
        var pp = Geo.GreatCircle(pa, pb, n - 1);
        var prof = pp.Select(x => AtAny(x.Lat, x.Lon, t)).ToList();
        if (prof.Count(x => x != null) < 0.6 * prof.Count) return new { ok = false, error = "path outside the forecast area" };
        var opt = new LinkCalc.Options { FreqMHz = f, Utc = t, PersistFrac = pp.Average(x => TileFor(x.Lat, x.Lon)?.PersistAt(x.Lat, x.Lon, t, f) ?? 0) };
        _calc.Wait();
        try
        {
            var tx = St(a, pa, aslA, aglA); var rx = St(b, pb, aslB, aglB);
            var r = LinkCalc.Compute(tx, rx, opt, _srtm, prof, CancellationToken.None, sub: !pe).GetAwaiter().GetResult();
            return new
            {
                ok = true, km = Math.Round(km), az = Math.Round(Geo.Azimuth(pa, pb)), lossDb = Math.Round(r.LpredDb, 1), baseLossDb = Math.Round(r.LbaseDb, 1),
                freeSpaceDb = Math.Round(r.LfsDb, 1), layerGainDb = Math.Round(r.LbaseDb - r.LpredDb, 1), mechanism = r.Mechanism, ductFrac = Math.Round(r.DuctFrac, 2),
                txVsDuct = r.TxVsDuct, rxVsDuct = r.RxVsDuct, coupled = r.DuctCoupled, txAsl = Math.Round(tx.AntennaAsl), rxAsl = Math.Round(rx.AntennaAsl)
            };
        }
        finally { _calc.Release(); }
    }

    static IEnumerable<string> Files(IEnumerable<string> patterns)
    {
        foreach (var p in patterns ?? Array.Empty<string>())
        {
            string dir = Path.GetDirectoryName(p); if (string.IsNullOrEmpty(dir)) dir = ".";
            string name = Path.GetFileName(p);
            if (!Directory.Exists(dir)) continue;
            foreach (var f in Directory.GetFiles(dir, name).OrderBy(x => x)) yield return f;
        }
    }

    /// <summary>Strati dei radiosondaggi entro ±6 ore dall'ora scelta (formato sounding_layers.csv del tropo collector).</summary>
    static object Soundings(DateTime t)
    {
        var ci = CultureInfo.InvariantCulture;
        var list = new List<object>();
        foreach (var f in Files(_cfg.SoundingFiles))
        {
            string[] head = null;
            foreach (var line in File.ReadLines(f))
            {
                var p = line.Split(';');
                if (head == null) { head = p.Select(x => x.Trim().ToLowerInvariant()).ToArray(); continue; }
                string V(string k) { int i = Array.IndexOf(head, k); return i >= 0 && i < p.Length ? p[i].Trim() : ""; }
                if (!DateTime.TryParse(V("utc"), ci, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var u) || Math.Abs((u - t).TotalHours) > 6) continue;
                double Dv(string k) => double.TryParse(V(k), NumberStyles.Float, ci, out var v) ? v : double.NaN;
                list.Add(new { utc = u, src = V("source"), name = V("name"), lat = Dv("lat"), lon = Dv("lon"), duct = V("duct_0_3km") == "1", b = Dv("base_m_asl"), tp = Dv("top_m_asl"), dm = Dv("dm") });
            }
        }
        return list;
    }

    /// <summary>Tratte ascoltate nelle ore prima dell'ora scelta (formato del validatore), sopra PathMinKm.</summary>
    static object Paths(DateTime t, double f)
    {
        var ci = CultureInfo.InvariantCulture;
        var list = new List<object>();
        foreach (var file in Files(_cfg.PathFiles))
            foreach (var line in File.ReadLines(file))
            {
                if (line.StartsWith("#") || line.Trim() == "") continue;
                var p = line.Split(';');
                if (p.Length < 4) continue;
                if (!DateTime.TryParse(p[0], ci, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var u)) continue;
                if (u > t || u < t.AddHours(-Math.Max(1, _cfg.PathHours))) continue;
                if (!LocatorX.TryParse(p[1], out var a) || !LocatorX.TryParse(p[2], out var b)) continue;
                double mhz = double.TryParse(p[3], NumberStyles.Float, ci, out var m) ? m : 0;
                if (f > 0 && Math.Abs(mhz - f) > 0.2 * f) continue;
                double km = Geo.DistKm(a, b);
                if (km < _cfg.PathMinKm) continue;
                list.Add(new { utc = u, a = p[1], b = p[2], la1 = a.Lat, lo1 = a.Lon, la2 = b.Lat, lo2 = b.Lon, km = Math.Round(km), mhz });
            }
        return list.Take(5000);
    }
}
