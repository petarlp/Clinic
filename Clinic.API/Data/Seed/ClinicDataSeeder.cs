
using Clinic.API.Data;
using Clinic.API.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Clinic.API.Data.Seed;

public static class ClinicDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var provider = scope.ServiceProvider;

        var context = provider.GetRequiredService<ApplicationDbContext>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = provider.GetRequiredService<IConfiguration>();

        // 1. Проверка за администратора
        var adminEmail = configuration["AdminSeed:Email"];

        if (string.IsNullOrWhiteSpace(adminEmail))
            throw new InvalidOperationException("Липсва AdminSeed:Email.");

        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin == null)
            throw new InvalidOperationException("Администраторът не е намерен.");

        // 2. Данни за петте лекари
        var doctorPassword = configuration["DoctorSeed:Password"];

        if (string.IsNullOrWhiteSpace(doctorPassword))
            throw new InvalidOperationException("Липсва DoctorSeed:Password.");

        var doctorsData = new[]
        {
            new
            {
                Email = "doctor1@clinic.bg",
                FirstName = "Иван",
                LastName = "Петров",
                Uin = "DEMO-UIN-0001",
                CodSpec = "GP",
                Address = "Варна"
            },
            new
            {
                Email = "doctor2@clinic.bg",
                FirstName = "Мария",
                LastName = "Иванова",
                Uin = "DEMO-UIN-0002",
                CodSpec = "CARD",
                Address = "Варна"
            },
            new
            {
                Email = "doctor3@clinic.bg",
                FirstName = "Георги",
                LastName = "Димитров",
                Uin = "DEMO-UIN-0003",
                CodSpec = "PED",
                Address = "Добрич"
            },
            new
            {
                Email = "doctor4@clinic.bg",
                FirstName = "Елена",
                LastName = "Георгиева",
                Uin = "DEMO-UIN-0004",
                CodSpec = "DERM",
                Address = "Шумен"
            },
            new
            {
                Email = "doctor5@clinic.bg",
                FirstName = "Петър",
                LastName = "Стоянов",
                Uin = "DEMO-UIN-0005",
                CodSpec = "NEURO",
                Address = "Варна"
            }
        };

        var doctorOwnerIds = new List<string>();

        foreach (var item in doctorsData)
        {
            var user = await userManager.FindByEmailAsync(item.Email);

            // Създаване на потребител
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = item.Email,
                    Email = item.Email,
                    EmailConfirmed = true,
                    FirstName = item.FirstName,
                    LastName = item.LastName
                };

                var createResult = await userManager.CreateAsync(
                    user, doctorPassword);

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Грешка при създаване на {item.Email}: " +
                        string.Join(", ",
                            createResult.Errors.Select(e => e.Description)));
                }
            }

            // Гарантиране на роля User
            if (!await userManager.IsInRoleAsync(user, "User"))
            {
                var roleResult = await userManager.AddToRoleAsync(user, "User");

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Грешка при задаване на роля за {item.Email}: " +
                        string.Join(", ",
                            roleResult.Errors.Select(e => e.Description)));
                }
            }

            // Създаване на лекарски профил, ако липсва
            var doctorExists = await context.Doctors
                .AnyAsync(d => d.OwnerId == user.Id);

            if (!doctorExists)
            {
                context.Doctors.Add(new Doctor
                {
                    Name = $"{item.FirstName} {item.LastName}",
                    Uin = item.Uin,
                    CodSpec = item.CodSpec,
                    Address = item.Address,
                    OwnerId = user.Id
                });
            }

            doctorOwnerIds.Add(user.Id);
        }

        await context.SaveChangesAsync();

        // 3. МКБ справочник
        var mkbData = new[]
        {
            ("E11", "Захарен диабет тип 2"),
            ("E10", "Захарен диабет тип 1"),
            ("I10", "Есенциална (първична) хипертония"),
            ("I25.1", "Атеросклеротична болест на сърцето"),
            ("J06.9", "Остра инфекция на горните дихателни пътища"),
            ("J20.9", "Остър бронхит"),
            ("J45.9", "Астма, неуточнена"),
            ("K21.9", "Гастроезофагеален рефлукс"),
            ("M54.5", "Болка в кръста"),
            ("E78.5", "Хиперлипидемия, неуточнена"),
            ("N39.0", "Инфекция на пикочните пътища"),
            ("R51", "Главоболие"),
            ("J02.9", "Остър фарингит"),
            ("K29.7", "Гастрит, неуточнен"),
            ("M17.9", "Гонартроза, неуточнена")
        };

        foreach (var item in mkbData)
        {
            bool exists = await context.Mkbs
                .AnyAsync(m => m.Code == item.Item1);

            if (!exists)
            {
                context.Mkbs.Add(new Mkb
                {
                    Code = item.Item1,
                    Text = item.Item2,
                    OwnerId = admin.Id
                });
            }
        }

        // 4. Медикаменти
        var medicamentData = new[]
        {
            "Paracetamol",
            "Ibuprofen",
            "Amoxicillin",
            "Metformin",
            "Amlodipine",
            "Bisoprolol",
            "Omeprazole",
            "Atorvastatin",
            "Enalapril",
            "Losartan",
            "Pantoprazole",
            "Cetirizine",
            "Loratadine",
            "Azithromycin",
            "Salbutamol"
        };

        foreach (var name in medicamentData)
        {
            bool exists = await context.Medicaments
                .AnyAsync(m => m.Name == name);

            if (!exists)
            {
                context.Medicaments.Add(new Medicament
                {
                    Name = name
                });
            }
        }

        // 5. Примерни пациенти - по пет за всеки лекар

        // 5. Примерни пациенти - по 10 различни за всеки лекар
        var patientData = new[]
                {
            ("Анна Николова", "0888100001", "Варна"),
            ("Димитър Христов", "0888100002", "Варна"),
            ("Ралица Тодорова", "0888100003", "Добрич"),
            ("Николай Василев", "0888100004", "Шумен"),
            ("Силвия Костова", "0888100005", "Варна"),
            ("Борислав Ангелов", "0888100006", "Балчик"),
            ("Десислава Маринова", "0888100007", "Варна"),
            ("Калоян Петров", "0888100008", "Добрич"),
            ("Милена Георгиева", "0888100009", "Шумен"),
            ("Стефан Димов", "0888100010", "Варна"),

            ("Виктория Иванова", "0888100011", "Варна"),
            ("Христо Стоянов", "0888100012", "Добрич"),
            ("Габриела Пенева", "0888100013", "Шумен"),
            ("Мартин Илиев", "0888100014", "Варна"),
            ("Цветелина Донева", "0888100015", "Балчик"),
            ("Александър Павлов", "0888100016", "Варна"),
            ("Надежда Кирова", "0888100017", "Добрич"),
            ("Пламен Симеонов", "0888100018", "Шумен"),
            ("Теодора Христова", "0888100019", "Варна"),
            ("Васил Колев", "0888100020", "Варна"),

            ("Йорданка Петрова", "0888100021", "Добрич"),
            ("Кирил Димитров", "0888100022", "Варна"),
            ("Росица Николова", "0888100023", "Шумен"),
            ("Тодор Георгиев", "0888100024", "Балчик"),
            ("Емилия Василева", "0888100025", "Варна"),
            ("Даниел Костов", "0888100026", "Добрич"),
            ("Валентина Ангелова", "0888100027", "Шумен"),
            ("Михаил Маринов", "0888100028", "Варна"),
            ("Светлана Илиева", "0888100029", "Балчик"),
            ("Румен Тодоров", "0888100030", "Варна"),

            ("Илияна Стоянова", "0888100031", "Шумен"),
            ("Божидар Николов", "0888100032", "Варна"),
            ("Мая Христова", "0888100033", "Добрич"),
            ("Кристиян Петров", "0888100034", "Балчик"),
            ("Петя Димова", "0888100035", "Варна"),
            ("Ангел Борисов", "0888100036", "Шумен"),
            ("Лилия Костова", "0888100037", "Добрич"),
            ("Симеон Василев", "0888100038", "Варна"),
            ("Нели Маринова", "0888100039", "Балчик"),
            ("Радослав Илиев", "0888100040", "Варна"),

            ("Зорница Павлова", "0888100041", "Варна"),
            ("Антон Кирилов", "0888100042", "Добрич"),
            ("Искра Симеонова", "0888100043", "Шумен"),
            ("Владимир Дончев", "0888100044", "Варна"),
            ("Маргарита Колева", "0888100045", "Балчик"),
            ("Любомир Ангелов", "0888100046", "Добрич"),
            ("Снежана Пенева", "0888100047", "Варна"),
            ("Росен Христов", "0888100048", "Шумен"),
            ("Яна Георгиева", "0888100049", "Балчик"),
            ("Никола Стоянов", "0888100050", "Варна")
        };

        for (int doctorIndex = 0;
             doctorIndex < doctorOwnerIds.Count;
             doctorIndex++)
        {
            var ownerId = doctorOwnerIds[doctorIndex];

            for (int patientIndex = 0;
                 patientIndex < 10;
                 patientIndex++)
            {
                var item = patientData[doctorIndex * 10 + patientIndex];

                // Уникално тестово ЕГН
                var egn = (9000000001L +
                    doctorIndex * 10L +
                    patientIndex).ToString();

                bool exists = await context.Patients.AnyAsync(p =>
                    p.OwnerId == ownerId && p.Egn == egn);

                if (!exists)
                {
                    context.Patients.Add(new Patient
                    {
                        Name = item.Item1,
                        Egn = egn,
                        PhoneNumber = item.Item2,
                        Address = item.Item3,
                        OwnerId = ownerId
                    });
                }
            }
        }
       

        // Записване на всички начални данни
        await context.SaveChangesAsync();
    }
}
