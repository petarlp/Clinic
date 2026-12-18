
using Clinic.API.Data;
using Clinic.API.Models.Entities;
using Clinic.API.Models.DTOs;
using Clinic.API.Services.Implementations;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Tests;

public class PatientServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;
    private readonly PatientService _service;

    public PatientServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        _service = new PatientService(_context);
    }

    private async Task CreateOwnerAsync(string id)
    {
        _context.Users.Add(new ApplicationUser
        {
            Id = id,
            UserName = id,
            NormalizedUserName = id.ToUpperInvariant(),
            Email = $"{id}@clinic.test",
            NormalizedEmail = $"{id.ToUpperInvariant()}@CLINIC.TEST",
            SecurityStamp = Guid.NewGuid().ToString()
        });

        await _context.SaveChangesAsync();
    }

    private async Task<Patient> CreatePatientAsync(
        string ownerId,
        string name = "Иван Иванов",
        string egn = "1234567890")
    {
        var patient = new Patient
        {
            Name = name,
            Egn = egn,
            PhoneNumber = "0888123456",
            Address = "София",
            OwnerId = ownerId
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        return patient;
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyPatientsOfOwner()
    {
        await CreateOwnerAsync("user1");
        await CreateOwnerAsync("user2");

        await CreatePatientAsync("user1", "Иван Иванов");
        await CreatePatientAsync("user2", "Петър Петров");

        var result = (await _service.GetAllAsync("user1")).ToList();

        Assert.Single(result);
        Assert.Equal("Иван Иванов", result[0].Name);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyList_WhenOwnerHasNoPatients()
    {
        await CreateOwnerAsync("user1");

        var result = await _service.GetAllAsync("user1");

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsPatient_WhenOwnerMatches()
    {
        await CreateOwnerAsync("user1");
        var patient = await CreatePatientAsync("user1");

        var result = await _service.GetByIdAsync(patient.Id, "user1");

        Assert.NotNull(result);
        Assert.Equal(patient.Id, result.Id);
        Assert.Equal("Иван Иванов", result.Name);
        Assert.Equal("1234567890", result.Egn);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenPatientBelongsToAnotherOwner()
    {
        await CreateOwnerAsync("user1");
        await CreateOwnerAsync("user2");

        var patient = await CreatePatientAsync("user1");

        var result = await _service.GetByIdAsync(patient.Id, "user2");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenPatientDoesNotExist()
    {
        await CreateOwnerAsync("user1");

        var result = await _service.GetByIdAsync(999, "user1");

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_CreatesPatientWithCorrectOwner()
    {
        await CreateOwnerAsync("user1");

        var request = new CreatePatientRequest
        {
            Name = "Мария Иванова",
            Egn = "9876543210",
            PhoneNumber = "0888999999",
            Address = "Варна"
        };

        var result = await _service.CreateAsync(request, "user1");

        Assert.True(result.Id > 0);
        Assert.Equal("Мария Иванова", result.Name);
        Assert.Equal("9876543210", result.Egn);

        var saved = await _context.Patients.FindAsync(result.Id);

        Assert.NotNull(saved);
        Assert.Equal("user1", saved.OwnerId);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesPatient_WhenOwnerMatches()
    {
        await CreateOwnerAsync("user1");
        var patient = await CreatePatientAsync("user1");

        var request = new UpdatePatientRequest
        {
            Name = "Ново име",
            Egn = "9876543210",
            PhoneNumber = "0899999999",
            Address = "Пловдив"
        };

        var result = await _service.UpdateAsync(
            patient.Id, request, "user1");

        Assert.NotNull(result);
        Assert.Equal("Ново име", result.Name);
        Assert.Equal("9876543210", result.Egn);
        Assert.Equal("0899999999", result.PhoneNumber);
        Assert.Equal("Пловдив", result.Address);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenOwnerDoesNotMatch()
    {
        await CreateOwnerAsync("user1");
        await CreateOwnerAsync("user2");

        var patient = await CreatePatientAsync("user1");

        var request = new UpdatePatientRequest
        {
            Name = "Опит за промяна",
            Egn = "9876543210"
        };

        var result = await _service.UpdateAsync(
            patient.Id, request, "user2");

        Assert.Null(result);

        var unchanged = await _context.Patients.FindAsync(patient.Id);
        Assert.Equal("Иван Иванов", unchanged!.Name);
    }

    [Fact]
    public async Task DeleteAsync_DeletesPatient_WhenOwnerMatches()
    {
        await CreateOwnerAsync("user1");
        var patient = await CreatePatientAsync("user1");

        var result = await _service.DeleteAsync(patient.Id, "user1");

        Assert.True(result);
        Assert.Null(await _context.Patients.FindAsync(patient.Id));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenOwnerDoesNotMatch()
    {
        await CreateOwnerAsync("user1");
        await CreateOwnerAsync("user2");

        var patient = await CreatePatientAsync("user1");

        var result = await _service.DeleteAsync(patient.Id, "user2");

        Assert.False(result);
        Assert.NotNull(await _context.Patients.FindAsync(patient.Id));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenPatientDoesNotExist()
    {
        await CreateOwnerAsync("user1");

        var result = await _service.DeleteAsync(999, "user1");

        Assert.False(result);
    }

    [Fact]
    public async Task CountAsync_ReturnsOnlyPatientsOfOwner()
    {
        await CreateOwnerAsync("user1");
        await CreateOwnerAsync("user2");

        await CreatePatientAsync("user1", "Пациент 1", "1111111111");
        await CreatePatientAsync("user1", "Пациент 2", "2222222222");
        await CreatePatientAsync("user2", "Пациент 3", "3333333333");

        var result = await _service.CountAsync("user1");

        Assert.Equal(2, result);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
