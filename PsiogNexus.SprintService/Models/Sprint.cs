using System;
using System.Collections.Generic;

namespace PsiogNexus.SprintService.Models;

public partial class Sprint
{
    public int SprintId { get; set; }

    public int ProjectId { get; set; }

    public string Name { get; set; } = null!;

    public string? Goal { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
