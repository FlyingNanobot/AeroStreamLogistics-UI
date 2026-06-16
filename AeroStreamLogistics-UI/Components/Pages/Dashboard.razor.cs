using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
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
                var res = await ApiClient.GetAsync("api/dashboard");
                if (!res.IsSuccessStatusCode)
                {
                    errorMessage = $"Unable to load telemetry: {res.StatusCode}";
                    return;
                }

                var apiResp = await res.Content.ReadFromJsonAsync<AeroStreamLogistics_UI.Object.Models.ApiResponse<System.Collections.Generic.List<AeroStreamLogistics_UI.Object.Models.FlightTelemetry>>>();
                if (apiResp == null || !apiResp.Success)
                {
                    errorMessage = "Invalid response from telemetry API.";
                    return;
                }

                Model.LiveFlights = apiResp.Data ?? new System.Collections.Generic.List<AeroStreamLogistics_UI.Object.Models.FlightTelemetry>();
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
