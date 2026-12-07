namespace AnaliticaCritica.Web.Models;

public class ErrorViewModel
{
    public int Codigo { get; set; }
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId) && Codigo >= 500;
}
