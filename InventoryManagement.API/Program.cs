using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Factory;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Middleware;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Models.DTOs.Categories;
using InventoryManagement.API.Rules;
using InventoryManagement.API.Services;
using InventoryManagement.API.Updaters;
using InventoryManagement.API.Validators;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Reflection;
using Microsoft.IdentityModel.Tokens.Experimental;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using InventoryManagement.API.Models.DTOs;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Interfaces.Auth;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

// Register ALL validators in the assembly
builder.Services.AddValidatorsFromAssemblyContaining<ProductCreateDTOValidator>();//FluenValidation registration

builder.Services.AddValidatorsFromAssemblyContaining<RegisterViewModelValidator>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p =>
        p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("InventoryConnection"))); //PostgreSQL DB Registration
builder.Services.AddDbContext<UsersDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ClientsConnection"))); //UsersDbContext registration

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    options.Password.RequiredLength = 8;
}).AddEntityFrameworkStores<UsersDbContext>();

var jwt = builder.Configuration.GetSection("Jwt");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        { 
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"])),
        };
     });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

builder.Services.AddSingleton<IMessageCatalog, MessageCatalog>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantContext, TenantContext>();

builder.Services.AddScoped<IValidator<CategoryUpdateDTO>, CategoryUpdateDTOValidator>();
builder.Services.AddScoped<IValidator<ProductUpdateDTO>, ProductUpdateDTOValidator>();
builder.Services.AddScoped<IValidator<AttributeDefinitionUpdateDTO>, AttributeDefinitionUpdateDTOValidator>();
builder.Services.AddScoped<IValidator<RegisterViewModel>, RegisterViewModelValidator>();

builder.Services.AddScoped<ICategoryRules, CategoryRules>(); 
builder.Services.AddScoped<IProductTypeRules, ProductTypeRules>();
builder.Services.AddScoped<IProductRules, ProductRules>();
builder.Services.AddScoped<IAttributeDefinitionRules, AttributeDefinitionRules>();
builder.Services.AddScoped<IAttributeValueRules, AttributeValueRules>();

builder.Services.AddScoped<IAttributeValueBuilder, AttributeValueBuilder>();
builder.Services.AddScoped<IProductFactory, ProductFactory>();
builder.Services.AddScoped<ICategoryFactory, CategoryFactory>();
builder.Services.AddScoped<IProductTypeFactory, ProductTypeFactory>();
builder.Services.AddScoped<IAttributeDefinitionFactory, AttributeDefinitionFactory>();

builder.Services.AddScoped<IAttributeDefinitionUpdater, AttributeDefinitionUpdater>();
builder.Services.AddScoped<IProductUpdater, ProductUpdater>();
builder.Services.AddScoped<ICategoryUpdater, CategoryUpdater>();
builder.Services.AddScoped<IProductTypeUpdater, ProductTypeUpdater>();

builder.Services.AddScoped<ServiceHelpers>();
builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductTypeService, ProductTypeService>();
builder.Services.AddScoped<IAttributeDefinitionService, AttributeDefinitionService>();
builder.Services.AddScoped<IAttributeValueService, AttributeValueService>();
builder.Services.AddScoped<AttributeSynchronizer>();

var app = builder.Build();

//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//    db.Database.Migrate();
//}

using (var scope = app.Services.CreateScope())
{
    await RoleSeeder.SeedAsync(scope.ServiceProvider);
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
