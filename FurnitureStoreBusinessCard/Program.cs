using FurnitureStoreBusinessCard.Extensions;
using Microsoft.AspNetCore.HttpOverrides;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog только как дополнительный логгер для файла
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Services.AddLogging(logging =>
{
    logging.ClearProviders();
    logging.AddConsole(); // стандартный вывод в консоль
    logging.AddSerilog(); // Serilog для файла
});

builder.Services.AddControllersWithViews();
builder.Services.AddFurnitureStoreServices(builder.Configuration);
builder.Services.AddFurnitureStoreAuthentication();

var app = builder.Build();

//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Error/Error");
//    app.UseHsts();
//}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles(); // Без этого ошибка на деплое

app.MapStaticAssets();
app.MapGet("/", () => Results.Redirect("/portfolio"));
app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action}/{id?}")
    .WithStaticAssets();

app.Run();