using FireAlert.Models;

namespace FireAlert.Services;

public class FireAlertService
{
    private readonly LinkedList<double> _densityHistory = new();
    private readonly LinkedList<AlertPayload> _alertHistory = new();
    private FrameStats _lastFrame = new();
    private readonly object _lock = new();

    public void PushFrameStats(FrameStats stats)
    {
        lock (_lock)
        {
            _lastFrame = stats;
            _densityHistory.AddLast(stats.Density);
            if (_densityHistory.Count > 120) _densityHistory.RemoveFirst();
        }
    }

    public void PushAlert(AlertPayload alert)
    {
        lock (_lock)
        {
            _alertHistory.AddFirst(alert);
            if (_alertHistory.Count > 50) _alertHistory.RemoveLast();
        }
    }

    public IEnumerable<double> GetDensityHistory() { lock (_lock) return _densityHistory.ToList(); }
    public IEnumerable<AlertPayload> GetAlertHistory() { lock (_lock) return _alertHistory.ToList(); }
    public FrameStats GetLastFrame() { lock (_lock) return _lastFrame; }
}
