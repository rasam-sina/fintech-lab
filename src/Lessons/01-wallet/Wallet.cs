namespace FinTechLab;

public sealed class Wallet : ILesson
{
    public LessonSpec Spec { get; } = new("01-wallet", "The wallet balance",
        "When a customer deposits funds, how much belongs to the company?",
        [new("capital", "Opening capital", 200), new("deposit", "Customer deposit", 1000),
         new("withdrawal", "Withdrawal", 250), new("fee", "Wallet fee", 20),
         new("cost", "Bank charge", 5)]);

    public Balance Calculate(IReadOnlyDictionary<string, int> input)
    {
        long cash = input["capital"] + input["deposit"] - input["withdrawal"] - input["cost"];
        long owed = input["deposit"] - input["withdrawal"] - input["fee"];
        if (owed < 0 || cash < 0) throw new ArgumentException("The wallet or bank would be overdrawn.");
        long equity = input["capital"] + input["fee"] - input["cost"];
        return new(cash, owed, equity, equity < 0
            ? "The bank charge has consumed all capital. Customer claims exceed cash."
            : "The deposit raises both cash and the amount owed. Only the fee, less the bank charge, changes profit.");
    }
}
