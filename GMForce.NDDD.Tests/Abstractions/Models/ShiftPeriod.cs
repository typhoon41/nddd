namespace GMForce.NDDD.Tests.Abstractions.Models;

/// <summary>A domain period derived from <see cref="Period"/>.</summary>
internal sealed record ShiftPeriod(DateTimeOffset Start, DateTimeOffset End, string Name) : Period(Start, End);
