using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OnlineLessons.Application.Abstractions;
using OnlineLessons.Application.Models;

namespace OnlineLessons.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IOptions<JwtOptions> _jwtOptions;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IOptions<JwtOptions> jwtOptions)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtOptions = jwtOptions;
    }

    public async Task<IdentityOperationResult> RegisterUserAsync(string email, string password, string displayName, CancellationToken cancellationToken)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = email.Trim().ToLowerInvariant(),
            UserName = email.Trim().ToLowerInvariant(),
            DisplayName = displayName.Trim()
        };

        var identityResult = await _userManager.CreateAsync(user, password).ConfigureAwait(false);

        if (!identityResult.Succeeded)
        {
            return IdentityOperationResult.Failure(identityResult.Errors.Select(error => error.Description));
        }

        return IdentityOperationResult.Success(user.Id);
    }

    public async Task<IdentityOperationResult> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _userManager.FindByEmailAsync(normalizedEmail).ConfigureAwait(false);

        if (user is null)
        {
            return IdentityOperationResult.Failure(new[] { "Invalid credentials." });
        }

        var passwordCheck = await _signInManager.CheckPasswordSignInAsync(user, password, false).ConfigureAwait(false);

        if (!passwordCheck.Succeeded)
        {
            return IdentityOperationResult.Failure(new[] { "Invalid credentials." });
        }

        var roles = await _userManager.GetRolesAsync(user).ConfigureAwait(false);

        return IdentityOperationResult.Success(user.Id, roles);
    }

    public Task<string> GenerateAccessTokenAsync(Guid userId, string email, IEnumerable<string> roles, CancellationToken cancellationToken)
    {
        var options = _jwtOptions.Value;

        if (string.IsNullOrWhiteSpace(options.Key))
        {
            throw new InvalidOperationException("JWT signing key is not configured.");
        }

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (roles is not null)
        {
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        }

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(options.ExpiryMinutes <= 0 ? 60 : options.ExpiryMinutes),
            signingCredentials: credentials);

        var tokenHandler = new JwtSecurityTokenHandler();
        return Task.FromResult(tokenHandler.WriteToken(token));
    }
}
