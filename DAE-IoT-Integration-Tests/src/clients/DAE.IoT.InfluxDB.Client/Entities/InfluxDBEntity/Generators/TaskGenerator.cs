using System.Text;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Generators;

public static class TaskGenerator
{
    public static void GenerateTasks(int levels, string outputDir, int taskTimeOffsetInSeconds = 0)
    {
        Directory.CreateDirectory(outputDir);

        for (int level = 1; level <= levels; level++)
        {
            string fluxCode = GenerateFluxForLevel(level, taskTimeOffsetInSeconds);
            string fileName = Path.Combine(outputDir, $"Aggregated-Level-{level}.flux");
            File.WriteAllText(fileName, fluxCode, Encoding.UTF8);
        }
    }

    static string GenerateFluxForLevel(int level, int taskTimeOffsetInSeconds)
    {
        var sb = new StringBuilder();

        sb.AppendLine(@"import ""strings""
            import ""experimental""
            
            option task = {name: ""aggregated_task_level_" + level + @""", cron: ""0 0 * * *"", offset: " + ((level - 1) * taskTimeOffsetInSeconds) + @"s}

            today = today()

            data =
                from(bucket: ""influxdb"")
                    |> range(start: today, stop: now())
                    |> filter(fn: (r) => r[""_measurement""] == ""history"")
                    |> filter(fn: (r) => r[""_field""] == ""Double"")

            withLevels =
                data
                    |> map(
                        fn: (r) => {
                            split = strings.split(v: r[""group""], t: "":"")
                            return {
                                _time: r._time,
                                _value: r._value,
                                name: r.name,");

        sb.AppendLine($"                    level: {GenerateLevelField(level)}");
        sb.AppendLine("               } }");
        sb.AppendLine("        )");

        sb.AppendLine($@"

            level =
                withLevels
                    |> filter(fn: (r) => r.level != """")
                    |> map(fn: (r) => ({{_time: r._time, _value: r._value, name: r.name, tree_path: r.level}}))

            flattened =
                level
                    |> group(columns: [""tree_path"", ""name""])

            sumTable =
                flattened
                    |> sum()
                    |> rename(columns: {{_value: ""SumMetrics""}})

            countTable =
                flattened
                    |> count()
                    |> rename(columns: {{_value: ""NumMetrics""}})

            join(tables: {{sum: sumTable, count: countTable}}, on: [""tree_path"", ""name""])
                |> map(
                    fn: (r) =>
                        ({{r with
                            _measurement: ""mean_per_day"",
                            _field: ""Double"",
                            _time: today,
                            _value:
                                if r[""NumMetrics""] != 0 then
                                    float(v: r[""SumMetrics""]) / float(v: r[""NumMetrics""])
                                else
                                    0.0,
                            SumMetrics: string(v: r[""SumMetrics""]),
                            NumMetrics: string(v: r[""NumMetrics""])
                        }}),
                )
                |> rename(columns: {{tree_path: ""group""}})
                |> to(bucket: ""influxdb"")");

        return sb.ToString();
    }

    static string GenerateLevelField(int level)
    {
        if (level == 1)
            return $"if length(arr: split) >= 1 then split[0] else \"\"";

        var parts = new string[level];
        for (int i = 0; i < level; i++)
        {
            parts[i] = $"split[{i}]";
        }

        return $"if length(arr: split) >= {level} then " + string.Join(" + \":\" + ", parts) + " else \"\"";
    }
}