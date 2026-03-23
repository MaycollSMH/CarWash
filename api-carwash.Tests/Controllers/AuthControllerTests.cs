using CarWash.Api.Common.Dtos.Auth;
using CarWash.Api.Controllers;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CarWash.Api.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<ITokenService> _tokenService = new();
    private readonly ApplicationDbContext _context;

    public AuthControllerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationDbContext(options);

        // Seed roles
        _context.Roles.AddRange(
            new Role { Id = 0, Name = "Admin" },
            new Role { Id = 1, Name = "Usuario" }
        );
        _context.SaveChanges();
    }

    private AuthController CreateController()
    {
        return new AuthController(_context, _tokenService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public async Task Login_ValidUsername_ReturnsToken()
    {
        // Arrange
        var password = "Password123!";
        var user = new User
        {
            Username = "testuser",
            Email = "test@test.com",
            PasswordHash = "AQAAAAIAAYagAAAAEP...", // This won't work with actual hasher, but we can set it
            RoleId = 0
        };
        
        // Use actual hasher to set password
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _tokenService.Setup(s => s.CreateToken(It.IsAny<User>())).Returns("fake-token");

        var controller = CreateController();
        var loginDto = new LoginDto { UsernameOrEmail = "testuser", Password = password };

        // Act
        var result = await controller.Login(loginDto);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<LoginResponseDto>().Subject;
        response.Token.Should().Be("fake-token");
        response.Username.Should().Be("testuser");
    }

    [Fact]
    public async Task Login_ValidEmail_ReturnsToken()
    {
        // Arrange
        var password = "Password123!";
        var user = new User { Username = "testuser", Email = "test@test.com" };
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _tokenService.Setup(s => s.CreateToken(It.IsAny<User>())).Returns("fake-token");

        var controller = CreateController();
        var loginDto = new LoginDto { UsernameOrEmail = "test@test.com", Password = password };

        // Act
        var result = await controller.Login(loginDto);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        // Arrange
        var user = new User { Username = "testuser", Email = "test@test.com" };
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, "CorrectPassword");

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var controller = CreateController();
        var loginDto = new LoginDto { UsernameOrEmail = "testuser", Password = "WrongPassword" };

        // Act
        var result = await controller.Login(loginDto);

        // Assert
        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Register_NewUser_ReturnsOk()
    {
        // Arrange
        var controller = CreateController();
        var registerDto = new RegisterDto 
        { 
            Username = "newuser", 
            Email = "new@test.com", 
            Password = "Password123!" 
        };

        // Act
        var result = await controller.Register(registerDto);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        _context.Users.Should().Contain(u => u.Username == "newuser");
    }

    [Fact]
    public async Task Register_DuplicateUsername_ReturnsBadRequest()
    {
        // Arrange
        _context.Users.Add(new User { Username = "existing", Email = "other@test.com" });
        await _context.SaveChangesAsync();

        var controller = CreateController();
        var registerDto = new RegisterDto { Username = "existing", Email = "new@test.com", Password = "P1" };

        // Act
        var result = await controller.Register(registerDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }
}
