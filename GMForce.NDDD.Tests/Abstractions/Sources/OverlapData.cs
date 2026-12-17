namespace GMForce.NDDD.Tests.Abstractions.Sources;

internal sealed record OverlapData(DateTimeOffset OtherStart, DateTimeOffset OtherEnd, bool Expected);
