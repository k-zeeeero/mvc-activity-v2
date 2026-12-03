using MvcActivity.Models;
using MvcActivity.Services;
using MvcActivity.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MvcActivity.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentStore _store;

    public StudentsController(IStudentStore store) => _store = store;

    public IActionResult Index() => View(_store.GetAll());

    public IActionResult Details(int id)
    {
        var student = _store.Find(id);
        if (student is null) return NotFound();
        return View(student);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StudentCreateVm input)
    {
        if (!ModelState.IsValid) return View(input);

        _store.Add(new Student { Name = input.Name, Email = input.Email });
        return RedirectToAction(nameof(Index));
    }
}
