// DTOs/SlabIngestDto.cs
using PikeSlabApi.Models;
using System.ComponentModel.DataAnnotations;

namespace PikeSlabApi.DTOs;

public class SlabIngestDto
{
    [Required] public string SlabId { get; set; } = string.Empty;
    [Required] public double Weight { get; set; }
    [Required] public double Length { get; set; }
    [Required] public double Width { get; set; }
    [Required] public string Status { get; set; } = string.Empty;
}