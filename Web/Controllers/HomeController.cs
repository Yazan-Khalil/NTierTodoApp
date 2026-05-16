using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Web.Models;
using NTierTodoApp.Business;
using Microsoft.VisualBasic;

namespace Web.Controllers;

public class HomeController : Controller
{
    private readonly TaskService taskService;

    public HomeController(TaskService service)
    {
        taskService = service;
    }

    public IActionResult Index()
    {
        var tasks = taskService.GetTasks();
        return View(tasks);
    }

    [HttpPost]
    public IActionResult AddTask(string title)
    {
        if(!string.IsNullOrWhiteSpace(title))
            taskService.AddTask(title);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult CompleteTask(int Id)
    {
        taskService.CompleteTask(Id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult DeleteTask(int Id)
    {
        taskService.DeleteTask(Id);
        return RedirectToAction("Index");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
