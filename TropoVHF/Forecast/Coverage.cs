using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TropoVHF.Core;

namespace TropoVHF.Forecast;

/// <summary>
/// 1.8.0 — Copertura: livello di ricezione previsto attorno alla propria stazione, su una raggiera di direzioni.
/// Per ogni direzione si legge il profilo del terreno (Copernicus 30 m, TINITALY 10 m vicino alla stazione in Italia) e,
/// a passi regolari, si calcola ITU-R P.452-18 completa (diffrazione sul profilo reale, troposcatter, condotti e strati
/// sopraelevati, frazione di mare) con ΔN e N0 della previsione propria lungo la direzione, alla stessa percentuale di tempo
/// usata come calibrazione nel calcolo della tratta. Il livello è all'ingresso del ricevitore del corrispondente.
/// </summary>
public sealed class CoverageInput
{
    public LatLon Tx;
    public double TxAglM = 10, PowerW = 100, TxGainDbi = 13, TxCableDb = 1.5;
    public double RxAglM = 10, RxGainDbi = 12, RxCableDb = 1;
    public double FreqMHz = 144.3, RadiusKm = 500;
    public DateTime Utc;
    public bool UseForecast = true;     // ΔN e N0 dalla previsione (condotti previsti); spento = valori medi
    public int Azimuths = 180;          // una direzione ogni 2°
}

public sealed class CoverageResult
{
    public LatLon Tx;
    public double RadiusKm, FreqMHz, StepKm, EirpDbm;
    public DateTime Utc;
    public double[] Az;                 // gradi
    public double[] Dist;               // km, anelli
    public float[,] Dbm;                // [direzione, anello], NaN = non calcolato
    public double[,] Ground;            // suolo (m) in ogni punto calcolato
    public bool[,] Sea;
    public double CalibDb;              // spostamento della taratura (dB)
    public int DemMissing;
    public int ForecastPoints;          // punti della previsione propria usati (0 = valori medi)
    public double Seconds;

    /// <summary>Livello nel punto p (interpolato fra le direzioni e gli anelli vicini), NaN fuori dal raggio.</summary>
    public double At(LatLon p)
    {
        double d = Geo.DistKm(Tx, p);
        if (d > RadiusKm || d < Dist[0] * 0.5) return double.NaN;
        double az = Geo.Azimuth(Tx, p), da = 360.0 / Az.Length;
        int i0 = (int)Math.Floor(az / da) % Az.Length, i1 = (i0 + 1) % Az.Length;
        double fa = (az - i0 * da) / da;
        double fj = Math.Max(0, Math.Min(Dist.Length - 1.0001, (d - Dist[0]) / StepKm));
        int j0 = (int)fj; double fd = fj - j0;
        double v00 = Dbm[i0, j0], v01 = Dbm[i0, j0 + 1], v10 = Dbm[i1, j0], v11 = Dbm[i1, j0 + 1];
        double a = v00 + (v01 - v00) * fd, b = v10 + (v11 - v10) * fd;
        return a + (b - a) * fa + CalibDb;
    }
}

public static class Coverage
{
    /// <summary>Punti S: S9 al livello dato, un punto S ogni passo (3 dB o 6 dB IARU). Restituisce 0 sotto S1, 9 da S9 in su.</summary>
    public static int SUnit(double dbm, double s9Dbm, double stepDb)
    {
        if (double.IsNaN(dbm)) return -1;
        for (int k = 9; k >= 1; k--) if (dbm >= s9Dbm - (9 - k) * stepDb) return k;
        return 0;
    }

    public static async Task<CoverageResult> Compute(CoverageInput a, Srtm srtm, OwnForecast own, Action<string> progress, CancellationToken ct)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        double R = Math.Max(10, Math.Min(1000, a.RadiusKm));
        double ds = Math.Max(0.25, R / 1000);              // passo del profilo del terreno (km)
        double ring = Math.Max(2, Math.Round(R / 150));    // passo degli anelli (km)
        int nAz = Math.Max(36, a.Azimuths), nRing = (int)Math.Floor(R / ring);
        var res = new CoverageResult
        {
            Tx = a.Tx, RadiusKm = R, FreqMHz = a.FreqMHz, StepKm = ring, Utc = a.Utc,
            Az = Enumerable.Range(0, nAz).Select(i => i * 360.0 / nAz).ToArray(),
            Dist = Enumerable.Range(1, nRing).Select(j => j * ring).ToArray(),
            Dbm = new float[nAz, nRing], Ground = new double[nAz, nRing], Sea = new bool[nAz, nRing]
        };
        res.EirpDbm = 10 * Math.Log10(Math.Max(0.001, a.PowerW) * 1000) - a.TxCableDb + a.TxGainDbi;
        double rxGain = a.RxGainDbi - a.RxCableDb;
        int nPts = (int)Math.Ceiling(R / ds) + 1;
        srtm.Near = new[] { a.Tx };
        int missing0 = srtm.Missing;
        CalcLog.Section($"Copertura attorno a {a.Tx.Lat:0.0000}, {a.Tx.Lon:0.0000}: raggio {R:0} km, {nAz} direzioni, anelli ogni {ring:0} km, {a.FreqMHz:0.0} MHz, ora {a.Utc:dd/MM HH} UTC");
        CalcLog.W($"EIRP {res.EirpDbm:0.0} dBm ({a.PowerW:0.#} W, cavo {a.TxCableDb:0.0} dB, {a.TxGainDbi:0.0} dBi); corrispondente {a.RxAglM:0.0} m, {a.RxGainDbi:0.0} dBi, cavo {a.RxCableDb:0.0} dB; " +
                   $"profilo ogni {ds * 1000:0} m; P.452-18 al {LinkCalc.P452P:0}% del tempo; {(a.UseForecast ? "ΔN e N0 dalla previsione" : "ΔN 45 e N0 325 (valori medi)")}");
        for (int i = 0; i < nAz; i++)
        {
            ct.ThrowIfCancellationRequested();
            if (i % 6 == 0) progress?.Invoke(Ui.Lang.Tr("Copertura: direzione ", "Coverage: bearing ") + $"{res.Az[i]:0}° ({i * 100 / nAz}%)…");
            var pts = new List<LatLon>(nPts);
            var dist = new double[nPts];
            for (int k = 0; k < nPts; k++) { dist[k] = k * ds; pts.Add(Geo.Destination(a.Tx, res.Az[i], dist[k])); }
            var (hh, ok) = await srtm.Heights(pts, ct);
            var h = new double[nPts]; var sea = new bool[nPts];
            for (int k = 0; k < nPts; k++) { h[k] = double.IsNaN(hh[k]) || !ok[k] ? 0 : Math.Max(0, hh[k]); sea[k] = h[k] <= 0.5; }
            // previsione lungo la direzione: ΔN del primo km e Ns ogni 25 km
            var dnAt = new List<(double d, double dn, double ns)>();
            if (a.UseForecast && own != null && own.HasData)
                for (double d = 0; d <= R; d += 25)
                {
                    var pr = own.At(pts[Math.Min(nPts - 1, (int)Math.Round(d / ds))].Lat, pts[Math.Min(nPts - 1, (int)Math.Round(d / ds))].Lon, a.Utc);
                    if (pr != null && !double.IsNaN(pr.DN1km)) dnAt.Add((d, -pr.DN1km, pr.Ns));
                }
            res.ForecastPoints += dnAt.Count;
            var dctAll = new double[nPts];      // distanza dalla costa: primo tratto di terra dal TX
            double dct = 0; bool seen = false;
            for (int k = 0; k < nPts; k++) { if (!seen && sea[k]) seen = true; if (!seen) dct = dist[k]; dctAll[k] = dct; }
            int nr = nRing, ii = i;
            Parallel.For(0, nr, new ParallelOptions { CancellationToken = ct }, j =>
            {
                double dk = res.Dist[j];
                int n = Math.Min(nPts, (int)Math.Round(dk / ds) + 1);
                if (n < 3) { res.Dbm[ii, j] = float.NaN; return; }
                var pd = new double[n]; var ph = new double[n]; var ps = new bool[n];
                Array.Copy(dist, pd, n); Array.Copy(h, ph, n); Array.Copy(sea, ps, n);
                double dN = 45, n0 = 325;
                var sel = dnAt.Where(x => x.d <= dk + 1).ToList();
                if (sel.Count > 0)
                {
                    var dns = sel.Select(x => x.dn).OrderBy(x => x).ToList();
                    dN = dns[dns.Count / 2]; n0 = sel.Average(x => x.ns);
                }
                dN = Math.Max(1, Math.Min(150, dN)); n0 = Math.Max(250, Math.Min(400, n0));
                bool anySea = ps.Any(x => x);
                double dcr = 0; for (int k = n - 1; k >= 0 && !ps[k]; k--) dcr = pd[n - 1] - pd[k];
                double lb;
                try
                {
                    var o = P452.Compute(new P452In
                    {
                        Dist = pd, H = ph, Sea = ps, FGHz = a.FreqMHz / 1000, P = LinkCalc.P452P, Htg = Math.Max(0.5, a.TxAglM), Hrg = Math.Max(0.5, a.RxAglM),
                        Gt = a.TxGainDbi, Gr = a.RxGainDbi, Dct = anySea ? dctAll[n - 1] : 500, Dcr = anySea ? dcr : 500, DN = dN, N0 = n0,
                        LatCenter = Geo.Destination(a.Tx, res.Az[ii], dk / 2).Lat
                    });
                    lb = o.Lb;
                }
                catch { lb = double.NaN; }
                res.Dbm[ii, j] = (float)(res.EirpDbm - lb + rxGain);
                res.Ground[ii, j] = ph[n - 1]; res.Sea[ii, j] = ps[n - 1];
            });
        }
        res.DemMissing = srtm.Missing - missing0;
        res.Seconds = sw.Elapsed.TotalSeconds;
        CalcLog.W($"TEMPI copertura: {CalcLog.Dur(sw.Elapsed.TotalMilliseconds)}; riquadri DEM mancanti {res.DemMissing}; punti della previsione usati {res.ForecastPoints}");
        return res;
    }

    /// <summary>Scomposizione di P.452-18 fino a un punto (stessi dati della mappa): per il riquadro del punto scelto.</summary>
    public static async Task<(P452Out o, double dN, double n0, int n)> Explain(CoverageInput a, LatLon p, Srtm srtm, OwnForecast own, CancellationToken ct)
    {
        double D = Geo.DistKm(a.Tx, p), az = Geo.Azimuth(a.Tx, p);
        double ds = Math.Max(0.1, Math.Min(0.5, D / 1000));
        int n = Math.Max(3, (int)Math.Ceiling(D / ds) + 1);
        var pts = new List<LatLon>(n); var dist = new double[n];
        for (int k = 0; k < n; k++) { dist[k] = Math.Min(D, k * ds); pts.Add(Geo.Destination(a.Tx, az, dist[k])); }
        srtm.Near = new[] { a.Tx, p };
        var (hh, ok) = await srtm.Heights(pts, ct);
        var h = new double[n]; var sea = new bool[n];
        for (int k = 0; k < n; k++) { h[k] = double.IsNaN(hh[k]) || !ok[k] ? 0 : Math.Max(0, hh[k]); sea[k] = h[k] <= 0.5; }
        double dN = 45, n0 = 325;
        if (a.UseForecast && own != null && own.HasData)
        {
            var sel = new List<(double dn, double ns)>();
            for (double d = 0; d <= D; d += 25) { var q = pts[Math.Min(n - 1, (int)Math.Round(d / ds))]; var pr = own.At(q.Lat, q.Lon, a.Utc); if (pr != null && !double.IsNaN(pr.DN1km)) sel.Add((-pr.DN1km, pr.Ns)); }
            if (sel.Count > 0) { var dns = sel.Select(x => x.dn).OrderBy(x => x).ToList(); dN = dns[dns.Count / 2]; n0 = sel.Average(x => x.ns); }
        }
        dN = Math.Max(1, Math.Min(150, dN)); n0 = Math.Max(250, Math.Min(400, n0));
        bool anySea = sea.Any(x => x);
        double dct = 0; for (int k = 0; k < n && !sea[k]; k++) dct = dist[k];
        double dcr = 0; for (int k = n - 1; k >= 0 && !sea[k]; k--) dcr = D - dist[k];
        var o = P452.Compute(new P452In
        {
            Dist = dist, H = h, Sea = sea, FGHz = a.FreqMHz / 1000, P = LinkCalc.P452P, Htg = Math.Max(0.5, a.TxAglM), Hrg = Math.Max(0.5, a.RxAglM),
            Gt = a.TxGainDbi, Gr = a.RxGainDbi, Dct = anySea ? dct : 500, Dcr = anySea ? dcr : 500, DN = dN, N0 = n0, LatCenter = Geo.Destination(a.Tx, az, D / 2).Lat
        });
        CalcLog.W($"Copertura, punto {p.Lat:0.000}, {p.Lon:0.000} ({D:0} km, az {az:0}°): ΔN {dN:0.0}, N0 {n0:0}, θ {o.Theta:0.0} mrad, θt {o.ThetaT:0.0}, θr {o.ThetaR:0.0}; " +
                  $"spazio libero {o.Lbfsg:0.0}, diffrazione {o.Ldp:0.0}, troposcatter {o.Lbs:0.0}, condotti {o.Lba:0.0} → Lb {o.Lb:0.0} dB");
        return (o, dN, n0, n);
    }
}
