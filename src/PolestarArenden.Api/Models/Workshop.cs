namespace PolestarArenden.Api.Models;

public class Workshop
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    public List<User> Users { get; set; } = [];
}