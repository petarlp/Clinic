using Clinic.API.Models.Entities;
using Clinic.API.Models.DTOs.Medicaments;
using Clinic.API.Services.Implementations;

namespace Clinic.Tests;

public class MedicamentServiceTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsSortedMedicaments()
    {
        using var db = new TestDbFactory();
        db.Context.Medicaments.AddRange(new Medicament { Name = "Zeta" }, new Medicament { Name = "Alpha" });
        await db.Context.SaveChangesAsync();
        var result = await new MedicamentService(db.Context).GetAllAsync();
        Assert.Equal(new[] { "Alpha", "Zeta" }, result.Select(x => x.Name));
    }

    [Fact]
    public async Task CreateAsync_TrimsName()
    {
        using var db = new TestDbFactory();
        var result = await new MedicamentService(db.Context).CreateAsync(new CreateMedicamentRequest { Name = "  Aspirin  " });
        Assert.Equal("Aspirin", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullWhenMissing()
    {
        using var db = new TestDbFactory();
        Assert.Null(await new MedicamentService(db.Context).GetByIdAsync(999));
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNullWhenMissing()
    {
        using var db = new TestDbFactory();
        Assert.Null(await new MedicamentService(db.Context).UpdateAsync(999, new UpdateMedicamentRequest { Name = "New" }));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalseWhenMissing()
    {
        using var db = new TestDbFactory();
        Assert.False(await new MedicamentService(db.Context).DeleteAsync(999));
    }

    [Fact]
    public async Task GetPagedAsync_FiltersByName()
    {
        using var db = new TestDbFactory();
        db.Context.Medicaments.AddRange(new Medicament { Name = "Aspirin" }, new Medicament { Name = "Paracetamol" });
        await db.Context.SaveChangesAsync();
        var result = await new MedicamentService(db.Context).GetPagedAsync(1, 10, "asp");
        Assert.Single(result.Items); Assert.Equal("Aspirin", result.Items[0].Name);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task GetPagedAsync_ClampsPageAndPageSize()
    {
        using var db = new TestDbFactory();
        var result = await new MedicamentService(db.Context).GetPagedAsync(0, 500 , null);
        Assert.Equal(1, result.Page); Assert.Equal(100, result.PageSize);
    }
}
