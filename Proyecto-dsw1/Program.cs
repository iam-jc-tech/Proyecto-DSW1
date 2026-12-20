using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Proyecto_dsw1.Data;
using Proyecto_dsw1.Hubs;
using Proyecto_dsw1.Repositories;
using Proyecto_dsw1.Services;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONFIGURACIÓN MVC
// ==========================================

builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// ==========================================
// CONEXIÓN A SQL SERVER
// ==========================================

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

// ==========================================
// REPOSITORIOS
// ==========================================

builder.Services.AddScoped(
    typeof(IRepository<>),
    typeof(Repository<>));

// Repositorio con procedimientos almacenados (ADO.NET)
builder.Services.AddScoped<ProductoRepository>();

// Repositorio de los gráficos (Productos y Pedidos) con procedimientos almacenados
builder.Services.AddScoped<GraficoRepository>();

// ==========================================
// CHAT EN VIVO (SignalR + procedimientos almacenados)
// ==========================================

builder.Services.AddSignalR();
builder.Services.AddScoped<ChatRepository>();
builder.Services.AddScoped<ChatService>();

// ==========================================
// gRPC
// ==========================================

builder.Services.AddGrpc();

// ==========================================
// CORS = Orígenes permitidos
// ==========================================

builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyHeader()
            .AllowAnyMethod()
            .AllowAnyOrigin();
    })
);

// ==========================================
// SWAGGER (documentación de la API REST)
// ==========================================

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(config =>
{
    config.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "ProteccionTotal API"
    });
    // Evita conflictos de nombres entre clases con el mismo nombre
    config.CustomSchemaIds(t => t.FullName);
});

// ==========================================
// PROTECCIÓN ANTIFALSIFICACIÓN
// ==========================================

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});

// ==========================================
// AUTENTICACIÓN
// ==========================================

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Login";

        options.AccessDeniedPath = "/Home/AccesoDenegado";

        options.Cookie.Name = "ProteccionTotal.Auth";

        options.Cookie.HttpOnly = true;

        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

        options.Cookie.SameSite = SameSiteMode.Lax;

        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);

        options.SlidingExpiration = true;

        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = 401;
            }
            else
            {
                context.Response.Redirect(context.RedirectUri);
            }

            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = 403;
            }
            else
            {
                context.Response.Redirect(context.RedirectUri);
            }

            return Task.CompletedTask;
        };
    });

// ==========================================
// AUTORIZACIÓN
// ==========================================

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy =
        new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireRole("Administrador")
            .Build();
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ==========================================
// BASE DE DATOS: aplica las migraciones (tablas + procedimientos
// almacenados), crea el administrador inicial y carga datos de prueba
// si la base está vacía (Data/DbInitializer.cs y Data/DatosDePrueba.cs)
// ==========================================

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    var configuration = scope.ServiceProvider
        .GetRequiredService<IConfiguration>();

    await context.Database.MigrateAsync();

    await DbInitializer.InicializarAsync(
        context,
        configuration);
}

// ==========================================
// CONFIGURACIÓN DE LA APLICACIÓN
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    // Swagger disponible en /swagger (solo en desarrollo)
    app.UseSwagger();
    app.UseSwaggerUI(config =>
    {
        config.SwaggerEndpoint("/swagger/v1/swagger.json", "ProteccionTotal API v1");
    });
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseCors("AllowAll");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}");

// Servicio gRPC (usar https://localhost:7188 con HTTP/2)
app.MapGrpcService<ProductoGrpcService>();

// Chat en vivo (SignalR): el navegador se conecta a /chatHub
app.MapHub<ChatHub>("/chatHub");

app.Run();