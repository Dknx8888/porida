using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Porida.Api.Data;

namespace Porida.Api.Features.GuestSessions;

public sealed class GuestSessionCookieEvents(
    PoridaDbContext dbContext) : CookieAuthenticationEvents
{
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        if (context.Principal?.GuestSessionId is not { } guestSessionId)
        {
            await RejectSessionAsync(context);
            return;
        }
        
        var isActive = await dbContext.GuestSessions
            .AnyAsync(gs => 
                gs.Id == guestSessionId && 
                gs.ExpiresAt > DateTimeOffset.UtcNow,
                context.HttpContext.RequestAborted);
        
        if (!isActive) await RejectSessionAsync(context);
    }

    private static async Task RejectSessionAsync(
        CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}