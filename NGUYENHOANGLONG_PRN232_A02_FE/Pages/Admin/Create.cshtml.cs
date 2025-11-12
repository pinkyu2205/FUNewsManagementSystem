using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using NGUYENHOANGLONG_PRN232_A02_FE.Models;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.Text;

namespace NGUYENHOANGLONG_PRN232_A02_FE.Pages.Admin
{
    [Authorize(Policy = "AdminOnly")]
    public class CreateModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CreateModel(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public AccountDTO Account { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var token = _httpContextAccessor.HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            var client = _httpClientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(Account);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var beResponse = await client.PostAsync("SystemAccount", content);

            if (beResponse.IsSuccessStatusCode)
            {
                var responseString = await beResponse.Content.ReadAsStringAsync();
                var responseWrapper = JsonConvert.DeserializeObject<ResponseModel<SystemAccount>>(responseString);

                if (responseWrapper.StatusCode == 201)
                {
                    return RedirectToPage("./Index");
                }
                else
                {
                    ErrorMessage = responseWrapper.Message;
                    return Page();
                }
            }
            else
            {
                var errorString = await beResponse.Content.ReadAsStringAsync();
                var errorWrapper = JsonConvert.DeserializeObject<ResponseModel<object>>(errorString);
                ErrorMessage = errorWrapper?.Message ?? "Lỗi không xác định khi tạo tài khoản.";
                return Page();
            }
        }
    }
}
