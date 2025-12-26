using Microsoft.AspNetCore.Mvc;
using StudentMvc.Models;
namespace StudentMvc.Controllers;
public class StudentsController : Controller
{
    private static readonly List<Student> _students = new()
    {
        new Student { Id = 1, Name = "Ahmet",  Age = 20 },
        new Student { Id = 2, Name = "Ayşe",   Age = 21 },
        new Student { Id = 3, Name = "Mehmet", Age = 22 }
    };
    public IActionResult Index()
    {        
        return View(_students);    
    }

    // GET: /Students/Create
[HttpGet]
public IActionResult Create()
{
     return View(new Student());
}
// ... (Önceki kodlar buraya kadar aynı)

    // GET: /Students/Edit/5
    public IActionResult Edit(int id)
    {
        // Listeden düzenlenecek öğrenciyi bul
        var student = _students.FirstOrDefault(s => s.Id == id);
        
        if (student == null)
        {
            return NotFound();
        }
        
        return View(student);
    }

    // POST: /Students/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Student model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Listeden mevcut öğrenciyi bul ve bilgilerini güncelle
        var existingStudent = _students.FirstOrDefault(s => s.Id == model.Id);
        if (existingStudent != null)
        {
            existingStudent.Name = model.Name;
            existingStudent.Age = model.Age;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Students/Delete/5 (Silme onay sayfası)
    public IActionResult Delete(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }

    // POST: /Students/Delete/5 (Gerçek silme işlemi)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student != null)
        {
            _students.Remove(student);
        }
        return RedirectToAction(nameof(Index));
    }

// ... (Sınıfın kapanış parantezi)


// POST: /Students/Create
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Student model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    // Id vermek için 
    int newId = _students.Any() ? _students.Max(s => s.Id) + 1 : 1;
    model.Id = newId;
    _students.Add(model);
    return RedirectToAction(nameof(Index));
}

}