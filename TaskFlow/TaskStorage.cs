
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace TaskFlow
{
    public static class TaskStorage
    {
        private static readonly string FolderPath =
            Application.LocalUserAppDataPath;

        private static readonly string FilePath =
            Path.Combine(FolderPath, "tasks.json");

        // SAVE TASKS
        public static void SaveTasks(List<Task> tasks)
        {
            Directory.CreateDirectory(FolderPath);

            string json = JsonSerializer.Serialize(
                tasks,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(FilePath, json);
        }

        // LOAD TASKS
        public static List<Task> LoadTasks()
        {
            if (!File.Exists(FilePath))
            {
                return new List<Task>();
            }

            string json = File.ReadAllText(FilePath);

            List<Task> tasks =
                JsonSerializer.Deserialize<List<Task>>(json);

            return tasks ?? new List<Task>();
        }
    }
}
