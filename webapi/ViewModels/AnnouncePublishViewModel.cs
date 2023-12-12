namespace webapi.ViewModels;

public class AnnouncePublishViewModel
{
    public int Id { get; set; } 
    public DateTime? ExpirDate { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string PublishContent { get; set; } = string.Empty;
    public DateTime AnnounceDate { get; set; }
}
