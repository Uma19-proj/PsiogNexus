using System;
using System.Collections.Generic;

namespace PsiogNexus.AimlService.Models;

public partial class Airecommendation
{
    public int RecommendationId { get; set; }

    public int TaskId { get; set; }

    public int? SuggestedUserId { get; set; }

    public decimal? FitScore { get; set; }

    public string? Reason { get; set; }

    public DateTime? GeneratedAt { get; set; }
}
