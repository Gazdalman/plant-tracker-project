using System.ComponentModel.DataAnnotations;

namespace PlantTracker.Model;

public class Project
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; }

    [Range(1000, 999999, ErrorMessage = "Goals must be above $1000 and $999,999.")]
    public float Goal { get; set; }
    public string? Description { get; set; }
    public float EarnedToday { get; set; }
    public int UserID { get; set; }
    public User User { get; set; }
}
