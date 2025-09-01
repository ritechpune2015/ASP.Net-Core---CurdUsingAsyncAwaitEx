using CurdUsingAsyncAwaitEx.Models;
using CurdUsingAsyncAwaitEx.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var con = builder.Configuration.GetConnectionString("scon");
builder.Services.AddDbContext<CompanyContext>(opt=>opt.UseSqlServer(con));
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IProduct, ProductRepo>();
var app = builder.Build();

app.MapDefaultControllerRoute();
app.Run();
