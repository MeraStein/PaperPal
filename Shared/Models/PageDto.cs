namespace PaperPal.Shared.Models;

public class PageDto
{
    public int Number { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "Empty";
    public List<ElementTypeBase> Elements { get; set; } = new();
}
