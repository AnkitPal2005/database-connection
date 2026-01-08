using Database.Models;
using Microsoft.Extensions.Options;
namespace Database.Repohelper
{
    public class StudentRepo : IStudentRepo
    {
        private readonly string _appSettingEmail;
        private List<Student> students;
        public StudentRepo(IOptions<AppSettingOptions> options)
        {
            _appSettingEmail = options.Value.Email;
            students = new List<Student>
            {

            new Student{Id=1,Name="Ankit",Email="A@gmail.com",Phone="1111111111", AppSettingEmail=_appSettingEmail},
            new Student{Id=2,Name="Aman",Email="Aman@gmail.com",Phone="2111111111",AppSettingEmail=_appSettingEmail},
            new Student{Id=3,Name="Annu",Email="Annu@gmail.com",Phone="3111111111",AppSettingEmail=_appSettingEmail}
            };
        }
        public List<Student> GetAllStudents()
        {
            return students;
        }
        public Student GetStudentById(int id)
        {
            return students.FirstOrDefault(x => x.Id == id);
        }



    }
}
