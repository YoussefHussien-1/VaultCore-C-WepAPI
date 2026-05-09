using Microsoft.OpenApi.Models;
using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using VaultCore.Data;
using VaultCore.Interfaces;
using VaultCore.Models;
using VaultCore.Services;
using VaultCore.Validator;

var builder = WebApplication.CreateBuilder(args);

// 1. تسجيل الـ Validators
builder.Services.AddScoped<IValidator<User>, UserValidator>();
builder.Services.AddScoped<IValidator<Account>, AccountValidator>();
builder.Services.AddScoped<IValidator<Transaction>, TransactionValidator>();

builder.Services.AddControllers()
    .AddJsonOptions(options => {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// 2. إعداد الـ Authentication (مهم جداً التأكد من الاسم "Basic")
builder.Services.AddAuthentication("Basic")
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("Basic", null);

builder.Services.AddValidation();
builder.Services.AddMemoryCache();

// 3. إعدادات الـ Swagger مع دعم الـ Basic Auth
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Basic", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Basic",
        In = ParameterLocation.Header,
        Description = "FullName:Email:Phone:NationalId"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Basic" }
            },
            new string[] {}
        }
    });
});
builder.Services.AddOpenApi();

// 4. تسجيل الـ Services
builder.Services.AddScoped<INotificationService, NotificationServices>();
builder.Services.AddScoped<IAccountService, AccountService>();

// 5. ربط الداتابيز
var connectionString = builder.Configuration.GetConnectionString("VaultCoreConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseSqlServer(connectionString));

var app = builder.Build(); 

// --- ترتيب الـ Middleware (مهم جداً يا يوسف) ---

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// الترتيب هنا "حياة أو موت" للكود:
app.UseAuthentication(); // 1. لازم السيرفر يفتش الأول (البواب يشتغل)
app.UseAuthorization();  // 2. بعدين يقرر مسموح لك تخش الـ Controller ده ولا لأ

app.MapControllers();

app.Run();