# Module 2 – Modern C# and LINQ

The uploaded assignment contains the model and six sample orders, but no explicit numbered list of analytics questions. The program therefore supplies representative business queries.

- `Where`: filters delivered/pending orders or a category.
- `OrderByDescending`: sorts expensive orders first.
- `Sum`: calculates sales revenue.
- `GroupBy` + `Count` + `Sum`: creates category-level reporting.
- `Select`: projects only the fields needed by a report.
- `FirstOrDefault`: safely gets the highest-value order (or null if the list is empty).

The queries use LINQ rather than writing traditional `foreach` or `if` statements to perform the filtering and aggregation. `ToList().ForEach(...)` is used only to display the results.

Run: `dotnet run`
