using System.IO.Ports;
using TrimZero.Core;

namespace TrimZero.Services;

/// <summary>
/// Owns the serial side of the LED trim bar. A background thread keeps the link
/// alive: it probes ports for the TRIMIND identity, sends the protocol at 10 Hz,
/// and re-probes when the cable is pulled. The UI thread only calls Update.
/// Nothing here blocks the dial.
/// </summary>
public sealed class IndicatorLink : IDisposable
{
    private readonly IndicatorProtocol _protocol = new();
    private readonly object _gate = new();

    private double _pct;
    private bool _connected;
    private double _takeoff = -1;
    private bool _hasDatum;
    private int _brightness = 40;
    private string _port = "";
    private bool _portChanged;

    private SerialPort? _serial;
    private string _linkedPort = "";
    private Thread? _thread;
    private volatile bool _stop;
    private long _lastScan;
    private int _idleTick;
    private volatile string _status = "OFF";

    /// <summary>OFF, SCANNING, or the linked port name. Read from the UI thread.</summary>
    public string Status => _status;

    /// <summary>Raised on the link thread when a bar answers on a new port.</summary>
    public event Action<string>? PortFound;

    public void Start(string port)
    {
        lock (_gate) _port = port;
        _thread = new Thread(Run) { IsBackground = true, Name = "IndicatorLink" };
        _thread.Start();
    }

    public void SetPort(string port)
    {
        lock (_gate)
        {
            _port = port;
            _portChanged = true;
            _status = port == "" ? "OFF" : "SCANNING";
        }
    }

    public void SetBrightness(int brightness)
    {
        lock (_gate) _brightness = Math.Clamp(brightness, 0, 100);
    }

    public void Update(double pct, bool connected, double takeoffPct, bool hasDatum)
    {
        lock (_gate)
        {
            _pct = pct;
            _connected = connected;
            _takeoff = takeoffPct;
            _hasDatum = hasDatum;
        }
    }

    private void Run()
    {
        while (!_stop)
        {
            string port;
            bool portChanged;
            double pct, takeoff;
            bool connected, hasDatum;
            int brightness;
            lock (_gate)
            {
                port = _port;
                portChanged = _portChanged;
                _portChanged = false;
                pct = _pct;
                connected = _connected;
                takeoff = _takeoff;
                hasDatum = _hasDatum;
                brightness = _brightness;
            }

            if (portChanged)
            {
                CloseSerial();
                _lastScan = 0;
            }

            if (port == "")
            {
                _status = "OFF";
                CloseSerial();
                Thread.Sleep(300);
                continue;
            }

            if (_serial is null || !_serial.IsOpen)
            {
                _status = "SCANNING";
                if (Environment.TickCount64 - _lastScan < 3000)
                {
                    Thread.Sleep(200);
                    continue;
                }
                _lastScan = Environment.TickCount64;
                TryLink(port);
                continue;
            }

            try
            {
                var lines = _protocol.Update(pct, connected, takeoff, hasDatum, brightness);
                foreach (var line in lines) _serial.WriteLine(line);

                // While the sim is away nothing flows, so a pulled cable would go
                // unnoticed. A periodic PING keeps the write path honest.
                if (!connected && ++_idleTick % 50 == 0) _serial.WriteLine("PING");

                _status = _linkedPort;
            }
            catch
            {
                CloseSerial();
            }

            Thread.Sleep(100);
        }
        CloseSerial();
    }

    private void TryLink(string preferred)
    {
        var candidates = new List<string>();
        if (preferred != "") candidates.Add(preferred);
        foreach (var p in SerialPort.GetPortNames())
            if (!candidates.Contains(p, StringComparer.OrdinalIgnoreCase)) candidates.Add(p);

        foreach (var p in candidates)
        {
            if (_stop) return;
            SerialPort? sp = null;
            try
            {
                sp = new SerialPort(p, 115200)
                {
                    DtrEnable = true,
                    RtsEnable = true,
                    ReadTimeout = 120,
                    WriteTimeout = 500,
                };
                sp.Open();
                sp.WriteLine("I");

                bool ok = false;
                long deadline = Environment.TickCount64 + 500;
                while (Environment.TickCount64 < deadline)
                {
                    try
                    {
                        var line = sp.ReadLine();
                        if (line.StartsWith("TRIMIND", StringComparison.Ordinal)) { ok = true; break; }
                    }
                    catch (TimeoutException) { }
                }

                if (ok)
                {
                    _serial = sp;
                    _linkedPort = p;
                    _status = p;
                    _idleTick = 0;
                    if (!string.Equals(p, preferred, StringComparison.OrdinalIgnoreCase))
                        PortFound?.Invoke(p);
                    return;
                }
            }
            catch
            {
                // Port busy, absent, or not ours: move on.
            }
            try { sp?.Close(); sp?.Dispose(); } catch { }
        }
    }

    private void CloseSerial()
    {
        try { _serial?.Close(); _serial?.Dispose(); } catch { }
        _serial = null;
        _linkedPort = "";
    }

    public void Dispose()
    {
        _stop = true;
        try { _thread?.Join(600); } catch { }
        CloseSerial();
    }
}
