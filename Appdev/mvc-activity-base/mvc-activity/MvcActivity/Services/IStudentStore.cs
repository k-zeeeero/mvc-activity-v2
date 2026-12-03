using MvcActivity.Models;

namespace MvcActivity.Services;

public interface IStudentStore
{
    IReadOnlyList<Student> GetAll();
    Student? Find(int id);
    void Add(Student student);
}
