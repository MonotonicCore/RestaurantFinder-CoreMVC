using RestaurantFinderCore.Data;
using RestaurantFinderCore.Helpers;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// before build, this code connect to db, dont touch this.
// your DB code will have cosntructor dependency injection ( it just means this.db = db , and it will work.)
builder.Services.AddScoped<RestaurantFinderCore.Helpers.DBConnect>();

// list the Data object according, this should be easily organized :)
builder.Services.AddScoped<RestaurantFinderCore.Data.RestaurantDB>();
builder.Services.AddScoped<UserDB>();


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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=MainPage}/{id?}");

app.Run();
