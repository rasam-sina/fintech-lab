namespace FinTechLab;

public record Field(string Id, string Label, int Initial);
public record LessonSpec(string Slug, string Title, string Question, Field[] Fields);
public record Balance(long Assets, long Liabilities, long Equity, string Note)
{
    public bool Balanced => Assets == Liabilities + Equity;
}

public interface ILesson
{
    LessonSpec Spec { get; }
    Balance Calculate(IReadOnlyDictionary<string, int> input);
}

public static class LessonCatalog
{
    // Discover only compiled lessons from this assembly. No external plugins.
    public static IReadOnlyDictionary<string, ILesson> Discover() =>
        typeof(ILesson).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(ILesson).IsAssignableFrom(t))
            .Select(t => (ILesson)Activator.CreateInstance(t)!)
            .OrderBy(x => x.Spec.Slug, StringComparer.Ordinal)
            .ToDictionary(x => x.Spec.Slug, StringComparer.Ordinal);

    public static Balance Run(ILesson lesson, IReadOnlyDictionary<string, int> input)
    {
        if (input.Count != lesson.Spec.Fields.Length || lesson.Spec.Fields.Any(f =>
            !input.TryGetValue(f.Id, out var value) || value is < 0 or > 1_000_000))
            throw new ArgumentException("Enter a whole number from 0 to 1,000,000 in each field.");
        var result = lesson.Calculate(input);
        if (!result.Balanced) throw new InvalidOperationException("Unbalanced lesson result.");
        return result;
    }
}
