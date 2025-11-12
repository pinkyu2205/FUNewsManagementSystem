using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using NGUYENHOANGLONG_PRN232_A02_FE.Models;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;

namespace NGUYENHOANGLONG_PRN232_A02_FE.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public LoginRequest LoginRequest { get; set; }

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

            var client = _httpClientFactory.CreateClient("ApiClient");
            var json = JsonConvert.SerializeObject(LoginRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var beResponse = await client.PostAsync("Auth/login", content);

            if (beResponse.IsSuccessStatusCode)
            {
                var responseString = await beResponse.Content.ReadAsStringAsync();
                var loginResponseWrapper = JsonConvert.DeserializeObject<ResponseModel<LoginResponse>>(responseString);

                if (loginResponseWrapper.StatusCode == 200)
                {
                    var loginData = loginResponseWrapper.Data;

                    HttpContext.Session.SetString("JWToken", loginData.Token);

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Email, loginData.Email),
                        new Claim(ClaimTypes.Role, loginData.Role)
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true
                    };

                    await HttpContext.SignInAsync("MyCookieAuth", new ClaimsPrincipal(claimsIdentity), authProperties);

                    if (loginData.Role == "Admin")
                    {
                        return RedirectToPage("/Admin/Index");
                    }
                    else
                    {
                        return RedirectToPage("/Index");
                    }
                }
                else
                {
                    ErrorMessage = loginResponseWrapper.Message;
                    return Page();
                }
            }
            else
            {
                ErrorMessage = "Đăng nhập thất bại. Email hoặc mật khẩu không đúng.";
                return Page();
            }
        }
    }
}
