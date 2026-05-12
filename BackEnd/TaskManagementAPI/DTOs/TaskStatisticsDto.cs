namespace TaskManagementAPI.DTOs
{
    public class TaskStatisticsDto
    {
        public int TotalTasks { get; set; }

        public int PendingTasks { get; set; }

        public int InProgressTasks { get; set; }

        public int DoneTasks { get; set; }

        public int LowPriorityTasks { get; set; }

        public int MediumPriorityTasks { get; set; }

        public int HighPriorityTasks { get; set; }
    }
}