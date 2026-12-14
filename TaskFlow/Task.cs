
namespace TaskFlow
{
    public class Task
    {
        public string TaskName { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }

        public Task()
        {
            TaskName = "";
            Priority = "Medium";
            Status = "Pending";
        }

        public Task(string taskName, string priority)
        {
            TaskName = taskName;
            Priority = priority;
            Status = "Pending";
        }
    }
}
