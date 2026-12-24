
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tazkara.Models;

namespace Tazkara.Data;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        const string organizerEmail =
            "organizer.demo@tazkara.example";

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        // =====================================
        // DEMONSTRATION ORGANIZER
        // =====================================

        var organizer = await userManager
            .FindByEmailAsync(organizerEmail);

        if (organizer == null)
        {
            organizer = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = organizerEmail,
                Email = organizerEmail,
                FirstName = "Tazkara",
                LastName = "Demo Organizer",
                IsActive = true
            };

            // No password: demonstration ownership account
            var result = await userManager
                .CreateAsync(organizer);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        result.Errors.Select(
                            e => e.Description)));
            }

            var roleResult = await userManager
                .AddToRoleAsync(organizer, Roles.Organizer);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        roleResult.Errors.Select(
                            e => e.Description)));
            }
        }
        else if (!await userManager.IsInRoleAsync(
            organizer, Roles.Organizer))
        {
            throw new InvalidOperationException(
                "The demo account is not an organizer.");
        }

        // =====================================
        // CATEGORIES
        // =====================================

        var categoryData = new Dictionary<string, string>
        {
            ["Concert"] = "Concerts et spectacles musicaux.",
            ["Sport"] = "Compétitions et événements sportifs.",
            ["Festival"] = "Festivals culturels et artistiques.",
            ["Conférence"] = "Conférences et rencontres professionnelles.",
            ["Théâtre"] = "Théâtre, humour et spectacles.",
            ["Exposition"] = "Expositions artistiques et culturelles."
        };

        var categories = new Dictionary<string, Category>();

        foreach (var item in categoryData)
        {
            var category = await db.Categories
                .FirstOrDefaultAsync(c => c.Name == item.Key);

            if (category == null)
            {
                category = new Category
                {
                    Id = Guid.NewGuid(),
                    Name = item.Key,
                    Description = item.Value
                };

                db.Categories.Add(category);
            }

            categories[item.Key] = category;
        }

        await db.SaveChangesAsync();

        // =====================================
        // DEMONSTRATION EVENTS
        // =====================================

        var demoEvents = new[]
        {
            new
            {
                Title = "Morocco Music Festival",
                Description = "Une expérience musicale exceptionnelle avec des artistes et des performances live.",
                Category = "Concert",
                City = "Rabat",
                Location = "Espace événementiel de Rabat",
                ImageUrl = "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?w=1000&q=85",
                Days = 22,
                Capacity = 1000,
                Price = 250m
            },

            new
            {
                Title = "Champions Night",
                Description = "Une soirée sportive réunissant les passionnés de football.",
                Category = "Sport",
                City = "Casablanca",
                Location = "Complexe sportif de Casablanca",
                ImageUrl = "https://images.unsplash.com/photo-1522778119026-d647f0596c20?w=1000&q=85",
                Days = 29,
                Capacity = 2000,
                Price = 150m
            },

            new
            {
                Title = "Digital Future Summit",
                Description = "Découvrez les innovations en intelligence artificielle, cybersécurité et transformation digitale.",
                Category = "Conférence",
                City = "Marrakech",
                Location = "Centre de conférences de Marrakech",
                ImageUrl = "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=1000&q=85",
                Days = 46,
                Capacity = 500,
                Price = 350m
            },

            new
            {
                Title = "Marrakech Cultural Festival",
                Description = "Un festival célébrant la diversité culturelle, la musique et les traditions marocaines.",
                Category = "Festival",
                City = "Marrakech",
                Location = "Espace culturel de Marrakech",
                ImageUrl = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?w=1000&q=85",
                Days = 52,
                Capacity = 1500,
                Price = 200m
            },

            new
            {
                Title = "Comedy Night",
                Description = "Une soirée de rire et de divertissement avec des humoristes.",
                Category = "Théâtre",
                City = "Tanger",
                Location = "Salle de spectacle de Tanger",
                ImageUrl = "https://images.unsplash.com/photo-1503095396549-807759245b35?w=1000&q=85",
                Days = 60,
                Capacity = 300,
                Price = 120m
            },

            new
            {
                Title = "Morocco Art Experience",
                Description = "Une exposition consacrée à l'art contemporain et à la créativité.",
                Category = "Exposition",
                City = "Casablanca",
                Location = "Galerie d'art de Casablanca",
                ImageUrl = "https://images.unsplash.com/photo-1531058020387-3be344556be6?w=1000&q=85",
                Days = 67,
                Capacity = 400,
                Price = 80m
            }
        };

        int createdEvents = 0;

        foreach (var item in demoEvents)
        {
            bool exists = await db.Events.AnyAsync(e =>
                e.Title == item.Title &&
                e.OrganizerId == organizer.Id);

            if (exists)
            {
                continue;
            }

            var startDate = DateTimeOffset.UtcNow
                .AddDays(item.Days);

            var eventEntity = new Event
            {
                Id = Guid.NewGuid(),
                Title = item.Title,
                Description = item.Description,
                City = item.City,
                Location = item.Location,
                ImageUrl = item.ImageUrl,
                CategoryId = categories[item.Category].Id,
                OrganizerId = organizer.Id,
                StartDate = startDate,
                EndDate = startDate.AddHours(4),
                CancellationDeadline = startDate.AddDays(-2),
                Capacity = item.Capacity
            };

            eventEntity.Publish();

            db.Events.Add(eventEntity);

            // 80% Standard tickets
            int standardCapacity =
                item.Capacity * 80 / 100;

            // Remaining 20% VIP tickets
            int vipCapacity =
                item.Capacity - standardCapacity;

            db.TicketTypes.AddRange(

                new TicketType
                {
                    Id = Guid.NewGuid(),
                    EventId = eventEntity.Id,
                    Name = "Standard",
                    Price = item.Price,
                    Capacity = standardCapacity
                },

                new TicketType
                {
                    Id = Guid.NewGuid(),
                    EventId = eventEntity.Id,
                    Name = "VIP",
                    Price = item.Price * 2,
                    Capacity = vipCapacity
                }
            );

            createdEvents++;
        }

        await db.SaveChangesAsync();

        await transaction.CommitAsync();

        Console.WriteLine(
            "[TAZKARA] Demo database initialized.");

        Console.WriteLine(
            $"[TAZKARA] Categories configured: {categories.Count}");

        Console.WriteLine(
            $"[TAZKARA] New events created: {createdEvents}");

        Console.WriteLine(
            $"[TAZKARA] New ticket types: {createdEvents * 2}");
    }
}
