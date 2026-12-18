namespace FinTechLab;

public sealed class Settlement : ILesson
{
    public LessonSpec Spec { get; } = new("02-settlement", "Merchant settlement",
        "What happens to the balance sheet when a merchant receives a payout?",
        [new("sales", "Captured sales", 2400), new("fee", "Processing fee", 60),
         new("payout", "Paid to merchant", 1700)]);

    public Balance Calculate(IReadOnlyDictionary<string, int> input)
    {
        long cash = input["sales"] - input["payout"];
        long payable = cash - input["fee"];
        if (payable < 0) throw new ArgumentException("The payout exceeds sales after fees.");
        return new(cash, payable, input["fee"],
            "A payout reduces cash and the merchant payable equally. The earned processing fee stays in equity.");
    }
}
