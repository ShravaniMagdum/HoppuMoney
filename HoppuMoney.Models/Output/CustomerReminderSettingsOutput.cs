using System;

namespace HoppuMoney.Models.Output
{
    public class CustomerReminderSettingsOutput
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public int DefaultOffsetMinutes { get; set; }

        public string AlarmTone { get; set; }

        public bool Vibration { get; set; }

        public bool NotificationsEnabled { get; set; }
    }
}
