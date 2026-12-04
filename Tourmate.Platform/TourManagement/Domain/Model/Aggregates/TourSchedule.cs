using Tourmate.Platform.Shared.Domain.Model.Aggregates.Internal;
using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Domain.Model.Entities;
using Tourmate.Platform.TourManagement.Domain.Model.Events;
using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Aggregates;

public partial class TourSchedule : AggregateRoot
{
    
    public TourScheduleId Id { get; }
    public TourId TourId { get; private set; }
    public DepartureDateTime DepartureDateTime { get; private set; }
    
    public int MaxCapacity { get; private set; }
    public List<Participant> Participants { get; private set; }
    public ETourScheduleStatus Status { get; private set; }

    private TourSchedule()
    {
        TourId = new TourId();
        DepartureDateTime = new DepartureDateTime();
        Participants = new List<Participant>();
        Status = ETourScheduleStatus.Opened;
    }

    public TourSchedule(TourId tourId, DateTimeOffset departureDateTime, int maxCapacity)
    {
        TourId = tourId;
        DepartureDateTime = new DepartureDateTime(departureDateTime);
        MaxCapacity = maxCapacity;
        Participants = new List<Participant>();
        Status = ETourScheduleStatus.Opened;
        AddDomainEvent(new TourScheduleCreatedEvent(Id,  DepartureDateTime, MaxCapacity));
    }

    public TourSchedule(CreateTourScheduleCommand command) : this(command.TourId, command.DepartureDateTime, command.MaxCapacity)
    {
    }

    public void ChangeDetails(DepartureDateTime departureDateTime, int maxCapacity)
    {
        if (maxCapacity <= 0)
        {
            throw new ArgumentException("Max capacity cannot be negative or zero");
        }

        DepartureDateTime = departureDateTime;
        MaxCapacity = maxCapacity;
    }

    public void AddParticipant(Participant participant)
    {
        ArgumentNullException.ThrowIfNull(participant);

        if (Status.Equals(ETourScheduleStatus.Closed))
        {
            throw new InvalidOperationException("This tour schedule is currently closed.");
        }

        if (Participants.Count >= MaxCapacity)
        {
            throw new InvalidOperationException("This tour schedule is already full.");
        }

        if(Participants.Any(p => p.UserId == participant.UserId))
        {
            throw new InvalidOperationException("This participant is already registered.");
        }
        
        Participants.Add(participant);
    }

    public void RemoveParticipant(ParticipantId participantId)
    {
        if (!Participants.Any(p => p.Id == participantId))
        {
            throw new InvalidOperationException("This participant is not registered.");
        }
        
        Participants.Remove(Participants.First(p => p.Id == participantId));
        
    }

    public void Open()
    {
        if (Status == ETourScheduleStatus.Opened)
        {
            throw new InvalidOperationException("Tour schedule already opened.");
        }

        Status = ETourScheduleStatus.Opened;
    }

    public void Close()
    {
        if (Status == ETourScheduleStatus.Closed)
        {
            throw new InvalidOperationException("Tour schedule already closed.");
        }
        
        Status = ETourScheduleStatus.Closed;
    }
    
}