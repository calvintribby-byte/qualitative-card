namespace QualitativeKpiSample.Models
{
    public enum ContentBlockType
    {
        Text,
        Heading,
        Image,
        Quote,
        Divider
    }

    public enum TextAlignment
    {
        Left,
        Center,
        Right,
        Justify
    }

    public enum HeadingLevel
    {
        H1 = 1,
        H2 = 2,
        H3 = 3,
        H4 = 4
    }

    public class ContentBlock
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int Order { get; set; }
        public ContentBlockType Type { get; set; }
        public string Content { get; set; } = string.Empty;
        public ContentBlockStyle Style { get; set; } = new();
    }

    public class ContentBlockStyle
    {
        public TextAlignment TextAlignment { get; set; } = TextAlignment.Left;
        public bool IsBold { get; set; }
        public bool IsItalic { get; set; }
        public string TextColor { get; set; } = "#000000";
        public string BackgroundColor { get; set; } = "transparent";
        public HeadingLevel HeadingLevel { get; set; } = HeadingLevel.H2;
        public int FontSize { get; set; } = 16;
        public string ImageUrl { get; set; } = string.Empty;
        public string ImageCaption { get; set; } = string.Empty;
        public int ImageWidth { get; set; } = 100; // percentage
        public string ImageAlignment { get; set; } = "left"; // left, right, center, full
    }
}