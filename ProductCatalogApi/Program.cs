using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProductCatalogApi.Data;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

<<<<<<< HEAD
// register services
builder.Services.AddScoped<ProductCatalogApi.Services.IProductService, ProductCatalogApi.Services.ProductService>();
builder.Services.AddScoped<ProductCatalogApi.Services.ICategoryService, ProductCatalogApi.Services.CategoryService>();

=======
>>>>>>> 26fb1ebaa7fa07d6ac1e8e8436b80c253de6b25e
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();



if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => Results.Ok("ProductCatalogApi running"));

app.Run();
