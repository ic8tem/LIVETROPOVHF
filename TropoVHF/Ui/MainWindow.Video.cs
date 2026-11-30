using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TropoVHF.Core;
using TropoVHF.Forecast;

namespace TropoVHF.Ui;

/// <summary>
/// Solo sul ramo video-140: LIVETROPOVHF_VIDEO=cartella fa girare da solo il programma (mappa, previsione, calcolo di una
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
        Opened += (_, _) => _ = Task.Run(VideoScript);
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
                using var rtb = new RenderTargetBitmap(new PixelSize(w, h), new Vector(96, 96));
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

    async Task VideoScript()
    {
        try
        {
            VLog("inizio");
            await Task.Delay(14000);                       // avviso iniziale (si chiude da solo dopo 10 s)
            await OnUi(() => ShowTab("map"));
            await Task.Delay(60000);                       // spot dal vivo, FM-DX, corridoi
            await Shot("mappa");
            await OnUi(() => ShowTab("fc"));
            await WaitFor(() => _own.HasData, 420, "griglia della previsione");
            await Task.Delay(5000);
            await Shot("previsione");
            // la verifica con le radiosonde parte qui e lavora in sottofondo
            await OnUi(() => _st.StartSondeCheck(FcHttp));
            await OnUi(FcComputeLink);
            await Task.Delay(3000);
            await Shot("calcolo");
            await WaitFor(() => _fcLast != null, 600, "risultato del calcolo");
            await Task.Delay(3000);
            await Shot("risultato");
            await WaitFor(() => Radiosonde.Last != null, 300, "verifica con le radiosonde");
            await OnUi(() => { if (_fcLast != null) FcShowResult(_fcLast); });
            await Task.Delay(2000);
            await ScrollShots("righe", 6);
            await OnUi(() => { var sv = ResultsScroll(); if (sv != null) sv.Offset = new Vector(0, 0); });
            await OnUi(() => ShowTab("map"));
            await Task.Delay(3000);
            await Shot("mappa-fine");
            VLog("fine");
        }
        catch (Exception ex) { VLog("ERRORE " + ex); }
        await Task.Delay(1000);
        await OnUi(() => Close());
    }
}
