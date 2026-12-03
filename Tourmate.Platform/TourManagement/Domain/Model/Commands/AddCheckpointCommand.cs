using Tourmate.Platform.FeedbackAndTourReviews.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Commands;

public record AddCheckpointCommand(TourId TourId, string Name, double Xaxis, double Yaxis,  int Order, string Description);