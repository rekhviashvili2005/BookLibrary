using BookLibrary.Components;
using MudBlazor.Services;
using BookLibrary.Data;
using BookLibrary.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//MudBlazor
builder.Services.AddMudServices();

//data
var dbConnectionString = builder.Configuration.GetConnectionString("BookDbConnectionString");
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(dbConnectionString));


builder.Services.AddScoped<IBookService, BookService>();







var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
