namespace GMForce.NDDD.Tests.Abstractions;

internal sealed class PeriodFixture
{
    private static readonly TimeOnly AfternoonStart = new(14, 0);
    private static readonly TimeOnly AfternoonEnd = new(15, 30);

    [Test]
    public void RejectsStartAfterEnd()
    {
        Action act = () => _ = new Period(Dates.RangeEnd, Dates.RangeStart);

        act.ShouldThrow<ArgumentOutOfRangeException>();
    }

    [Test]
    public void StoresBoundsInUtc()
    {
        var period = new Period(Dates.HourStart.ToOffset(TimeSpan.FromHours(2)), Dates.HourEnd.ToOffset(TimeSpan.FromHours(-5)));

        PeriodBounds.Of(period).ShouldEqual(PeriodBounds.InUtc(Dates.HourStart, Dates.HourEnd));
    }

    [TestCaseSource(typeof(ContainsSource), nameof(ContainsSource.Cases))]
    public void ContainsMomentsWithinBounds(MomentData row)
    {
        var period = new Period(Dates.RangeStart, Dates.RangeEnd);

        period.Contains(row.Moment).ShouldEqual(row.Expected);
    }

    [TestCaseSource(typeof(InFutureSource), nameof(InFutureSource.Cases))]
    public void InFutureBeforeItStarts(MomentData row)
    {
        var period = new Period(Dates.RangeStart, Dates.RangeEnd);

        period.InFuture(new FakeTimeProvider(row.Moment)).ShouldEqual(row.Expected);
    }

    [TestCaseSource(typeof(InPastSource), nameof(InPastSource.Cases))]
    public void InPastAfterItEnds(MomentData row)
    {
        var period = new Period(Dates.RangeStart, Dates.RangeEnd);

        period.InPast(new FakeTimeProvider(row.Moment)).ShouldEqual(row.Expected);
    }

    [TestCaseSource(typeof(InPresentSource), nameof(InPresentSource.Cases))]
    public void InPresentWhileItLasts(MomentData row)
    {
        var period = new Period(Dates.RangeStart, Dates.RangeEnd);

        period.InPresent(new FakeTimeProvider(row.Moment)).ShouldEqual(row.Expected);
    }

    [Test]
    public void CountsWholeMinutes()
    {
        var period = new Period(Dates.HourStart, Dates.HourEnd);

        period.InMinutes.ShouldEqual(Dates.HourInMinutes);
    }

    [Test]
    public void DurationSpansBothEnds()
    {
        var period = new Period(Dates.HourStart, Dates.HourEnd);

        period.Duration.ShouldEqual(TimeSpan.FromMinutes(Dates.HourInMinutes));
    }

    [TestCaseSource(typeof(OverlapSource), nameof(OverlapSource.Cases))]
    public void OverlapsOnlyWhenSharingTime(OverlapData row)
    {
        var period = new Period(Dates.RangeStart, Dates.RangeEnd);

        period.Overlaps(new Period(row.OtherStart, row.OtherEnd)).ShouldEqual(row.Expected);
    }

    [TestCaseSource(typeof(WithinSource), nameof(WithinSource.Cases))]
    public void WithinConvertsWallClockToUtc(WithinData row)
    {
        var period = Period.Within(row.Day, AfternoonStart, AfternoonEnd, Zones.Belgrade);

        PeriodBounds.Of(period).ShouldEqual(PeriodBounds.InUtc(row.ExpectedStart, row.ExpectedStart.AddMinutes(90)));
    }

    [Test]
    public void DaysSpanWholeLocalDays()
    {
        var period = Period.Days(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 6), Zones.Belgrade);

        PeriodBounds.Of(period).ShouldEqual(PeriodBounds.InUtc(new DateTimeOffset(2026, 11, 30, 23, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 12, 6, 23, 0, 0, TimeSpan.Zero).AddTicks(-1)));
    }

    [Test]
    public void ReadsWallClockBack()
    {
        var period = Period.Within(new DateOnly(2026, 7, 15), AfternoonStart, AfternoonEnd, Zones.Belgrade);

        WallClock.Of(period, Zones.Belgrade).ShouldEqual(new WallClock(new DateTime(2026, 7, 15, 14, 0, 0), new DateTime(2026, 7, 15, 15, 30, 0)));
    }

    [Test]
    public void DerivedPeriodKeepsBaseRules()
    {
        Period period = new ShiftPeriod(Dates.HourStart, Dates.HourEnd, "morning");

        period.InMinutes.ShouldEqual(Dates.HourInMinutes);
    }

    [Test]
    [SetCulture("en-US")]
    public void FormatsAsBracketedDateRange()
    {
        var period = new Period(Dates.RangeStart, Dates.RangeEnd);

        period.ToString().ShouldEqual("[1/1/2024, 12/31/2026]");
    }
}
