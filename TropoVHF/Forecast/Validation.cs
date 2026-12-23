using System.Globalization;
using System.Text;
using TropoVHF.Core;

namespace TropoVHF.Forecast;

/// <summary>
/// Validazione del modello su collegamenti reali (riga di comando: --valida dati.txt esito.txt).
/// Per ogni collegamento si calcola il guadagno previsto lungo la tratta all'ora del collegamento, dalla griglia GFS
/// d'archivio; lo stesso calcolo sulle stesse tratte e alle stesse ore 14 giorni dopo fa da confronto ("giorni normali").
/// Si ripete con e senza le correzioni meteo (Misme, subsidenza). Non usa SRTM: è il guadagno della mappa lungo la tratta.
/// </summary>
public static class Validation
{
    sealed class Qso
    {
        public DateTime Utc; public LatLon A, B; public string LA = "", LB = "", Cat = ""; public double Km, Freq, Snr = double.NaN;
        // 1.8.1: altezze dell'antenna dal suolo e sul mare alle due estremità, se il file le ha (colonne con nome nell'intestazione)
        public double AglA = double.NaN, AslA = double.NaN, AglB = double.NaN, AslB = double.NaN;
        public bool HasHeights => !double.IsNaN(AglA) || !double.IsNaN(AslA) || !double.IsNaN(AglB) || !double.IsNaN(AslB);
    }

    /// <summary>
    /// Lettura del file: «ora;locatore A;locatore B;MHz;categoria;snr» e, dalla 1.8.1, colonne in più con il nome nella riga
    /// d'intestazione che comincia con «#» (agl_A, asl_A, agl_B, asl_B in metri), come nei file di OK1CDJ.
    /// </summary>
    static List<Qso> ReadFile(string file, CultureInfo ci)
    {
        var qs = new List<Qso>();
        int iAglA = -1, iAslA = -1, iAglB = -1, iAslB = -1;
        foreach (var line in File.ReadAllLines(file))
        {
            if (line.StartsWith("#"))
            {
                if (line.Contains("locator_A") || line.Contains("locatore"))
                {
                    var h = line.TrimStart('#', ' ').Split(';').Select(x => x.Trim().Split(' ', '(')[0].ToLowerInvariant()).ToList();
                    iAglA = h.IndexOf("agl_a"); iAslA = h.IndexOf("asl_a"); iAglB = h.IndexOf("agl_b"); iAslB = h.IndexOf("asl_b");
                }
                continue;
            }
            if (line.Trim() == "") continue;
            var p = line.Split(';');
            if (p.Length < 5) continue;
            if (!DateTime.TryParse(p[0], ci, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var t)) continue;
            if (!LocatorX.TryParse(p[1], out var a) || !LocatorX.TryParse(p[2], out var b)) continue;
            double Col(int i) => i >= 0 && i < p.Length && double.TryParse(p[i].Trim(), NumberStyles.Float, ci, out var v) && v > -100 && v < 9000 ? v : double.NaN;
            qs.Add(new Qso
            {
                Utc = DateTime.SpecifyKind(t, DateTimeKind.Utc), A = a, B = b, LA = p[1], LB = p[2], Freq = double.Parse(p[3], ci), Cat = p[4].Trim(), Km = Geo.DistKm(a, b),
                Snr = p.Length > 5 && double.TryParse(p[5], NumberStyles.Float, ci, out var sn) ? sn : double.NaN,
                AglA = Col(iAglA), AslA = Col(iAslA), AglB = Col(iAglB), AslB = Col(iAslB)
            });
        }
        return qs;
    }
    sealed class Res { public double Mean = double.NaN, Frac10 = double.NaN, Max = double.NaN, Stab = double.NaN; public int Subs, Sci, N; }

    public static int Run(string inFile, string outFile, string ctrlFile = null)
    {
        var sb = new StringBuilder();
        void W(string s) { sb.AppendLine(s); Console.WriteLine(s); try { File.WriteAllText(outFile, sb.ToString()); } catch { } }
        var ci = CultureInfo.InvariantCulture;
        var qs = ReadFile(inFile, ci);
        var qc = ctrlFile != null && File.Exists(ctrlFile) ? ReadFile(ctrlFile, ci) : null;
        W($"VALIDAZIONE su {qs.Count} collegamenti da {System.IO.Path.GetFileName(inFile)} — LIVETROPOVHF {Core.ErrorLog.Version}");
        if (qs.Any(q => q.HasHeights)) W($"altezze d'antenna nel file: {qs.Count(q => !double.IsNaN(q.AslA) || !double.IsNaN(q.AglA))} collegamenti per l'estremità A, {qs.Count(q => !double.IsNaN(q.AslB) || !double.IsNaN(q.AglB))} per la B");
        if (qc != null) W($"controllo con date proprie: {qc.Count} collegamenti da {System.IO.Path.GetFileName(ctrlFile)}");
        if (qs.Count == 0) { File.WriteAllText(outFile, sb.ToString()); return 1; }
        var d0 = qs.Min(q => q.Utc).Date; var d1 = qs.Max(q => q.Utc).Date;
        double la1 = qs.Min(q => Math.Min(q.A.Lat, q.B.Lat)) - 0.5, la2 = qs.Max(q => Math.Max(q.A.Lat, q.B.Lat)) + 0.5;
        double lo1 = qs.Min(q => Math.Min(q.A.Lon, q.B.Lon)) - 0.5, lo2 = qs.Max(q => Math.Max(q.A.Lon, q.B.Lon)) + 0.5;
        int days = (int)(d1 - d0).TotalDays + 1;
        const int shift = 14;
        var ev = new HistCase { Name = $"evento {d0:dd/MM/yyyy}–{d1:dd/MM/yyyy}", StartUtc = DateTime.SpecifyKind(d0, DateTimeKind.Utc), Days = days, LatMin = la1, LatMax = la2, LonMin = lo1, LonMax = lo2 };
        var ct = new HistCase { Name = $"confronto +{shift} giorni", StartUtc = ev.StartUtc.AddDays(shift), Days = days, LatMin = la1, LatMax = la2, LonMin = lo1, LonMax = lo2 };
        W($"riquadro {la1:0.0}–{la2:0.0} N, {lo1:0.0}–{lo2:0.0} E; evento {days} giorni dal {d0:dd/MM/yyyy}; confronto stesse tratte e ore {shift} giorni dopo");
        HistCase cfc = null;
        if (qc != null && qc.Count > 0)
        {
            var c0 = qc.Min(q => q.Utc).Date; var c1 = qc.Max(q => q.Utc).Date;
            cfc = new HistCase { Name = $"controllo {c0:dd/MM/yyyy}–{c1:dd/MM/yyyy}", StartUtc = DateTime.SpecifyKind(c0, DateTimeKind.Utc), Days = (int)(c1 - c0).TotalDays + 1,
                                 LatMin = qc.Min(q => Math.Min(q.A.Lat, q.B.Lat)) - 0.5, LatMax = qc.Max(q => Math.Max(q.A.Lat, q.B.Lat)) + 0.5,
                                 LonMin = qc.Min(q => Math.Min(q.A.Lon, q.B.Lon)) - 0.5, LonMax = qc.Max(q => Math.Max(q.A.Lon, q.B.Lon)) + 0.5 };
        }

        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(180) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("LIVETROPOVHF-validazione/1.3");
        OwnForecast Load(HistCase h)
        {
            var own = new OwnForecast { Hist = h };
            var sw = System.Diagnostics.Stopwatch.StartNew();
            bool ok = Task.Run(() => own.UpdateAsync(http, h.LatMin, h.LatMax, h.LonMin, h.LonMax, null, CancellationToken.None)).GetAwaiter().GetResult();
            W($"griglia «{h.Name}»: {(ok ? "ok" : "NON riuscita")} — {own.Status} ({sw.Elapsed.TotalSeconds:0} s)");
            return ok ? own : null;
        }
        // base 1.3.1: le novità della 1.3.2 spente, si accendono una alla volta più sotto
        Refractivity.UseDuctCeiling = false; Refractivity.UseHighPressure = false; Refractivity.UseSeaAir = false; Refractivity.UseMixScatter = false; Refractivity.UseCrplNormal = false; Refractivity.UseItuSuper = false; Refractivity.UseDeepWx = false; Refractivity.UseDuctStat = false;
        // 1.8.1 (PR n. 2 di OK1CDJ): con LIVETROPOVHF_VALIDA_SOLO_PREDEFINITA=1 si provano solo le configurazioni «predefinita»;
        // in quel caso le griglie si leggono subito con le regole giuste e non con quelle della 1.3.1
        bool soloPred = Environment.GetEnvironmentVariable("LIVETROPOVHF_VALIDA_SOLO_PREDEFINITA") == "1";
        OwnForecast gEv = null, gCt = null, gCf = null;
        if (!soloPred)
        {
            gEv = Load(ev); gCt = Load(ct); if (cfc != null) gCf = Load(cfc);
            if (gEv == null) { File.WriteAllText(outFile, sb.ToString()); return 2; }
        }

        Res Path(OwnForecast g, Qso q, DateTime t)
        {
            var r = new Res();
            if (g == null) return r;
            int n = Math.Max(3, (int)Math.Ceiling(q.Km / 25) + 1);
            var pts = Geo.GreatCircle(q.A, q.B, n - 1);
            var vals = new List<double>();
            double stab = 0; int ns = 0;
            foreach (var p in pts)
            {
                double v = g.Index(p.Lat, p.Lon, t, q.Freq);
                if (double.IsNaN(v)) continue;
                vals.Add(v * 2.5);
                var pr = g.At(p.Lat, p.Lon, t);
                if (pr != null) { stab += pr.StabDb; ns++; if (pr.Subsidence) r.Subs++; if (pr.Scirocco) r.Sci++; }
            }
            r.N = pts.Count;
            if (vals.Count < 0.6 * pts.Count) return r;
            r.Mean = vals.Average(); r.Max = vals.Max(); r.Frac10 = vals.Count(x => x >= 10) / (double)vals.Count;
            r.Stab = ns > 0 ? stab / ns : double.NaN;
            return r;
        }

        // reload: la novità cambia l'analisi dei profili, quindi le griglie si rileggono (dalla cache) con le nuove regole
        var configs = new (string name, bool soft, bool corr, bool pers, bool detail, int v132, bool reload)[]
        {
            ("modello 1.2 (niente condotto morbido, niente correzioni)", false, false, false, false, 0, false),
            ("+ condotto morbido", true, false, false, false, 0, false),
            ("+ condotto morbido + Misme e subsidenza", true, true, false, false, 0, false),
            ("1.3.1 completo: + persistenza", true, true, true, true, 0, false),
            ("1.3.2: + alta pressione estesa e vento debole", true, true, true, false, 1, false),
            ("1.3.2: + condotti cercati solo sotto 2500 m", true, true, true, false, 2, true),
            ("1.3.2 alternativa: + profilo normale CRPL con Ns locale", true, true, true, false, 3, true),
            ("1.3.2 stima aggressiva: soglia classica di super-rifrazione 79 N/km, k ≈ 2 (senza CRPL)", true, true, true, false, 4, true),
            ("1.3.2 prudente (configurazione predefinita fino alla 1.5)", true, true, true, true, 5, true),
            ("1.7.0: + probabilità di condotto dai radiosondaggi (+4 / −2 dB)", true, true, true, true, 5, false),
            ("1.7.0 forte: probabilità di condotto (+6 / −3 dB)", true, true, true, false, 5, false),
            ("1.7.0 solo in più: probabilità di condotto (+4 / 0 dB)", true, true, true, false, 5, false),
            ("1.7.0 sopraelevato: probabilità di condotto sopraelevato (+4 / −2 dB)", true, true, true, false, 5, false),
            ("1.7.0 sopraelevato forte: probabilità di condotto sopraelevato (+6 / −3 dB)", true, true, true, false, 5, false),
            // 1.8.1: le regole del programma di oggi (con il meteo approfondito della 1.6.0, che prima il validatore lasciava spento)
            ("1.8 attuale (configurazione predefinita del programma)", true, true, true, true, 5, true),
        };
        if (soloPred) configs = configs.Where(c => c.name.Contains("predefinita")).ToArray();
        bool anyOk = false;
        foreach (var cf in configs)
        {
            Refractivity.UseSoftDuct = cf.soft; Refractivity.UseCorrections = cf.corr; Refractivity.UsePersistence = cf.pers;
            Refractivity.UseHighPressure = cf.v132 >= 1; Refractivity.UseSeaAir = cf.v132 >= 1; Refractivity.UseMixScatter = cf.v132 >= 1;
            Refractivity.UseDuctCeiling = cf.v132 >= 2;
            Refractivity.UseCrplNormal = cf.v132 == 3;
            Refractivity.UseItuSuper = cf.v132 == 4;
            Refractivity.UseDuctStat = cf.name.StartsWith("1.7.0");
            Refractivity.DuctStatMaxDb = cf.name.Contains("forte") ? 6 : 4;
            Refractivity.DuctStatMinDb = cf.name.Contains("forte") ? 3 : cf.name.Contains("solo in più") ? 0 : 2;
            Refractivity.DuctStatElev = cf.name.Contains("sopraelevato");
            Refractivity.UseDeepWx = cf.name.StartsWith("1.8");
            if (cf.reload || gEv == null)
            {
                // 1.8.1 (segnalazione n. 1 di OK1CDJ): se una griglia non si rilegge, non si tengono quelle della configurazione prima
                // sotto l'intestazione nuova: la configurazione si salta e lo si dice
                var e2 = Load(ev); var c2 = Load(ct); var f2 = cfc != null ? Load(cfc) : null;
                if (e2 == null || c2 == null || (cfc != null && f2 == null))
                {
                    W(""); W($"===== {cf.name} =====");
                    W("   SALTATA: " + (e2 == null ? "la griglia dell'evento" : c2 == null ? "la griglia del confronto +" + shift + " giorni" : "la griglia del controllo") +
                      " non si è riletta (limite di Open-Meteo?); i risultati con le griglie di prima non sarebbero di questa configurazione");
                    gEv = e2 ?? gEv; gCt = c2 ?? gCt; gCf = f2 ?? gCf;
                    if (e2 == null) gEv = null;
                    continue;
                }
                gEv = e2; gCt = c2; gCf = f2;
            }
            anyOk = true;
            bool corr = cf.detail;
            W("");
            W($"===== {cf.name} =====");
            if (cf.name.StartsWith("1.7.0:"))
            {
                // probabilità di condotto media lungo la tratta, da sola: evento contro confronto (stesse tratte 14 giorni dopo)
                foreach (var (kind, sel) in new (string, Func<ProfileResult, double>)[] { ("qualsiasi", z => z.PDuct), ("al suolo", z => z.PDuctSurf), ("sopraelevato", z => z.PDuctElev) })
                foreach (var cat in qs.Select(q => q.Cat).Distinct())
                {
                    double PMean(OwnForecast g, Qso q, DateTime t)
                    {
                        if (g == null) return double.NaN;
                        var ps = Geo.GreatCircle(q.A, q.B, Math.Max(2, (int)Math.Ceiling(q.Km / 25))).Select(pt => g.At(pt.Lat, pt.Lon, t)).Where(pr => pr != null && !double.IsNaN(pr.PDuct)).ToList();
                        return ps.Count > 0 ? ps.Average(sel) : double.NaN;
                    }
                    var pe = qs.Where(q => q.Cat == cat).Select(q => PMean(gEv, q, q.Utc)).Where(v => !double.IsNaN(v)).ToList();
                    var pc = qs.Where(q => q.Cat == cat).Select(q => PMean(gCt, q, q.Utc.AddDays(shift))).Where(v => !double.IsNaN(v)).ToList();
                    if (pe.Count == 0) { W($"--- probabilità di condotto «{cat}»: non calcolata"); continue; }
                    double wins = 0; foreach (var x in pe) foreach (var y in pc) wins += x > y ? 1 : x == y ? 0.5 : 0;
                    W(string.Format(ci, "--- probabilità di condotto " + kind + " lungo la tratta «{0}»: evento {1:0}% ({2} tratte), confronto {3:0}% ({4}), separazione (AUC) {5:0.00}",
                        cat, 100 * pe.Average(), pe.Count, pc.Count > 0 ? 100 * pc.Average() : double.NaN, pc.Count, pc.Count > 0 ? wins / ((double)pe.Count * pc.Count) : double.NaN));
                }
            }
            foreach (var cat in qs.Select(q => q.Cat).Distinct().OrderByDescending(c => c == "tropo"))
            {
                var sel = qs.Where(q => q.Cat == cat).ToList();
                var e = sel.Select(q => (q, r: Path(gEv, q, q.Utc))).Where(x => !double.IsNaN(x.r.Mean)).ToList();
                var c = sel.Select(q => (q, r: Path(gCt, q, q.Utc.AddDays(shift)))).Where(x => !double.IsNaN(x.r.Mean)).ToList();
                W($"--- categoria «{cat}»: {sel.Count} collegamenti, con griglia sul percorso {e.Count} (evento) / {c.Count} (confronto)");
                if (e.Count == 0) continue;
                string Q(IEnumerable<double> v) { var a = v.OrderBy(x => x).ToArray(); if (a.Length == 0) return "—"; double P(double f) => a[(int)Math.Min(a.Length - 1, Math.Floor(f * a.Length))]; return string.Format(ci, "mediana {0:0.0}, 10° {1:0.0}, 90° {2:0.0}", P(0.5), P(0.1), P(0.9)); }
                W($"   guadagno medio lungo la tratta (dB): evento {Q(e.Select(x => x.r.Mean))}; confronto {Q(c.Select(x => x.r.Mean))}");
                W($"   guadagno massimo lungo la tratta (dB): evento {Q(e.Select(x => x.r.Max))}; confronto {Q(c.Select(x => x.r.Max))}");
                foreach (var thr in new[] { 7.0, 10.0, 13.0, 16.0 })
                    W(string.Format(ci, "   tratte con guadagno medio ≥ {0:0} dB: evento {1:0}% (presi), confronto {2:0}% (falsi allarmi)", thr,
                        100.0 * e.Count(x => x.r.Mean >= thr) / e.Count, c.Count > 0 ? 100.0 * c.Count(x => x.r.Mean >= thr) / c.Count : double.NaN));
                W(string.Format(ci, "   frazione media della tratta sopra 10 dB: evento {0:0}%, confronto {1:0}%", 100 * e.Average(x => x.r.Frac10), c.Count > 0 ? 100 * c.Average(x => x.r.Frac10) : double.NaN));
                if (c.Count > 0)
                {
                    // AUC (Mann-Whitney): probabilità che una tratta dell'evento abbia un guadagno maggiore della stessa nel confronto
                    double wins = 0; foreach (var x in e) foreach (var y in c) wins += x.r.Mean > y.r.Mean ? 1 : x.r.Mean == y.r.Mean ? 0.5 : 0;
                    W(string.Format(ci, "   separazione evento/confronto (AUC, 0,5 = nessuna, 1 = perfetta): {0:0.00}", wins / ((double)e.Count * c.Count)));
                }
                W(string.Format(ci, "   termine di Misme medio sulle tratte: evento {0:+0.0;-0.0} dB, confronto {1:+0.0;-0.0} dB; punti con subsidenza: evento {2}, confronto {3}; con scirocco: evento {4}, confronto {5}",
                    e.Where(x => !double.IsNaN(x.r.Stab)).Select(x => x.r.Stab).DefaultIfEmpty(double.NaN).Average(), c.Where(x => !double.IsNaN(x.r.Stab)).Select(x => x.r.Stab).DefaultIfEmpty(double.NaN).Average(),
                    e.Sum(x => x.r.Subs), c.Sum(x => x.r.Subs), e.Sum(x => x.r.Sci), c.Sum(x => x.r.Sci)));
                if (cat != "tropo" || !corr) continue;
                W("   per giorno (mediana del guadagno medio, evento / confronto):");
                foreach (var g in e.GroupBy(x => x.q.Utc.Date).OrderBy(g => g.Key))
                {
                    var cc = c.Where(x => x.q.Utc.Date == g.Key).Select(x => x.r.Mean).OrderBy(v => v).ToList();
                    var ee = g.Select(x => x.r.Mean).OrderBy(v => v).ToList();
                    W(string.Format(ci, "      {0:dd/MM}: {1} QSO, {2:0.0} / {3:0.0} dB", g.Key, ee.Count, ee[ee.Count / 2], cc.Count > 0 ? cc[cc.Count / 2] : double.NaN));
                }
                W("   per distanza (mediana del guadagno medio, evento / confronto):");
                foreach (var (lo, hi) in new[] { (0.0, 500.0), (500.0, 900.0), (900.0, 1300.0), (1300.0, 5000.0) })
                {
                    var ee = e.Where(x => x.q.Km >= lo && x.q.Km < hi).Select(x => x.r.Mean).OrderBy(v => v).ToList();
                    var cc = c.Where(x => x.q.Km >= lo && x.q.Km < hi).Select(x => x.r.Mean).OrderBy(v => v).ToList();
                    if (ee.Count == 0) continue;
                    W(string.Format(ci, "      {0:0}–{1:0} km: {2} QSO, {3:0.0} / {4:0.0} dB", lo, hi, ee.Count, ee[ee.Count / 2], cc.Count > 0 ? cc[cc.Count / 2] : double.NaN));
                }
                W("   tratte con il guadagno previsto più basso (collegamenti che il modello non vede):");
                foreach (var x in e.OrderBy(x => x.r.Mean).Take(12))
                    W(string.Format(ci, "      {0:dd/MM HH:mm} {1}–{2} {3:0} km: medio {4:0.0} dB, massimo {5:0.0} dB", x.q.Utc, x.q.LA, x.q.LB, x.q.Km, x.r.Mean, x.r.Max));
            }
            // 1.8.1 — controllo con date proprie (OK1CDJ): tratte di un altro giorno con esito noto (per esempio la stessa gara
            // un altro anno, senza apertura) invece delle stesse tratte 14 giorni dopo, di cui non si sa com'erano
            if (qc != null && gCf != null)
                foreach (var cat in qs.Select(q => q.Cat).Distinct().OrderByDescending(c => c == "tropo"))
                {
                    var e = qs.Where(q => q.Cat == cat).Select(q => Path(gEv, q, q.Utc).Mean).Where(v => !double.IsNaN(v)).OrderBy(v => v).ToList();
                    var c = qc.Where(q => q.Cat == cat).Select(q => Path(gCf, q, q.Utc).Mean).Where(v => !double.IsNaN(v)).OrderBy(v => v).ToList();
                    if (e.Count == 0 || c.Count == 0) continue;
                    double wins = 0; foreach (var x in e) foreach (var y in c) wins += x > y ? 1 : x == y ? 0.5 : 0;
                    W(string.Format(ci, "--- controllo con date proprie, categoria «{0}»: evento {1} tratte, mediana {2:0.0} dB; controllo {3} tratte, mediana {4:0.0} dB; separazione (AUC) {5:0.00}",
                        cat, e.Count, e[e.Count / 2], c.Count, c[c.Count / 2], wins / ((double)e.Count * c.Count)));
                    foreach (var thr in new[] { 7.0, 10.0, 13.0, 16.0 })
                        W(string.Format(ci, "   guadagno medio ≥ {0:0} dB: evento {1:0}% (presi), controllo {2:0}% (falsi allarmi)", thr, 100.0 * e.Count(v => v >= thr) / e.Count, 100.0 * c.Count(v => v >= thr) / c.Count));
                }
            // 1.4 — ricezioni contro assenze nello stesso periodo (stesse stazioni lontane, ore d'ascolto senza la loro decodifica)
            if (qs.Any(q => q.Cat == "assente") && qs.Any(q => q.Cat == "tropo"))
            {
                var pr = qs.Where(q => q.Cat == "tropo").Select(q => Path(gEv, q, q.Utc).Mean).Where(v => !double.IsNaN(v)).ToList();
                var ab = qs.Where(q => q.Cat == "assente").Select(q => Path(gEv, q, q.Utc).Mean).Where(v => !double.IsNaN(v)).ToList();
                if (pr.Count > 0 && ab.Count > 0)
                {
                    double wins = 0; foreach (var x in pr) foreach (var y in ab) wins += x > y ? 1 : x == y ? 0.5 : 0;
                    W(string.Format(ci, "--- ricevute contro assenti nello stesso periodo: {0} / {1} tratte, mediana del guadagno medio {2:0.0} / {3:0.0} dB, separazione (AUC) {4:0.00}",
                        pr.Count, ab.Count, pr.OrderBy(v => v).ElementAt(pr.Count / 2), ab.OrderBy(v => v).ElementAt(ab.Count / 2), wins / ((double)pr.Count * ab.Count)));
                }
            }
            // 1.4 — SNR misurato contro guadagno previsto, per la stessa stazione in ore diverse (si tolgono la potenza e l'antenna)
            var withSnr = qs.Where(q => q.Cat == "tropo" && !double.IsNaN(q.Snr)).Select(q => (q, g: Path(gEv, q, q.Utc).Mean)).Where(x => !double.IsNaN(x.g)).ToList();
            var an = new List<(double dg, double ds)>();
            foreach (var grp in withSnr.GroupBy(x => x.q.LB).Where(gr => gr.Count() >= 3))
            {
                double mg = grp.Average(x => x.g), ms = grp.Average(x => x.q.Snr);
                foreach (var x in grp) an.Add((x.g - mg, x.q.Snr - ms));
            }
            if (an.Count >= 8)
            {
                double mx = an.Average(a => a.dg), my = an.Average(a => a.ds);
                double sxy = an.Sum(a => (a.dg - mx) * (a.ds - my)), sxx = an.Sum(a => (a.dg - mx) * (a.dg - mx)), syy = an.Sum(a => (a.ds - my) * (a.ds - my));
                double r = sxx > 0 && syy > 0 ? sxy / Math.Sqrt(sxx * syy) : double.NaN;
                W(string.Format(ci, "--- SNR contro guadagno previsto, stessa stazione (scarti dalla media della stazione): {0} ricezioni, correlazione {1:+0.00;-0.00}, pendenza {2:0.00} dB di SNR per dB previsto",
                    an.Count, r, sxx > 0 ? sxy / sxx : double.NaN));
            }
        }
        Refractivity.UseCorrections = true; Refractivity.UseSoftDuct = true; Refractivity.UsePersistence = true;
        Refractivity.UseDuctStat = false; Refractivity.DuctStatMaxDb = 4; Refractivity.DuctStatMinDb = 2; Refractivity.DuctStatElev = false;
        Refractivity.UseHighPressure = true; Refractivity.UseSeaAir = true; Refractivity.UseMixScatter = true; Refractivity.UseDuctCeiling = true;
        Refractivity.UseCrplNormal = false; Refractivity.UseItuSuper = false; Refractivity.UseDeepWx = true;
        if (!anyOk) { W(""); W("NESSUNA configurazione valida: le griglie non si sono lette."); File.WriteAllText(outFile, sb.ToString()); return 3; }

        // ---- 1.8.1: calcolo da punto a punto del programma (strati, condotti, accoppiamento delle antenne) con le altezze del file
        try { P2pSection(qs, qc, gEv, gCt, gCf, shift, W, ci); }
        catch (Exception ex) { W("punto a punto: sezione non riuscita: " + ex.Message); }

        // ---- ITM (Longley-Rice, NTIA) sulle tratte reali, terreno da Open-Meteo (DEM Copernicus 90 m, 100 punti per tratta):
        // quanti QSO si spiegano con una giornata normale, e se il guadagno previsto copre quello che manca
        try { var tq0 = qs.Where(q => q.Cat == "tropo").ToList(); int everyN = Math.Max(1, tq0.Count / 150); ItmSection(tq0.Where((q, i) => i % everyN == 0).ToList(), gEv, gCt, shift, W, ci, Path); }
        catch (Exception ex) { W("ITM: sezione non riuscita: " + ex.Message); }

        // ---- equazione parabolica nel profilo M del GFS: guadagno rispetto all'atmosfera standard, evento contro confronto
        // (lenta: circa 10 minuti; si rilancia con LIVETROPOVHF_VALIDA_PE=1)
        if (Environment.GetEnvironmentVariable("LIVETROPOVHF_VALIDA_PE") == "1")
        {
            var tq = qs.Where(q => q.Cat == "tropo").ToList();
            int every = Math.Max(1, tq.Count / 100);
            foreach (double hAnt in new[] { 30.0, 300.0 })
            {
            var sample = tq.Where((q, i) => i % every == 0).ToList();
            W("");
            W($"===== equazione parabolica (campione di {sample.Count} collegamenti, terreno piatto, antenne a {hAnt:0} m, 144 MHz) =====");
            var ge = new List<double>(); var gc = new List<double>();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            foreach (var q in sample)
            {
                int n = Math.Max(3, (int)Math.Ceiling(q.Km / 25) + 1);
                var pts = Geo.GreatCircle(q.A, q.B, n - 1);
                var pe1 = pts.Select(p => gEv.At(p.Lat, p.Lon, q.Utc)).ToList();
                if (pe1.Count(p => p != null) < 0.6 * pe1.Count) continue;
                var std = ParabolicEq.Run(q.Freq, q.Km, hAnt, hAnt, null, null, null, 20, CancellationToken.None, false).LossDb;
                var le = ParabolicEq.Run(q.Freq, q.Km, hAnt, hAnt, null, null, pe1, 20, CancellationToken.None, false).LossDb;
                ge.Add(std - le);
                if (gCt != null)
                {
                    var pc = pts.Select(p => gCt.At(p.Lat, p.Lon, q.Utc.AddDays(shift))).ToList();
                    if (pc.Count(p => p != null) >= 0.6 * pc.Count)
                        gc.Add(std - ParabolicEq.Run(q.Freq, q.Km, hAnt, hAnt, null, null, pc, 20, CancellationToken.None, false).LossDb);
                }
            }
            string Qp(List<double> v) { if (v.Count == 0) return "—"; var a2 = v.OrderBy(x => x).ToArray(); return string.Format(ci, "mediana {0:0.0}, 10° {1:0.0}, 90° {2:0.0}", a2[a2.Length / 2], a2[a2.Length / 10], a2[Math.Min(a2.Length - 1, a2.Length * 9 / 10)]); }
            W($"   guadagno del profilo (dB): evento {Qp(ge)}; confronto {Qp(gc)}  ({sw.Elapsed.TotalSeconds:0} s)");
            foreach (var thr in new[] { 10.0, 20.0, 30.0 })
                W(string.Format(ci, "   tratte con guadagno ≥ {0:0} dB: evento {1:0}%, confronto {2:0}%", thr, ge.Count > 0 ? 100.0 * ge.Count(x => x >= thr) / ge.Count : double.NaN, gc.Count > 0 ? 100.0 * gc.Count(x => x >= thr) / gc.Count : double.NaN));
            if (ge.Count > 0 && gc.Count > 0)
            {
                double wins = 0; foreach (var x in ge) foreach (var y in gc) wins += x > y ? 1 : x == y ? 0.5 : 0;
                W(string.Format(ci, "   separazione evento/confronto (AUC): {0:0.00}", wins / ((double)ge.Count * gc.Count)));
            }
            }
        }

        try { File.WriteAllText(outFile, sb.ToString()); } catch { }
        return 0;
    }

    /// <summary>Bilancio di riferimento per una stazione media in SSB: 100 W, cavo 2 dB per lato, antenne 14 dBi per lato,
    /// rumore −174 + 10·log 2400 + NF 2 dB, rapporto segnale/rumore 3 dB → perdita massima circa 210 dB.</summary>
    const double BudgetSsbDb = 50 - 2 + 14 + 14 - 2 - (-174 + 33.8 + 2 + 3);
    // 1.8.1: lo stesso impianto in CW, S/N 0 dB in 500 Hz (suggerimento di OK1CDJ: la A1 è una gara solo CW)
    const double BudgetCwDb = 50 - 2 + 14 + 14 - 2 - (-174 + 27.0 + 2 + 0);

    /// <summary>Altezza dell'antenna dal suolo per l'ITM: dalla quota sul mare del file (meno il suolo del DEM), poi dall'altezza dal suolo, poi 10 m.</summary>
    static double AntAgl(double agl, double asl, double ground)
    {
        if (!double.IsNaN(asl) && asl > 0) return Math.Max(2, Math.Min(500, asl - ground));
        if (!double.IsNaN(agl) && agl > 0) return Math.Min(500, agl);
        return 10;
    }

    /// <summary>
    /// 1.8.1 — Il calcolo da punto a punto del programma (LinkCalc, come la linguetta «Propria», senza equazione parabolica) sulle tratte
    /// «tropo»: strati e condotti lungo la tratta, intrappolamento per la banda e accoppiamento delle antenne al condotto, che dipende
    /// dall'altezza delle stazioni. Su richiesta di OK1CDJ (segnalazione n. 3): con le altezze del file e senza (10 m dal suolo).
    /// </summary>
    static void P2pSection(List<Qso> qs, List<Qso> qc, OwnForecast gEv, OwnForecast gCt, OwnForecast gCf, int shift, Action<string> W, CultureInfo ci)
    {
        int nMax = int.TryParse(Environment.GetEnvironmentVariable("LIVETROPOVHF_VALIDA_P2P"), out var nm) ? nm : 300;
        if (nMax <= 0 || gEv == null) return;
        List<Qso> Sample(List<Qso> l) { if (l == null) return new List<Qso>(); int k = Math.Max(1, (int)Math.Ceiling(l.Count / (double)nMax)); return l.Where((q, i) => i % k == 0).ToList(); }
        var tq = Sample(qs.Where(q => q.Cat == "tropo").ToList());
        var tc = Sample(qc?.Where(q => q.Cat == "tropo").ToList());
        bool hasH = tq.Any(q => q.HasHeights) || tc.Any(q => q.HasHeights);
        W("");
        W($"===== Calcolo da punto a punto del programma (come la linguetta «Propria», senza equazione parabolica): {tq.Count} tratte «tropo» =====");
        W("   guadagno degli strati = perdita di base senza strati − perdita prevista (lo stesso calcolo dà le due); «dentro» = antenna dentro il condotto.");
        if (hasH) W("   con le altezze: antenna alla quota sul mare del file; se manca, all'altezza dal suolo; se manca anche quella, 10 m dal suolo. Senza: 10 m dal suolo alle due estremità.");
        using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(300) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("LIVETROPOVHF-validazione/1.8");
        var srtm = new Srtm(http);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        LinkResult One(Qso q, OwnForecast g, DateTime t, bool heights)
        {
            if (g == null) return null;
            Station St(string loc, LatLon pos, double agl, double asl)
            {
                var st = new Station { Loc = loc, Pos = pos, Precise = false, AglM = 10, AslM = 0, PowerW = 100, CableDb = 1 };
                if (heights) { if (!double.IsNaN(asl) && asl > 0) st.AslM = asl; else if (!double.IsNaN(agl) && agl > 0) st.AglM = agl; }
                return st;
            }
            int n = Math.Max(2, Math.Min(40, (int)Math.Ceiling(q.Km / 25) + 1));
            var pp = Geo.GreatCircle(q.A, q.B, n - 1);
            var prof = pp.Select(x => g.At(x.Lat, x.Lon, t)).ToList();
            if (prof.Count(x => x != null) < 0.6 * prof.Count) return null;
            var opt = new LinkCalc.Options { FreqMHz = q.Freq, Utc = t, PersistFrac = pp.Average(x => g.PersistAt(x.Lat, x.Lon, t, q.Freq)) };
            try
            {
                return Task.Run(async () => { CalcLog.Quiet.Value = true; return await LinkCalc.Compute(St(q.LA, q.A, q.AglA, q.AslA), St(q.LB, q.B, q.AglB, q.AslB), opt, srtm, prof, CancellationToken.None, sub: true); })
                           .GetAwaiter().GetResult();
            }
            catch { return null; }
        }
        var sets = new List<(string name, List<(Qso q, LinkResult r)> rows)>();
        void Do(string name, List<Qso> l, OwnForecast g, int addDays, bool heights)
        {
            var rows = new List<(Qso, LinkResult)>();
            foreach (var q in l) { var r = One(q, g, q.Utc.AddDays(addDays), heights); if (r != null && !double.IsNaN(r.LpredDb)) rows.Add((q, r)); }
            sets.Add((name, rows));
            W($"   … {name}: {rows.Count} tratte calcolate ({sw.Elapsed.TotalSeconds:0} s)");
        }
        Do(hasH ? "evento, con le altezze" : "evento", tq, gEv, 0, true);
        if (hasH) Do("evento, senza altezze", tq, gEv, 0, false);
        Do($"stesse tratte {shift} giorni dopo" + (hasH ? ", con le altezze" : ""), tq, gCt, shift, true);
        if (tc.Count > 0) Do("controllo con date proprie" + (hasH ? ", con le altezze" : ""), tc, gCf, 0, true);
        double Gain(LinkResult r) => r.LbaseDb - r.LpredDb;
        string Q(IEnumerable<double> v) { var a = v.Where(x => !double.IsNaN(x)).OrderBy(x => x).ToArray(); if (a.Length == 0) return "—"; double P(double f) => a[(int)Math.Min(a.Length - 1, Math.Floor(f * a.Length))]; return string.Format(ci, "mediana {0:0.0}, 10° {1:0.0}, 90° {2:0.0}", P(0.5), P(0.1), P(0.9)); }
        foreach (var (name, rows) in sets)
        {
            if (rows.Count == 0) continue;
            int n = rows.Count;
            W(string.Format(ci, "   {0}: guadagno degli strati (dB) {1}; perdita prevista {2}; condotto come meccanismo {3:0}%; antenne entrambe dentro il condotto {4:0}%; spiegati con il bilancio CW {5:0}%, SSB {6:0}%",
                name, Q(rows.Select(x => Gain(x.r))), Q(rows.Select(x => x.r.LpredDb)), 100.0 * rows.Count(x => x.r.Mechanism.StartsWith("condotto")) / n,
                100.0 * rows.Count(x => x.r.DuctCoupled) / n, 100.0 * rows.Count(x => x.r.LpredDb <= BudgetCwDb) / n, 100.0 * rows.Count(x => x.r.LpredDb <= BudgetSsbDb) / n));
            foreach (var m in rows.GroupBy(x => x.r.Mechanism).OrderByDescending(g => g.Count()).Take(5)) W($"      meccanismo «{m.Key}»: {m.Count()}");
        }
        double Auc(List<double> a, List<double> b) { if (a.Count == 0 || b.Count == 0) return double.NaN; double w = 0; foreach (var x in a) foreach (var y in b) w += x > y ? 1 : x == y ? 0.5 : 0; return w / ((double)a.Count * b.Count); }
        var ev = sets[0].rows;
        foreach (var (name, rows) in sets.Skip(1).Where(x => !x.name.StartsWith("evento")))
            W(string.Format(ci, "   separazione evento / {0} (AUC): guadagno degli strati {1:0.00}; perdita prevista (più bassa = meglio) {2:0.00}",
                name, Auc(ev.Select(x => Gain(x.r)).ToList(), rows.Select(x => Gain(x.r)).ToList()), Auc(ev.Select(x => -x.r.LpredDb).ToList(), rows.Select(x => -x.r.LpredDb).ToList())));
        if (hasH && sets.Count > 1 && sets[1].name.StartsWith("evento, senza"))
        {
            var no = sets[1].rows.ToDictionary(x => x.q, x => x.r);
            var pair = ev.Where(x => no.ContainsKey(x.q)).Select(x => (x.q, w: x.r, wo: no[x.q])).ToList();
            if (pair.Count > 0)
            {
                W(string.Format(ci, "   effetto delle altezze sull'evento ({0} tratte): perdita prevista con − senza {1}; accoppiamento cambiato in {2} tratte ({3} entrano nel condotto, {4} ne escono)",
                    pair.Count, Q(pair.Select(x => x.w.LpredDb - x.wo.LpredDb)), pair.Count(x => x.w.DuctCoupled != x.wo.DuctCoupled),
                    pair.Count(x => x.w.DuctCoupled && !x.wo.DuctCoupled), pair.Count(x => !x.w.DuctCoupled && x.wo.DuctCoupled)));
                foreach (var x in pair.OrderBy(x => x.w.LpredDb - x.wo.LpredDb).Take(8))
                    W(string.Format(ci, "      {0:dd/MM HH:mm} {1}–{2} {3:0} km, A {4} m s.l.m.: {5:0.0} dB con le altezze, {6:0.0} senza ({7} / {8}; A {9}, B {10})",
                        x.q.Utc, x.q.LA, x.q.LB, x.q.Km, double.IsNaN(x.q.AslA) ? "?" : x.q.AslA.ToString("0", ci), x.w.LpredDb, x.wo.LpredDb, x.w.Mechanism, x.wo.Mechanism, x.w.TxVsDuct, x.w.RxVsDuct));
            }
        }
        W($"   tempo del calcolo da punto a punto: {sw.Elapsed.TotalSeconds:0} s");
    }

    static void ItmSection(List<Qso> tq, OwnForecast gEv, OwnForecast gCt, int shift, Action<string> W, CultureInfo ci, Func<OwnForecast, Qso, DateTime, Res> path)
    {
        W("");
        // 1.8.1: terreno dal DEM Copernicus 30 m del programma (prima Open-Meteo, che si fermava al limite orario dopo poche tratte)
        // e altezze delle antenne dal file quando ci sono (OK1CDJ, segnalazione n. 3)
        W($"===== ITM (Longley-Rice, NTIA) sulle tratte reali: campione di {tq.Count} QSO tropo, terreno Copernicus 30 m (100 punti), antenne all'altezza del file o a 10 m =====");
        W(string.Format(ci, "   bilanci di riferimento: SSB (100 W, 2×14 dBi, cavi 2+2 dB, NF 2 dB, S/N 3 dB in 2,4 kHz) perdita massima {0:0} dB; CW (stessa stazione, S/N 0 dB in 500 Hz) {1:0} dB", BudgetSsbDb, BudgetCwDb));
        using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(300) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("LIVETROPOVHF-validazione/1.8");
        var srtm = new Srtm(http);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var rows = new List<(Qso q, double l50, double l10, double l1, string mode, double gEv, double gCt)>();
        int fail = 0, done = 0; bool limit = false;
        foreach (var q in tq)
        {
            if (limit) break;
            var pts = Geo.GreatCircle(q.A, q.B, 99);
            double[] hh = null;
            try
            {
                srtm.Near = new[] { q.A, q.B };
                var (h0, ok0) = Task.Run(() => srtm.Heights(pts, CancellationToken.None)).GetAwaiter().GetResult();
                if (ok0.Count(x => x) >= 0.9 * pts.Count) hh = h0.Select(x => double.IsNaN(x) ? 0 : x).ToArray();
            }
            catch { hh = null; }
            if (hh == null || hh.Length != pts.Count) { fail++; continue; }
            int np = hh.Length - 1;
            var pfl = new double[np + 3]; pfl[0] = np; pfl[1] = q.Km * 1000 / np;
            int seaN = 0;
            for (int i = 0; i <= np; i++) { pfl[i + 2] = Math.Max(0, hh[i]); if (hh[i] <= 0.5) seaN++; }
            bool seaP = seaN >= 0.5 * (np + 1);
            var cl = seaP ? Itm.Climate.MaritimeTemperateSea : Itm.Climate.MaritimeTemperateLand;
            double n0 = seaP ? 350 : 320, eps = seaP ? 81 : 15, sig = seaP ? 5 : 0.005;
            double HtA = AntAgl(q.AglA, q.AslA, Math.Max(0, hh[0])), HtB = AntAgl(q.AglB, q.AslB, Math.Max(0, hh[np]));
            var a50 = Itm.P2P(HtA, HtB, pfl, cl, n0, q.Freq, false, eps, sig, 13, 50, 50, 50);
            if (a50.Error != 0) { fail++; continue; }
            var a10 = Itm.P2P(HtA, HtB, pfl, cl, n0, q.Freq, false, eps, sig, 13, 10, 50, 50);
            var a01 = Itm.P2P(HtA, HtB, pfl, cl, n0, q.Freq, false, eps, sig, 13, 1, 50, 50);
            rows.Add((q, a50.AdB, a10.AdB, a01.AdB, a50.ModeName, path(gEv, q, q.Utc).Mean, gCt != null ? path(gCt, q, q.Utc.AddDays(shift)).Mean : double.NaN));
            if (++done % 100 == 0) W($"   … {done} tratte ({sw.Elapsed.TotalSeconds:0} s)");
        }
        W($"   tratte calcolate {rows.Count}, senza terreno o fuori dai limiti {fail} ({sw.Elapsed.TotalSeconds:0} s)" + (limit ? " — interrotto dal limite orario di Open-Meteo" : ""));
        if (rows.Count == 0) return;
        string Q(IEnumerable<double> v) { var a = v.Where(x => !double.IsNaN(x)).OrderBy(x => x).ToArray(); if (a.Length == 0) return "—"; double P(double f) => a[(int)Math.Min(a.Length - 1, Math.Floor(f * a.Length))]; return string.Format(ci, "mediana {0:0.0}, 10° {1:0.0}, 90° {2:0.0}", P(0.5), P(0.1), P(0.9)); }
        W($"   perdita ITM al 50% del tempo (dB): {Q(rows.Select(x => x.l50))}; al 10%: {Q(rows.Select(x => x.l10))}; all'1%: {Q(rows.Select(x => x.l1))}");
        foreach (var m in rows.GroupBy(x => x.mode)) W($"   meccanismo ITM «{m.Key}»: {m.Count()} tratte");
        double B = Environment.GetEnvironmentVariable("LIVETROPOVHF_VALIDA_MODO") == "CW" ? BudgetCwDb : BudgetSsbDb;
        W(string.Format(ci, "   (bilancio usato sotto: {0}, {1:0} dB; LIVETROPOVHF_VALIDA_MODO=CW per il CW)", B == BudgetCwDb ? "CW" : "SSB", B));
        W(string.Format(ci, "   QSO spiegati da una giornata normale (perdita ≤ {0:0} dB): al 50% del tempo {1:0}%, nel 10% migliore {2:0}%, nell'1% migliore {3:0}%",
            B, 100.0 * rows.Count(x => x.l50 <= B) / rows.Count, 100.0 * rows.Count(x => x.l10 <= B) / rows.Count, 100.0 * rows.Count(x => x.l1 <= B) / rows.Count));
        var need = rows.Where(x => x.l50 > B).ToList();
        if (need.Count > 0)
        {
            W($"   dB mancanti rispetto all'ITM al 50% (solo i {need.Count} QSO che non bastano): {Q(need.Select(x => x.l50 - B))}");
            var ev = need.Where(x => !double.IsNaN(x.gEv)).ToList(); var ct = need.Where(x => !double.IsNaN(x.gCt)).ToList();
            if (ev.Count > 0)
                W(string.Format(ci, "   il guadagno medio previsto lungo la tratta copre i dB mancanti: evento {0:0}% ({1} QSO), stesse tratte 14 giorni dopo {2:0}% ({3}) — falsi allarmi",
                    100.0 * ev.Count(x => x.gEv >= x.l50 - B) / ev.Count, ev.Count, ct.Count > 0 ? 100.0 * ct.Count(x => x.gCt >= x.l50 - B) / ct.Count : double.NaN, ct.Count));
            foreach (var (lo, hi) in new[] { (0.0, 500.0), (500.0, 900.0), (900.0, 1300.0), (1300.0, 5000.0) })
            {
                var sel = rows.Where(x => x.q.Km >= lo && x.q.Km < hi).ToList();
                if (sel.Count == 0) continue;
                W(string.Format(ci, "      {0:0}–{1:0} km: {2} QSO, ITM 50% mediana {3:0}, spiegati al 50% {4:0}%, all'1% {5:0}%", lo, hi, sel.Count,
                    sel.Select(x => x.l50).OrderBy(x => x).ElementAt(sel.Count / 2), 100.0 * sel.Count(x => x.l50 <= B) / sel.Count, 100.0 * sel.Count(x => x.l1 <= B) / sel.Count));
            }
        }
    }
}
