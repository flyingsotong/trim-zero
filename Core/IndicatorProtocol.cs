using System.Globalization;

namespace TrimZero.Core;

/// <summary>
/// The indicator bar's wire protocol, as pure state. Feed it the same snapshot the
/// dial shows; it returns the lines to send. The bar shows the AIRCRAFT's trim
/// (SimPct), never the wheel's ghost, so it cannot lie when the autopilot trims.
/// No serial code here: this file is the part the tests can reach.
/// </summary>
public sealed class IndicatorProtocol
{
    // Half a LED slice each side of the datum: one amber segment at the mark.
    // The dial's +/-1.4% band is finer than a 10-segment bar can resolve.
    public const double BandHalfWidth = 5.0;

    private double _lastBandLo = double.NaN;
    private double _lastBandHi = double.NaN;
    private int _lastBrightness = -1;
    private bool _wasConnected;
    private int _tick;

    /// <summary>
    /// Lines for one update, called at ~10 Hz. T always flows while connected;
    /// B and D flow on change, on reconnect, and every 50th tick so a bar that
    /// rebooted mid-flight picks its band and brightness back up.
    /// </summary>
    public List<string> Update(double pct, bool connected, double takeoffPct, bool hasDatum, int brightness)
    {
        var lines = new List<string>();

        if (!connected)
        {
            if (_wasConnected) lines.Add("OFF");
            _wasConnected = false;
            _lastBrightness = -1;
            _lastBandLo = double.NaN;
            _lastBandHi = double.NaN;
            return lines;
        }

        bool reconnect = !_wasConnected;
        _wasConnected = true;
        _tick++;

        lines.Add("T " + Math.Clamp(pct, 0, 100).ToString("0.0", CultureInfo.InvariantCulture));

        bool band = hasDatum && takeoffPct >= 0;
        double lo = band ? Math.Max(0, takeoffPct - BandHalfWidth) : -1;
        double hi = band ? Math.Min(100, takeoffPct + BandHalfWidth) : -1;
        bool refresh = reconnect || _tick % 50 == 0;

        if (lo != _lastBandLo || hi != _lastBandHi || refresh)
        {
            lines.Add(band
                ? "B " + lo.ToString("0.0", CultureInfo.InvariantCulture) + " " + hi.ToString("0.0", CultureInfo.InvariantCulture)
                : "B -1 -1");
            _lastBandLo = lo;
            _lastBandHi = hi;
        }

        brightness = Math.Clamp(brightness, 0, 100);
        if (brightness != _lastBrightness || refresh)
        {
            lines.Add("D " + brightness.ToString(CultureInfo.InvariantCulture));
            _lastBrightness = brightness;
        }

        return lines;
    }
}
