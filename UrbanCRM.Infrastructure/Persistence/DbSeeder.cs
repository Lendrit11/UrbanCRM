using Microsoft.EntityFrameworkCore;
using UrbanCRM.Domain.Entities;
using UrbanCRM.Domain.Enums;

namespace UrbanCRM.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.StaffUsers.AnyAsync())
            return;

        var admin = new StaffUser
        {
            Id = Guid.NewGuid(),
            FullName = "Admin Urban",
            Email = "admin@urbancrm.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = StaffRole.Admin
        };

        var staff1 = new StaffUser
        {
            Id = Guid.NewGuid(),
            FullName = "Arta Krasniqi",
            Email = "arta@urbancrm.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Staff123!"),
            Role = StaffRole.Staff
        };

        var staff2 = new StaffUser
        {
            Id = Guid.NewGuid(),
            FullName = "Driton Berisha",
            Email = "driton@urbancrm.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Staff123!"),
            Role = StaffRole.Staff
        };

        context.StaffUsers.AddRange(admin, staff1, staff2);

        var biz1 = new Business
        {
            Id = Guid.NewGuid(),
            Name = "AgroKosova SH.P.K.",
            Category = "Bujqësi",
            City = "Pejë",
            Phone = "+383 44 100 200",
            Email = "info@agrokosova-demo.local",
            Notes = "Biznes i interesuar për grante makinerish bujqësore.",
            CreatedAt = DateTime.UtcNow.AddDays(-10)
        };

        var biz2 = new Business
        {
            Id = Guid.NewGuid(),
            Name = "TechPulse Solutions",
            Category = "Teknologji",
            City = "Prishtinë",
            Phone = "+383 49 300 400",
            Email = "hello@techpulse-demo.local",
            Notes = "Kërkon konsulencë për digjitalizim dhe eksport.",
            CreatedAt = DateTime.UtcNow.AddDays(-7)
        };

        var biz3 = new Business
        {
            Id = Guid.NewGuid(),
            Name = "Buka e Gërmisë",
            Category = "Prodhimtari / Ushqim",
            City = "Prishtinë",
            Phone = "+383 44 500 600",
            Email = "kontakt@buka-demo.local",
            Notes = "Interesim për pajisje të reja prodhimi.",
            CreatedAt = DateTime.UtcNow.AddDays(-3)
        };

        context.Businesses.AddRange(biz1, biz2, biz3);

        context.Contacts.AddRange(
            new Contact
            {
                Id = Guid.NewGuid(),
                BusinessId = biz1.Id,
                FullName = "Besnik Gashi",
                JobTitle = "Drejtor",
                Email = "besnik@agrokosova-demo.local",
                Phone = "+383 44 100 201"
            },
            new Contact
            {
                Id = Guid.NewGuid(),
                BusinessId = biz2.Id,
                FullName = "Elira Hoxha",
                JobTitle = "Menaxhere Projektesh",
                Email = "elira@techpulse-demo.local",
                Phone = "+383 49 300 401"
            }
        );

        context.Leads.AddRange(
            new Lead
            {
                Id = Guid.NewGuid(),
                BusinessId = biz1.Id,
                Title = "Aplikim për grant pajisjesh bujqësore",
                Source = LeadSource.Referral,
                Stage = LeadStage.Qualified,
                Notes = "Ka dokumentacionin bazë gati.",
                CreatedAt = DateTime.UtcNow.AddDays(-8)
            },
            new Lead
            {
                Id = Guid.NewGuid(),
                BusinessId = biz2.Id,
                Title = "Konsulencë për eksport shërbimesh IT",
                Source = LeadSource.Website,
                Stage = LeadStage.New,
                Notes = "Dërgoi formularin nga faqja.",
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            }
        );

        context.Communications.AddRange(
            new Communication
            {
                Id = Guid.NewGuid(),
                BusinessId = biz1.Id,
                Channel = CommunicationChannel.Phone,
                OccurredAt = DateTime.UtcNow.AddDays(-6),
                Description = "Telefonatë hyrëse për t'u informuar rreth afateve të granteve.",
                CreatedByStaffId = staff1.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-6)
            },
            new Communication
            {
                Id = Guid.NewGuid(),
                BusinessId = biz2.Id,
                Channel = CommunicationChannel.Email,
                OccurredAt = DateTime.UtcNow.AddDays(-4),
                Description = "U dërgua email me listën fillestare të shërbimeve të konsulencës.",
                CreatedByStaffId = admin.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-4)
            }
        );

        context.Activities.AddRange(
            new Activity
            {
                Id = Guid.NewGuid(),
                BusinessId = biz1.Id,
                Title = "Cakto takim për verifikimin e dokumenteve",
                DueDate = DateTime.UtcNow.AddDays(3),
                Status = ActivityStatus.Open,
                Notes = "Takim në zyrë ose online.",
                AssignedToStaffId = staff1.Id
            },
            new Activity
            {
                Id = Guid.NewGuid(),
                BusinessId = biz2.Id,
                Title = "Telefonatë ndjekëse (follow-up)",
                DueDate = DateTime.UtcNow.AddDays(2),
                Status = ActivityStatus.InProgress,
                Notes = "Kontrollo nëse e kanë pranuar ofertën.",
                AssignedToStaffId = staff2.Id
            }
        );

        context.GrantCalls.AddRange(
            new GrantCall
            {
                Id = Guid.NewGuid(),
                Title = "Grant për Modernizimin e Pajisjeve Bujqësore 2027 (Demo)",
                Funder = "Ministria e Bujqësisë (Shembull)",
                Deadline = DateTime.UtcNow.AddDays(45),
                Status = GrantStatus.Open,
                Summary = "Mbështetje financiare për fermerë dhe biznese agrobiznesi për blerjen e makinerive.",
                IsSample = true
            },
            new GrantCall
            {
                Id = Guid.NewGuid(),
                Title = "Fond për Digjitalizim dhe Eksport të NVM-ve (Demo)",
                Funder = "KIESA / Fond Shembull",
                Deadline = DateTime.UtcNow.AddDays(30),
                Status = GrantStatus.Open,
                Summary = "Subvencionim për zhvillimin e platformave digjitale dhe certifikimeve ndërkombëtare.",
                IsSample = true
            }
        );

        await context.SaveChangesAsync();
    }
}