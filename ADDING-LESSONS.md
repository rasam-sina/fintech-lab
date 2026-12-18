# Add a balance sheet lesson

Each lesson owns a folder under [src/Lessons](src/Lessons). The catalog discovers compiled implementations of `ILesson` in slug order. The browser builds its menu and input form from that catalog.

1. Copy `02-settlement` to a new folder such as `03-refunds`. Rename the C# classes and the source file. Keep the test filename `Tests.cs`.
2. Give the lesson a unique, zero-padded slug matching the folder. Write one question and choose synthetic defaults for each input. The public interface uses whole units from 0 through 1,000,000.
3. Compute each balance independently. Reject impossible events with an actionable `ArgumentException`. The catalog checks the accounting equation.
4. Add examples for the usual case, a boundary and a rejected input. The test project automatically includes each lesson's `Tests.cs`.
5. Run `dotnet test tests` and restart `dotnet run --project src`. Select the new lesson and check its defaults and reset behavior.

Keep lessons self-contained. Write original examples using invented amounts. Do not copy deployment files, customer records, account identifiers or operational logs. If a lesson needs a different output model, extend the shared contract and view explicitly before adding it.
