using Newtonsoft.Json;
using QLDuASolution.ViewModels.Catalog.Common;
using QLDuASolution.ViewModels.Catalog.TaiKhoan;
using System.Net.Http.Headers;
using System.Text;

namespace QLDuAnSolution.WebAdmin.Services
{
    public class TaiKhoanApiClient : ITaiKhoanApiClient
    {
        private readonly IHttpClientFactory _httpClientFactory;  // Inject IHttpClientFactory
        private readonly IConfiguration _configuration;  // Inject IConfiguration
        private readonly HttpClient _httpClient;  // Inject IConfiguration

        public TaiKhoanApiClient(IHttpClientFactory httpClientFactory, IConfiguration configuration, HttpClient httpClient)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpClient = httpClient;

        }


        public async Task<string> Authenticate(TaiKhoanCreateService request)
        {
            var json = JsonConvert.SerializeObject(request);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            // Create the client using IHttpClientFactory
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(_configuration["BaseAddress"]);  // Get the base address from configuration

            var response = await client.PostAsync("/api/User/", httpContent);
            var token = await response.Content.ReadAsStringAsync();
            return token;
        }

        public async Task<PagedResult<TaiKhoanViewModel>> GetTaiKhoanPagings(TaiKhoanPagingRequest request)
        {
            // Create the client using IHttpClientFactory
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(_configuration["BaseAddress"]);  // Get the base address from configuration

            // Add authorization header if needed
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", request.BearerToken);

            var response = await client.GetAsync($"/api/User/paging?pageIndex=" +
                $"{request.PageIndex}&pageSize={request.PageSize}&keyword={request.KeyWord}");

            var body = await response.Content.ReadAsStringAsync();
            var user = JsonConvert.DeserializeObject<PagedResult<TaiKhoanViewModel>>(body);
            return user;
        }
    }
}
