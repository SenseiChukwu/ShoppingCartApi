public class ResponseDetails
{
    public bool isSuccess { get; set; }
    public string? message { get; set; }
    public Dictionary<string, ItemDetails>? cart { get; set; }
}