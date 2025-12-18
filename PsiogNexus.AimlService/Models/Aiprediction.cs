using System;
using System.Collections.Generic;

namespace PsiogNexus.AimlService.Models;

public partial class Aiprediction
{
    public int PredictionId { get; set; }

    public int TaskId { get; set; }

    public DateOnly? PredictedCompletionDate { get; set; }

    public decimal? PredictedDelayRisk { get; set; }

    public decimal? ConfidenceScore { get; set; }

    public string? ModelVersion { get; set; }

    public DateTime? GeneratedAt { get; set; }
}
