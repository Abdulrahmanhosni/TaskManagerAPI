using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TaskManagerAPI.Data;
using TaskManagerAPI.DTOs.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TaskManagerAPI.Exceptions;
using TaskManagerAPI.Services;
using TaskManagerAPI.Settings;

public class AuthServiceTests
{
    private readonly AuthService _service;
    private readonly AppDbContext _context;

    public AuthServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        var jwt = Options.Create(new JwtSettings
        {
            Key = "this-is-a-test-key-with-more-than-32-characters",
            Issuer = "test",
            Audience = "test",
            ExpiryMinutes = 60
        });
        _service = new AuthService(_context, jwt);
    }

    [Fact]
    public async Task Register_NormalizesAndHashes()
    {
        var dto = new RegisterDto { Name = " Ali ", Email = " Ali@Test.com ", Password = "Pass123!" };

        await _service.RegisterAsync(dto);

        var user = await _context.Users.SingleAsync();
        Assert.Equal("ali@test.com", user.Email);
        Assert.Equal("Ali", user.Name);
        Assert.NotEqual("Pass123!", user.Password);
        Assert.True(BCrypt.Net.BCrypt.Verify("Pass123!", user.Password));
    }

    [Fact]
    public async Task Register_DuplicateEmail_ThrowsConflict()
    {
        await _service.RegisterAsync(new RegisterDto { Name = "Ali", Email = "ali@test.com", Password = "Pass123!" });
        var duplicate = new RegisterDto { Name = "Ali 2", Email = "ALI@test.com", Password = "Pass123!" };

        await Assert.ThrowsAsync<ConflictException>(() => _service.RegisterAsync(duplicate));

        Assert.Equal(1, await _context.Users.CountAsync());
    }

    [Fact]
    public async Task Login_WrongPassword_ThrowsUnauthorized()
    {
        await _service.RegisterAsync(new RegisterDto { Name = "Ali", Email = "ali@test.com", Password = "Pass123!" });
        var login = new LoginDto { Email = "ali@test.com", Password = "WrongPass" };

        var ex = await Assert.ThrowsAsync<UnauthorizedException>(() => _service.LoginAsync(login));

        Assert.Equal("Invalid email or password", ex.Message);
    }

    [Fact]
    public async Task Login_UnknownEmail_ThrowsSameMessage()
    {
        var login = new LoginDto { Email = "nobody@test.com", Password = "Pass123!" };

        var ex = await Assert.ThrowsAsync<UnauthorizedException>(() => _service.LoginAsync(login));

        Assert.Equal("Invalid email or password", ex.Message);
    }
    [Fact]
    public async Task Login_Token_ContainsUserId()
    {
        await _service.RegisterAsync(new RegisterDto { Name = "Ali", Email = "ali@test.com", Password = "Pass123!" });
        var user = await _context.Users.SingleAsync();

        var tokenString = await _service.LoginAsync(new LoginDto { Email = "ali@test.com", Password = "Pass123!" });

        var token = new JwtSecurityTokenHandler().ReadJwtToken(tokenString);
        var idClaim = token.Claims.First(c => c.Type == ClaimTypes.NameIdentifier);
        Assert.Equal(user.Id.ToString(), idClaim.Value);
    }
}