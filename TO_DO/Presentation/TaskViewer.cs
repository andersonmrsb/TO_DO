using TO_DO.Models;


namespace TO_DO.Presentation
{
    internal class TaskViewer
    {
        public void ShowTask(TodoTask task)
        {
            task.ShowTaskType();

            Console.WriteLine($"ID; {task.ID}");
            Console.WriteLine($"Title: {task.Title}");
            Console.WriteLine($"Description: {task.Description}");
            Console.WriteLine($"Status: {task.Status}");

            Console.WriteLine();

        }
    }
}
