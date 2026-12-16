namespace Blazor.ToDo.Medyanichev.V14.Models;

public sealed class Tour
{
    public int Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Duration { get; init; }
    public required string Difficulty { get; init; }
    public int GuideId { get; init; }
    public List<int> PlaceIds { get; init; } = [];
    public List<TourReview> Reviews { get; } = [];
}
