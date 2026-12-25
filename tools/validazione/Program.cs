// Prove di validazione di LIVETROPOVHF (manuale delle previsioni, § 11 e § 14).
// I dati di prova NON sono qui (niente ridistribuzione dei dati ITU): scaricarli a parte.
//   dotnet run -- p452 <cartella tests/validation_examples di https://github.com/eeveetza/Py452>   (variabile FMAX in GHz, di base 2)
//   dotnet run -- itm  <cartella con p2p.csv e pfls.csv di https://github.com/NTIA/itm>
//   dotnet run -- griglia .   (--valida quando Open-Meteo rifiuta una griglia: segnalazione 1 di OK1CDJ; risposte finte, senza rete)
using System.Globalization;
using System.Net;
using System.Text;
using TropoVHF.Forecast;

static class Prova
{
    static int Main(string[] args)
    {
        if (args.Length < 2) { Console.WriteLine("uso: p452 <cartella> | itm <cartella> | griglia ."); return 1; }
        string dir = args[1].TrimEnd('/', '\\') + "/";
        if (args[0] == "p452") P452Test(dir); else if (args[0] == "itm") ItmTest(dir); else if (args[0] == "griglia") return GridTest(); else return 1;
        return 0;
    }

    static void P452Test(string dir)
    {
        var ci = CultureInfo.InvariantCulture;
        
        double fmax = double.Parse(Environment.GetEnvironmentVariable("FMAX") ?? "2", ci);
        var cols = new[] { "omega","b0","hstd","hsrd","theta","hte","hre","dlt","dlr","Lbfsg","Lb0p","Lb0b","Ldsph","Ld50","Ldp","Lbs","Lba","Lb" };
        var csvPath = Environment.GetEnvironmentVariable("CSV"); using var csv = csvPath != null ? new StreamWriter(csvPath) : null;
        var worst = cols.ToDictionary(c => c, c => (0.0, "")); var sum = cols.ToDictionary(c => c, c => 0.0); int rows = 0;
        foreach (var pf in Directory.GetFiles(dir + "profiles").OrderBy(x => x))
        {
            var name = Path.GetFileName(pf);
            var pl = File.ReadAllLines(pf).Skip(1).Where(l => l.Trim() != "").Select(l => l.Split(',')).ToList();
            var dist = pl.Select(p => double.Parse(p[0], ci)).ToArray();
            var h = pl.Select(p => double.Parse(p[1], ci)).ToArray();
            var rr = pl.Select(p => double.Parse(p[2], ci)).ToArray();
            var sea = pl.Select(p => p[4].Trim() == "3").ToArray();
            if (rr.Any(x => x > 0)) continue;
            var res = File.ReadAllLines(dir + "results/" + name.Replace("test_profile", "test_result"));
            var hdr = res[0].Split(',').Select(s => s.Trim()).ToList();
            foreach (var line in res.Skip(1).Where(l => l.Trim() != ""))
            {
                var v = line.Split(',');
                double G(string k) => double.Parse(v[hdr.IndexOf(k)].Trim(), ci);
                double f = G("f (GHz)"); if (f > fmax) continue;
                var o = P452.Compute(new P452In { Dist = dist, H = h, Sea = sea, FGHz = f, P = G("p (%)"), Htg = G("htg (m)"), Hrg = G("hrg (m)"), Gt = G("Gt (dBi)"), Gr = G("Gr (dBi)"),
                    Dct = G("dct (km)"), Dcr = G("dcr (km)"), DN = G("DN"), N0 = G("N0"), LatCenter = (G("phit_n (deg)") + G("phir_n (deg)")) / 2 });
                var mine = new Dictionary<string, double> { ["omega"] = o.Omega, ["b0"] = o.Beta0, ["hstd"] = o.Hstd, ["hsrd"] = o.Hsrd, ["theta"] = o.Theta, ["hte"] = o.Hte, ["hre"] = o.Hre, ["dlt"] = o.Dlt, ["dlr"] = o.Dlr,
                    ["Lbfsg"] = o.Lbfsg, ["Lb0p"] = o.Lb0p, ["Lb0b"] = o.Lb0b, ["Ldsph"] = o.Ldsph, ["Ld50"] = o.Ld50, ["Ldp"] = o.Ldp, ["Lbs"] = o.Lbs, ["Lba"] = o.Lba, ["Lb"] = o.Lb };
                rows++;
                if (csv != null) csv.WriteLine(string.Format(ci, "{0},{1},{2},{3:0.###},{4:0.###}", name, f, G("p (%)"), G("Lb"), o.Lb));
                foreach (var (k, m) in mine) { double diff = m - G(k); sum[k] += Math.Abs(diff); if (Math.Abs(diff) > Math.Abs(worst[k].Item1)) worst[k] = (diff, $"{name.Replace("test_profile_", "")} f {f} p {G("p (%)")}: noi {m:0.###} rif {G(k):0.###}"); }
            }
        }
        Console.WriteLine($"righe {rows} (f ≤ {fmax} GHz, senza clutter)");
        foreach (var (k, w) in worst) Console.WriteLine($"{k,-6} medio {sum[k] / Math.Max(1, rows):0.000}  massimo {w.Item1:+0.000;-0.000}  {w.Item2}");

    }

    /// <summary>Open-Meteo finto: un'atmosfera uguale per tutti i punti (un poco più umida nell'evento) e il limite orario sulle
    /// griglie con i numeri dati (1 = la prima richiesta d'archivio).</summary>
    sealed class FakeMeteo : HttpMessageHandler
    {
        public readonly HashSet<int> Refuse = new(); public int Grids;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage rq, CancellationToken ct)
        {
            var ci = CultureInfo.InvariantCulture;
            if (!rq.RequestUri.Host.StartsWith("historical")) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            Grids++;
            if (Refuse.Contains(Grids))
                return Task.FromResult(new HttpResponseMessage((HttpStatusCode)429) { Content = new StringContent("{\"error\":true,\"reason\":\"Hourly API request limit exceeded.\"}") });
            var q = Uri.UnescapeDataString(rq.RequestUri.Query).TrimStart('?').Split('&').Select(x => x.Split('=', 2)).ToDictionary(x => x[0], x => x[1]);
            var d0 = DateTime.Parse(q["start_date"], ci); int hours = ((int)(DateTime.Parse(q["end_date"], ci) - d0).TotalDays + 1) * 24;
            double Val(string v)
            {
                if (v == "surface_pressure") return 1013;
                if (v.EndsWith("hPa") && double.TryParse(v[(v.LastIndexOf('_') + 1)..^3], NumberStyles.Float, ci, out var pl))
                {
                    double z = 44330 * (1 - Math.Pow(pl / 1013, 0.19));
                    if (v.StartsWith("temperature")) return 15 - 0.0065 * z;
                    if (v.StartsWith("relative_humidity")) return z < 900 && d0.Day < 10 ? 95 : 40;
                    return 1;
                }
                return v.StartsWith("temperature") || v == "surface_temperature" ? 15 : v.StartsWith("relative_humidity") ? 70 : v == "boundary_layer_height" ? 600 : 1;
            }
            string times = string.Join(",", Enumerable.Range(0, hours).Select(h => "\"" + d0.AddHours(h).ToString("yyyy-MM-ddTHH:mm", ci) + "\""));
            string hourly = string.Join(",", q["hourly"].Split(',').Where(v => v != "").Distinct().Select(v => $"\"{v}\":[" + string.Join(",", Enumerable.Repeat(Val(v).ToString("0.###", ci), hours)) + "]"));
            string one = "{\"elevation\":10,\"hourly\":{\"time\":[" + times + "]," + hourly + "}}";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("[" + string.Join(",", q["latitude"].Split(',').Select(_ => one)) + "]", Encoding.UTF8, "application/json") });
        }
    }

    static int GridTest()
    {
        const string Only = "LIVETROPOVHF_VALIDA_SOLO_PREDEFINITA", Default = "1.3.2 prudente (configurazione predefinita)", Aggressive = "1.3.2 stima aggressiva";
        string fin = Path.GetTempFileName(), fout = Path.GetTempFileName(); int bad = 0;
        // categoria diversa da «tropo»: la sezione ITM non chiede le quote al servizio vero
        File.WriteAllText(fin, "2024-11-02T10:00:00Z;JN70AA;JN71AA;144.3;prova\n");
        (int code, string text, int grids) Go(bool only, params int[] refuse)
        {
            Environment.SetEnvironmentVariable(Only, only ? "1" : null);
            var f = new FakeMeteo(); foreach (var n in refuse) f.Refuse.Add(n);
            var o = Console.Out; Console.SetOut(TextWriter.Null); int code;
            try { code = Validation.Run(fin, fout, f); } finally { Console.SetOut(o); }
            return (code, File.ReadAllText(fout), f.Grids);
        }
        string Block(string text, string name) { int i = text.IndexOf("===== " + name); if (i < 0) return ""; int j = text.IndexOf("\n=====", i + 5); return j < 0 ? text[i..] : text[i..j]; }
        void Check(string what, bool ok) { Console.WriteLine((ok ? "ok      " : "ERRORE  ") + what); if (!ok) bad++; }

        var all = Go(false);
        Check("tutto riuscito: esito 0, 10 griglie, nessun avviso", all.code == 0 && all.grids == 10 && !all.text.Contains("NON CALCOLATA") && !all.text.Contains("INCOMPLETA"));
        Check("l'evento e il confronto finti danno numeri", Block(all.text, Default).Contains("guadagno medio") && Block(all.text, Default).Contains("AUC"));
        // il caso di OK1CDJ: confronto rifiutato nella penultima rilettura, evento rifiutato nell'ultima
        var cdj = Go(false, 8, 9);
        Check("confronto rifiutato: solo l'evento, con l'avviso", Block(cdj.text, Aggressive).Contains("ATTENZIONE") && Block(cdj.text, Aggressive).Contains("guadagno medio") && !Block(cdj.text, Aggressive).Contains("AUC"));
        Check("evento rifiutato: la predefinita non dà numeri", Block(cdj.text, Default).Contains("NON CALCOLATA") && !Block(cdj.text, Default).Contains("guadagno medio"));
        Check("anche le 1.7.0 che usano la stessa griglia sono saltate", System.Text.RegularExpressions.Regex.Matches(cdj.text, "NON CALCOLATA").Count == 6);
        Check("esito 3 e riepilogo in fondo", cdj.code == 3 && cdj.text.Contains("INCOMPLETA: 6 configurazioni non calcolate, 1 senza confronto"));
        Check("griglia tornata dopo un rifiuto: la configurazione dopo si calcola", Go(false, 3) is var back && back.code == 3 && Block(back.text, Default).Contains("AUC"));
        Check("prima griglia rifiutata: esito 2", Go(false, 1).code == 2);
        var one = Go(true);
        Check("sola predefinita: 2 griglie, stessi numeri del giro completo", one.code == 0 && one.grids == 2 && one.text.Contains(Block(all.text, Default).Split("\ngriglia")[0].TrimEnd()) && !one.text.Contains("===== 1.7.0"));
        Check("sola predefinita, evento rifiutato: esito 2", Go(true, 1) is var o1 && o1.code == 2 && o1.text.Contains("NON CALCOLATA"));
        Check("sola predefinita, confronto rifiutato: esito 3", Go(true, 2).code == 3);
        Environment.SetEnvironmentVariable(Only, null); File.Delete(fin); File.Delete(fout);
        Console.WriteLine(bad == 0 ? "tutto bene" : bad + " errori");
        return bad == 0 ? 0 : 1;
    }

    static void ItmTest(string dir)
    {
        var ci = CultureInfo.InvariantCulture;
        var cases = File.ReadAllLines(Path.Combine(dir, "p2p.csv")).Skip(1).Where(l => l.Trim() != "").Select(l => l.Split(',').Select(x => double.Parse(x, ci)).ToArray()).ToList();
        var pfls = File.ReadAllLines(Path.Combine(dir, "pfls.csv")).Where(l => l.Trim() != "").Select(l => l.Split(',').Where(x => x.Trim() != "").Select(x => double.Parse(x, ci)).ToArray()).ToList();
        for (int i = 0; i < cases.Count; i++)
        {
            var c = cases[i];
            var r = Itm.P2P(c[0], c[1], pfls[i], (Itm.Climate)(int)c[7], c[4], c[5], c[6] == 1, c[2], c[3], (int)c[11], c[8], c[9], c[10]);
            Console.WriteLine($"caso {i + 1}: noi {r.AdB:0.00} dB, NTIA {c[12]:0.00} dB → {(Math.Abs(r.AdB - c[12]) < 0.01 ? "ok" : "DIVERSO")} (err {r.Error})");
        }

    }
}
