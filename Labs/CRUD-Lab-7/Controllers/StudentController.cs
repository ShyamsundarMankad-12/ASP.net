using CRUD_Lab_7.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.Intrinsics.Arm;

namespace CRUD_Lab_7.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        public static List<Student> students = new List<Student>();



        //ActionResult is Generic class so we have to give return Type in <> and actionresult also makes the simple method to API Controller function
        [HttpGet]
        public  ActionResult<List<Student>> getAll()
        {
            return students;
        }

        [HttpPost]
        public ActionResult<String>  add(Student st)
        {
            students.Add(st);
            return "Added";
        }

        [HttpDelete("{id}")]
        public ActionResult<String> delete(int id)
        {
            var s = students.Find(s=>s.rno==id);
            students.Remove(s);
            return "Student Deleted";
        }

        [HttpPatch("{id}")]
        public ActionResult<Student> update(int id,String name)
        {
            var s = students.FindIndex(s => s.rno == id);
            //patchMethod full object is not changed
            students[s].name = name;

            return students[s];

            //if we want to change the whole object then put
            //students[s] = s1;

        }
    }
}
