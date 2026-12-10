using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SBRS.Application;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Common.Settings;
using SBRS.Authorization;
using SBRS.Cookies;
using SBRS.Infrastructure;
using SBRS.Middleware;
using SBRS.Services;
using SBRS.Swagger;
using System.Text;

namespace SBRS
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppDI(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddApplicationDI()
                    .AddInfrastructureDI(configuration);
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUser, CurrentUser>();
            services.AddScoped<IClientTypeResolver, ClientTypeResolver>();

            // HttpOnly refresh-token cookie for web clients (section "RefreshCookie", all values optional)
            services.Configure<RefreshCookieSettings>(configuration.GetSection(RefreshCookieSettings.SectionName));
            services.AddScoped<IRefreshCookieService, RefreshCookieService>();
            var jwt = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
             ?? throw new InvalidOperationException("The 'Jwt' settings section is missing.");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
       .AddJwtBearer(options =>
       {
           options.TokenValidationParameters = new TokenValidationParameters
           {
               ValidateIssuer = true,
               ValidIssuer = jwt.Issuer,
               ValidateAudience = true,
               ValidAudience = jwt.Audience,
               ValidateIssuerSigningKey = true,
               IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
               ValidateLifetime = true,
               ClockSkew = TimeSpan.Zero
           };

           // Authentication middleware failures must use the same ProblemDetails shape
           // as the exceptions handled by GlobalExceptionHandler.
           options.Events = new JwtBearerEvents
           {
               OnChallenge = context =>
               {
                   context.HandleResponse();
                   return WriteProblemAsync(context.HttpContext, StatusCodes.Status401Unauthorized,
                       "Unauthorized", "A valid access token is required.");
               },
               OnForbidden = context =>
               {
                   return WriteProblemAsync(context.HttpContext, StatusCodes.Status403Forbidden,
                       "Forbidden", "You do not have permission to perform this action.");
               }
           };
       });

            services.AddAuthorization(Policies.Configure);

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "SBRS API", Version = "v1" });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Paste the access token only, without the 'Bearer ' prefix."
                });

                // new in Swashbuckle 10: the requirement is a callback that receives the document
                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });

                options.OperationFilter<ClientTypeHeaderFilter>();

                // Controllers/contracts carry XML docs (e.g. the beneficiary search contract).
                var xmlPath = Path.Combine(
                    AppContext.BaseDirectory,
                    $"{typeof(DependencyInjection).Assembly.GetName().Name}.xml");
                if (File.Exists(xmlPath))
                    options.IncludeXmlComments(xmlPath);
            });

            return services;
        }

        private static Task WriteProblemAsync(HttpContext context, int status, string title, string detail) =>
            Results.Problem(statusCode: status, title: title, detail: detail,
                instance: context.Request.Path).ExecuteAsync(context);
    }
}
