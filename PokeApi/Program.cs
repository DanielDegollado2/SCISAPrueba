using OfficeOpenXml;
using PokeApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Añadir diferentes servicios
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<PokeApiService>(client =>
{
    var baseUrl = builder.Configuration["ApiSettings:BaseUrl"];
    client.BaseAddress = new Uri(baseUrl);
});
builder.Services.AddScoped<ExcelService>();
builder.Services.AddScoped<EmailService>();

ExcelPackage.License.SetNonCommercialPersonal("PokeApi");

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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
