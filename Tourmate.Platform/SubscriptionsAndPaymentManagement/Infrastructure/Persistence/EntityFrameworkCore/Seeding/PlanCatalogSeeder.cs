using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.SubscriptionsAndPaymentManagement.Domain.Model.Aggregates;

namespace Tourmate.Platform.SubscriptionsAndPaymentManagement
    .Infrastructure.Persistence.EntityFrameworkCore.Seeding;

/// <summary>
/// Initializes the default TourMate subscription plan catalog.
/// Existing plans are preserved.
/// </summary>
public static class PlanCatalogSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        CancellationToken cancellationToken = default)
    {
        // Read existing plans to prevent duplicate catalog entries.
        var existingNames = await context.Set<Plan>()
            .AsNoTracking()
            .Select(plan => plan.Name)
            .ToListAsync(cancellationToken);

        // Default commercial plans for TourMate.
        var catalog = new[]
        {
            new Plan("Plan Básico TourMate", 29.00m, "USD"),
            new Plan("Plan Profesional TourMate", 79.00m, "USD"),
            new Plan("Plan Empresarial TourMate", 149.90m, "USD")
        };

        foreach (var plan in catalog)
        {
            // Preserve plans that already exist.
            var exists = existingNames.Any(name =>
                string.Equals(
                    name.Trim(),
                    plan.Name,
                    StringComparison.OrdinalIgnoreCase));

            if (exists)
                continue;

            // Add only missing plans.
            await context.Set<Plan>()
                .AddAsync(plan, cancellationToken);

            existingNames.Add(plan.Name);
        }

        // Save the new catalog entries to MySQL.
        await context.SaveChangesAsync(cancellationToken);
    }
}