using System.Text;
using AutoMapper;
using EmpleateRD.Application.Mappers;
using EmpleateRD.Application.Seed;
using EmpleateRD.Application.Services.Abstraction;
using EmpleateRD.Application.Services.Implementation;
using EmpleateRD.Application.Validators;
using EmpleateRD.Domain.Entities;
using EmpleateRD.Infrastructure.Data;
using EmpleateRD.Infrastructure.Repositories.Abstraction;
using EmpleateRD.Infrastructure.Repositories.Implementation;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// =====================
// DB
// =====================
builder.Services.AddDbContext<EmpleateContext>(op =>
    op.UseSqlite(builder.Configuration.GetConnectionString("EmpleateConnection"))
);

// =====================
// Identity
// =====================
builder.Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<EmpleateContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddHttpContextAccessor();

// =====================
// JWT
// =====================
builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            ),
            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = async context =>
            {
                context.Response.StatusCode = 401;
                
                 await context.Response.WriteAsJsonAsync(new
                 {
                     status = 401,
                     message = "Token inválido o expirado"
                 });
            },
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = 401;
                await context.Response.WriteAsJsonAsync(new 
                {
                    status = 401,
                    message = "No autenticado"
                });
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;

                await context.Response.WriteAsJsonAsync(new
                {
                    status = 403,
                    message = "No autorizado"
                });
            }
        };
    });

// =====================
// FluentValidation
// =====================
builder.Services.AddValidatorsFromAssembly(
    typeof(AssemblyReference).Assembly
);

builder.Services.AddScoped<ICandidateRepository, CandidateRepository>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICandidateService, CandidateService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();




var mapperConfig = new MapperConfiguration(
    cfg =>
    {
        cfg.AddProfile<CandidateMapper>();
        cfg.AddProfile<CompanyMapper>();
        cfg.AddProfile<JobMapper>();
    },
    builder.Services.BuildServiceProvider()
        .GetRequiredService<ILoggerFactory>()
);

IMapper mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);
// =====================
// Controllers
// =====================
builder.Services.AddControllers();

// =====================
// Swagger (SOLO Swashbuckle)
// =====================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EmpleateRD API",
        Version = "v1"
    });
});

// =====================
// CORS
// =====================
builder.Services.AddCors(options =>
{
    options.AddPolicy("newPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// =====================
// Middleware
// =====================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await RoleSeed.SeedRolesAsync(services);
}

app.UseHttpsRedirection();

app.UseCors("newPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
