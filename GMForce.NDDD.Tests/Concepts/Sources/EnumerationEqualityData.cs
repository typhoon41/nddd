namespace GMForce.NDDD.Tests.Concepts.Sources;

internal sealed record EnumerationEqualityData(Enumeration<int>? Left, Enumeration<int>? Right, bool Expected);
