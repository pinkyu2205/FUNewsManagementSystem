using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using NGUYENHOANGLONG_PRN232_A02_FE.Models;

namespace NGUYENHOANGLONG_PRN232_A02_FE.Pages.Admin
{
    [Authorize(Policy = "AdminOnly")]
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IndexModel(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public List<Models.SystemAccount> Accounts { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            var client = _httpClientFactory.CreateClient("ApiClient");

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var beResponse = await client.GetAsync("SystemAccount");

            if (beResponse.IsSuccessStatusCode)
            {
                var responseString = await beResponse.Content.ReadAsStringAsync();
                var responseWrapper = JsonConvert.DeserializeObject<ResponseModel<IEnumerable<Models.SystemAccount>>>(responseString);

                if (responseWrapper.StatusCode == 200)
                {
                    Accounts = new List<Models.SystemAccount>(responseWrapper.Data);
                    return Page();
                }
            }

            await HttpContext.SignOutAsync("MyCookieAuth");
            HttpContext.Session.Remove("JWToken");
            return RedirectToPage("/Login", new { ErrorMessage = "Phiên làm việc hết hạn. Vui lòng đăng nhập lại." });
        }
    }
}
