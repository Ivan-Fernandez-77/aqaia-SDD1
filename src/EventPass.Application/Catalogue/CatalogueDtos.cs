namespace EventPass.Application.Catalogue;

public sealed record CatalogueActivityDto(
    Guid Id,
    string Name,
    string FixedDisplayContent,
    IReadOnlyCollection<CatalogueSessionDto> Sessions);

public sealed record CatalogueSessionDto(
    Guid Id,
    Guid ActivityIdentity,
    string Weekday,
    string StartTime,
    int CapacityLimit,
    int RegistrationCount);
