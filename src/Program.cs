using FinTechLab;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 32_768);
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

var lessons = LessonCatalog.Discover();
app.MapGet("/lessons", () => lessons.Values.Select(x => x.Spec));
app.MapPost("/lessons/{slug}", (string slug, Dictionary<string, int> values) =>
{
    if (!lessons.TryGetValue(slug, out var lesson)) return Results.NotFound();
    try { return Results.Ok(LessonCatalog.Run(lesson, values)); }
    catch (ArgumentException e) { return Results.BadRequest(new { error = e.Message }); }
});

app.Run();
