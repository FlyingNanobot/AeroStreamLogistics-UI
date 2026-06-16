using System.Net.Http;
using System.Threading.Tasks;

namespace AeroStreamLogistics_UI.Services
{
    public interface IApiClient
    {
        Task<HttpResponseMessage> GetAsync(string relativeUri);
    }
}
