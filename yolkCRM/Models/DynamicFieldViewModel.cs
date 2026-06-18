namespace yolkCRM.Models
{
    public class DynamicFieldViewModel
    {
        public string Name { get; set; }
        public string Label { get; set; }
        public string Type { get; set; } // text, select, date, checkbox
        public string? Value { get; set; }
        public List<DynamicFieldOption>? Options { get; set; }
        public int? MaxLength { get; set; }
        public bool Required { get; set; }
    }

    public class DynamicFieldOption
    {
        public string Value { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }
}
