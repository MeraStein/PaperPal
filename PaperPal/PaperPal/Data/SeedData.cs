using PaperPal.Data;
using PaperPal.Shared.Models;

namespace PaperPal.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            // אם כבר יש נתונים – לא מוסיפים שוב
            if (db.ElementTypes.Any()) return;

            // אלמנט בסיסי - קו מפריד
            var line = new TextElementType
            {
                Type = "Divider",
                Category = "Basic",
                Label = "קו מפריד",
                Icon = "fa-minus",
                Style = "border-bottom: 1px solid gray; margin: 10px 0;"
            };

            //header.
            var header = new TextElementType
            {
                Type = "header",
                Category = "Text & Titles",
                Label = "Header",
                Icon = "assets/icons/control_icons/text&titles_icons/icon_header.png",
                Style = "max-width: 100%; max-height: 100%;overflow: hidden; color: #222; margin: 2% auto; padding: 1%; cursor: text;",
                Content = "Header Goes Here",
                FontSize = 2,
                FontFamily = "'Georgia', serif",
                FontWeight = "bold",
                FontStyle = "normal",
                TextAlign = "center",
            };

            // paragraph.
            var paragraph = new TextElementType
            {
                Type = "paragraph",
                Category = "Text & Titles",
                Label = "Paragraph",
                Icon = "assets/icons/control_icons/text&titles_icons/icon_paragraph.png",
                Style = " max-width: 100%; max-height: 100%; margin: 1% 0; padding: 2%; background: #fff; border: 0.3% dashed #ccc; border-radius: 1%; overflow: hidden",
                Content = "Paragraph Goes Here",
                FontSize = 0.8,
                FontFamily = "'Arial', sans-serif",
                FontWeight = "normal",
                FontStyle = "normal",
                TextAlign = "justify"
            };

            // image.
            var image = new FileElementType
            {
                Type = "image",
                Category = "Images & Media",
                Label = "Image",
                Icon = "assets/icons/control_icons/images&media_icons/icon_image.png",
                Style = "max-width: 200px; border-radius: 8px;"
            };

            // מוסיפים ומעדכנים
            db.ElementTypes.AddRange(line, header, paragraph, image);
            db.SaveChanges();
        }
    }
}
