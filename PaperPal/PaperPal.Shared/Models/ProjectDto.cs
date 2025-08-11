namespace PaperPal.Shared.Models;

public class ProjectDto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = "";  
    public string Name { get; set; } = "Untitled";
    public List<PageDto> Pages { get; set; } = new();
}
