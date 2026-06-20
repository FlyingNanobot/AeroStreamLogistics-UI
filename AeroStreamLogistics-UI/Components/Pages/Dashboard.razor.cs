using Microsoft.AspNetCore.Components;
using AeroStreamLogistics_UI.Object.Models;
using AeroStreamLogistics_UI.Services;

namespace AeroStreamLogistics_UI.Components.Pages
{
    public partial class Dashboard : ComponentBase
    {
        [Inject]
        public IApiClient ApiClient { get; set; }

        protected DashboardViewModel Model { get; set; } = new DashboardViewModel();

        protected bool isLoading = true;
        protected string errorMessage;

        protected override async Task OnInitializedAsync()
        {
            await LoadTelemetry();
        }

        private async Task LoadTelemetry()
        {
            isLoading = true;
            errorMessage = null;

            try
            {
                // Redis: Live telemetry
                var res = await ApiClient.GetAsync("api/dashboard/live");
                if (!res.IsSuccessStatusCode)
                {
                    errorMessage = $"Unable to load telemetry: {res.StatusCode}";
                    return;
                }

                var apiResp = await res.Content.ReadFromJsonAsync<ApiResponse<List<FlightTelemetry>>>();
                if (apiResp == null || !apiResp.Success)
                {
                    errorMessage = "Invalid response from telemetry API.";
                    return;
                }

                Model.LiveFlights = apiResp.Data ?? [];

                // OpenSearch: History (example for one flight)
                var historyRes = await ApiClient.GetAsync("api/dashboard/history/ASL1001?from=2024-01-01&to=2024-12-31");
                if (historyRes.IsSuccessStatusCode)
                {
                    var historyResp = await historyRes.Content.ReadFromJsonAsync<ApiResponse<List<ProcessedState>>>();
                    Model.History = historyResp?.Data ?? [];
                }

                // Postgres: Audit events
                var auditRes = await ApiClient.GetAsync("api/dashboard/audit");
                if (auditRes.IsSuccessStatusCode)
                {
                    var auditResp = await auditRes.Content.ReadFromJsonAsync<ApiResponse<List<AuditEvent>>>();
                    Model.RecentAlerts = auditResp?.Data ?? [];
                }

                // S3: Raw archive (example for one key)
                var archiveRes = await ApiClient.GetAsync("api/dashboard/archive/ASL1001.json");
                if (archiveRes.IsSuccessStatusCode)
                {
                    Model.RawArchive = await archiveRes.Content.ReadAsStringAsync();
                }
            }
            catch (HttpRequestException ex)
            {
                errorMessage = "Error contacting telemetry API: " + ex.Message;
            }
            finally
            {
                isLoading = false;
            }
        }
    }
}
