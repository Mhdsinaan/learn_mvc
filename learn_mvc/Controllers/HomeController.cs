using learn_mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace learn_mvc.Controllers
{
    public class HomeController : Controller
    {
        static List<Student> students = new List<Student>();

        // READ
        public IActionResult Index()
        {
            return View(students);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        public IActionResult Create(Student student)
        {
            student.Id = students.Count + 1; // IMPORTANT
            students.Add(student);
            return RedirectToAction("Index");
        }

        // EDIT - GET
        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(x => x.Id == id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        // EDIT - POST
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            var s = students.FirstOrDefault(x => x.Id == student.Id);
            if (s == null)
                return NotFound();

            s.Name = student.Name;
            s.Age = student.Age;
            s.Department = student.Department;

            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(x => x.Id == id);
            if (student != null)
                students.Remove(student);

            return RedirectToAction("Index");
        }
    }
}
