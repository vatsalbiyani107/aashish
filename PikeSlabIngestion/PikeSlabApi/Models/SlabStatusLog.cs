// Models/SlabStatusLog.cs
using System.ComponentModel.DataAnnotations;

namespace PikeSlabApi.Models;

public class SlabStatusLog
{
    [Key]
    public int Id { get; set; }
    public string SlabId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
}