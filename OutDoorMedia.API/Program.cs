//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.

//builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();



using OutDoorMedia.API.Services;
using Hangfire;
using Microsoft.OpenApi.Models;
using OutDoorMedia.API.Helpers;
using OutDoorMedia.API.Service;
using OutDoorMedia.Repository.Container;
using OutDoorMedia.Repository.Factory;
using OutDoorMedia.Repository.Repositories.Interfaces;
using OutDoorMedia.Repository.Repositories.Repository;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);



AppDomain.CurrentDomain.FirstChanceException += (sender, e) =>
{
    if (e.Exception is ReflectionTypeLoadException rtl)
    {
        Console.WriteLine("===== ReflectionTypeLoadException =====");
        foreach (var ex in rtl.LoaderExceptions)
        {
            Console.WriteLine(ex.GetType().FullName);
            Console.WriteLine(ex.Message);
            Console.WriteLine("----------------------------------");
        }
    }
};


// Controllers
builder.Services.AddControllers();

// 🔥 SINGLE LINE — SAME AS ECLIP
builder.Services.AddCustomContainer(builder.Configuration);

// Swagger
//builder.Services.AddOpenApi();
// ✅ Add Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo
//    {
//        Title = "OutDoorMedia API",
//        Version = "v1"
//    });
//});

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

//builder.Services.AddOpenApi();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

// 🆕 --- START: Updated Swagger Section ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "OutDoorMedia API",
        Version = "v1",
        Description = "API documentation for OutDoorMedia project"
    });

    // 🆕 Added Swagger JWT Authorization Configuration
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter 'Bearer {your token}' below.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
// 🆕 --- END: Updated Swagger Section ---

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        policyBuilder => policyBuilder.AllowAnyOrigin()
                                      .AllowAnyMethod()
                                      .AllowAnyHeader());
});

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddScoped<CommonFileUploadService>();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddSingleton<ErrorLog>();
builder.Services.AddHttpClient();

// Hangfire
builder.Services.AddHangfire(x =>
    x.UseSqlServerStorage(
        builder.Configuration.GetConnectionString("DBconnectionOutDoorMedia")
    ));

builder.Services.AddHangfireServer();

// Firebase
builder.Services.AddScoped<FirebaseAccessTokenService>();
builder.Services.AddScoped<FirebaseNotificationService>();


builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<JobRunner>();

var app = builder.Build();

//// ✅ Swagger middleware
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "OutDoorMedia API v1");
//        c.RoutePrefix = string.Empty; // Optional: Swagger UI at root
//    });
//}

app.UseStaticFiles();
app.UseRouting();
app.UseHangfireDashboard();

// 🧩 Modified: Enable Swagger in all environments (simplified)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Out Door Media API v1");
    c.RoutePrefix = string.Empty;
});

app.UseCors("AllowAllOrigins");
app.UseHttpsRedirection();
app.UseSession(); 
app.UseAuthorization();
try
{
    app.MapControllers();
}
catch (ReflectionTypeLoadException ex)
{
    foreach (var loaderEx in ex.LoaderExceptions)
    {
        Console.WriteLine(loaderEx?.Message);
        Console.WriteLine(loaderEx?.StackTrace);
    }
    throw;
}
try
{
    using var scope = app.Services.CreateScope();
    var ns = scope.ServiceProvider.GetRequiredService<NotificationService>();
    Console.WriteLine("✅ NotificationService resolved OK");
}
catch (Exception ex)
{
    Console.WriteLine("❌ DI ERROR: " + ex.ToString());
}

app.Run();

