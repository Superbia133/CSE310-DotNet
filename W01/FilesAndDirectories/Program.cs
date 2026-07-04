using System.Text;

string salesFolder = "sales";
Directory.CreateDirectory(salesFolder);

File.WriteAllLines(Path.Combine(salesFolder, "store1.txt"), ["1200.50", "340.25", "99.99"]);
File.WriteAllLines(Path.Combine(salesFolder, "store2.txt"), ["850.00", "175.75"]);
File.WriteAllLines(Path.Combine(salesFolder, "store3.txt"), ["2100.00", "625.45"]);

GenerateSalesSummaryReport(salesFolder, "sales-summary.txt");

Console.WriteLine("Sales summary report created.");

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