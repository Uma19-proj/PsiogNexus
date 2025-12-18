using System;
using System.Collections.Generic;

namespace PsiogNexus.TaskService.Models;

public partial class WorkItemhistory
{
    public int HistoryId { get; set; }

    public int TaskId { get; set; }

    public string PreviousStatus { get; set; } = null!;

    public string NewStatus { get; set; } = null!;

    public int ChangedBy { get; set; }

    public DateTime? ChangedAt { get; set; }

    public virtual WorkItem? Task { get; set; }
}
