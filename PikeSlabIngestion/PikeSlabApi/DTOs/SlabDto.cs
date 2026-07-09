// DTOs/SlabDto.cs
using PikeSlabApi.Models;

namespace PikeSlabApi.DTOs;

public class SlabDto
{
    public string SlabId { get; set; } = string.Empty;
    public SlabStatus Status { get; set; }
    public int LastEvents { get; set; }
}