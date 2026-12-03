using RestaurantFinderCore.Data;
using RestaurantFinderCore.Helpers;
using Microsoft.AspNetCore.Authentication.Cookies;
using RestaurantFinderCore.Services;
using Microsoft.AspNetCore.Authorization;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
// before build, this code connect to db, dont touch this.
// your DB code will have cosntructor dependency injection ( it just means this.db = db , and it will work.)
builder.Services.AddScoped<RestaurantFinderCore.Helpers.DBConnect>();

// list the Data object according, this should be easily organized :)
builder.Services.AddScoped<RestaurantFinderCore.Data.RestaurantDB>();
builder.Services.AddScoped<UserDB>();
builder.Services.AddScoped<ReviewDB>();
builder.Services.AddScoped<GroupDiningDB>();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("ReviewApi")
    .ConfigurePrimaryHttpMessageHandler(() =>
        new HttpClientHandler
        {
            UseCookies = false,
            AllowAutoRedirect = false
        });
builder.Services.AddSingleton<ChatService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<AccountSecurityDB>();
builder.Services.AddScoped<VerificationService>();
builder.Services.AddSingleton<AblyService>();

// https://learn.microsoft.com/en-us/aspnet/core/security/authentication/cookie?view=aspnetcore-8.0
// Configures cookie authentication to remember logged in users,
// and redirect unauthenticated users to login page, and secure cookie access
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Authentication/LoginPage";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseWebSockets();

// THIS is my, the one below is from the built in environment
app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=MainPage}/{id?}");

app.Run();
