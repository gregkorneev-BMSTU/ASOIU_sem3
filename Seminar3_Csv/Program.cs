record CsvRow(Dictionary<string, string> Fields);

record CsvTable(string[] Headers, List<CsvRow> Rows);

class Program
{
    static void Main(string[] args)
    {
        if (args.Length < 1)
        {
            PrintUsage();
            return;
        }

        string command = args[0];
        CsvTable table = ReadCsvFromText(Console.In.ReadToEnd());

        if (command == "projection")
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Для projection нужно указать имя колонки.");
                return;
            }

            string columnName = args[1];
            CsvTable result = Projection(table, columnName);
            WriteCsv(result);
        }
        else if (command == "where")
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Для where нужно указать имя колонки и значение.");
                return;
            }

            string columnName = args[1];
            string value = args[2];
            CsvTable result = Where(table, columnName, value);
            WriteCsv(result);
        }
        else if (command == "join")
        {
            if (args.Length < 4)
            {
                Console.WriteLine("Для join нужно указать key1 key2 secondCsvPath.");
                return;
            }

            string key1 = args[1];
            string key2 = args[2];
            string secondCsvPath = args[3];

            CsvTable table2 = ReadCsvFromText(File.ReadAllText(secondCsvPath));
            CsvTable result = Join(table, table2, key1, key2);
            WriteCsv(result);
        }
        else if (command == "groupavg" || command == "group_avg")
        {
            // GroupAvg: group by one column and compute average of another column
            if (args.Length < 3)
            {
                Console.WriteLine("Для groupavg нужно указать groupColumn avgColumn.");
                return;
            }

            string groupColumn = args[1];
            string avgColumn = args[2];

            CsvTable result = GroupAvg(table, groupColumn, avgColumn);
            WriteCsv(result);
        }
        else
        {
            Console.WriteLine($"Неизвестная команда: {command}");
            PrintUsage();
        }
    }

    static void PrintUsage()
    {
        Console.WriteLine("Использование:");
        Console.WriteLine("  dotnet run projection <columnName> < input.csv");
        Console.WriteLine("  dotnet run where <columnName> <value> < input.csv");
        Console.WriteLine("  dotnet run join <key1> <key2> <secondCsvPath> < input.csv");
        Console.WriteLine("  dotnet run groupavg <groupColumn> <avgColumn> < input.csv");
    }

    static CsvTable ReadCsv()
    {
        return ReadCsvFromText(Console.In.ReadToEnd());
    }

    static CsvTable ReadCsvFromText(string input)
    {
        var lines = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToArray();

        if (lines.Length == 0)
            throw new Exception("CSV-поток пуст.");

        string[] headers = lines[0].Split(';');
        var rows = new List<CsvRow>();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(';');

            if (parts.Length != headers.Length)
                throw new Exception($"Ошибка в строке {i + 1}: число полей не совпадает с заголовком.");

            var dict = new Dictionary<string, string>();

            for (int j = 0; j < headers.Length; j++)
            {
                dict[headers[j]] = parts[j];
            }

            rows.Add(new CsvRow(dict));
        }

        return new CsvTable(headers, rows);
    }

    static CsvTable Projection(CsvTable table, string columnName)
    {
        if (!table.Headers.Contains(columnName))
            throw new Exception($"Колонка '{columnName}' не найдена.");

        var newHeaders = new[] { columnName };
        var newRows = new List<CsvRow>();

        foreach (var row in table.Rows)
        {
            var dict = new Dictionary<string, string>
            {
                [columnName] = row.Fields[columnName]
            };

            newRows.Add(new CsvRow(dict));
        }

        return new CsvTable(newHeaders, newRows);
    }

    static CsvTable Where(CsvTable table, string columnName, string value)
    {
        if (!table.Headers.Contains(columnName))
            throw new Exception($"Колонка '{columnName}' не найдена.");

        var newRows = new List<CsvRow>();

        foreach (var row in table.Rows)
        {
            if (row.Fields[columnName] == value)
            {
                newRows.Add(row);
            }
        }

        return new CsvTable(table.Headers, newRows);
    }

    static CsvTable Join(CsvTable table1, CsvTable table2, string key1, string key2)
    {
        if (!table1.Headers.Contains(key1))
            throw new Exception($"Колонка '{key1}' не найдена в первой таблице.");

        if (!table2.Headers.Contains(key2))
            throw new Exception($"Колонка '{key2}' не найдена во второй таблице.");

        var newHeaders = table1.Headers.Concat(table2.Headers).ToArray();
        var newRows = new List<CsvRow>();

        foreach (var row1 in table1.Rows)
        {
            foreach (var row2 in table2.Rows)
            {
                if (row1.Fields[key1] == row2.Fields[key2])
                {
                    var dict = new Dictionary<string, string>();

                    foreach (var h in table1.Headers)
                        dict[h] = row1.Fields[h];

                    foreach (var h in table2.Headers)
                        dict[h] = row2.Fields[h];

                    newRows.Add(new CsvRow(dict));
                }
            }
        }

        return new CsvTable(newHeaders, newRows);
    }

    /// <summary>
    /// Группировка по столбцу и вычисление среднего значения по другому столбцу.
    /// Аналог SQL: SELECT groupColumn, AVG(avgColumn) FROM table GROUP BY groupColumn
    /// </summary>
    static CsvTable GroupAvg(CsvTable table, string groupColumn, string avgColumn)
    {
        if (!table.Headers.Contains(groupColumn))
            throw new Exception($"Колонка '{groupColumn}' не найдена.");
        if (!table.Headers.Contains(avgColumn))
            throw new Exception($"Колонка '{avgColumn}' не найдена.");

        // Собираем значения по группам
        var groups = new Dictionary<string, List<double>>();
        foreach (var row in table.Rows)
        {
            string key = row.Fields[groupColumn];
            if (!double.TryParse(row.Fields[avgColumn], out double value))
                throw new Exception($"Не удалось преобразовать значение '{row.Fields[avgColumn]}' в число для вычисления среднего.");
            if (!groups.ContainsKey(key))
                groups[key] = new List<double>();
            groups[key].Add(value);
        }

        var newHeaders = new[] { groupColumn, $"avg_{avgColumn}" };
        var newRows = new List<CsvRow>();
        foreach (var kvp in groups)
        {
            var avg = kvp.Value.Average();
            var dict = new Dictionary<string, string>
            {
                [groupColumn] = kvp.Key,
                [$"avg_{avgColumn}"] = avg.ToString(System.Globalization.CultureInfo.InvariantCulture)
            };
            newRows.Add(new CsvRow(dict));
        }

        return new CsvTable(newHeaders, newRows);
    }

    static void WriteCsv(CsvTable table)
    {
        Console.WriteLine(string.Join(";", table.Headers));

        foreach (var row in table.Rows)
        {
            var values = table.Headers.Select(h => row.Fields[h]);
            Console.WriteLine(string.Join(";", values));
        }
    }
}
