// Models/Slab.cs
using System.ComponentModel.DataAnnotations;

namespace PikeSlabApi.Models;
public enum SlabStatus
{ InProduction, Rolled, Shipped }

public class Slab
{
    [Key]
    public string SlabId { get; set; } = string.Empty; // Business Key[cite: 1]
    public double Weight { get; set; }    
    public double Length { get; set; }
    public double Width { get; set; }
    public SlabStatus Status { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Native MS SQL Server rowversion concurrency tracker
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}