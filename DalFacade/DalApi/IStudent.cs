
using DO;

namespace DalApi;

public interface IStudent : ICrud<Student>
{
  public  int GetCode(int studentId, int examId);


}
