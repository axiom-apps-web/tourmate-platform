using System.Text.Json;
using Tourmate.Platform.Iam.Domain.Model.Aggregates;
using Tourmate.Platform.Iam.Domain.Model.ValueObjects;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Tourmate.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyIamConfiguration(this ModelBuilder builder)
    {
        // IAM Context

        builder.Entity<User>().HasKey(u => u.Id);
        builder.Entity<User>().Property(u => u.Id)
            .HasConversion(new StronglyTypedIdConverter<UserId, int>(id => id.Value, value => new UserId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<User>().Property(u => u.Username).IsRequired();
        builder.Entity<User>().Property(u => u.PasswordHash).IsRequired();
        builder.Entity<User>().Property(u => u.Role);

        builder.Entity<TourGuide>().HasKey(guide => guide.Id);
        builder.Entity<TourGuide>().Property(guide => guide.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<TourGuide>().Property(guide => guide.UserId)
            .HasConversion(new StronglyTypedIdConverter<UserId, int>(id => id.Value, value => new UserId(value)))
            .HasColumnName("user_id")
            .IsRequired();
        builder.Entity<TourGuide>().HasIndex(guide => guide.UserId).IsUnique();
        builder.Entity<TourGuide>().Property(guide => guide.AgencyId).IsRequired();
        builder.Entity<TourGuide>().Property(guide => guide.Languages)
            .HasConversion(
                languages => JsonSerializer.Serialize(languages, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<List<string>>(json, (JsonSerializerOptions?)null) ?? new List<string>())
            .Metadata.SetValueComparer(new ValueComparer<List<string>>(
                (left, right) => left != null && right != null && left.SequenceEqual(right),
                languages => languages.Aggregate(0, (hash, language) => HashCode.Combine(hash, language.GetHashCode())),
                languages => languages.ToList()));
        builder.Entity<TourGuide>().Property(guide => guide.Languages)
            .HasColumnType("longtext")
            .IsRequired();
        builder.Entity<TourGuide>().Property(guide => guide.PhoneNumber)
            .HasMaxLength(32)
            .IsRequired();
        builder.Entity<TourGuide>()
            .HasOne<User>()
            .WithOne()
            .HasForeignKey<TourGuide>(guide => guide.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}