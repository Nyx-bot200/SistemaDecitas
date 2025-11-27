<<<<<<< HEAD
using Microsoft.EntityFrameworkCore;
using SistemaDecitas.Data;
using SistemaDecitas.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("EXADB")));


builder.Services.AddScoped<ICitasRepository, CitaRepository>();
builder.Services.AddScoped<IMedicacionRepository, MedicacionRepository>();
// Add services to the container.

=======
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
>>>>>>> dfdb5cf8fb2cdd347578bbb7ee2a53bd3a93d57a
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
