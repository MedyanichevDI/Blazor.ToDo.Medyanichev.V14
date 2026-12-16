namespace Blazor.ToDo.Medyanichev.V14.Models;

public sealed class Guide
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string Specialty { get; init; }
    public required string Bio { get; init; }
}
