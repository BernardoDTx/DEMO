namespace R2UT.IoT.Manager.Entities.Common;

public class DeviceActionInfo
{
    public string? Alias { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string Description { get; set; } = default!;

    public string Category { get; set; } = DeviceCommandCategory;

    public List<ActionParameterInfo> Parameters { get; set; } = new();
}

public class ActionParameterInfo
{
    public string Key { get; set; } = default!;

    public string Name { get; set; } = default!;

    public int FieldType { get; set; }

    public bool Required { get; set; }

    public string? Notes { get; set; }

    public string? DefaultValue { get; set; }

    public List<ValidationRuleInfo> Validation { get; set; } = new();

    public List<OptionInfo> Options { get; set; } = new();

    public int Order { get; set; }
}

public class ValidationRuleInfo
{
    public string Type { get; set; } = default!;

    public Dictionary<string, object> Params { get; set; } = new();
}

public class OptionInfo
{
    public string Value { get; set; } = default!;

    public string Text { get; set; } = default!;
}