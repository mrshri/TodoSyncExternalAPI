using System;
using System.Collections.Generic;
using System.Text;

namespace TodoSyncExternalAPI.Domain.Models
{
    public class Todo
    {
        public int Id { get; set; }   // PK — matches external API Id
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }  // renamed from "completed" — internal naming
        public DateTime SyncedAt { get; set; }  // audit: when was this synced
        public bool IsActive { get; set; } = true;
    }
}
