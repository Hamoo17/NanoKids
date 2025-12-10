using System.Globalization;
using Microsoft.AspNetCore.Http;

namespace NanoKids.Api.Middleware;

/// <summary>
/// Middleware to set culture based on Accept-Language header
/// </summary>
public class LocalizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string[] _supportedCultures = { "en", "ar" };

    public LocalizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check for Accept-Language header
        var acceptLanguage = context.Request.Headers["Accept-Language"].ToString();
        
        // Default to English
        var culture = "en";

        if (!string.IsNullOrWhiteSpace(acceptLanguage))
        {
            // Parse Accept-Language header (e.g., "ar-SA,ar;q=0.9,en;q=0.8")
            var languages = acceptLanguage.Split(',')
                .Select(l => l.Split(';')[0].Trim())
                .ToList();

            // Find first supported language
            foreach (var lang in languages)
            {
                var langCode = lang.Split('-')[0]; // Get language code without region
                if (_supportedCultures.Contains(langCode))
                {
                    culture = langCode;
                    break;
                }
            }
        }

        // Set culture for the current request
        var cultureInfo = new CultureInfo(culture);
        CultureInfo.CurrentCulture = cultureInfo;
        CultureInfo.CurrentUICulture = cultureInfo;

        await _next(context);
    }
}

/// <summary>
/// Extension method to add localization middleware
/// </summary>
public static class LocalizationMiddlewareExtensions
{
    public static IApplicationBuilder UseNanoKidsLocalization(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<LocalizationMiddleware>();
    }
}
