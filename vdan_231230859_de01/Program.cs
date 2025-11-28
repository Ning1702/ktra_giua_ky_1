using Microsoft.EntityFrameworkCore;
using vdan_231230859_de01.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<vdanContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("vdanContext") ?? throw new InvalidOperationException("Connection string 'vdanContext' not found.")));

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
    pattern: "{controller=vdanHome}/{action=vdanIndex}/{id?}");

app.Run();
