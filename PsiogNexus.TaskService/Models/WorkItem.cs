using System;
using System.Collections.Generic;

namespace PsiogNexus.TaskService.Models;

public partial class WorkItem
{
    public int TaskId { get; set; }

    public int ProjectId { get; set; }

    public int? SprintId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? TaskType { get; set; }

    public string? Priority { get; set; }

    public string? Status { get; set; }

    public int? StoryPoints { get; set; }

    public string? Severity { get; set; }

    public int? AssignedTo { get; set; }

    public int CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public string? Comments { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<WorkItemhistory> Taskhistories { get; set; } = new List<WorkItemhistory>();
}
