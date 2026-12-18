namespace FinTechLab;

public class SettlementTests
{
    [Theory]
    [InlineData(0, 97)]
    [InlineData(40, 57)]
    [InlineData(97, 0)]
    public void PayoutDoesNotChangeIncome(int payout, long remaining)
    {
        var balance = LessonCatalog.Run(new Settlement(), new Dictionary<string, int>
            { ["sales"] = 100, ["fee"] = 3, ["payout"] = payout });
        Assert.Equal(remaining, balance.Liabilities);
        Assert.Equal(3, balance.Equity);
    }

    [Fact]
    public void RejectsExcessPayout() => Assert.Throws<ArgumentException>(() =>
        LessonCatalog.Run(new Settlement(), new Dictionary<string, int>
            { ["sales"] = 100, ["fee"] = 3, ["payout"] = 98 }));
}
