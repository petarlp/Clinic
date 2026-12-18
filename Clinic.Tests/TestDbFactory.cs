using Clinic.API.Data;
using Clinic.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Tests;

public sealed class TestDbFactory : IDisposable
{
    private readonly Microsoft.Data.Sqlite.SqliteConnection _connection;
    public ApplicationDbContext Context { get; }

    public TestDbFactory()
    {
        _connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection).Options;
        Context = new ApplicationDbContext(options);
        Context.Database.EnsureCreated();
    }

    public async Task<ApplicationUser> AddUserAsync(string id)
    {
        var user = new ApplicationUser { Id = id, UserName = id + "@clinic.bg", Email = id + "@clinic.bg", NormalizedUserName = (id + "@clinic.bg").ToUpperInvariant(), NormalizedEmail = (id + "@clinic.bg").ToUpperInvariant(), FirstName = id, LastName = "Test", SecurityStamp = Guid.NewGuid().ToString() };
        Context.Users.Add(user);
        await Context.SaveChangesAsync();
        return user;
    }

    public async Task<Doctor> AddDoctorAsync(string ownerId, string name = "Test Doctor")
    {
        var doctor = new Doctor { Name = name, Uin = "1234567890", CodSpec = "01", Address = "Sofia", OwnerId = ownerId };
        Context.Doctors.Add(doctor);
        await Context.SaveChangesAsync();
        return doctor;
    }

    public async Task<Patient> AddPatientAsync(string ownerId, string name = "Test Patient")
    {
        var patient = new Patient { Name = name, Egn = "8001010000", OwnerId = ownerId };
        Context.Patients.Add(patient);
        await Context.SaveChangesAsync();
        return patient;
    }

    public async Task<Medicament> AddMedicamentAsync(string name = "Test Medicament")
    {
        var medicament = new Medicament { Name = name };
        Context.Medicaments.Add(medicament);
        await Context.SaveChangesAsync();
        return medicament;
    }

    public async Task<Mkb> AddMkbAsync(string ownerId, string code = "A00", string text = "Test diagnosis")
    {
        var mkb = new Mkb { Code = code, Text = text, OwnerId = ownerId };
        Context.Mkbs.Add(mkb);
        await Context.SaveChangesAsync();
        return mkb;
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
