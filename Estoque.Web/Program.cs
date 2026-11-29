using Estoque.Data;
using Estoque.Domain;
using Estoque.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<EstoqueContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Estoque")));
builder.Services.AddScoped<IRepository<Categoria>, Repository<Categoria>>();
builder.Services.AddScoped<IRepository<Eletrodomestico>, EletrodomesticoRepository>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<EletrodomesticoService>();

var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
