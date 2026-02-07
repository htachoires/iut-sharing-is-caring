namespace SharingIsCaring;

public class ShipmentTracker
{
    private readonly Dictionary<string, int> _s = new();
    private readonly int[] _t = [0x6, 0xC, 0x1, 0x70, 0x80, 0xC0, 0x800, 0x1700, 0x1600, 0x0, 0x2000, 0x0, 0xA0, 0xA00];
    private readonly string[] _c = ["CR01", "VL02", "RJ03", "AP04", "PK05", "HD06", "CA07", "IT08", "OD09", "DL10", "LO11", "RF12", "RT13", "FD14"];

    public bool N(string id)
    {
        if (_s.ContainsKey(id)) return false;
        _s[id] = 0;
        return true;
    }

    public string? G(string id) => _s.TryGetValue(id, out var v) ? _c[v] : null;

    public bool M(string id, string to)
    {
        if (!_s.TryGetValue(id, out var c)) return false;
        var i = Array.IndexOf(_c, to);
        if (i < 0 || (_t[c] & (1 << i)) == 0) return false;
        _s[id] = i;
        return true;
    }

    public int T => _s.Count;

    public int S(string st) => _s.Count(x => _c[x.Value] == st);

    public List<string> F(string st) => _s.Where(x => _c[x.Value] == st).Select(x => x.Key).ToList();
}