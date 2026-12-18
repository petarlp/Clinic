using Clinic.API.Models.DTOs.Mkbs;
using Clinic.API.Services.Implementations;

namespace Clinic.Tests;

public class MkbServiceTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsAllOrderedByCode()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1");
        await db.AddMkbAsync("u1", "Z99", "Zed"); await db.AddMkbAsync("u1", "A00", "Alpha");
        var result = await new MkbService(db.Context).GetAllAsync();
        Assert.Equal(new[] { "A00", "Z99" }, result.Select(x => x.Code));
    }

    [Fact]
    public async Task GetPagedAsync_FiltersByCodeOrText()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1");
        await db.AddMkbAsync("u1", "A00", "Cholera"); await db.AddMkbAsync("u1", "B00", "Herpes");
        var result = await new MkbService(db.Context).GetPagedAsync(1, 10, "chol");
        Assert.Single(result.Items); Assert.Equal("A00", result.Items[0].Code);
    }

    [Fact]
    public async Task CreateAsync_TrimsValuesAndSetsOwner()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1");
        var result = await new MkbService(db.Context).CreateAsync(new CreateMkbRequest { Code = " A00 ", Text = " Diagnosis " }, "u1");
        Assert.Equal("A00", result.Code); Assert.Equal("Diagnosis", result.Text);
        Assert.Equal("u1", db.Context.Mkbs.Single().OwnerId);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullWhenMissing()
    {
        using var db = new TestDbFactory();
        Assert.Null(await new MkbService(db.Context).GetByIdAsync(999, "u1"));
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNullWhenMissing()
    {
        using var db = new TestDbFactory();
        Assert.Null(await new MkbService(db.Context).UpdateAsync(999, new UpdateMkbRequest { Code = "C00", Text = "Text" }, "u1"));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalseWhenMissing()
    {
        using var db = new TestDbFactory();
        Assert.False(await new MkbService(db.Context).DeleteAsync(999, "u1"));
    }
}
