using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TropoVHF.Core;
using TropoVHF.Forecast;

namespace TropoVHF.Ui;

/// <summary>
/// Solo sul ramo video-172: LIVETROPOVHF_VIDEO=cartella fa girare da solo il programma (mappa, previsione, calcolo di una
/// tratta, affidabilità, radiosonde, dettagli) e salva una fotografia della finestra a ogni passo, per la videolezione.
/// </summary>
public partial class MainWindow
{
    string _vidDir;
    int _vidN;

    void VideoModeInit()
    {
        _vidDir = Environment.GetEnvironmentVariable("LIVETROPOVHF_VIDEO");
        if (string.IsNullOrEmpty(_vidDir)) return;
        Directory.CreateDirectory(_vidDir);
        Width = 1600; Height = 900; WindowState = WindowState.Normal; Position = new PixelPoint(0, 0);
        Opened += (_, _) =>
        {
            // lo schermo del runner può essere più piccolo: si riprova dopo l'apertura
            DispatcherTimer.RunOnce(() => { Position = new PixelPoint(0, 0); Width = 1600; Height = 900; }, TimeSpan.FromSeconds(1));
            _ = Task.Run(VideoScript);
        };
    }

    void VLog(string s)
    {
        try { File.AppendAllText(Path.Combine(_vidDir, "registro.txt"), $"{DateTime.UtcNow:HH:mm:ss} {s}\n"); } catch { }
    }

    Task OnUi(Action a) => Dispatcher.UIThread.InvokeAsync(a).GetTask();

    async Task Shot(string name)
    {
        await Task.Delay(700);
        await OnUi(() =>
        {
            try
            {
                var w = (int)Math.Round(Bounds.Width); var h = (int)Math.Round(Bounds.Height);
                using var rtb = new RenderTargetBitmap(new PixelSize(w * 2, h * 2), new Vector(192, 192));   // doppia risoluzione
                rtb.Render(this);
                var f = Path.Combine(_vidDir, $"{++_vidN:00}-{name}.png");
                rtb.Save(f);
                VLog($"foto {f} {w}x{h}");
            }
            catch (Exception ex) { VLog("foto non riuscita: " + ex.Message); }
        });
    }

    async Task<bool> WaitFor(Func<bool> cond, int seconds, string what)
    {
        for (int i = 0; i < seconds * 2; i++)
        {
            bool ok = false;
            await OnUi(() => ok = cond());
            if (ok) { VLog($"pronto: {what} dopo {i / 2} s"); return true; }
            await Task.Delay(500);
        }
        VLog($"tempo scaduto: {what}");
        return false;
    }

    ScrollViewer ResultsScroll() => _fcResults?.GetVisualAncestors().OfType<ScrollViewer>().FirstOrDefault();

    /// <summary>Fotografie del risultato: dall'intestazione «Risultato» in giù, mezza finestra alla volta.</summary>
    async Task ResultShots(string name, int steps)
    {
        double top = 0, vp = 0, max = 0;
        await OnUi(() =>
        {
            var sv = ResultsScroll();
            if (sv?.Content is Visual content && _fcResults.Children.Count > 0)
            {
                var p = _fcResults.Children[0].TranslatePoint(new Point(0, 0), content);
                top = Math.Max(0, (p?.Y ?? 0) - 8); vp = sv.Viewport.Height; max = Math.Max(0, sv.Extent.Height - sv.Viewport.Height);
            }
        });
        for (int i = 0; i < steps; i++)
        {
            double y = Math.Min(max, top + i * vp * 0.5);
            await OnUi(() => { var sv = ResultsScroll(); if (sv != null) sv.Offset = new Vector(0, y); });
            await Shot($"{name}-{i}");
            if (y >= max) break;
        }
    }

    async Task ScrollShots(string name, int steps)
    {
        double max = 0;
        await OnUi(() => { var sv = ResultsScroll(); if (sv != null) max = Math.Max(0, sv.Extent.Height - sv.Viewport.Height); });
        for (int i = 0; i <= steps; i++)
        {
            double y = steps == 0 ? 0 : max * i / steps;
            await OnUi(() => { var sv = ResultsScroll(); if (sv != null) sv.Offset = new Vector(0, y); });
            await Shot($"{name}-{i}");
        }
    }

    ComboBox[] ColumnCombos() => (_fcColumn?.Parent as Panel)?.Children.OfType<ComboBox>().ToArray() ?? Array.Empty<ComboBox>();

    async Task Column(int q, int lev, int pt, string name)
    {
        await OnUi(() =>
        {
            _st.S.SetInt("fc_lev_pt", pt);
            var sp = _fcColumn?.Parent as Panel;
            if (sp != null)
            {
                foreach (var cb in sp.Children.OfType<CheckBox>()) cb.IsChecked = true;
                foreach (var g in sp.Children.OfType<Grid>())
                    for (int j = 0; j < g.Children.Count; j++) if (g.Children[j] is Avalonia.Controls.Primitives.ToggleButton tb) tb.IsChecked = j == pt;
            }
            var c = ColumnCombos();
            if (c.Length >= 2) { c[0].SelectedIndex = q; c[1].SelectedIndex = lev; }
            _fcColumn?.BringIntoView();
            _fcMap?.InvalidateVisual(); _fcColumn?.InvalidateVisual();
        });
        await Task.Delay(6000);
        await Shot(name);
    }

    async Task VideoScript()
    {
        try
        {
            VLog("inizio");
            await Task.Delay(14000);
            await OnUi(() => ShowTab("fc"));
            await OnUi(() => { _fcMap?.ShowBox(35, 47, 3, 19); _fcMap?.InvalidateVisual(); });
            await WaitFor(() => _own.HasData, 420, "griglia della previsione");
            await Task.Delay(5000);
            await Shot("previsione");
            await OnUi(FcComputeLink);
            await WaitFor(() => _fcLast != null, 600, "risultato del calcolo");
            await Task.Delay(4000);
            await OnUi(() => { if (_fcLast != null) FcShowResult(_fcLast); });
            await Task.Delay(2000);
            await ResultShots("righe", 6);
            await OnUi(() => { _st.S.SetBool("fc_full", true); if (_fcLast != null) FcShowResult(_fcLast); });
            await Task.Delay(2000);
            await ResultShots("tutte", 14);
            await OnUi(() => { _st.S.SetBool("fc_full", false); if (_fcLast != null) FcShowResult(_fcLast); });
            await OnUi(() => { var sv = ResultsScroll(); if (sv != null) sv.Offset = new Vector(0, 0); });
            await Column(0, 4, 1, "quota-gradiente-925");
            await Column(0, 0, 0, "quota-gradiente-suolo");
            await Column(1, 6, 1, "quota-temperatura-850");
            await Column(2, 6, 1, "quota-umidita-850");
            await Column(3, 4, 0, "quota-n-925");
            VLog("fine");
        }
        catch (Exception ex) { VLog("ERRORE " + ex); }
        await Task.Delay(1000);
        Environment.Exit(0);   // Close() restava appeso sul runner
    }
}
