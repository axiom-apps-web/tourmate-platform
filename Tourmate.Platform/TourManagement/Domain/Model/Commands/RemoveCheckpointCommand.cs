using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;
using TourId = Tourmate.Platform.FeedbackAndTourReviews.Domain.Model.ValueObjects.TourId;

namespace Tourmate.Platform.TourManagement.Domain.Model.Commands;

public record RemoveCheckpointCommand(TourId TourId, CheckpointId CheckpointId);