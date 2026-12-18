using System.Globalization;
using System.Text;

namespace TropoVHF.Core;

/// <summary>Impostazioni in LIVETROPOVHF.ini accanto all'eseguibile (mai AppData, mai registro).</summary>
public sealed class Settings
{
    readonly string _path;
    readonly Dictionary<string, string> _kv = new(StringComparer.OrdinalIgnoreCase);

    public static string AppDir
    {
        get
        {
            var p = Compat.ProcessPath;
            if (!string.IsNullOrEmpty(p))
            {
                var d = Path.GetDirectoryName(p);
                // Mac: il programma sta dentro LIVETROPOVHF.app/Contents/MacOS; i dati nascono accanto all'app,
                // per non scrivere dentro il pacchetto firmato
                var mac = d?.IndexOf(".app/Contents/MacOS", StringComparison.Ordinal) ?? -1;
                if (mac > 0) { var app = d[..(mac + 4)]; return Path.GetDirectoryName(app) ?? d; }
                if (!string.IsNullOrEmpty(d)) return d;
            }
            return AppContext.BaseDirectory;
        }
    }

    public static string DataDir
    {
        get
        {
            var d = Path.Combine(AppDir, "Dati");
            try { Directory.CreateDirectory(d); } catch { }
            return d;
        }
    }

    public Settings(string dir)
    {
        _path = Path.Combine(dir, "LIVETROPOVHF.ini");
        // dal vecchio nome (TropoVHF.ini) si riprendono le impostazioni una volta sola
        try { var old = Path.Combine(dir, "TropoVHF.ini"); if (!File.Exists(_path) && File.Exists(old)) File.Copy(old, _path); } catch { }
        // Claude: 1.7.5, copia di sicurezza. Se il file è rovinato (vuoto, troncato, pieno di zeri dopo un crash
        // o una mancanza di corrente durante il salvataggio) si riprendono le impostazioni da LIVETROPOVHF.ini.bak.
        if (!Load(_path) && Load(_path + ".bak")) RestoredFromBackup = true;
    }

    /// <summary>Vero se all'avvio il file era rovinato e le impostazioni vengono dalla copia di sicurezza.</summary>
    public bool RestoredFromBackup { get; private set; }

    static bool Valid(string path)
    {
        try
        {
            if (!File.Exists(path)) return false;
            var t = File.ReadAllText(path);
            return t.Length > 0 && t.IndexOf('\0') < 0 && t.IndexOf('=') > 0;
        }
        catch { return false; }
    }

    bool Load(string path)
    {
        if (!Valid(path)) return false;
        try
        {
            var kv = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var raw in File.ReadAllLines(path))
            {
                var l = raw.Trim();
                if (l.Length == 0 || l.StartsWith(";") || l.StartsWith("#")) continue;
                int i = l.IndexOf('=');
                if (i > 0) kv[l.Substring(0, i).Trim()] = l.Substring(i + 1).Trim();
            }
            if (kv.Count == 0) return false;
            foreach (var e in kv) _kv[e.Key] = e.Value;
            return true;
        }
        catch { return false; }
    }

    public string Get(string k, string def) => _kv.TryGetValue(k, out var v) ? v : def;
    public int GetInt(string k, int def) => int.TryParse(Get(k, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : def;
    public double GetDouble(string k, double def) => double.TryParse(Get(k, ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : def;
    public bool GetBool(string k, bool def)
    {
        var v = Get(k, "");
        if (v == "") return def;
        return v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase);
    }
    public void Set(string k, string v) => _kv[k] = v ?? "";
    public void Remove(string k) => _kv.Remove(k);
    public void SetInt(string k, int v) => _kv[k] = v.ToString(CultureInfo.InvariantCulture);
    public void SetDouble(string k, double v) => _kv[k] = v.ToString(CultureInfo.InvariantCulture);
    public void SetBool(string k, bool v) => _kv[k] = v ? "1" : "0";

    public void Save()
    {
        try
        {
            var sb = new StringBuilder();
            sb.Append("; LIVETROPOVHF - impostazioni (file portabile accanto al programma)\r\n");
            foreach (var k in _kv.Keys.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
                sb.Append(k).Append('=').Append(_kv[k]).Append("\r\n");
            // Claude: 1.7.5, salvataggio sicuro: si scrive un file temporaneo, lo si forza sul disco e poi lo si mette
            // al posto del vecchio, che diventa la copia di sicurezza .bak (solo se era integro).
            var tmp = _path + ".tmp";
            var bytes = new UTF8Encoding(false).GetBytes(sb.ToString());
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                fs.Write(bytes, 0, bytes.Length);
                fs.Flush(true);
            }
            if (File.Exists(_path) && Valid(_path))
            {
                try { File.Replace(tmp, _path, _path + ".bak", true); return; }
                catch { File.Copy(_path, _path + ".bak", true); }
            }
            if (File.Exists(_path)) File.Delete(_path);
            File.Move(tmp, _path);
        }
        catch { }
    }
}
