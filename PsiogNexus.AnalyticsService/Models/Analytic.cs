using System;
using System.Collections.Generic;

namespace PsiogNexus.AnalyticsService.Models;

public partial class Analytic
{
    public int AnalyticsId { get; set; }

    public string EntityType { get; set; } = null!;

    public int EntityId { get; set; }

    public string Action { get; set; } = null!;

    public int? UserId { get; set; }

    public DateTime? CreatedAt { get; set; }
}
