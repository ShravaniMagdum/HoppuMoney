using System;
using System.ComponentModel.DataAnnotations;

namespace HoppuMoney.Models.Input
{
    public class CustomerReminderSettingsInput
    {
        public Guid UserId { get; set; }

        [Range(-1440, 1440)]
        public int DefaultOffsetMinutes { get; set; }
        // Negative = before scheduled time, Positive = after

        [StringLength(100)]
        public string AlarmTone { get; set; }

        public bool Vibration { get; set; }

        public bool NotificationsEnabled { get; set; }
    }
}
