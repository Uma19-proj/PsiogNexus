using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace PsiogNexus.AimlService.Models;

public partial class AimlDbContext : DbContext
{
    public AimlDbContext()
    {
    }

    public AimlDbContext(DbContextOptions<AimlDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aiprediction> Aipredictions { get; set; }

    public virtual DbSet<Airecommendation> Airecommendations { get; set; }

    public virtual DbSet<Aisprintriskanalysis> Aisprintriskanalyses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=aiml_service_db;uid=root;pwd=Psiog@123", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.42-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Aiprediction>(entity =>
        {
            entity.HasKey(e => e.PredictionId).HasName("PRIMARY");

            entity.ToTable("aipredictions");

            entity.HasIndex(e => e.TaskId, "idx_aipredictions_taskid");

            entity.Property(e => e.PredictionId).HasColumnName("PredictionID");
            entity.Property(e => e.ConfidenceScore).HasPrecision(5, 2);
            entity.Property(e => e.GeneratedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.ModelVersion).HasMaxLength(50);
            entity.Property(e => e.PredictedDelayRisk).HasPrecision(5, 2);
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
        });

        modelBuilder.Entity<Airecommendation>(entity =>
        {
            entity.HasKey(e => e.RecommendationId).HasName("PRIMARY");

            entity.ToTable("airecommendations");

            entity.HasIndex(e => e.SuggestedUserId, "SuggestedUserID");

            entity.HasIndex(e => e.TaskId, "idx_airecommendations_taskid");

            entity.Property(e => e.RecommendationId).HasColumnName("RecommendationID");
            entity.Property(e => e.FitScore).HasPrecision(5, 2);
            entity.Property(e => e.GeneratedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Reason).HasColumnType("text");
            entity.Property(e => e.SuggestedUserId).HasColumnName("SuggestedUserID");
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
        });

        modelBuilder.Entity<Aisprintriskanalysis>(entity =>
        {
            entity.HasKey(e => e.AnalysisId).HasName("PRIMARY");

            entity.ToTable("aisprintriskanalysis");

            entity.HasIndex(e => e.SprintId, "idx_aisprintrisk_sprintid");

            entity.Property(e => e.AnalysisId).HasColumnName("AnalysisID");
            entity.Property(e => e.GeneratedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Probability).HasPrecision(5, 2);
            entity.Property(e => e.RiskLevel)
                .HasDefaultValueSql("'Low'")
                .HasColumnType("enum('Low','Medium','High')");
            entity.Property(e => e.RiskReason).HasColumnType("text");
            entity.Property(e => e.SprintId).HasColumnName("SprintID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
