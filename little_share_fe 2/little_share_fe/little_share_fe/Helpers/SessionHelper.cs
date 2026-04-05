using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Helpers
{
    public class SessionHelper
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public SessionHelper(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task UpdateUserPoints(HttpContext httpContext)
{
    try
    {
        var token = httpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("❌ SessionHelper: Token is null or empty");
            return;
        }

        Console.WriteLine($"✅ SessionHelper: Token found (length: {token.Length})");

        var client = _httpClientFactory.CreateClient();
        var apiUrl = _configuration["ApiSettings:BaseUrl"];
        
        Console.WriteLine($"🔍 SessionHelper: API URL = {apiUrl}");

        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", token);

        var fullUrl = $"{apiUrl}/api/users/profile";
        Console.WriteLine($"📡 SessionHelper: Calling {fullUrl}");

        var response = await client.GetAsync(fullUrl);
        
        Console.WriteLine($"📡 SessionHelper: Response Status = {response.StatusCode}");

        if (response.IsSuccessStatusCode)
        {
            var jsonResponse = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"📄 SessionHelper: API Response = {jsonResponse}");
            
            var userProfile = JsonSerializer.Deserialize<UserProfileDto>(jsonResponse,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            Console.WriteLine($"✅ SessionHelper: User Points from API = {userProfile.Points}");

            // Cập nhật điểm vào Session
            httpContext.Session.SetString("UserPoints", userProfile.Points.ToString());
            
            Console.WriteLine($"💾 SessionHelper: Updated Session UserPoints = {userProfile.Points}");
        }
        else
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"❌ SessionHelper: API Error = {errorContent}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ SessionHelper: Exception = {ex.Message}");
        Console.WriteLine($"   Stack trace: {ex.StackTrace}");
    }
}

    }

    public class UserProfileDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int Points { get; set; }
        public int CampaignsJoined { get; set; }
        public int DonationsCount { get; set; }
        public string ProfileImage { get; set; }
    }
}
