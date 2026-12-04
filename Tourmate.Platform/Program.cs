using Tourmate.Platform.Iam.Application.Acl;
using Tourmate.Platform.Iam.Application.CommandServices;
using Tourmate.Platform.Iam.Application.Internal.CommandServices;
using Tourmate.Platform.Iam.Application.Internal.OutboundServices;
using Tourmate.Platform.Iam.Application.Internal.QueryServices;
using Tourmate.Platform.Iam.Application.QueryServices;
using Tourmate.Platform.Iam.Domain.Repositories;
using Tourmate.Platform.Iam.Infrastructure.Hashing.BCrypt.Services;
using Tourmate.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Tourmate.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using Tourmate.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;
using Tourmate.Platform.Iam.Infrastructure.Tokens.Jwt.Services;
using Tourmate.Platform.Iam.Interfaces.Acl;
using Tourmate.Platform.Iam.Resources;
using Tourmate.Platform.FeedbackAndTourReviews.Application.CommandServices;
using Tourmate.Platform.FeedbackAndTourReviews.Application.Internal.CommandServices;
using Tourmate.Platform.FeedbackAndTourReviews.Application.Internal.QueryServices;
using Tourmate.Platform.FeedbackAndTourReviews.Application.QueryServices;
using Tourmate.Platform.FeedbackAndTourReviews.Domain.Repositories;
using Tourmate.Platform.FeedbackAndTourReviews.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Repositories;
using Tourmate.Platform.SafetyAndIncidentManagement.Application.Internal.CommandServices;
using Tourmate.Platform.SafetyAndIncidentManagement.Application.Internal.QueryServices;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;
using Tourmate.Platform.SafetyAndIncidentManagement.Infrastructure.Persistence.Repositories;

using Tourmate.Platform.SubscriptionsAndPaymentManagement.Application.CommandServices;
using Tourmate.Platform.SubscriptionsAndPaymentManagement.Application.Internal.CommandServices;
using Tourmate.Platform.SubscriptionsAndPaymentManagement.Application.Internal.QueryServices;
using Tourmate.Platform.SubscriptionsAndPaymentManagement.Application.QueryServices;
using Tourmate.Platform.SubscriptionsAndPaymentManagement.Domain.Repositories;
using Tourmate.Platform.SubscriptionsAndPaymentManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Tourmate.Platform.SubscriptionsAndPaymentManagement.Infrastructure.Persistence.EntityFrameworkCore.Seeding;


using Tourmate.Platform.Resources.Errors;
using Tourmate.Platform.Resources.Shared;
using Tourmate.Platform.Shared.Domain.Repositories;
using Tourmate.Platform.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Interfaces.AspNetCore.OpenApi;
using Tourmate.Platform.Shared.Infrastructure.Mediator.Cortex.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Tourmate.Platform.Shared.Infrastructure.Pipeline.Middleware.Components;
using Tourmate.Platform.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Scalar.AspNetCore;
using Tourmate.Platform.TourManagement.Application.CommandServices;
using Tourmate.Platform.Profiles.Application.CommandServices;
using Tourmate.Platform.Profiles.Application.Internal.CommandServices;
using Tourmate.Platform.Profiles.Application.Internal.QueryServices;
using Tourmate.Platform.Profiles.Application.QueryServices;
using Tourmate.Platform.Profiles.Domain.Repositories;
using Tourmate.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Tourmate.Platform.TourManagement.Application.CommandService;
using Tourmate.Platform.TourManagement.Application.Internal.CommandServices;
using Tourmate.Platform.TourManagement.Application.Internal.QueryServices;
using Tourmate.Platform.TourManagement.Application.QueryService;
using Tourmate.Platform.TourManagement.Domain.Repositories;
using Tourmate.Platform.TourManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Tourmate.Platform.TourMonitoring.Application.CommandServices;
using Tourmate.Platform.TourMonitoring.Application.Internal.CommandServices;
using Tourmate.Platform.TourMonitoring.Application.Internal.QueryServices;
using Tourmate.Platform.TourMonitoring.Application.QueryServices;
using Tourmate.Platform.TourMonitoring.Domain.Repositories;
using Tourmate.Platform.TourMonitoring.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Repositories;
// Added for ProblemDetailsFactory
// Added for base ProblemDetailsFactory
// Added for IamMessages
// Added for ProfilesMessages
using ProblemDetailsFactory = Tourmate.Platform.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

// Add ProblemDetails and ExceptionHandler services
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();


// Add CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllPolicy",
        policy => policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Add Database Connection

// Configure Database Context and route EF logs through the app logger pipeline.
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionStringTemplate))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .AddInterceptors(serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Explicitly register IStringLocalizer for ErrorMessages and Commons
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services
    .AddSingleton<IStringLocalizer<CommonMessages>,
        StringLocalizer<CommonMessages>>(); // Corrected from Common to Commons
builder.Services.AddSingleton<IStringLocalizer<IamMessages>, StringLocalizer<IamMessages>>(); // Added for IamMessages


// Register the custom ProblemDetailsFactory
builder.Services.AddSingleton<ProblemDetailsFactory>();


// OpenAPI / Scalar documentation
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    options.AddOperationTransformer<IamBearerSecurityOperationTransformer>();
});

// Dependency Injection

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();


// IAM Bounded Context Injection Configuration
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>();
builder.Services.AddScoped<ITourGuideRepository, TourGuideRepository>();
builder.Services.AddScoped<ITourGuideCommandService, TourGuideCommandService>();
builder.Services.AddScoped<ITourGuideQueryService, TourGuideQueryService>();
// TokenSettings Configuration

builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IHashingService, HashingService>();
builder.Services.AddScoped<IIamContextFacade, IamContextFacade>();


// FeedbackAndTourReviews Bounded Context Injection Configuration
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IReviewCommandService, ReviewCommandService>();
builder.Services.AddScoped<IReviewQueryService, ReviewQueryService>();

// SubscriptionsAndPaymentManagement Bounded Context Injection Configuration

// Repositories
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// Command Services
builder.Services.AddScoped<IPlanCommandService, PlanCommandService>();
builder.Services.AddScoped<ISubscriptionCommandService, SubscriptionCommandService>();
builder.Services.AddScoped<IPaymentCommandService, PaymentCommandService>();

// Query Services
builder.Services.AddScoped<IPlanQueryService, PlanQueryService>();
builder.Services.AddScoped<ISubscriptionQueryService, SubscriptionQueryService>();
builder.Services.AddScoped<IPaymentQueryService, PaymentQueryService>();
// SafetyAndIncidentManagement Bounded Context Injection Configuration
builder.Services.AddScoped<IIncidentRepository, IncidentRepository>();
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<ISafetyAlertRepository, SafetyAlertRepository>();
builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();
builder.Services.AddScoped<IWearableRepository, WearableRepository>();

// TourManagement Bounded Context Injection Configuration
builder.Services.AddScoped<ITourRepository, TourRepository>();
builder.Services.AddScoped<ITourCommandService, TourCommandService>();
builder.Services.AddScoped<ITourQueryService, TourQueryService>();
builder.Services.AddScoped<ITourScheduleRepository, TourScheduleRepository>();
builder.Services.AddScoped<ITourScheduleCommandService, TourScheduleCommandService>();
builder.Services.AddScoped<ITourScheduleQueryService, TourScheduleQueryService>();
builder.Services.AddScoped<IParticipantRepository, ParticipantRepository>();
builder.Services.AddScoped<IParticipantCommandService, ParticipantCommandService>();
builder.Services.AddScoped<IParticipantQueryService, ParticipantQueryService>();

// TourMonitoring Bounded Context Injection Configuration
builder.Services.AddScoped<IActiveTourRepository, ActiveTourRepository>();
builder.Services.AddScoped<IActiveTourCommandService, ActiveTourCommandService>();
builder.Services.AddScoped<IActiveTourQueryService, ActiveTourQueryService>();

// Profiles Bounded Context Dependency Injection Configuration
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IProfileCommandService, ProfileCommandService>();
builder.Services.AddScoped<IProfileQueryService, ProfileQueryService>();
// Mediator Configuration



// Add Mediator Injection Configuration
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(ExceptionHandlingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(TransactionCommandBehavior<>));

// Add Cortex Mediator for Event Handling
builder.Services.AddCortexMediator(
    [typeof(Program)]);


var app = builder.Build();

// Apply pending migrations on startup (safe to call even when schema is up to date)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.Migrate();

// Initialize missing TourMate subscription plans.
    await PlanCatalogSeeder.SeedAsync(context);

// Load sample subscriptions and payments only in Development.
// These records are for academic demonstrations, not real transactions.
    if (app.Environment.IsDevelopment())
    {
        await BillingDemoSeeder.SeedAsync(context);
    }


}

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

var supportedCultures = new[] { "en", "es" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);
/*
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "TourMate Platform API v1"));
    app.MapScalarApiReference();
}
*/
app.MapOpenApi().AllowAnonymous();
app.UseSwaggerUI(options =>
    options.SwaggerEndpoint("/openapi/v1.json", "Tourmate Platform API v1"));
app.MapScalarApiReference().AllowAnonymous();
// Apply CORS Policy
app.UseCors("AllowAllPolicy");

// Add Authorization Middleware to Pipeline
app.UseRequestAuthorization();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();