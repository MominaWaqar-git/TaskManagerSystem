using Microsoft.AspNetCore.Mvc;
using TaskManagerSystem.Data;
using TaskManagerSystem.Models;
using System.Linq;

namespace TaskManagerSystem.Controllers
{
    public class TaskController : Controller
    {
        DbHelper db = new DbHelper();

        public IActionResult Index()
        {
            return View(db.GetTasks());
        }

        public IActionResult Dashboard()
        {
            var tasks = db.GetTasks();
            ViewBag.Total = tasks.Count;
            ViewBag.Completed = tasks.Count(t => t.IsCompleted);
            ViewBag.Pending = tasks.Count(t => !t.IsCompleted);

            return View(tasks);
        }

        public IActionResult Create()
        {
            return View();
        }

        

        [HttpPost]
        public IActionResult Create(TaskItem task)
        {
            task.IsCompleted = Request.Form["IsCompleted"].Contains("true");

            db.AddTask(task);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var task = db.GetTasks().FirstOrDefault(t => t.Id == id);
            return View(task);
        }

        [HttpPost]
        public IActionResult Edit(TaskItem task, bool? IsCompleted)
        {
            task.IsCompleted = IsCompleted ?? false;
            db.UpdateTask(task);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var task = db.GetTasks().FirstOrDefault(t => t.Id == id);
            return View(task);
        }

        [HttpPost]
        public IActionResult Delete(TaskItem task)
        {
            db.DeleteTask(task.Id);
            return RedirectToAction("Index");
        }
    }
}