using little_share_fe.Helpers;  


var builder = WebApplication.CreateBuilder(args);

// Razor Pages
builder.Services.AddRazorPages();

// session helper
builder.Services.AddScoped<SessionHelper>();

// HttpClient với BaseAddress
builder.Services.AddHttpClient("LittleShareAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7125"); 
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Session - Lưu JWT token
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(24);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".littleshare.Session";
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; 
    options.Cookie.SameSite = SameSiteMode.Strict; 
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<little_share_fe.Helpers.ApiHelper>();
var app = builder.Build();

// ========== QUAN TRỌNG: Cấu hình để Frontend có thể truy cập từ mạng ==========
app.Urls.Add("https://localhost:7069");
app.Urls.Add("https://0.0.0.0:7069"); // Listen trên tất cả network interfaces

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession(); 
app.UseAuthorization();

app.MapRazorPages();

app.Run();