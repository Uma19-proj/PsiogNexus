using System;
using System.Collections.Generic;

namespace PsiogNexus.NotificationService.Models;

public partial class Notification
{
    public int NotificationId { get; set; }

    public int UserId { get; set; }

    public string Message { get; set; } = null!;

    public string NotificationType { get; set; } = null!;

    public string? EntityType { get; set; }

    public bool? IsRead { get; set; }

    public DateTime? CreatedAt { get; set; }
}
