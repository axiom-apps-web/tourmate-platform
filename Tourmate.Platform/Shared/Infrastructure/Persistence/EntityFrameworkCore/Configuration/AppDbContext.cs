using Tourmate.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Tourmate.Platform.FeedbackAndTourReviews.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Tourmate.Platform.SafetyAndIncidentManagement.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.TourMonitoring.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Tourmate.Platform.SubscriptionsAndPaymentManagement.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Tourmate.Platform.TourManagement.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
///     Application database context for the Learning Center Platform
/// </summary>
/// <param name="options">
///     The options for the database context
/// </param>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Apply audit timestamp interceptor for all IAuditableEntity implementations
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <summary>
    ///     On creating the database model
    /// </summary>
    /// <remarks>
    ///     This method is used to create the database model for the application.
    /// </remarks>
    /// <param name="builder">
    ///     The model builder for the database context
    /// </param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // IAM Context
        builder.ApplyIamConfiguration();

        // FeedbackAndTourReviews Context
        builder.ApplyFeedbackAndTourReviewsConfiguration();

        // SafetyAndIncidentManagement Context
        builder.ApplySafetyAndIncidentManagementConfiguration();
        
        // TourManagement Context
        builder.ApplyTourManagementConfiguration();
        
        //Tour Monitoring Context
        builder.ApplyTourMonitoringConfigurations();

        // Subscriptions and payments context
        builder.ApplySubscriptionsAndPaymentManagementConfiguration();

        // Profiles Context
        builder.ApplyProfilesConfiguration();

        // General Naming Convention for the database objects
        builder.UseSnakeCaseNamingConvention();
    }
}