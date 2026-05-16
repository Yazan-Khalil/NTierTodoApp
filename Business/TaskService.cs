using NTierTodoApp.Models;
using NTierTodoApp.DataAccess;

namespace NTierTodoApp.Business;

public class TaskService
{
    private readonly TaskRepository repository;

    public TaskService(TaskRepository repo)
    {
        repository = repo;
    }

    public List<TaskItem> GetTasks() => repository.GetAll();

    public void AddTask(string title)
    {
        if(!string.IsNullOrWhiteSpace(title))
        {
            List<TaskItem> tasks = GetTasks();
            int newId = tasks.Count > 0? tasks.Max(t => t.Id) + 1: 1;
            TaskItem newTask = new() { Id = newId, Title = title, IsComplete = false};
            repository.Add(newTask);
        }
    }

    public void CompleteTask(int Id)
    {
        var task = repository.GetById(Id);
        task?.IsComplete = true;
    }

    public void DeleteTask(int Id)
    {
        repository.Delete(Id);
    }
}