using CarWash.Api.Models;
using CarWash.Api.Repositories;
using CarWash.Api.Tests.Repositories;

namespace CarWash.Api.Tests.Repositories;

public class UserRepositoryTests : RepositoryTestBase
{
    private Role CreateRole(int id, string name) => new() { Id = id, Name = name };

    [Fact]
    public async Task AddAsync_PersistsUser()
    {
        // Arrange
        var role = CreateRole(1, "User");
        Context.Roles.Add(role);
        await Context.SaveChangesAsync();

        var repo = new UserRepository(Context);
        var user = new User
        {
            Username = "test",
            Email = "test@test.com",
            PasswordHash = "hash",
            RoleId = 1
        };

        // Act
        await repo.AddAsync(user);

        // Assert
        user.Id.Should().BeGreaterThan(0);
        Context.Users.Should().Contain(u => u.Username == "test");
    }

    [Fact]
    public async Task GetAllAsync_IncludesRole()
    {
        // Arrange
        var role = CreateRole(0, "Admin");
        Context.Roles.Add(role);
        Context.Users.Add(new User 
        { 
            Username = "admin", 
            Email = "a@t.com", 
            PasswordHash = "h", 
            RoleId = 0 
        });
        await Context.SaveChangesAsync();

        var repo = new UserRepository(Context);

        // Act
        var users = await repo.GetAllAsync();

        // Assert
        users.Should().ContainSingle();
        users.First().Role.Should().NotBeNull();
        users.First().Role.Name.Should().Be("Admin");
    }

    [Fact]
    public async Task GetByUsernameAsync_ReturnsCorrectUser()
    {
        // Arrange
        var role = CreateRole(1, "User");
        Context.Roles.Add(role);
        Context.Users.Add(new User { Username = "findme", Email = "f@t.com", PasswordHash = "h", RoleId = 1 });
        await Context.SaveChangesAsync();

        var repo = new UserRepository(Context);

        // Act
        var user = await repo.GetByUsernameAsync("findme");

        // Assert
        user.Should().NotBeNull();
        user!.Username.Should().Be("findme");
    }

    [Fact]
    public async Task DeleteAsync_RemovesUser()
    {
        // Arrange
        var role = CreateRole(1, "User");
        Context.Roles.Add(role);
        var user = new User { Username = "del", Email = "d@t.com", PasswordHash = "h", RoleId = 1 };
        Context.Users.Add(user);
        await Context.SaveChangesAsync();

        var repo = new UserRepository(Context);

        // Act
        await repo.DeleteAsync(user.Id);

        // Assert
        Context.Users.Should().NotContain(u => u.Username == "del");
    }
}
