namespace PaperPal.Shared.Models
{
    public class ElementTypeBase
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Type { get; set; } = "";
        public string Content { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; } = 100;
        public double Height { get; set; } = 100;
        public string Style { get; set; } = "";
        public string Category { get; set; } = "";
        public string Label { get; set; } = "";
        public string Icon { get; set; } = "";

        public string ToCssString()
        {
            return Style;
        }
    }

    public class TextElementType : ElementTypeBase
    {
        public double FontSize { get; set; } = 1;
        public string FontFamily { get; set; } = "'Arial', sans-serif";
        public string FontWeight { get; set; } = "normal";
        public string FontStyle { get; set; } = "normal";
        public string TextAlign { get; set; } = "center";

        public string ToCssString()
        {
            return Style
                + $" font-size: {FontSize}em; " +
                   $"font-family: {FontFamily}; " +
                   $"font-weight: {FontWeight}; " +
                   $"font-style: {FontStyle}; " +
                   $"text-align: {TextAlign};";
        }
    }

    public class FileElementType : ElementTypeBase
    {
        // שדות ספציפיים לקובץ, אם יש
    }
}
