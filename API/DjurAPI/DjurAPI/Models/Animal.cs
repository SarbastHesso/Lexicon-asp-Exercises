namespace DjurAPI.Models;

public class Animal
{
    public int? Id { get; set; }

    public string Species { get; set; } = null!;

    public decimal Weight { get; set; }

    public bool Flying { get; set; }

    public DateTime Created { get; set; }
}
