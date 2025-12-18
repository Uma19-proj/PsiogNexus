using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace PsiogNexus.TaskService.Models;

public partial class WorkItemDbContext : DbContext
{
    public WorkItemDbContext()
    {
    }

    public WorkItemDbContext(DbContextOptions<WorkItemDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<WorkItem> Tasks { get; set; }

    public virtual DbSet<WorkItemhistory> Taskhistories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=task_service_db;uid=root;pwd=Psiog@123", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.42-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<WorkItem>(entity =>
        {
            entity.HasKey(e => e.TaskId).HasName("PRIMARY");

            entity.ToTable("tasks");

            entity.HasIndex(e => e.CreatedBy, "CreatedBy");

            entity.HasIndex(e => e.UpdatedBy, "UpdatedBy");

            entity.HasIndex(e => e.AssignedTo, "idx_tasks_assignedto");

            entity.HasIndex(e => e.ProjectId, "idx_tasks_projectid");

            entity.HasIndex(e => e.SprintId, "idx_tasks_sprintid");

            entity.HasIndex(e => e.Status, "idx_tasks_status");

            entity.Property(e => e.TaskId).HasColumnName("TaskID");
            entity.Property(e => e.Comments).HasColumnType("text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Priority)
                .HasDefaultValueSql("'Medium'")
                .HasColumnType("enum('Low','Medium','High','Critical')");
            entity.Property(e => e.ProjectId).HasColumnName("ProjectID");
            entity.Property(e => e.Severity).HasMaxLength(50);
            entity.Property(e => e.SprintId).HasColumnName("SprintID");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'New'")
                .HasColumnType("enum('New','ToDo','InProgress','Review','Completed')");
            entity.Property(e => e.StoryPoints).HasDefaultValueSql("'0'");
            entity.Property(e => e.TaskType)
                .HasDefaultValueSql("'Task'")
                .HasColumnType("enum('Bug','Task','Feature')");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<WorkItemhistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PRIMARY");

            entity.ToTable("taskhistory");

            entity.HasIndex(e => e.ChangedBy, "ChangedBy");

            entity.HasIndex(e => e.TaskId, "idx_taskhistory_taskid");

            entity.Property(e => e.HistoryId).HasColumnName("HistoryID");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.NewStatus).HasMaxLength(50);
            entity.Property(e => e.PreviousStatus).HasMaxLength(50);
            entity.Property(e => e.TaskId).HasColumnName("TaskID");

            entity.HasOne(d => d.Task).WithMany(p => p.Taskhistories)
                .HasForeignKey(d => d.TaskId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("taskhistory_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
