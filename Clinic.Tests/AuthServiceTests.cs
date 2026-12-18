using Clinic.API.Data;
using Clinic.API.Models.Entities;
using Clinic.API.Services.Implementations;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Clinic.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_ReturnsNullWhenEmailDoesNotExist()
    {
        using var db = new TestDbFactory();
        var store = new Mock<IUserStore<ApplicationUser>>();
        var userManager = new Mock<UserManager<ApplicationUser>>(
            store.Object,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            Mock.Of<ILogger<UserManager<ApplicationUser>>>());
        userManager.Setup(x => x.FindByEmailAsync("missing@clinic.bg"))
            .ReturnsAsync((ApplicationUser?)null);

        var configuration = new ConfigurationBuilder().Build();
        var service = new AuthService(userManager.Object, configuration, db.Context);
        var result = await service.LoginAsync(new Clinic.API.Models.DTOs.LoginRequest
        {
            Email = "missing@clinic.bg",
            Password = "Invalid123!"
        });

        Assert.Null(result);
        userManager.Verify(x => x.FindByEmailAsync("missing@clinic.bg"), Times.Once);
        userManager.Verify(x => x.CheckPasswordAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
    }
}
