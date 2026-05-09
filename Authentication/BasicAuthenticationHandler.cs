using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VaultCore.Data;

public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly ApplicationDbContext _context;
    public BasicAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ApplicationDbContext context) : base(options, logger, encoder)
    {
        _context = context;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if(!Request.Headers.ContainsKey("Authorization")) return await Task.FromResult(AuthenticateResult.NoResult());

        var authHeader = Request.Headers["Authorization"].ToString();
        if(!authHeader.StartsWith("Basic " , StringComparison.OrdinalIgnoreCase)) return await Task.FromResult(AuthenticateResult.Fail("Unkown scheme"));


        var encodeCredentials = authHeader["Basic ".Length..];
        var decodeCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodeCredentials ));
        
        var input = decodeCredentials.Split(":");

        var user = await _context.Users.FirstOrDefaultAsync(u =>
            u.FullName == input[0] &&
            u.Email == input[1] &&
            u.PhoneNumber == input[2] &&
            u.NationalId == input[3]
        );

        if(user == null)
        {
            return AuthenticateResult.Fail("Invalid credentials");
        }


        var idnetity = new ClaimsIdentity(new Claim[]{
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, input[0])
        }, "Basic");

        var principal = new ClaimsPrincipal(idnetity);
        var ticket = new AuthenticationTicket(principal, "Basic");
        return await Task.FromResult(AuthenticateResult.Success(ticket));
    }
}