namespace GMForce.NDDD.Tests.Concepts.Sources;

internal sealed record EntityEqualityData(Entity<int> Entity, object? Other, bool Expected);
