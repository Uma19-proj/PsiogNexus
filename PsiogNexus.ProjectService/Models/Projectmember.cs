using System;
using System.Collections.Generic;

namespace PsiogNexus.ProjectService.Models;

public partial class Projectmember
{
    public int ProjectMemberId { get; set; }

    public int ProjectId { get; set; }

    public int UserId { get; set; }

    public string Role { get; set; } = null!;

    public DateTime? AddedAt { get; set; }

    public virtual Project? Project { get; set; }
}
