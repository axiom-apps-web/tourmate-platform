using Tourmate.Platform.FeedbackAndTourReviews.Domain.Model.Aggregates;
using Tourmate.Platform.FeedbackAndTourReviews.Domain.Model.ValueObjects;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.FeedbackAndTourReviews.Domain.Repositories;

public interface IReviewRepository : IBaseRepository<Review>
{
    /// <summary>
    ///     Lists all the reviews of a tour, including their comments.
    /// </summary>
    Task<IEnumerable<Review>> FindAllByTourIdAsync(int tourId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Checks whether a user has already reviewed a tour.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="tourId">The tour identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when a review of the user for the tour exists; otherwise, false.</returns>
    Task<bool> ExistsByUserIdAndTourIdAsync(UserId userId, TourId tourId, CancellationToken cancellationToken = default);
}