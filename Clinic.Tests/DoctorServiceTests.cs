using Clinic.API.Models.DTOs.Doctors;
using Clinic.API.Services;

namespace Clinic.Tests;

public class DoctorServiceTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsOnlyDoctorsOfOwner()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        await db.AddDoctorAsync("u1", "Doctor 1"); await db.AddDoctorAsync("u2", "Doctor 2");
        var result = await new DoctorService(db.Context).GetAllAsync("u1");
        Assert.Single(result); Assert.Equal("Doctor 1", result[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullForAnotherOwner()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        var doctor = await db.AddDoctorAsync("u2");
        Assert.Null(await new DoctorService(db.Context).GetByIdAsync(doctor.Id, "u1"));
    }

    [Fact]
    public async Task CreateAsync_SavesDoctorForOwner()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1");
        var request = new CreateDoctorRequest { Name = "New Doctor", Uin = "111", CodSpec = "02", Address = "Varna" };
        var result = await new DoctorService(db.Context).CreateAsync(request, "u1");
        Assert.Equal("New Doctor", result.Name);
        Assert.Equal("u1", db.Context.Doctors.Single().OwnerId);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesOwnedDoctor()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1");
        var doctor = await db.AddDoctorAsync("u1");
        var result = await new DoctorService(db.Context).UpdateAsync(doctor.Id, new UpdateDoctorRequest { Name = "Updated", Uin = "222", CodSpec = "03", Address = "Plovdiv" }, "u1");
        Assert.Equal("Updated", result!.Name);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalseForAnotherOwner()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        var doctor = await db.AddDoctorAsync("u2");
        Assert.False(await new DoctorService(db.Context).DeleteAsync(doctor.Id, "u1"));
        Assert.Single(db.Context.Doctors);
    }
}
