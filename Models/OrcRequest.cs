using System.Text.Json.Serialization;

public class OrcRequest
{
    public string Question { get; set; }
    [JsonIgnore]
    public string? Id { get; set; }
}