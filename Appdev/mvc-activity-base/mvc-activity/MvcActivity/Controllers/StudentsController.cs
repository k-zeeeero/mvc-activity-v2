using MvcActivity.Services;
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
}
