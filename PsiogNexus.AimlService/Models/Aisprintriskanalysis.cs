using System;
using System.Collections.Generic;

namespace PsiogNexus.AimlService.Models;

public partial class Aisprintriskanalysis
{
    public int AnalysisId { get; set; }

    public int SprintId { get; set; }

    public string? RiskLevel { get; set; }

    public string? RiskReason { get; set; }

    public decimal? Probability { get; set; }

    public DateTime? GeneratedAt { get; set; }
}
