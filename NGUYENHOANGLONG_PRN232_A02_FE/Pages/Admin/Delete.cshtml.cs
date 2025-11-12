using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using NGUYENHOANGLONG_PRN232_A02_FE.Models;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace NGUYENHOANGLONG_PRN232_A02_FE.Pages.Admin
{
    [Authorize(Policy = "AdminOnly")]
    public class DeleteModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteModel(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public SystemAccount Account { get; set; }

        [TempData] // Dùng TempData để thông báo lỗi không bị mất khi redirect
        public string ErrorMessage { get; set; }

        private async Task<IActionResult> LoadAccountData()
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            var client = _httpClientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var beResponse = await client.GetAsync($"SystemAccount/{Id}");

            if (beResponse.IsSuccessStatusCode)
            {
                var responseString = await beResponse.Content.ReadAsStringAsync();
                var responseWrapper = JsonConvert.DeserializeObject<ResponseModel<SystemAccount>>(responseString);
                Account = responseWrapper.Data;
                return Page();
            }
            return RedirectToPage("./Index");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            return await LoadAccountData();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            var client = _httpClientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var beResponse = await client.DeleteAsync($"SystemAccount/{Id}");

            if (beResponse.IsSuccessStatusCode)
            {
                return RedirectToPage("./Index");
            }
            else
            {
                // Xử lý lỗi (ví dụ: không thể xóa vì đã có bài viết)
                var errorString = await beResponse.Content.ReadAsStringAsync();
                var errorWrapper = JsonConvert.DeserializeObject<ResponseModel<object>>(errorString);
                ErrorMessage = errorWrapper?.Message ?? "Lỗi không xác định khi xóa.";

                // Tải lại dữ liệu để hiển thị trang Delete
                return await LoadAccountData();
            }
        }
    }
}