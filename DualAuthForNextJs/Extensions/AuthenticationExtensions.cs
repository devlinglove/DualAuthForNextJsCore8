using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AppIdentity.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddDualCookieJwtExtension(
            this IServiceCollection services, IConfiguration _config)
        {
            services.AddAuthentication(
                 options =>
                 {
                     options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                     options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                     //options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                     //options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                 })
                 //.AddPolicyScheme("DualScheme", "JWT-Cookie", options =>
                 //{
                 //    options.ForwardDefaultSelector = context =>
                 //    {
                 //        string authorizationHeader = context.Request.Headers["Authorization"];
                 //        return !string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer ")
                 //            ? JwtBearerDefaults.AuthenticationScheme
                 //            : CookieAuthenticationDefaults.AuthenticationScheme;
                 //    };
                 //})
                 .AddCookieAuthExtension()
                 .AddJwtAuthExtension(_config);
                 
            return services;
        }
        public static AuthenticationBuilder AddCookieAuthExtension(
            this AuthenticationBuilder builder)
        {
            return builder.AddCookie(options =>
            {
                //options.Cookie.Path = "api/account/login";   
                options.Cookie.Name = "RFUM";
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.None;
                options.Cookie.HttpOnly = true;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                options.SlidingExpiration = true;
                options.Events = new CookieAuthenticationEvents
                {
                    OnRedirectToLogin = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    },
                    OnRedirectToAccessDenied = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    }
                };
            });
        }

        public static AuthenticationBuilder AddJwtAuthExtension(
            this AuthenticationBuilder builder, IConfiguration _config)
        {


            return builder.AddJwtBearer(options =>
            {
                var jwtIssuer = _config.GetSection("Token:Issuer").Get<string>();
                var jwtKey = _config.GetSection("Token:Key").Get<string>();

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidateAudience = true,
                    ValidAudience = "my-api-audience",
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtKey))
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // 1. Check if the token exists in the Cookie's claims
                        var tokenClaim = context.HttpContext.User.FindFirst("access_token");
                        var user = context.HttpContext.User;
                        // 2. Alternatively, if you just want to grab it from a raw cookie string:
                        //context.Token = context.Request.Cookies["RFUM"];

                        //Bearer token check 
                        //string authorizationHeader = context.Request.Headers["Authorization"];

                        if (tokenClaim != null)
                        {
                            context.Token = tokenClaim.Value;
                        }
                        return Task.CompletedTask;
                    },
                    // Add these to find the exact failure point:
                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine($"Auth FAILED: {context.Exception.Message}");
                        return Task.CompletedTask;
                    },

                    OnTokenValidated = context =>
                    {
                        Console.WriteLine("Token VALIDATED successfully");
                        return Task.CompletedTask;
                    },

                    OnChallenge = context =>
                    {
                        Console.WriteLine($"Challenge triggered: {context.Error} - {context.ErrorDescription}");
                        return Task.CompletedTask;
                    }
                };

            });                
        }
    }
}
