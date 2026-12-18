using Clinic.API.Models.DTOs.Recipes;
using Clinic.API.Models.Entities;
using Clinic.API.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Tests;

public class RecipeServiceTests
{
    private static CreateRecipeRequest CreateRequest(int patientId,int medicamentId) => new()
    { Date=DateTime.Today, PatientId=patientId, MedicamentId=medicamentId, Exec=" 2x1 ", MedText=" Take after meal " };

    [Fact]
    public async Task GetAllAsync_NonAdminReturnsOnlyOwnRecipes()
    {
        using var db=new TestDbFactory(); await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        var d1=await db.AddDoctorAsync("u1"); var d2=await db.AddDoctorAsync("u2");
        var p1=await db.AddPatientAsync("u1"); var p2=await db.AddPatientAsync("u2");
        var med=await db.AddMedicamentAsync("Aspirin");
        db.Context.Recipes.AddRange(Make(p1.Id,d1.Id,med.Id,"u1"),Make(p2.Id,d2.Id,med.Id,"u2")); await db.Context.SaveChangesAsync();
        var result=await new RecipeService(db.Context).GetAllAsync("u1",false);
        Assert.Single(result); Assert.Equal(p1.Id,result[0].PatientId);
    }

    [Fact]
    public async Task GetAllAsync_AdminReturnsAllRecipes()
    {
        using var db=new TestDbFactory(); await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        var d1=await db.AddDoctorAsync("u1"); var d2=await db.AddDoctorAsync("u2");
        var p1=await db.AddPatientAsync("u1"); var p2=await db.AddPatientAsync("u2"); var med=await db.AddMedicamentAsync("Aspirin");
        db.Context.Recipes.AddRange(Make(p1.Id,d1.Id,med.Id,"u1"),Make(p2.Id,d2.Id,med.Id,"u2")); await db.Context.SaveChangesAsync();
        Assert.Equal(2,(await new RecipeService(db.Context).GetAllAsync("admin",true)).Count);
    }

    [Fact]
    public async Task CreateAsync_AssignsDoctorsIdAndTrimsText()
    {
        using var db=new TestDbFactory(); await db.AddUserAsync("u1");
        var doctor=await db.AddDoctorAsync("u1"); var patient=await db.AddPatientAsync("u1"); var med=await db.AddMedicamentAsync("Aspirin");
        var result=await new RecipeService(db.Context).CreateAsync(CreateRequest(patient.Id,med.Id),"u1");
        Assert.NotNull(result); Assert.Equal(doctor.Id,result!.DoctorId); Assert.Equal("2x1",result.Exec); Assert.Equal("Take after meal",result.MedText);
    }

    [Fact]
    public async Task CreateAsync_ReturnsNullWhenPatientBelongsToAnotherUser()
    {
        using var db=new TestDbFactory(); await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        await db.AddDoctorAsync("u1"); var patient=await db.AddPatientAsync("u2"); var med=await db.AddMedicamentAsync("Aspirin");
        Assert.Null(await new RecipeService(db.Context).CreateAsync(CreateRequest(patient.Id,med.Id),"u1"));
    }

    [Fact]
    public async Task CreateAsync_ReturnsNullWhenDoctorMissing()
    {
        using var db=new TestDbFactory(); await db.AddUserAsync("u1");
        var patient=await db.AddPatientAsync("u1"); var med=await db.AddMedicamentAsync("Aspirin");
        Assert.Null(await new RecipeService(db.Context).CreateAsync(CreateRequest(patient.Id,med.Id),"u1"));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullForOtherOwner()
    {
        using var db=new TestDbFactory(); await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        var d=await db.AddDoctorAsync("u2"); var p=await db.AddPatientAsync("u2"); var med=await db.AddMedicamentAsync("Aspirin");
        var entity=Make(p.Id,d.Id,med.Id,"u2"); db.Context.Recipes.Add(entity); await db.Context.SaveChangesAsync();
        Assert.Null(await new RecipeService(db.Context).GetByIdAsync(entity.Id,"u1",false));
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNullForOtherOwnersRecipe()
    {
        using var db=new TestDbFactory(); await db.AddUserAsync("u1"); await db.AddUserAsync("u2");
        var d=await db.AddDoctorAsync("u2"); var p=await db.AddPatientAsync("u2"); var med=await db.AddMedicamentAsync("Aspirin");
        var entity=Make(p.Id,d.Id,med.Id,"u2"); db.Context.Recipes.Add(entity); await db.Context.SaveChangesAsync();
        var request=new UpdateRecipeRequest { Date=DateTime.Today,PatientId=p.Id,MedicamentId=med.Id,Exec="1x1",MedText="Updated" };
        Assert.Null(await new RecipeService(db.Context).UpdateAsync(entity.Id,request,"u1"));
    }

    [Fact]
    public async Task DeleteAsync_AdminCanDeleteAnyRecipe()
    {
        using var db=new TestDbFactory(); await db.AddUserAsync("u1");
        var d=await db.AddDoctorAsync("u1"); var p=await db.AddPatientAsync("u1"); var med=await db.AddMedicamentAsync("Aspirin");
        var entity=Make(p.Id,d.Id,med.Id,"u1"); db.Context.Recipes.Add(entity); await db.Context.SaveChangesAsync();
        Assert.True(await new RecipeService(db.Context).DeleteAsync(entity.Id,"admin",true));
        Assert.Empty(await db.Context.Recipes.ToListAsync());
    }

    private static Recipe Make(int patientId,int doctorId,int medicamentId,string ownerId) => new()
    { Date=DateTime.Today,PatientId=patientId,DoctorId=doctorId,MedicamentId=medicamentId,Exec="1x1",MedText="Take",OwnerId=ownerId };
}
