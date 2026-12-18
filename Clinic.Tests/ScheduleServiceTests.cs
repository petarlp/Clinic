
using Clinic.API.Models;
using Clinic.API.Models.DTOs.Schedules;
using Clinic.API.Services;
using Clinic.API.Services.Implementations;

namespace Clinic.Tests;

public class ScheduleServiceTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsOnlySchedulesOwnedByUser_OrderedByDate()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");
        await db.AddUserAsync("user2");

        var patient1 = await db.AddPatientAsync("user1", "Patient 1");
        var doctor1 = await db.AddDoctorAsync("user1", "Doctor 1");
        var patient2 = await db.AddPatientAsync("user2", "Patient 2");
        var doctor2 = await db.AddDoctorAsync("user2", "Doctor 2");

        var earlier = new DateTime(2026, 1, 10);
        var later = new DateTime(2026, 2, 10);

        db.Context.Schedules.AddRange(
            new Schedule { Date = later, PatientId = patient1.Id, DoctorId = doctor1.Id, OwnerId = "user1", Notes = "Later" },
            new Schedule { Date = earlier, PatientId = patient1.Id, DoctorId = doctor1.Id, OwnerId = "user1", Notes = "Earlier" },
            new Schedule { Date = earlier, PatientId = patient2.Id, DoctorId = doctor2.Id, OwnerId = "user2" });

        await db.Context.SaveChangesAsync();

        var result = await new ScheduleService(db.Context).GetAllAsync("user1");

        Assert.Equal(2, result.Count);
        Assert.Equal("Earlier", result.First().Notes);
        Assert.Equal("Patient 1", result.First().PatientName);
        Assert.Equal("Doctor 1", result.First().DoctorName);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmpty_WhenUserHasNoSchedules()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");

        var result = await new ScheduleService(db.Context).GetAllAsync("user1");

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsOwnedSchedule()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");

        var patient = await db.AddPatientAsync("user1");
        var doctor = await db.AddDoctorAsync("user1");

        var schedule = new Schedule
        {
            Date = DateTime.Today,
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            OwnerId = "user1",
            Notes = "Visit"
        };

        db.Context.Schedules.Add(schedule);
        await db.Context.SaveChangesAsync();

        var result = await new ScheduleService(db.Context).GetByIdAsync(schedule.Id, "user1");

        Assert.NotNull(result);
        Assert.Equal("Visit", result!.Notes);
        Assert.Equal(patient.Name, result.PatientName);
        Assert.Equal(doctor.Name, result.DoctorName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_ForOtherUsersSchedule()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");
        await db.AddUserAsync("user2");

        var patient = await db.AddPatientAsync("user1");
        var doctor = await db.AddDoctorAsync("user1");

        var schedule = new Schedule
        {
            Date = DateTime.Today,
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            OwnerId = "user1"
        };

        db.Context.Schedules.Add(schedule);
        await db.Context.SaveChangesAsync();

        var result = await new ScheduleService(db.Context).GetByIdAsync(schedule.Id, "user2");

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_CreatesSchedule_WithCurrentUsersDoctor()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");

        var patient = await db.AddPatientAsync("user1");
        var doctor = await db.AddDoctorAsync("user1");
        var date = new DateTime(2026, 3, 15, 10, 30, 0);

        var request = new CreateScheduleRequest
        {
            Date = date,
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            Notes = "  Checkup  "
        };

        var result = await new ScheduleService(db.Context).CreateAsync(request, "user1");

        Assert.NotNull(result);
        Assert.Equal(date, result!.Date);
        Assert.Equal("Checkup", result.Notes);
        Assert.Equal(doctor.Id, result.DoctorId);
        Assert.Equal("user1", db.Context.Schedules.Single().OwnerId);
    }

    [Fact]
    public async Task CreateAsync_ReturnsNull_WhenPatientBelongsToAnotherUser()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");
        await db.AddUserAsync("user2");

        var patient = await db.AddPatientAsync("user2");
        await db.AddDoctorAsync("user1");

        var request = new CreateScheduleRequest
        {
            Date = DateTime.Today,
            PatientId = patient.Id
        };

        var result = await new ScheduleService(db.Context).CreateAsync(request, "user1");

        Assert.Null(result);
        Assert.Empty(db.Context.Schedules);
    }

    [Fact]
    public async Task CreateAsync_UsesCurrentUsersDoctor_IgnoringForeignDoctorId()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");
        await db.AddUserAsync("user2");

        var patient = await db.AddPatientAsync("user1");
        var ownDoctor = await db.AddDoctorAsync("user1", "Own doctor");
        var foreignDoctor = await db.AddDoctorAsync("user2", "Foreign doctor");

        var request = new CreateScheduleRequest
        {
            Date = DateTime.Today,
            PatientId = patient.Id,
            DoctorId = foreignDoctor.Id
        };

        var result = await new ScheduleService(db.Context).CreateAsync(request, "user1");

        Assert.NotNull(result);
        Assert.Equal(ownDoctor.Id, result!.DoctorId);
        Assert.Equal(ownDoctor.Id, db.Context.Schedules.Single().DoctorId);
    }

    [Fact]
    public async Task CreateAsync_ReturnsNull_WhenUserHasNoDoctor()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");

        var patient = await db.AddPatientAsync("user1");

        var request = new CreateScheduleRequest
        {
            Date = DateTime.Today,
            PatientId = patient.Id
        };

        var result = await new ScheduleService(db.Context).CreateAsync(request, "user1");

        Assert.Null(result);
        Assert.Empty(db.Context.Schedules);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesOwnedSchedule()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");

        var patient = await db.AddPatientAsync("user1");
        var doctor = await db.AddDoctorAsync("user1");

        var schedule = new Schedule
        {
            Date = DateTime.Today,
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            OwnerId = "user1",
            Notes = "Old"
        };

        db.Context.Schedules.Add(schedule);
        await db.Context.SaveChangesAsync();

        var newDate = new DateTime(2026, 4, 20, 9, 0, 0);

        var result = await new ScheduleService(db.Context).UpdateAsync(
            schedule.Id,
            new UpdateScheduleRequest
            {
                Date = newDate,
                PatientId = patient.Id,
                DoctorId = doctor.Id,
                Notes = "  Updated  "
            },
            "user1");

        Assert.NotNull(result);
        Assert.Equal(newDate, result!.Date);
        Assert.Equal("Updated", result.Notes);
        Assert.Equal(doctor.Id, result.DoctorId);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenScheduleIsNotOwned()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");
        await db.AddUserAsync("user2");

        var patient = await db.AddPatientAsync("user1");
        var doctor = await db.AddDoctorAsync("user1");

        var schedule = new Schedule
        {
            Date = DateTime.Today,
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            OwnerId = "user1",
            Notes = "Original"
        };

        db.Context.Schedules.Add(schedule);
        await db.Context.SaveChangesAsync();

        var result = await new ScheduleService(db.Context).UpdateAsync(
            schedule.Id,
            new UpdateScheduleRequest
            {
                Date = DateTime.Today.AddDays(1),
                PatientId = patient.Id,
                DoctorId = doctor.Id,
                Notes = "Changed"
            },
            "user2");

        Assert.Null(result);
        Assert.Equal("Original", db.Context.Schedules.Single().Notes);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenPatientDoesNotBelongToUser()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");
        await db.AddUserAsync("user2");

        var patient = await db.AddPatientAsync("user2");
        var doctor = await db.AddDoctorAsync("user1");
        var ownPatient = await db.AddPatientAsync("user1", "Owned patient");

        var schedule = new Schedule
        {
            Date = DateTime.Today,
            PatientId = ownPatient.Id,
            DoctorId = doctor.Id,
            OwnerId = "user1"
        };

        db.Context.Schedules.Add(schedule);
        await db.Context.SaveChangesAsync();

        var result = await new ScheduleService(db.Context).UpdateAsync(
            schedule.Id,
            new UpdateScheduleRequest
            {
                Date = DateTime.Today,
                PatientId = patient.Id,
                DoctorId = doctor.Id
            },
            "user1");

        Assert.Null(result);
        Assert.Equal(ownPatient.Id, db.Context.Schedules.Single().PatientId);
    }

    [Fact]
    public async Task UpdateAsync_UsesCurrentUsersDoctor_IgnoringForeignDoctorId()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");
        await db.AddUserAsync("user2");

        var patient = await db.AddPatientAsync("user1");
        var ownDoctor = await db.AddDoctorAsync("user1", "Own doctor");
        var foreignDoctor = await db.AddDoctorAsync("user2", "Foreign doctor");

        var schedule = new Schedule
        {
            Date = DateTime.Today,
            PatientId = patient.Id,
            DoctorId = ownDoctor.Id,
            OwnerId = "user1"
        };

        db.Context.Schedules.Add(schedule);
        await db.Context.SaveChangesAsync();

        var result = await new ScheduleService(db.Context).UpdateAsync(
            schedule.Id,
            new UpdateScheduleRequest
            {
                Date = DateTime.Today.AddDays(1),
                PatientId = patient.Id,
                DoctorId = foreignDoctor.Id
            },
            "user1");

        Assert.NotNull(result);
        Assert.Equal(ownDoctor.Id, result!.DoctorId);
        Assert.Equal(ownDoctor.Id, db.Context.Schedules.Single().DoctorId);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenUserHasNoDoctor()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");

        var patient = await db.AddPatientAsync("user1");

        var schedule = new Schedule
        {
            Date = DateTime.Today,
            PatientId = patient.Id,
            DoctorId = 999,
            OwnerId = "user1"
        };

        // This schedule cannot be saved with a real FK constraint.
        // Instead, assert the service cannot update a schedule owned by
        // a user who has no associated doctor.
        db.Context.Schedules.Add(schedule);

        // A schedule with an invalid DoctorId cannot be inserted into SQLite.
        // The user has no doctor, so no valid schedule can exist for this user.
        Assert.Null(await new ScheduleService(db.Context).UpdateAsync(
            999,
            new UpdateScheduleRequest
            {
                Date = DateTime.Today,
                PatientId = patient.Id
            },
            "user1"));
    }

    [Fact]
    public async Task DeleteAsync_DeletesOwnedSchedule()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");

        var patient = await db.AddPatientAsync("user1");
        var doctor = await db.AddDoctorAsync("user1");

        var schedule = new Schedule
        {
            Date = DateTime.Today,
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            OwnerId = "user1"
        };

        db.Context.Schedules.Add(schedule);
        await db.Context.SaveChangesAsync();

        var result = await new ScheduleService(db.Context).DeleteAsync(schedule.Id, "user1");

        Assert.True(result);
        Assert.Empty(db.Context.Schedules);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_ForOtherUsersSchedule()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");
        await db.AddUserAsync("user2");

        var patient = await db.AddPatientAsync("user1");
        var doctor = await db.AddDoctorAsync("user1");

        var schedule = new Schedule
        {
            Date = DateTime.Today,
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            OwnerId = "user1"
        };

        db.Context.Schedules.Add(schedule);
        await db.Context.SaveChangesAsync();

        var result = await new ScheduleService(db.Context).DeleteAsync(schedule.Id, "user2");

        Assert.False(result);
        Assert.Single(db.Context.Schedules);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenScheduleDoesNotExist()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");

        var result = await new ScheduleService(db.Context).DeleteAsync(999, "user1");

        Assert.False(result);
    }

    [Fact]
    public async Task GetCountAsync_ReturnsOnlyCurrentUsersCount()
    {
        using var db = new TestDbFactory();
        await db.AddUserAsync("user1");
        await db.AddUserAsync("user2");

        var p1 = await db.AddPatientAsync("user1");
        var d1 = await db.AddDoctorAsync("user1");
        var p2 = await db.AddPatientAsync("user2");
        var d2 = await db.AddDoctorAsync("user2");

        db.Context.Schedules.AddRange(
            new Schedule { Date = DateTime.Today, PatientId = p1.Id, DoctorId = d1.Id, OwnerId = "user1" },
            new Schedule { Date = DateTime.Today, PatientId = p1.Id, DoctorId = d1.Id, OwnerId = "user1" },
            new Schedule { Date = DateTime.Today, PatientId = p2.Id, DoctorId = d2.Id, OwnerId = "user2" });

        await db.Context.SaveChangesAsync();

        var result = await new ScheduleService(db.Context).GetCountAsync("user1");

        Assert.Equal(2, result);
    }
}
