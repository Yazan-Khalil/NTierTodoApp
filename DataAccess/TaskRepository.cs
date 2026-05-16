using NTierTodoApp.Models;

namespace NTierTodoApp.DataAccess;

public class TaskRepository
{
    private readonly List<TaskItem> tasks = 
    [
        new TaskItem {Id = 1, Title = "Task 1", IsComplete = false},
        new TaskItem {Id = 2, Title = "Task 2", IsComplete = false}
    ];

    public List<TaskItem> GetAll() => tasks;

    public void Add(TaskItem newTask)
    {
        tasks.Add(newTask);
    }

    public TaskItem? GetById(int Id)
    {
        return tasks.FirstOrDefault(t => t.Id == Id);
    }

    public void Delete(int Id)
    {   
        var task = tasks.FirstOrDefault(t => t.Id == Id);
        if(task != null)
            tasks.Remove(task);
    }
}