using SimpleBankReceiptApp.Domain.Models;
using System.Net.Http.Json;

namespace WebUI.Services
{
    public class UserRightsService
    {
        private readonly HttpClient _httpClient;

        public UserRightsService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("BankApiClient");
        }

        public async Task<PagedResult<UserPopupSearchResult>> SearchUsersAsync(int pageNumber, int pageSize, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null)
        {
            var url = $"UserRights/users?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(searchTerm)) url += $"&searchTerm={Uri.EscapeDataString(searchTerm)}";
            if (!string.IsNullOrEmpty(sortColumn)) url += $"&sortColumn={Uri.EscapeDataString(sortColumn)}";
            if (!string.IsNullOrEmpty(sortDirection)) url += $"&sortDirection={Uri.EscapeDataString(sortDirection)}";

            try 
            {
                return await _httpClient.GetFromJsonAsync<PagedResult<UserPopupSearchResult>>(url) ?? new PagedResult<UserPopupSearchResult>();
            }
            catch
            {
                return new PagedResult<UserPopupSearchResult>();
            }
        }

        public async Task<List<UserCompanyDto>> GetUserCompaniesAsync(int userId)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<UserCompanyDto>>($"UserRights/companies/{userId}") ?? new List<UserCompanyDto>();
            }
            catch
            {
                return new List<UserCompanyDto>();
            }
        }

        public async Task<List<RightsGridRow>> GetModuleRightsAsync(int ucId, int roleId, int compCode)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<RightsGridRow>>($"UserRights/grid?ucId={ucId}&roleId={roleId}&compCode={compCode}") ?? new List<RightsGridRow>();
            }
            catch
            {
                return new List<RightsGridRow>();
            }
        }
        public async Task<UserRoleInfo?> GetUserRoleInfoAsync(int userId, int compCode)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<UserRoleInfo>($"UserRights/rolename?userId={userId}&compCode={compCode}");
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> SaveRightsAsync(List<UserAccessRight> rights)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("UserRights/save", rights);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
