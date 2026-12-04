using Tourmate.Platform.Profiles.Domain.Model.Commands;
using Tourmate.Platform.Profiles.Domain.Model.Events;
using Tourmate.Platform.Profiles.Domain.Model.ValueObjects;
using Tourmate.Platform.Shared.Domain.Model;
using Tourmate.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace Tourmate.Platform.Profiles.Domain.Model.Aggregates;

/// <summary>
///     Profile Aggregate Root
/// </summary>
/// <remarks>
///     This class represents the Profile aggregate root.
///     It contains the properties and methods to manage the profile information.
/// </remarks>
public partial class Profile : AggregateRoot
{
    public Profile()
    {
        Name = new PersonName();
        Email = new EmailAddress();
        Address = new StreetAddress();
        UserId = new UserId(0);
    }

    public Profile(int userId, string firstName, string lastName, string email, string street, string city, string state,
        string postalCode, string country)
    {
        Name = new PersonName(firstName, lastName);
        Email = new EmailAddress(email);
        Address = new StreetAddress(street, city, state, postalCode, country);
        UserId = new UserId(userId);
        AddDomainEvent(new ProfileCreatedEvent(Id, Email));
    }

    public Profile(CreateProfileCommand command)
    {
        Name = new PersonName(command.FirstName, command.LastName);
        Email = new EmailAddress(command.Email);
        Address = new StreetAddress(command.Street, command.Number, command.City, command.PostalCode, command.Country);
        UserId = command.UserId;
        AddDomainEvent(new ProfileCreatedEvent(Id, Email));
    }

    public ProfileId Id { get; }
    
    public UserId UserId { get; private set; }
    public PersonName Name { get; private set; }
    public EmailAddress Email { get; private set; }
    public StreetAddress Address { get; private set; }

    public string FullName => Name.FullName;
    public string EmailAddress => Email.Address;
    public string StreetAddress => Address.FullAddress;
}