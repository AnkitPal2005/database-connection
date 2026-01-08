using Database.Models;
namespace Database.Repohelper
{
    public interface IStudentRepo
    {
        List<Student> 
            GetAllStudents();
        Student GetStudentById(int id);
    }
}
