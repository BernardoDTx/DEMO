using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Builders.Queries;

public static class InfluxuQueryBuilder
{
  public static string BuildHistoryDataQuery(string bucket, InfluxHistoryParams histParams)
  {
    string fluxQuery = $@"
    
    From = {histParams.From}
    To = {histParams.To}

    from(bucket: ""{bucket}"")
        |> range(start: From, stop: To)
        |> filter(fn: (r) => r._measurement == ""{histParams.TimeseriesNamespace}"")
        |> filter(fn: (r) => r.thing == ""{histParams.ThingId}"")
        |> map(fn: (r) => ({{ r with _value: string(v: r._value) }}))";

    if (!string.IsNullOrEmpty(histParams.Name))
    {
      fluxQuery += $@"
        |> filter(fn: (r) => r.name == ""{histParams.Name}"" or r.name == ""N/A"")";
    }

    fluxQuery += $@"
      |> group(columns: [""thing""])
      |> sort(columns: [""_time""], desc: {(histParams.Sort == "desc").ToString().ToLower()})
      |> limit(n: {histParams.Limit})
      ";
  
    return fluxQuery;
  }

  public static (string, string) BuildAggregatedDataQuery(string bucket, InfluxAggregatedParams aggParams)
  {
    var start = aggParams.From;
    var stop = aggParams.To;

    string fluxQuery = $@"

    From = {start}
    To = {stop}

    from(bucket: ""{bucket}"")
    |> range(start: From, to: To)
    |> filter(fn: (r) => r[""_measurement""] == ""{aggParams.TimeseriesNamespace}"") 
    |> filter(fn: (r) => r[""group""] == ""{aggParams.AssetGroup}"")
    |> group(columns: [""name""])
    ";

    if (!string.IsNullOrEmpty(aggParams.Name))
    {
      fluxQuery += $@"|> filter(fn: (r) => r[""name""] == ""{aggParams.Name}"")";
    }

    var fluxNumMetricsQuery = fluxQuery +
    ($@"|> map(fn: (r) => ({{ r with NumMetrics: float(v: r[""NumMetrics""]) }}))
    |> sum(column: ""NumMetrics"")   
    ");

    var fluxSumMetricsQuery = fluxQuery +
    ($@"|> map(fn: (r) => ({{ r with SumMetrics: float(v: r[""SumMetrics""]) }}))
    |> sum(column: ""SumMetrics"")
    ");

    return (fluxNumMetricsQuery, fluxSumMetricsQuery);
  }

  public static string GetAggregatedDataQuery(string bucket, InfluxDataAggregationParams parameters)
  {
    var start = parameters.From;
    var stop = parameters.To;
    bool isSumOrCountOp = parameters.Aggregation.Equals("count", StringComparison.OrdinalIgnoreCase) || parameters.Aggregation.Equals("sum", StringComparison.OrdinalIgnoreCase);
    bool isWeightedOp = parameters.IsWeightedOperation;

    string fluxQuery = (isSumOrCountOp || !isWeightedOp) 
      ? CalculateSimpleOperation(bucket, start!, stop!, parameters.Window, parameters.Aggregation, parameters.ThingId, parameters.Name, parameters.Sort!, parameters.Limit!.Value) 
      : CalculateWeightedOperation(bucket, start!, stop!, parameters.Window, parameters.Aggregation, parameters.ThingId, parameters.Name, parameters.Sort!, parameters.Limit!.Value, parameters.Precision!) ;

    return fluxQuery;
  }


  private static string CalculateSimpleOperation
  (
    string bucket,
    string start,
    string stop,
    string window,
    string aggregation,
    string thing,
    string? name,
    string sort,
    int limit
  )
  {
    string fluxQuery;

    fluxQuery = $@"
      From = {start}
      To = {stop}
      Window = {window}
      AggFunction = {aggregation}
      ThingId = ""{thing}""
      from(bucket: ""{bucket}"")
          |> range(start: From, stop: To)
          |> filter(fn: (r) => r._measurement == ""history"" and r.type == ""Double"" and r.thing == ThingId)
          |> group(columns: [""thing"", ""name""])";

    if (!string.IsNullOrEmpty(name))
    {
      fluxQuery += $@"
        |> filter(fn: (r) => r.name == ""{name}"")";
    }

    fluxQuery += $@"
        |> aggregateWindow(every: {window}, fn: {aggregation})
        |> sort(columns: [""_time""], desc: {(sort == "desc").ToString().ToLower()})
        |> limit(n: {limit})
        ";

    return fluxQuery;
  }

  private static string CalculateWeightedOperation
  (
    string bucket,
    string start,
    string stop,
    string window,
    string aggregation,
    string thing,
    string? name,
    string sort,
    int limit,
    string precision
  )
  {
    string fluxQuery;

    fluxQuery = $@"
        import ""join""
        import ""array""
        import ""internal/debug""

        From = {start}
        To = {stop}
        UnixTime = {DatetimeConstants.UnixEpochStr}
        Precision = {precision}
        Window = {window}
        AggFunction = {aggregation}
        ThingId = ""{thing}""

        getLastValueBeforeIntervalAux = (start, thing, name) => {{
          rec = from(bucket: ""{bucket}"")
            |> range(start: UnixTime, stop: From)
            |> filter(fn: (r) => r._measurement == ""history"" and (r.type == ""Double"" or r.type == ""N/A"") and r.thing == thing and (r.name == name or r.name == ""N/A"") and (r.messageType == ""DDATA"" or r.messageType == ""DDEATH""))
            |> sort(columns: [""_time""], desc: true)
            |> keep(columns: [""_time"", ""_value"", ""name""])
            |> group(columns: [""name""])
            |> limit(n: 1)

          return rec
        }}
 
        tableCount = (table) => {{
            res = table
                |> map(fn: (r) => ({{ r with _value: 0 }}))
                |> group()
                |> count()
                |> findRecord(fn: (key) => true, idx: 0)  

            return if exists res._value then float(v: res._value) else 0.0
        }}

        isFirstDBirth = (start, stop, thing) => {{
            res = 
                from(bucket: ""influxdb"")
                |> range(start: start, stop: stop)
                |> filter(fn: (r) => r._measurement == ""history"" and r.thing == thing and (r.messageType == ""DBIRTH"" or r.messageType == ""DDEATH""))
                |> group()
                |> sort(columns: [""_time""], desc: false)
                |> limit(n: 1)
                |> keep(columns: [""messageType""])
                |> filter(fn: (r) => r.messageType == ""DBIRTH"")
                |> findRecord(fn: (key) => true, idx: 0)  

            return if exists res.messageType then true else false
        }} 
 
        getLastValueBeforeInterval = (start, thing, name) => {{
          rec = getLastValueBeforeIntervalAux(start: start, thing: thing, name: name)
            |> findRecord(fn: (key) => true, idx: 0)

          return float(v: rec._value)
        }}

        getExtraDBirth = (table) => {{
            res = 
                table
                    |> sort(columns: [""birth_time""], desc: false)
                    |> limit(n: 1)
                    |> map(fn: (r) => ({{r with death_time: From}}))
                    |> group()

            return res 
        }}

        getExtraDDeath = (table) => {{
            res = 
                table
                    |> sort(columns: [""death_time""], desc: true)
                    |> limit(n: 1)
                    |> map(fn: (r) => ({{r with birth_time: To}}))
                    |> group()

            return res        
        }}
 
        checkIfLastValueBeforeIntervalIsDeathOrEmpty = (start, thing, name) => {{
          rec = getLastValueBeforeIntervalAux(start: start, thing: thing, name: name)
            |> map(fn: (r) => ({{r with _value: string(v: r._value) }}))
            |> group()
            |> sort(columns: [""_time""], desc: true)
            |> limit(n: 1)
            |> findRecord(fn: (key) => true, idx: 0)

          return if (rec._value == ""N/A"" or not exists rec._value) then true else false
        }}

        dummyD = array.from(rows: [{{
            death_time: UnixTime,
            thing: ""dummy"",
        }}])
 
        dummyB = array.from(rows: [{{
            birth_time: UnixTime,
            thing: ""dummy"",
        }}])

        death = from(bucket: ""influxdb"")
          |> range(start: From, stop: To)
          |> filter(fn: (r) => r._measurement == ""history"" and r.messageType == ""DDEATH"")
          |> keep(columns: [""_time"", ""thing""])
          |> rename(columns: {{_time: ""death_time""}})

        deathWithDummy = union(tables: [death, dummyD])
 
        birth = from(bucket: ""influxdb"")
          |> range(start: From, stop: To)
          |> filter(fn: (r) => r._measurement == ""history"" and r.messageType == ""DBIRTH"")
          |> keep(columns: [""_time"", ""thing""])
          |> rename(columns: {{_time: ""birth_time""}})

        birthWithDummy = union(tables: [birth, dummyB])

        extraBirthOrDeathInterval =
            if tableCount(table: death) > tableCount(table: birth)
                then
                    getExtraDDeath(table: death)
            else
                if tableCount(table: death) < tableCount(table: birth)  
                    then
                        getExtraDBirth(table: birth)
                    else
                        if tableCount(table: death) == tableCount(table: birth) and isFirstDBirth(start: From, stop: To, thing: ThingId)
                            then
                                union(tables: [getExtraDDeath(table: death), getExtraDBirth(table: birth)])
                            else 
                                death
                                  |> filter(fn: (r) => false)
        
        innerDeathIntervals = join.inner(
              left: deathWithDummy,
              right: birthWithDummy,
              on: (l, r) => l.thing == r.thing,
              as: (l, r) => ({{ l with
                  birth_time: r.birth_time
              }}),
            )
            |> filter(fn: (r) => r.thing != ""dummy"")
            |> filter(fn: (r) => r.birth_time > r.death_time)
            |> group(columns: [""thing"", ""death_time""])    
            |> sort(columns: [""birth_time""])
            |> limit(n: 1)  
            |> group(columns: [""thing""])
        
        deathIntervals = union(tables: [innerDeathIntervals, extraBirthOrDeathInterval])

        dummyRow = array.from(rows: [
          {{_time: UnixTime, _value: 0.0, thing: ""dummy"", name: ""dummy""}}
        ])

        dummyDeathIntervalRow = array.from(rows: [
          {{birth_time: UnixTime, death_time: UnixTime, thing: ""dummy""}}
        ])

        fullTable = from(bucket: ""influxdb"")            
        |> range(start: From, stop: To)
        |> filter(fn: (r) => r._measurement == ""history"" and r.type == ""Double"" and r.thing == ThingId)";


    if (!string.IsNullOrEmpty(name))
    {
      fluxQuery += $@"|> filter(fn: (r) => r.name == ""{name}"")";
    }

    fluxQuery += $@"
        |> keep(columns: [""_time"", ""_value"", ""thing"", ""name""])
        |> aggregateWindow(every: Precision, fn: last, createEmpty: true)

        fullTableWithDummy = union(tables: [fullTable, dummyRow])
          |> group(columns: [""thing"", ""name""])

        firstRows = fullTable
          |> sort(columns: [""_time""])    
          |> limit(n: 1)              
          |> map(fn: (r) => (
            {{
                _time: r._time,
                name: r.name,
                thing: r.thing,
                _value:
                    if exists r._value
                        then r._value
                        else
                            if checkIfLastValueBeforeIntervalIsDeathOrEmpty(start: To, thing: r.thing, name: r.name) == true
                                then debug.null()
                                else getLastValueBeforeInterval(start: To, thing: r.thing, name: r.name)
            }}))
        
        firstRowsWithDummy = union(tables: [firstRows, dummyRow])
          |> group(columns: [""thing"", ""name""])

        allPoints = join.left(
            left: fullTableWithDummy,
            right: firstRowsWithDummy,
            on: (l, r) => l.thing == r.thing and l._time == r._time and l.name == r.name,
            as: (l, r) => ({{ l with _value: if not exists l._value then r._value else l._value}})
        )
        |> filter(fn: (r) => r.thing != ""dummy"")
        |> fill(usePrevious: true)
        |> group(columns: [""thing"", ""name""])

        allPointsWithDummy = union(tables: [allPoints, dummyRow])
          |> group(columns: [""thing""])

        deathIntervalsWithDummy = union(tables: [deathIntervals, dummyDeathIntervalRow])
          |> group(columns: [""thing""])

        pointsInDeathIntervals = join.inner(
            left: allPointsWithDummy,
            right: deathIntervalsWithDummy,
            on: (l, r) => l.thing == r.thing,
            as: (l, r) => ({{ l with birth_time: r.birth_time, death_time: r.death_time }}),
        )
         |> filter(fn: (r) => r.thing != ""dummy"")
         |> filter(fn: (r) => r._time <= r.birth_time and r._time >= r.death_time)
         |> keep(columns: [""_time"", ""thing"", ""name""])
         |> group(columns: [""_time"", ""thing"", ""name""])
         |> distinct(column: ""_time"")
         |> map(fn: (r) => ({{ r with inside: true }}))
         |> group(columns: [""thing""])

        dummyDeathIntervalWithInsideRow = array.from(rows: [
          {{_time: UnixTime, thing: ""dummy"", inside: false, name: ""dummy""}}
        ])

        pointsInDeathIntervalsWithDummy = union(tables: [pointsInDeathIntervals, dummyDeathIntervalWithInsideRow])
          |> group(columns: [""thing"", ""name""])

        validPoints = join.left(
            left: allPointsWithDummy,
            right: pointsInDeathIntervalsWithDummy,
            on: (l, r) => l._time == r._time and l.thing == r.thing and l.name == r.name,
            as: (l, r) => ({{ l with inside: if r.inside == true then true else false }})
        )
          |> filter(fn: (r) => r.thing != ""dummy"")
          |> filter(fn: (r) => r.inside == false)
          |> drop(columns: [""inside""])
          |> group(columns: [""name""])

        result = validPoints
        |> aggregateWindow(every: Window, fn: AggFunction, createEmpty: false)
        |> sort(columns: [""_time""], desc: {(sort == "desc").ToString().ToLower()})
        |> limit(n: {limit})
        
        result
        
        ";

    return fluxQuery;    
  }
}