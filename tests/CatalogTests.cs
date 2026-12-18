using FinTechLab;

public class CatalogTests
{
    [Fact]
    public void EveryLessonHasWorkingDefaults()
    {
        var lessons = LessonCatalog.Discover();
        Assert.NotEmpty(lessons);
        foreach (var (slug, lesson) in lessons)
        {
            Assert.Matches("^[0-9]{2,}-[a-z0-9-]+$", slug);
            Assert.NotEmpty(lesson.Spec.Fields);
            var input = lesson.Spec.Fields.ToDictionary(x => x.Id, x => x.Initial);
            Assert.True(LessonCatalog.Run(lesson, input).Balanced);
            input.Clear();
            Assert.Throws<ArgumentException>(() => LessonCatalog.Run(lesson, input));
        }
    }
}
