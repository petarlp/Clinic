using Clinic.API.Models.DTOs.AmbulatoryLists;
using Clinic.API.Models.Entities;
using Clinic.API.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Tests;

public class AmbulatoryListServiceTests
{
    private static CreateAmbulatoryListRequest Request(int patientId, int mkbId) => new()
    {
        Date = new DateTime(2026, 12, 18), PatientId = patientId, MkbId = mkbId,
        MainDiagnose = " Diagnosis ", MedHistory = " History ", ObjState = " State ",
        MedResearch = " Research ", Teraphy = " Therapy "
    };

    [Fact]
    public async Task GetAllAsync_NonAdminReturnsOnlyOwnRecords()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        var d1 = await db.AddDoctorAsync("u1"); var d2 = await db.AddDoctorAsync("u2");
        var p1 = await db.AddPatientAsync("u1"); var p2 = await db.AddPatientAsync("u2");
        var m1 = await db.AddMkbAsync("u1"); var m2 = await db.AddMkbAsync("u2", "B00", "Other");
        db.Context.AmbulatoryLists.AddRange(
            Make(p1.Id, d1.Id, m1.Id, "u1"), Make(p2.Id, d2.Id, m2.Id, "u2"));
        await db.Context.SaveChangesAsync();
        var result = await new AmbulatoryListService(db.Context).GetAllAsync("u1", false);
        Assert.Single(result); Assert.Equal(p1.Id, result[0].PatientId);
    }

    [Fact]
    public async Task GetAllAsync_AdminReturnsAllRecords()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        var d1 = await db.AddDoctorAsync("u1"); var d2 = await db.AddDoctorAsync("u2");
        var p1 = await db.AddPatientAsync("u1"); var p2 = await db.AddPatientAsync("u2");
        var m1 = await db.AddMkbAsync("u1"); var m2 = await db.AddMkbAsync("u2", "B00", "Other");
        db.Context.AmbulatoryLists.AddRange(Make(p1.Id,d1.Id,m1.Id,"u1"), Make(p2.Id,d2.Id,m2.Id,"u2"));
        await db.Context.SaveChangesAsync();
        Assert.Equal(2, (await new AmbulatoryListService(db.Context).GetAllAsync("admin", true)).Count);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullForOtherOwner()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        var d = await db.AddDoctorAsync("u2"); var p = await db.AddPatientAsync("u2"); var m = await db.AddMkbAsync("u2");
        var entity = Make(p.Id,d.Id,m.Id,"u2"); db.Context.AmbulatoryLists.Add(entity); await db.Context.SaveChangesAsync();
        Assert.Null(await new AmbulatoryListService(db.Context).GetByIdAsync(entity.Id,"u1",false));
    }

    [Fact]
    public async Task CreateAsync_AssignsCurrentDoctorsIdAndTrimsText()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1");
        var doctor = await db.AddDoctorAsync("u1"); var patient = await db.AddPatientAsync("u1"); var mkb = await db.AddMkbAsync("u1");
        var result = await new AmbulatoryListService(db.Context).CreateAsync(Request(patient.Id,mkb.Id),"u1");
        Assert.NotNull(result); Assert.Equal(doctor.Id,result!.DoctorId); Assert.Equal("Diagnosis",result.MainDiagnose);
    }

    [Fact]
    public async Task CreateAsync_ReturnsNullWhenDoctorMissing()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1");
        var patient = await db.AddPatientAsync("u1"); var mkb = await db.AddMkbAsync("u1");
        Assert.Null(await new AmbulatoryListService(db.Context).CreateAsync(Request(patient.Id,mkb.Id),"u1"));
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNullForRecordOwnedByAnotherUser()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        var d = await db.AddDoctorAsync("u2"); var p = await db.AddPatientAsync("u2"); var m = await db.AddMkbAsync("u2");
        var entity = Make(p.Id,d.Id,m.Id,"u2"); db.Context.AmbulatoryLists.Add(entity); await db.Context.SaveChangesAsync();
        var req = new UpdateAmbulatoryListRequest { Date=DateTime.Today, PatientId=p.Id, MkbId=m.Id, MainDiagnose="x", MedHistory="x", ObjState="x", MedResearch="x", Teraphy="x" };
        Assert.Null(await new AmbulatoryListService(db.Context).UpdateAsync(entity.Id,req,"u1"));
    }

    [Fact]
    public async Task DeleteAsync_AdminCanDeleteAnotherOwnersRecord()
    {
        using var db = new TestDbFactory(); await db.AddUserAsync("u1");
        var d = await db.AddDoctorAsync("u1"); var p = await db.AddPatientAsync("u1"); var m = await db.AddMkbAsync("u1");
        var entity=Make(p.Id,d.Id,m.Id,"u1"); db.Context.AmbulatoryLists.Add(entity); await db.Context.SaveChangesAsync();
        Assert.True(await new AmbulatoryListService(db.Context).DeleteAsync(entity.Id,"admin",true));
        Assert.Empty(await db.Context.AmbulatoryLists.ToListAsync());
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalseWhenMissing()
    {
        using var db = new TestDbFactory();
        Assert.False(await new AmbulatoryListService(db.Context).DeleteAsync(999,"u1",false));
    }

    private static AmbulatoryList Make(int patientId,int doctorId,int mkbId,string ownerId) => new()
    {
        Date=DateTime.Today, PatientId=patientId, DoctorId=doctorId, MkbId=mkbId,
        MainDiagnose="Diagnosis", MedHistory="History", ObjState="State", MedResearch="Research", Teraphy="Therapy", OwnerId=ownerId
    };
}
