
using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.SubscriptionsAndPaymentManagement.Domain.Model.Aggregates;

namespace Tourmate.Platform.SubscriptionsAndPaymentManagement.Infrastructure.Persistence.EntityFrameworkCore.Seeding;

/// <summary>
/// Creates sample subscriptions and payments for development demonstrations.
/// Existing records are preserved.
/// </summary>
public static class BillingDemoSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        CancellationToken cancellationToken = default)
    {
        // Load the subscription plans from MySQL.
        var plans = await context.Set<Plan>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var basic = plans.First(p => p.Name == "Plan Básico TourMate");
        var professional = plans.First(p => p.Name == "Plan Profesional TourMate");
        var enterprise = plans.First(p => p.Name == "Plan Empresarial TourMate");

        // Use fixed dates to identify demonstration records.
        var demoDate = new DateTime(
            2026, 11, 20, 10, 0, 0, DateTimeKind.Utc);

        // Sample agency identifier already used in local tests.
        const int demoAgencyId = 1;

        // Create subscriptions with different statuses.
        var subscriptions = new[]
        {
            new Subscription(demoAgencyId, basic.Id, "PENDING", demoDate),
            new Subscription(demoAgencyId, basic.Id, "ACTIVE", demoDate.AddDays(1)),

            new Subscription(demoAgencyId, professional.Id, "ACTIVE", demoDate.AddDays(2)),
            new Subscription(demoAgencyId, professional.Id, "CANCELLED", demoDate.AddDays(3)),

            new Subscription(demoAgencyId, enterprise.Id, "ACTIVE", demoDate.AddDays(4)),
            new Subscription(demoAgencyId, enterprise.Id, "SUSPENDED", demoDate.AddDays(5))
        };

        var existingSubscriptions = await context.Set<Subscription>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        foreach (var subscription in subscriptions)
        {
            // Avoid inserting the same demonstration record twice.
            var exists = existingSubscriptions.Any(existing =>
                existing.AgencyId == subscription.AgencyId &&
                existing.PlanId.Value == subscription.PlanId.Value &&
                existing.ActivatedAt == subscription.ActivatedAt);

            if (!exists)
                context.Set<Subscription>().Add(subscription);
        }

        // Create example payments using each plan's actual price and currency.
        var payments = new[]
        {
            new Payment(demoAgencyId, basic.Id,
                basic.PriceAmount, basic.PriceCurrency, "PENDING", demoDate),

            new Payment(demoAgencyId, basic.Id,
                basic.PriceAmount, basic.PriceCurrency, "PAID", demoDate.AddDays(1)),

            new Payment(demoAgencyId, professional.Id,
                professional.PriceAmount, professional.PriceCurrency, "PAID", demoDate.AddDays(2)),

            new Payment(demoAgencyId, professional.Id,
                professional.PriceAmount, professional.PriceCurrency, "FAILED", demoDate.AddDays(3)),

            new Payment(demoAgencyId, enterprise.Id,
                enterprise.PriceAmount, enterprise.PriceCurrency, "PAID", demoDate.AddDays(4)),

            new Payment(demoAgencyId, enterprise.Id,
                enterprise.PriceAmount, enterprise.PriceCurrency, "PENDING", demoDate.AddDays(5))
        };

        var existingPayments = await context.Set<Payment>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        foreach (var payment in payments)
        {
            // Identify demo payments by agency, plan and fixed request date.
            var exists = existingPayments.Any(existing =>
                existing.AgencyId == payment.AgencyId &&
                existing.PlanId.Value == payment.PlanId.Value &&
                existing.RequestedAt == payment.RequestedAt);

            if (!exists)
                context.Set<Payment>().Add(payment);
        }

        // Persist only the missing demonstration records.
        await context.SaveChangesAsync(cancellationToken);
    }
}
