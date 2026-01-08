using Microsoft.AspNetCore.Mvc;
using Database.Repohelper;
namespace Database.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepo _repo;
        public StudentController(IStudentRepo repo)
        {
            _repo = repo;
        }
        public IActionResult Index()
        {
            var students = _repo.GetAllStudents();

            return View(students);
        }
        public IActionResult Details(int id)
        {
            var student = _repo.GetStudentById(id);
            return View(student);
        }
        public IActionResult GetById()
        {
            return View();
        }

    }
}
