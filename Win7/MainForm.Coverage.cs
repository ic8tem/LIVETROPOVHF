using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using TropoVHF.Core;
using TropoVHF.Forecast;
using TropoVHF.Ui;
using AC = Avalonia.Controls;

namespace TropoVHF.Win7;

// 1.8.0 — linguetta «Copertura» (stessa logica della versione Avalonia, MainWindow.Coverage.cs).
public sealed partial class MainForm
{
    MapView _covMap;
    AC.ControlHost _covMapHost;
    CoveragePainter _covPaint;
    CoverageResult _covLast;
    CoverageInput _covInput;
    int _covExplainSeq;
    CancellationTokenSource _covCts;
    Label _covStatus, _covInfo, _covRadiusLbl, _covTime, _covHz, _covRx;
    CheckBox _covB3, _covB6;
    readonly Dictionary<string, TextBox> _covBox = new();

    double CNum(string key, double def)
    {
        if (!_covBox.TryGetValue(key, out var tb)) return def;
        var s = (tb.Text ?? "").Trim().Replace(',', '.').Replace('−', '-');
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : def;
    }

    double CovS9 => CNum("cov_s9", -93);
    double CovStep => _st.S.GetInt("cov_step", 3) == 6 ? 6 : 3;
    double CovHzThr => Math.Max(-2, Math.Min(30, CNum("cov_hz", 2)));

    /// <summary>1.8.1: fino a 3 settori in cui l'antenna non si gira mai (impostazioni cov_na1…cov_na3, «da-a» in gradi).</summary>
    List<(double From, double To)> CovNoAim
    {
        get
        {
            var l = new List<(double From, double To)>();
            foreach (var k in new[] { "cov_na1", "cov_na2", "cov_na3" })
                if (Coverage.TryParseSector(_st.S.Get(k, ""), out var sec)) l.Add(sec);
            return l;
        }
    }

    /// <summary>1.8.1: larghezza degli spicchi (impostazione cov_az): 0 = automatica, oppure 5, 2, 1 gradi.</summary>
    int CovAzStep { get { int v = _st.S.GetInt("cov_az", 0); return v is 1 or 2 or 5 ? v : 0; } }

    string CovSlicesText(CoverageResult r)
    {
        if (r.N5 > 0 && (r.N2 > 0 || r.N1 > 0)) return L($" (spicchi automatici: {r.N5} a 5°, {r.N2} a 2°, {r.N1} a 1°)", $" (automatic slices: {r.N5} at 5°, {r.N2} at 2°, {r.N1} at 1°)");
        if (r.N5 > 0) return L(" (spicchi di 5°)", " (5° slices)");
        if (r.N2 > 0) return L(" (spicchi di 2°)", " (2° slices)");
        if (r.N1 > 0) return L(" (spicchi di 1°)", " (1° slices)");
        return "";
    }

    Control BuildCoverageTab()
    {
        _srtm ??= new Srtm(FcHttp);
        var tips = _fcTips ?? new ToolTip { AutoPopDelay = 30000, InitialDelay = 250, ReshowDelay = 100 };
        var root = new Panel { BackColor = C(_th.Page) };
        var col = Stack(new Padding(12, 10, 12, 10));
        Add(col, Lbl(L("Copertura", "Coverage"), 14f, _th.Accent, true));
        Add(col, WrapLbl(L("Livello previsto all'ingresso del ricevitore del corrispondente, punto per punto attorno alla tua stazione: terreno reale (Copernicus 30 m, TINITALY in Italia), mare e coste, condotti della previsione propria (ITU-R P.452-18). Banda e ora sono quelle della linguetta «Propria». Manuale delle previsioni, § 14 bis.",
                           "Predicted level at the other station's receiver input, point by point around your station: real terrain (Copernicus 30 m, TINITALY in Italy), sea and coasts, ducts from the own forecast (ITU-R P.452-18). Band and hour are those of the «Own» tab. Forecast manual, § 14 bis."), 8.5f, _th.Muted));

        TextBox Field(string key, string def, int w = 80)
        {
            var t = Box(_st.S.Get(key, def), w);
            t.TextChanged += (_, _) => { _st.S.Set(key, (t.Text ?? "").Trim()); _st.Dirty = true; if (key == "cov_s9") _covMap?.InvalidateVisual();
                                         if (key.StartsWith("cov_rx_") && key != "cov_rx_agl") CovRxChanged();
                                         if (key.StartsWith("cov_na") || key == "cov_hz") { _covMap?.InvalidateVisual(); CovHorizonText(); CovShowInfo(); } };
            _covBox[key] = t;
            return t;
        }
        Control FRow(string label, Control c, Control extra = null)
        {
            var r = Row(); r.WrapContents = false;
            var l = Lbl(label, 8.5f, _th.Muted); l.AutoSize = false; l.Width = 210; l.Height = 34; l.TextAlign = ContentAlignment.MiddleLeft;
            r.Controls.Add(l); r.Controls.Add(c);
            if (extra != null) r.Controls.Add(extra);
            return r;
        }

        var (meSec, me) = Section(L("La mia stazione", "My station"), 0);
        Add(me, FRow(L("Locatore (quello in alto)", "Locator (the one at the top)"), Lbl(_st.Loc ?? "", 9f, _th.Text, true, true)));
        Add(me, FRow(L("Antenna dal suolo, m", "Antenna above ground, m"), Field("cov_tx_agl", _st.S.Get("fc_tx_agl", "10"))));
        Add(me, FRow(L("Potenza, W", "Power, W"), Field("cov_tx_w", _st.S.Get("fc_tx_w", "100"))));
        double g0 = Dl6wu.GainDbi(double.TryParse(_st.S.Get("fc_tx_boom", "2").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var bm) ? bm : 2, FcFreq);
        Add(me, FRow(L("Guadagno dell'antenna, dBi", "Antenna gain, dBi"), Field("cov_tx_gain", g0.ToString("0.0", CultureInfo.InvariantCulture))));
        Add(me, FRow(L("Perdita del cavo, dB", "Cable loss, dB"), Field("cov_tx_cable", _st.S.Get("fc_tx_cable", "1"))));
        Add(col, meSec);

        var (rxSec, rx) = Section(L("Il corrispondente (uguale in ogni punto)", "The other station (same everywhere)"), 1);
        Add(rx, FRow(L("Antenna dal suolo, m", "Antenna above ground, m"), Field("cov_rx_agl", "10")));
        Add(rx, FRow(L("Guadagno dell'antenna, dBi", "Antenna gain, dBi"), Field("cov_rx_gain", "12")));
        // 1.8.1: catena di ricezione come in YAEC (perdite, preampli, cavo, MDS della radio) e rumore esterno
        Add(rx, FRow(L("Perdite prima del preampli, dB", "Losses before the preamp, dB"), Field("cov_rx_lpre", "0.3")));
        Add(rx, Chk(L("Preampli in antenna", "Mast preamp"), _st.S.GetBool("cov_rx_pa", false), v => { _st.S.SetBool("cov_rx_pa", v); _st.Dirty = true; CovRxChanged(); }));
        Add(rx, FRow(L("Guadagno del preampli, dB", "Preamp gain, dB"), Field("cov_rx_pag", "20")));
        Add(rx, FRow(L("Cifra di rumore del preampli, dB", "Preamp noise figure, dB"), Field("cov_rx_panf", "0.6")));
        Add(rx, FRow(L("Perdita del cavo di discesa, dB", "Feed line loss, dB"), Field("cov_rx_cable", "1")));
        Add(rx, FRow(L("MDS della radio, dBm", "Radio MDS, dBm"), Field("cov_rx_mds", "-138")));
        Add(rx, FRow(L("MDS misurato in, Hz", "MDS measured in, Hz"), Field("cov_rx_mdsbw", "500")));
        Add(rx, FRow(L("Banda di ascolto, Hz", "Listening bandwidth, Hz"), Field("cov_rx_bw", "2500")));
        Add(rx, FRow(L("Temperatura d'antenna, K", "Antenna temperature, K"), Field("cov_rx_ta", "300")));
        Add(rx, Lbl(L("Rumore artificiale (ITU-R P.372)", "Man-made noise (ITU-R P.372)"), 8.5f, _th.Sub));
        var envRow = Row();
        var envChk = new List<(CheckBox c, int v)>();
        bool envBusy = false;
        string[] envIt = { "Solo antenna", "Rurale", "Residenziale", "Città" }, envEn = { "Antenna only", "Rural", "Residential", "City" };
        for (int e = 0; e < 4; e++)
        {
            int ev = e;
            var cbx = Chk(L(envIt[e], envEn[e]), _st.S.GetInt("cov_rx_env", 0) == e, on =>
            {
                if (envBusy) return;
                envBusy = true;
                if (on) { _st.S.SetInt("cov_rx_env", ev); _st.Dirty = true; }
                int cur = _st.S.GetInt("cov_rx_env", 0);
                foreach (var (c2, v2) in envChk) c2.Checked = v2 == cur;
                envBusy = false;
                CovRxChanged();
            });
            tips.SetToolTip(cbx, L("Rumore artificiale mediano della ITU-R P.372-16 (§ 5), che si somma alla temperatura d'antenna. È riferito a un'antenna verticale corta: una Yagi orizzontale ne raccoglie di solito meno.",
                                   "Median man-made noise from ITU-R P.372-16 (§ 5), added to the antenna temperature. It refers to a short vertical antenna: a horizontal Yagi usually picks up less."));
            envChk.Add((cbx, e)); envRow.Controls.Add(cbx);
        }
        Add(rx, envRow);
        _covRx = WrapLbl("", 8.5f, _th.Sub);
        Add(rx, _covRx);
        Add(col, rxSec);

        var (scSec, sc) = Section(L("Scala S-meter e raggio", "S-meter scale and radius"), 2);
        Add(sc, FRow(L("S9 corrisponde a, dBm", "S9 equals, dBm"), Field("cov_s9", "-93")));
        var seg = Row();
        _covB3 = Chk(L("3 dB per punto S", "3 dB per S-unit"), CovStep == 3, v => { if (v) { _st.S.SetInt("cov_step", 3); _st.Dirty = true; if (_covB6 != null) _covB6.Checked = false; _covMap?.InvalidateVisual(); CovShowInfo(); } });
        _covB6 = Chk(L("6 dB (IARU)", "6 dB (IARU)"), CovStep == 6, v => { if (v) { _st.S.SetInt("cov_step", 6); _st.Dirty = true; if (_covB3 != null) _covB3.Checked = false; _covMap?.InvalidateVisual(); CovShowInfo(); } });
        tips.SetToolTip(_covB6, L("Raccomandazione IARU R1 per le VHF: S9 = −93 dBm e 6 dB per punto S, quindi S1 = −141 dBm.", "IARU R1 recommendation for VHF: S9 = −93 dBm and 6 dB per S-unit, so S1 = −141 dBm."));
        seg.Controls.Add(_covB3); seg.Controls.Add(_covB6);
        Add(sc, seg);
        // 1.8.1: colori per punti S oppure per S/N (margine sul rumore del sistema del corrispondente)
        var mRow = Row();
        CheckBox mS = null, mN = null;
        mS = Chk(L("Livelli S", "S levels"), !CovSnr, v => { if (v) { _st.S.SetInt("cov_mode", 0); _st.Dirty = true; if (mN != null) mN.Checked = false; _covMap?.InvalidateVisual(); CovShowInfo(); } });
        mN = Chk(L("S/N sul rumore", "S/N over noise"), CovSnr, v => { if (v) { _st.S.SetInt("cov_mode", 1); _st.Dirty = true; if (mS != null) mS.Checked = false; _covMap?.InvalidateVisual(); CovShowInfo(); } });
        tips.SetToolTip(mN, L("Colori per S/N nella banda di ascolto del corrispondente: 0 dB è il suo rumore di sistema (MDS del sistema, con antenna, rumore artificiale, preampli, cavo e radio); un colore ogni 3 o 6 dB.",
                              "Colours by S/N in the other station's listening bandwidth: 0 dB is its system noise (system MDS, with antenna, man-made noise, preamp, cable and radio); one colour every 3 or 6 dB."));
        mRow.Controls.Add(mS); mRow.Controls.Add(mN);
        Add(sc, FRow(L("Colori della mappa", "Map colours"), mRow));
        int r0 = Math.Clamp(_st.S.GetInt("cov_r", 500), 10, 1000);
        _covRadiusLbl = Lbl($"{r0} km", 9f, _th.Accent, true);
        var sl = new TrackBar { Minimum = 1, Maximum = 100, Value = Math.Clamp(r0 / 10, 1, 100), TickFrequency = 10, Width = 220, BackColor = C(_th.Chip) };
        sl.ValueChanged += (_, _) => { int v = sl.Value * 10; _covRadiusLbl.Text = $"{v} km"; _st.S.SetInt("cov_r", v); _st.Dirty = true; };
        Add(sc, FRow(L("Raggio della mappa (10–1000 km)", "Map radius (10–1000 km)"), sl, _covRadiusLbl));
        var useFc = Chk(L("Condotti e rifrazione dalla previsione propria", "Ducts and refraction from the own forecast"), _st.S.GetBool("cov_fc", true), v => { _st.S.SetBool("cov_fc", v); _st.Dirty = true; });
        tips.SetToolTip(useFc, L("Spento: ΔN 45 N/km e N0 325 (valori medi), cioè la copertura in condizioni normali.", "Off: ΔN 45 N/km and N0 325 (average values), i.e. coverage in normal conditions."));
        Add(sc, useFc);
        var useFull = Chk(L("Condotti e strati come nella «Propria» (più lento)", "Ducts and layers as in «Own» (slower)"), _st.S.GetBool("cov_full", true), v => { _st.S.SetBool("cov_full", v); _st.Dirty = true; });
        tips.SetToolTip(useFull, L("Dove la previsione vede condotti o strati lungo una direzione, il livello si corregge con lo stesso calcolo da punto a punto della linguetta «Propria» (strati lungo la tratta, intrappolamento per la banda, antenne dentro o fuori dal condotto), fatto in punti di controllo e interpolato fra loro. Più lento; spento resta solo la P.452 con ΔN e N0.", "Where the forecast sees ducts or layers along a bearing, the level is corrected with the same point-to-point computation as the «Own» tab (layers along the path, trapping for the band, antennas inside or outside the duct), done at control points and interpolated between them. Slower; off leaves only P.452 with ΔN and N0."));
        Add(sc, useFull);
        // 1.8.1: larghezza degli spicchi
        var azRow = Row();
        var azChk = new List<(CheckBox c, int v)>();
        bool azBusy = false;
        foreach (var (lab, v) in new[] { (L("Auto", "Auto"), 0), ("5°", 5), ("2°", 2), ("1°", 1) })
        {
            int vv = v;
            CheckBox cbx = null;
            cbx = Chk(lab, CovAzStep == v, on =>
            {
                if (azBusy) return;
                azBusy = true;
                if (on) { _st.S.SetInt("cov_az", vv); _st.Dirty = true; }
                foreach (var (c2, v2) in azChk) c2.Checked = v2 == CovAzStep;
                azBusy = false;
            });
            tips.SetToolTip(cbx, L("Automatici: prima una direzione ogni 5°, poi il programma infittisce a 2° o a 1° solo dove due direzioni vicine danno livelli molto diversi (ombre delle montagne, coste, bordi dei condotti) o un orizzonte diverso. 1° fisso è il più preciso ma richiede il doppio del tempo dei 2°.", "Automatic: first one bearing every 5°, then the program refines to 2° or 1° only where two neighbouring bearings give very different levels (mountain shadows, coasts, duct edges) or a different horizon. Fixed 1° is the most precise but takes twice as long as 2°."));
            azChk.Add((cbx, v)); azRow.Controls.Add(cbx);
        }
        Add(sc, FRow(L("Spicchi delle direzioni", "Bearing slices"), azRow));
        _covTime = WrapLbl("", 9f, _th.Sub);
        Add(sc, _covTime);
        Add(col, scSec);

        // 1.8.1: zone in cui l'antenna non si gira mai (orizzonte chiuso, palazzi, limiti del rotore)
        var (naSec, na) = Section(L("Zone in cui l'antenna non si gira mai (fino a 3)", "Zones where the antenna is never turned (up to 3)"), 4);
        Add(na, WrapLbl(L("Settori di azimut, da-a in gradi in senso orario (es. 20-60 oppure 350-15): lì la mappa non mostra copertura. Servono dove l'orizzonte è chiuso da montagne o palazzi vicini, o dove il rotore non arriva. «Proponi» li prende dalle chiusure d'orizzonte dell'ultimo calcolo; si cambiano senza ricalcolare.",
                          "Azimuth sectors, from-to in degrees clockwise (e.g. 20-60 or 350-15): there the map shows no coverage. Use them where the horizon is closed by nearby mountains or buildings, or where the rotator does not reach. «Suggest» takes them from the horizon closures of the last computation; they change without recomputing."), 8.5f, _th.Muted));
        var naRow = Row();
        naRow.Controls.Add(Field("cov_na1", "", 80)); naRow.Controls.Add(Field("cov_na2", "", 80)); naRow.Controls.Add(Field("cov_na3", "", 80));
        Add(na, naRow);
        Add(na, FRow(L("Orizzonte chiuso da, gradi", "Horizon closed from, degrees"), Field("cov_hz", "2", 60)));
        var nb = Row();
        nb.Controls.Add(Btn(L("Proponi dalle chiusure d'orizzonte", "Suggest from horizon closures"), CovProposeNoAim, false));
        nb.Controls.Add(Btn(L("Svuota", "Clear"), () => CovSetNoAim(new List<(double, double)>()), false));
        Add(na, nb);
        _covHz = WrapLbl("", 8.5f, _th.Sub);
        Add(na, _covHz);
        Add(col, naSec);

        var (calSec, cal) = Section(L("Taratura con un rapporto vero (facoltativa)", "Calibration with a real report (optional)"), 3);
        Add(cal, WrapLbl(L("Un collegamento reale: locatore del corrispondente e livello che ha letto. La mappa si sposta della differenza.", "A real contact: the other station's locator and the level it read. The map shifts by the difference."), 8.5f, _th.Muted));
        Add(cal, FRow(L("Locatore", "Locator"), Field("cov_cal_loc", "", 110)));
        Add(cal, FRow(L("Livello ricevuto, dBm", "Received level, dBm"), Field("cov_cal_dbm", "")));
        var cb = Row();
        cb.Controls.Add(Btn(L("Applica", "Apply"), () => CovCalibrate(true), false));
        cb.Controls.Add(Btn(L("Togli", "Remove"), () => CovCalibrate(false), false));
        Add(cal, cb);
        Add(col, calSec);

        var act = Row();
        act.Controls.Add(Btn(L("Calcola la copertura", "Compute coverage"), CovCompute, true));
        act.Controls.Add(Btn(L("Ferma", "Stop"), () => _covCts?.Cancel(), false));
        Add(col, act);
        _covStatus = WrapLbl(L("Nessun calcolo ancora.", "No computation yet."), 9f, _th.Sub);
        Add(col, _covStatus);
        _covInfo = WrapLbl("", 9f, _th.Text);
        Add(col, _covInfo);

        var left = ScrollBox(col, C(_th.Panel));
        left.Dock = DockStyle.Left; left.Width = 420;
        _covMap = new MapView(_st, _th) { PreviewSource = "own" };
        _covPaint = new CoveragePainter { Map = _covMap, Th = _th, Result = () => _covLast, S9 = () => CovS9, Step = () => CovStep, NoAim = () => CovNoAim,
                                      Adj = () => CovAdj(_covLast), Snr = () => CovSnr, NoiseDbm = () => CovChain.NoiseInDbm, BwHz = () => CovChain.BwHz };
        _covMap.OwnLayer = ctx => _covPaint.DrawLayer(ctx);
        _covMap.OwnOverlay = ctx => _covPaint.DrawOverlay(ctx);
        _covMap.SelectionChanged += () => Ui(CovShowInfo);
        _covMapHost = new AC.ControlHost(_covMap) { Dock = DockStyle.Fill, BackColor = C(_th.MapSea) };
        _covMapHost.RenderError += ex => ErrorLog.Write(ex, "disegno della mappa Copertura");
        root.Controls.Add(_covMapHost);
        root.Controls.Add(left);
        CovTimeLabel();
        CovHorizonText();
        CovRxText();
        return root;
    }

    void CovTimeLabel()
    {
        if (_covTime == null || _covTime.IsDisposed) return;
        var t = FcTime;
        _covTime.Text = L("Ora della previsione: ", "Forecast hour: ") + $"{t:dd/MM HH}:00 UTC · {FcFreq:0.0} MHz" + (_own.HasData ? "" : L(" (previsione propria non scaricata: valori medi)", " (own forecast not downloaded: average values)"));
    }

    void CovSetStatus(string s) => Ui(() => { if (_covStatus != null && !_covStatus.IsDisposed) _covStatus.Text = s; });

    void CovCompute()
    {
        if (!_st.TryQth(out var q)) { CovSetStatus(L("Locatore della mia stazione non valido (riga in alto).", "Invalid own locator (top bar).")); return; }
        _covCts?.Cancel(); _covCts = new CancellationTokenSource();
        var ct = _covCts.Token;
        CovTimeLabel();
        var a = new CoverageInput
        {
            Tx = q, TxAglM = CNum("cov_tx_agl", 10), PowerW = CNum("cov_tx_w", 100), TxGainDbi = CNum("cov_tx_gain", 13), TxCableDb = CNum("cov_tx_cable", 1),
            RxAglM = CNum("cov_rx_agl", 10), RxGainDbi = CNum("cov_rx_gain", 12), RxCableDb = CNum("cov_rx_cable", 1), RxChainDb = CovChain.GainDb,
            FreqMHz = FcFreq, RadiusKm = Math.Clamp(_st.S.GetInt("cov_r", 500), 10, 1000), Utc = FcTime, UseForecast = _st.S.GetBool("cov_fc", true),
            AzStepDeg = CovAzStep, FullDucts = _st.S.GetBool("cov_full", true),
            ForceFull = Environment.GetEnvironmentVariable("LIVETROPOVHF_COV_FULL") == "1"   // Claude: solo per le prove su Linux
        };
        _covInput = a;
        _srtm.Progress = CovSetStatus;
        Task.Run(async () =>
        {
            try
            {
                await CovEnsureForecast(a, ct);
                var r = await Coverage.Compute(a, _srtm, _own, CovSetStatus, ct);
                Ui(() =>
                {
                    _covLast = r;
                    // la mappa si allarga sul cerchio calcolato
                    double dLa = r.RadiusKm / 111.0, dLo = r.RadiusKm / (111.0 * Math.Max(0.2, Math.Cos(r.Tx.Lat * Math.PI / 180)));
                    _covMap?.ShowBox(r.Tx.Lat - dLa, r.Tx.Lat + dLa, r.Tx.Lon - dLo, r.Tx.Lon + dLo);
                    CovCalibrate(LocatorX.TryParse(_st.S.Get("cov_cal_loc", ""), out _) && _st.S.Get("cov_cal_dbm", "") != "", true);
                    _covMap?.InvalidateVisual();
                    CovHorizonText();
                    CovRxText();
                    CovShowInfo();
                });
                CovSetStatus(L("Copertura calcolata", "Coverage computed") + $": {r.RadiusKm:0} km, {r.Az.Length} " + L("direzioni", "bearings") + CovSlicesText(r) + $", EIRP {r.EirpDbm:0.0} dBm, " +
                             L("in ", "in ") + CalcLog.Dur(r.Seconds * 1000) + (r.DemMissing > 0 ? L($" · {r.DemMissing} riquadri del terreno non scaricati (trattati come mare)", $" · {r.DemMissing} terrain tiles not downloaded (treated as sea)") : "") +
                             (a.UseForecast && r.ForecastPoints == 0 ? L(" · la previsione propria non copre la zona: rifrazione e condotti a valori medi (ΔN 45, N0 325)", " · the own forecast does not cover the area: refraction and ducts at average values (ΔN 45, N0 325)") : "") +
                             (r.FullCalcs > 0 ? L($" · condotti e strati: calcolo completo come nella «Propria» su {r.FullDirs} direzioni, {r.FullCalcs} punti ogni {r.FullStepKm:0} km (fino a {r.FullMaxGainDb:0} dB in più della P.452)",
                                                    $" · ducts and layers: full computation as in «Own» on {r.FullDirs} bearings, {r.FullCalcs} points every {r.FullStepKm:0} km (up to {r.FullMaxGainDb:0} dB more than P.452)")
                              : a.FullDucts && a.UseForecast && r.ForecastPoints > 0 ? L(" · la previsione non vede condotti né strati sulla zona", " · the forecast sees no ducts or layers over the area") : "") +
                             L(". Clic sulla mappa per il livello di un punto.", ". Click the map for a point's level."));
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { CovSetStatus(L("Interrotto.", "Stopped.")); }
            catch (Exception ex) { CalcLog.W("ERRORE copertura: " + ex); ErrorLog.Write(ex, "copertura"); CovSetStatus(L("Errore: ", "Error: ") + ex.Message); }
        });
    }

    void CovCalibrate(bool on, bool quiet = false)
    {
        if (_covLast == null) { if (!quiet) CovSetStatus(L("Prima calcola la copertura.", "Compute the coverage first.")); return; }
        _covLast.CalibDb = 0;
        if (on)
        {
            if (!LocatorX.TryParse(_st.S.Get("cov_cal_loc", "").Trim(), out var p)) { if (!quiet) CovSetStatus(L("Locatore della taratura non valido.", "Invalid calibration locator.")); return; }
            double meas = CNum("cov_cal_dbm", double.NaN), model = _covLast.At(p) + CovAdj(_covLast);
            if (double.IsNaN(meas) || double.IsNaN(model)) { if (!quiet) CovSetStatus(L("Taratura: livello mancante o punto fuori dal raggio.", "Calibration: level missing or point outside the radius.")); return; }
            _covLast.CalibDb = meas - model;
            CovSetStatus(L("Taratura: ", "Calibration: ") + $"{_st.S.Get("cov_cal_loc", "").Trim().ToUpperInvariant()} {meas:0} dBm " + L("contro", "vs") + $" {model:0} dBm " + L("calcolati", "computed") + $" → {_covLast.CalibDb:+0.0;−0.0} dB " + L("su tutta la mappa.", "on the whole map."));
        }
        else if (!quiet) CovSetStatus(L("Taratura tolta.", "Calibration removed."));
        _covMap?.InvalidateVisual();
        CovShowInfo();
    }

    void CovShowInfo()
    {
        if (_covInfo == null || _covInfo.IsDisposed) return;
        var r = _covLast;
        if (r == null) { _covInfo.Text = L("Calcola la copertura, poi clicca un punto della mappa.", "Compute the coverage, then click a point on the map."); return; }
        if (!(_covMap?.Probe is LatLon p)) { _covInfo.Text = L("Clicca un punto della mappa per il livello previsto lì.", "Click a point on the map for its predicted level."); return; }
        double v = r.At(p) + CovAdj(r), d = Geo.DistKm(r.Tx, p), az = Geo.Azimuth(r.Tx, p);
        int u = Coverage.SUnit(v, CovS9, CovStep);
        var ch = CovChain;
        string hz = r.HorizonDeg == null ? "" : " · " + L("orizzonte", "horizon") + $" {r.HorizonDeg[r.IndexOfAz(az)]:+0.0;−0.0}°";
        if (Coverage.InAny(az, CovNoAim))
        {
            _covInfo.Text = $"{LocatorX.From(p, 6)} · {d:0} km · az {az:0}°{hz}\r\n" +
                L("Zona in cui l'antenna non si gira mai: qui la mappa non mostra copertura. Svuota la zona per vederla.", "Zone where the antenna is never turned: the map shows no coverage here. Clear the zone to see it.");
            ++_covExplainSeq;
            return;
        }
        _covInfo.Text = $"{LocatorX.From(p, 6)} · {d:0} km · az {az:0}°{hz}\r\n" +
            (double.IsNaN(v) ? L("Fuori dal raggio calcolato.", "Outside the computed radius.")
             : $"{v:0.0} dBm · " + (u >= 1 ? $"S{u}" : L("sotto S1", "below S1")) + $" · S/N {v - ch.NoiseInDbm:+0.0;−0.0} dB in {ch.BwHz:0} Hz" + "\r\n" +
               $"EIRP {r.EirpDbm:0.0} dBm · " + L("perdita di tratta", "path loss") + $" {r.EirpDbm - (r.At(p) - r.CalibDb) + r.RxTotalDb:0.0} dB" +
               (Math.Abs(r.CalibDb) > 0.05 ? " · " + L("taratura", "calibration") + $" {r.CalibDb:+0.0;−0.0} dB" : "") +
               (r.Ducted != null && r.Ducted[r.IndexOfAz(az)] && r.FullCalcs > 0 ? "\r\n" + L("Direzione con condotti o strati: il livello comprende la correzione del calcolo completo della «Propria».", "Bearing with ducts or layers: the level includes the correction from the «Own» full computation.") : "") +
               "\r\n" + L("Per il calcolo completo di questa tratta (S/N per modo, strati, puntamento) usa la linguetta «Propria».", "For the full computation of this path (S/N per mode, layers, heading) use the «Own» tab."));
        if (double.IsNaN(v) || _covInput == null) return;
        int seq = ++_covExplainSeq; var inp = _covInput; string head = _covInfo.Text;
        Task.Run(async () =>
        {
            try
            {
                var (o, dN, n0, _) = await Coverage.Explain(inp, p, _srtm, _own, CancellationToken.None);
                double lvl = 10 * Math.Log10(Math.Max(0.001, inp.PowerW) * 1000) - inp.TxCableDb + inp.TxGainDbi - o.Lb + inp.RxTotalDb + (_covLast?.CalibDb ?? 0) + CovAdj(_covLast);
                string t = "\r\n" + L("Sul profilo esatto fino al punto (P.452-18 al 20% del tempo):", "On the exact profile to the point (P.452-18 at 20% of time):") + "\r\n" +
                           L("spazio libero e gas", "free space and gas") + $" {o.Lbfsg:0.0} dB · " + L("diffrazione sul terreno", "terrain diffraction") + $" {o.Ldp:0.0} dB\r\n" +
                           L("troposcatter", "troposcatter") + $" {o.Lbs:0.0} dB · " + L("condotti e strati", "ducts and layers") + $" {o.Lba:0.0} dB\r\n" +
                           L("perdita risultante", "resulting loss") + $" {o.Lb:0.0} dB → {lvl:0.0} dBm · ΔN {dN:0} N/km, N0 {n0:0}" +
                           (o.Los ? " · " + L("in vista ottica", "line of sight") : "");
                Ui(() => { if (seq == _covExplainSeq && _covInfo != null) _covInfo.Text = head + t; });
            }
            catch (Exception ex) { CalcLog.W("copertura, scomposizione del punto: " + ex.Message); }
        });
    }

    /// <summary>La previsione propria deve coprire il cerchio della copertura: se non lo copre si scarica su quel riquadro
    /// (la stessa previsione della linguetta «Propria», che poi mostra la zona nuova).</summary>
    async Task CovEnsureForecast(CoverageInput a, CancellationToken ct)
    {
        if (!a.UseForecast || _own.Hist != null) return;
        double dLa = a.RadiusKm / 111.0, dLo = a.RadiusKm / (111.0 * Math.Max(0.2, Math.Cos(a.Tx.Lat * Math.PI / 180)));
        double la1 = a.Tx.Lat - dLa, la2 = a.Tx.Lat + dLa, lo1 = a.Tx.Lon - dLo, lo2 = a.Tx.Lon + dLo;
        for (int i = 0; i < 90 && _own.Busy; i++) { CovSetStatus(L("Aspetto lo scaricamento della previsione in corso…", "Waiting for the forecast download in progress…")); await Task.Delay(2000, ct); }
        bool covers = _own.HasData && _own.LatMin <= la1 + 0.5 && _own.LatMax >= la2 - 0.5 && _own.LonMin <= lo1 + 0.5 && _own.LonMax >= lo2 - 0.5;
        if (covers) return;
        CalcLog.Section("Aggiornamento della previsione propria per la copertura");
        CalcLog.W($"riquadro {la1:0.##}–{la2:0.##} N, {lo1:0.##}–{lo2:0.##} E");
        CovSetStatus(L("Scarico la previsione sul cerchio della copertura…", "Downloading the forecast over the coverage circle…"));
        await _own.UpdateAsync(FcHttp, la1, la2, lo1, lo2, () => { CovSetStatus(_own.Status); _fcMap?.InvalidateVisual(); }, ct);
    }

    /// <summary>1.8.1: chiusure d'orizzonte dell'ultimo calcolo, sotto le zone «mai puntata».</summary>
    void CovHorizonText()
    {
        if (_covHz == null || _covHz.IsDisposed) return;
        var r = _covLast;
        if (r?.HorizonDeg == null) { _covHz.Text = L("Le chiusure d'orizzonte si vedono dopo il calcolo.", "Horizon closures are shown after the computation."); return; }
        double thr = CovHzThr;
        int im = Array.IndexOf(r.HorizonDeg, r.HorizonDeg.Max());
        var cl = Coverage.Closures(r, thr);
        string top = L("orizzonte più alto", "highest horizon") + $" {r.HorizonDeg[im]:+0.0;−0.0}° " + L("a", "at") + $" {r.Az[im]:0}°";
        _covHz.Text = cl.Count == 0
            ? L($"Orizzonte aperto: nessuna direzione chiusa da {thr:0.#}° in su", $"Open horizon: no bearing closed from {thr:0.#}° up") + $" ({top})."
            : L($"Chiuso da {thr:0.#}° in su: ", $"Closed from {thr:0.#}° up: ") + string.Join(", ", cl.Select(c => $"{c.From:0}–{c.To:0}° (max {c.MaxDeg:0.0}°)")) + $" · {top}.";
    }

    void CovSetNoAim(List<(double From, double To)> secs)
    {
        string[] keys = { "cov_na1", "cov_na2", "cov_na3" };
        for (int i = 0; i < 3; i++)
        {
            string v = i < secs.Count ? Coverage.SectorText(secs[i]) : "";
            _st.S.Set(keys[i], v);
            if (_covBox.TryGetValue(keys[i], out var tb)) tb.Text = v;
        }
        _st.Dirty = true;
        _covMap?.InvalidateVisual();
        CovShowInfo();
    }

    void CovProposeNoAim()
    {
        if (_covLast?.HorizonDeg == null) { CovSetStatus(L("Prima calcola la copertura: le chiusure d'orizzonte vengono dal calcolo.", "Compute the coverage first: the horizon closures come from the computation.")); return; }
        double thr = CovHzThr;
        var cl = Coverage.Closures(_covLast, thr).Where(c => (c.To - c.From + 360) % 360 > 0.5).Take(3).Select(c => (c.From, c.To)).ToList();
        if (cl.Count == 0) { CovSetStatus(L($"Nessuna direzione con l'orizzonte chiuso da {thr:0.#}° in su: abbassa la soglia o scrivi le zone a mano.", $"No bearing with the horizon closed from {thr:0.#}° up: lower the threshold or type the zones by hand.")); return; }
        CovSetNoAim(cl);
        CovSetStatus(L("Zone proposte dalle chiusure d'orizzonte: ", "Zones suggested from the horizon closures: ") + string.Join(", ", cl.Select(c => $"{c.From:0}–{c.To:0}°")) + L(". Si possono correggere a mano.", ". They can be corrected by hand."));
    }

    /// <summary>1.8.1: catena di ricezione del corrispondente dalle impostazioni (come in YAEC).</summary>
    RxChain CovChain => new RxChain
    {
        LossPreDb = CNum("cov_rx_lpre", 0.3), Preamp = _st.S.GetBool("cov_rx_pa", false), PreampGainDb = CNum("cov_rx_pag", 20), PreampNfDb = CNum("cov_rx_panf", 0.6),
        CableDb = CNum("cov_rx_cable", 1), MdsDbm = CNum("cov_rx_mds", -138), MdsBwHz = CNum("cov_rx_mdsbw", 500), BwHz = CNum("cov_rx_bw", 2500),
        TantK = CNum("cov_rx_ta", 300), Env = Math.Max(0, Math.Min(3, _st.S.GetInt("cov_rx_env", 0))), FreqMHz = FcFreq
    };

    bool CovSnr => _st.S.GetInt("cov_mode", 0) == 1;

    /// <summary>dB da aggiungere ai livelli dell'ultimo calcolo se guadagno o catena del corrispondente sono cambiati dopo.</summary>
    double CovAdj(CoverageResult r) => r == null ? 0 : CNum("cov_rx_gain", 12) + CovChain.GainDb - r.RxTotalDb;

    void CovRxChanged() { _covMap?.InvalidateVisual(); CovRxText(); CovShowInfo(); }

    void CovRxText()
    {
        if (_covRx == null || _covRx.IsDisposed) return;
        var c = CovChain;
        _covRx.Text = L("Radio: NF", "Radio: NF") + $" {c.RadioNfDb:0.0} dB " + L("(dall'MDS)", "(from the MDS)") + " · " + L("sistema: NF", "system: NF") + $" {c.SysNfDb:0.00} dB, Te {c.TeK:0} K\r\n" +
                      L("T di sistema", "System T") + $" {c.TsysK:0} K (" + L("antenna", "antenna") + $" {c.TantK:0} K" + (c.ManMadeK > 0 ? " + " + L("artificiale", "man-made") + $" {c.ManMadeK:0} K" : "") + ")\r\n" +
                      L("Rumore all'antenna in", "Noise at the antenna in") + $" {c.BwHz:0} Hz: {c.NoiseAntDbm:0.0} dBm (" + L("MDS del sistema", "system MDS") + ") · " +
                      L("catena", "chain") + $" {c.GainDb:+0.0;−0.0} dB → " + L("alla radio", "at the radio") + $" {c.NoiseInDbm:0.0} dBm" +
                      (_covLast != null && Math.Abs(CovAdj(_covLast)) > 0.05 ? "\r\n" + L($"Rispetto al calcolo: {CovAdj(_covLast):+0.0;−0.0} dB, applicati senza ricalcolare.", $"Compared with the computation: {CovAdj(_covLast):+0.0;−0.0} dB, applied without recomputing.") : "");
    }
}
