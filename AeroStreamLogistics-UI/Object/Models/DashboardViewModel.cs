namespace AeroStreamLogistics_UI.Object.Models
{
    public class DashboardViewModel
    {
        public List<FlightTelemetry> LiveFlights { get; set; } = new();
        public List<ProcessedState> History { get; set; } = new();
        public List<AuditEvent> RecentAlerts { get; set; } = new();
        public string RawArchive { get; set; }
    }
}
