# W01 Assignment Notes

## Part 1 - Pizza API

Additional Pizza Record:

```json
{
  "id": 3,
  "name": "BBQ Chicken",
  "isGlutenFree": false
}
```

Verified CRUD Operations:

GET /Pizza
- Status Code: 200 OK

GET /Pizza/{id}
- Status Code: 200 OK
- Invalid ID: 404 Not Found

POST /Pizza
- Status Code: 201 Created

PUT /Pizza/{id}
- Status Code: 204 No Content

DELETE /Pizza/{id}
- Status Code: 204 No Content


## Part 2 - Sales Summary Function

```csharp
static void GenerateSalesSummaryReport(string salesDirectory, string reportFileName)
{
    var report = new StringBuilder();
    decimal totalSales = 0;
    var fileTotals = new Dictionary<string, decimal>();

    foreach (var file in Directory.GetFiles(salesDirectory, "*.txt"))
    {
        decimal fileTotal = 0;

        foreach (var line in File.ReadAllLines(file))
        {
            if (decimal.TryParse(line, out decimal sale))
            {
                fileTotal += sale;
            }
        }

        fileTotals[Path.GetFileName(file)] = fileTotal;
        totalSales += fileTotal;
    }

    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: {totalSales:C}");
    report.AppendLine();
    report.AppendLine(" Details:");

    foreach (var item in fileTotals)
    {
        report.AppendLine($"  {item.Key}: {item.Value:C}");
    }

    File.WriteAllText(reportFileName, report.ToString());
}
```