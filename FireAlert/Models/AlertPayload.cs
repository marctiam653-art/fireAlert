namespace FireAlert.Models;

public class AlertPayload
{
    public string Timestamp { get; set; } = "";
    public string Location { get; set; } = "";
    public double Confidence { get; set; }
    public double Density { get; set; }
    public int Detections { get; set; }
    public string Severity { get; set; } = "CLEARED";
}

public class FrameStats
{
    public string Timestamp { get; set; } = "";
    public double Density { get; set; }
    public int Detections { get; set; }
    public double Confidence { get; set; }
    public string Location { get; set; } = "";
    public int FrameCount { get; set; }
    public bool FireActive { get; set; }
}

public class AlertRecord
{
    public int Id { get; set; }
    public string Timestamp { get; set; } = "";
    public string Location { get; set; } = "";
    public double Confidence { get; set; }
    public double Density { get; set; }
    public string Severity { get; set; } = "";
}