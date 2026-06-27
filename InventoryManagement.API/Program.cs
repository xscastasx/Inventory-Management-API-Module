using FluentValidation;
using InventoryManagement.API.Data;
using InventoryManagement.API.Factory;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Middleware;
using InventoryManagement.API.Rules;
using InventoryManagement.API.Services;
using InventoryManagement.API.Updaters;
using InventoryManagement.API.Validators;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

// Register ALL validators in the assembly
builder.Services.AddValidatorsFromAssemblyContaining<ProductCreateDTOValidator>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p =>
        p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<ICategoryRules, CategoryRules>();
builder.Services.AddSingleton<IProductTypeRules, ProductTypeRules>();
builder.Services.AddSingleton<IProductRules, ProductRules>();

builder.Services.AddScoped<IAttributeValueBuilder, AttributeValueBuilder>();
builder.Services.AddScoped<IProductFactory, ProductFactory>();
builder.Services.AddScoped<ICategoryFactory, CategoryFactory>();
builder.Services.AddScoped<IProductTypeFactory, ProductTypeFactory>();
builder.Services.AddScoped<IAttributeDefinitionFactory, AttributeDefinitionFactory>();

builder.Services.AddScoped<IAttributeDefinitionUpdater, AttributeDefinitionUpdater>();

builder.Services.AddScoped<ServiceHelpers>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductTypeService, ProductTypeService>();
builder.Services.AddScoped<IAttributeDefinitionService, AttributeDefinitionService>();
builder.Services.AddScoped<IAttributeValueService, AttributeValueService>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseCors("AllowAll");

app.MapOpenApi();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();

app.UseAuthorization();
app.MapControllers();

app.Run();
