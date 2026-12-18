namespace FinTechLab;

public class WalletTests
{
    [Fact]
    public void DocumentedExampleIncludesBankCost()
    {
        var lesson = new Wallet();
        var input = lesson.Spec.Fields.ToDictionary(x => x.Id, x => x.Initial);
        var result = LessonCatalog.Run(lesson, input);
        Assert.Equal(945, result.Assets);
        Assert.Equal(730, result.Liabilities);
        Assert.Equal(215, result.Equity);
    }

    [Theory]
    [InlineData(0, 0, 0, 0, 0)]
    [InlineData(1000, 0, 0, 1000, 0)]
    [InlineData(1000, 20, 5, 980, 15)]
    [InlineData(1000, 0, 5, 1000, -5)]
    [InlineData(50, 50, 0, 0, 50)]
    public void SeparatesCustomerFunds(int deposit, int fee, int cost, long owed, long equity)
    {
        var result = LessonCatalog.Run(new Wallet(), new Dictionary<string, int>
        {
            ["deposit"] = deposit, ["fee"] = fee, ["capital"] = 0,
            ["withdrawal"] = 0, ["cost"] = cost
        });
        Assert.Equal(owed, result.Liabilities);
        Assert.Equal(equity, result.Equity);
    }

    [Fact]
    public void RejectsOverdraft() => Assert.Throws<ArgumentException>(() =>
        LessonCatalog.Run(new Wallet(), new Dictionary<string, int>
        {
            ["deposit"] = 10, ["withdrawal"] = 10, ["capital"] = 10, ["fee"] = 1, ["cost"] = 0
        }));
}
