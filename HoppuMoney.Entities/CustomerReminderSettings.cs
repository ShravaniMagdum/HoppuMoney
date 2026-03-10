using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoppuMoney.Entities
{
    [Table("CustomerReminderSettings")]
    public class CustomerReminderSettings : DateEntity
    {
        // CustomerId itself acts as PK (1–1 with CustomerDetails)
        [Key]
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public int DefaultOffsetMinutes { get; set; }
        // Example: -10 (before), 0 (exact), +5 (after)

        public string AlarmTone { get; set; }
        // Example: "default", "tone1.mp3"

        public bool Vibration { get; set; }

        public bool NotificationsEnabled { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual CustomerDetails User { get; set; }
    }
}
