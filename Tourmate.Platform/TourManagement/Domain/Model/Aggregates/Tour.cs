using Tourmate.Platform.Shared.Domain.Model.Aggregates.Internal;
using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Domain.Model.Entities;
using Tourmate.Platform.TourManagement.Domain.Model.Events;
using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Aggregates;

public partial class Tour : AggregateRoot
{
    public TourId Id { get; }
    public AgencyId AgencyId { get; private set; }
    public TourDetails Details { get; private set; }
    
    public Money Price { get; private set; }
    public List<Checkpoint> Checkpoints { get; private set; }
    public ETourStatus Status { get; private set; }

    private Tour()
    {
        AgencyId = new AgencyId();
        Details = new TourDetails();
        Checkpoints = new List<Checkpoint>();
        Status = ETourStatus.Draft;
    }

    public Tour(AgencyId agencyId, string title, string description, string duration, EDifficultyLevel difficultyLevel,
        double amount, string currency)
    {
        AgencyId = agencyId;
        Details = new TourDetails(title, description, duration, difficultyLevel);
        Price = new Money(amount, currency);
        Checkpoints = new List<Checkpoint>();
        Status = ETourStatus.Draft;
        AddDomainEvent(new TourCreatedEvent(Id, AgencyId, Details.Title));
    }

    public Tour(CreateTourCommand command) : this(command.AgencyId, command.Title, command.Description,
        command.Duration, command.DifficultyLevel, command.Amount, command.Currency)
    {
    }

    public void Publish()
    {
        
        if (Checkpoints.Count == 0)
        {
            throw new InvalidOperationException("A tour without checkpoints cannot be published.");
        }

        if (Status == ETourStatus.Published)
        {
            throw new InvalidOperationException("This tour is currently published.");
        }

        Status = ETourStatus.Published;
    }

    public void MakeUnavailable()
    {
        if (Status == ETourStatus.Draft)
        {
            throw new InvalidOperationException("A tour with draft status cannot be unavailable.");
        }

        if (Status == ETourStatus.Unavailable)
        {
            throw new  InvalidOperationException("This tour is currently unavailable.");
        }

        Status = ETourStatus.Unavailable;
    }

    public void ChangeDetails(TourDetails details, Money price)
    {
        ArgumentNullException.ThrowIfNull(details);
        ArgumentNullException.ThrowIfNull(price);
        
        Details = details;
        Price = price;
    }

    public void AddCheckpoint(Checkpoint checkpoint)
    {
        ArgumentNullException.ThrowIfNull(checkpoint);

        if (checkpoint.Order <= 0)
        {
            throw new InvalidOperationException("The checkpoint order must be greater than or equal to 0.");
        }
        
        if(Checkpoints.Any(c => c.Order == checkpoint.Order))
        {
            throw new InvalidOperationException("A checkpoint with this order already exists.");
        }
        
        Checkpoints.Add(checkpoint);
    }

    public void RemoveCheckpoint(CheckpointId checkpointId)
    {

        var checkpoint = Checkpoints.FirstOrDefault(c => c.Id == checkpointId) ??
                         throw new InvalidOperationException("The checkpoint with this id does not exist.");

        var removedOrder = checkpoint.Order;
        Checkpoints.Remove(checkpoint);

        foreach (var c in Checkpoints.Where(c => c.Order > removedOrder))
        {
            c.ChangeOrder(c.Order - 1);
        }
    }
}