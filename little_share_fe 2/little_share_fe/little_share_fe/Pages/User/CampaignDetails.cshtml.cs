using little_share_fe.DTOs.CampaignDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.User
{
    public class CampaignDetailsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public CampaignDetailDto Campaign { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public CampaignDetailsModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                var response = await client.GetAsync($"{apiUrl}/api/campaigns/{Id}");
                if (!response.IsSuccessStatusCode)
                    return RedirectToPage("/User/Home");

                var json = await response.Content.ReadAsStringAsync();
                Campaign = JsonSerializer.Deserialize<CampaignDetailDto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return Page();
            }
            catch
            {
                return RedirectToPage("/User/Home");
            }
        }
    }
}
