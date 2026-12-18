using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CoreApisWithGlobalDBForjenkins.Models;
namespace CoreApisWithGlobalDBForjenkins.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        CoreapidbContext db;
        public StudentController(CoreapidbContext db)
        {
            this.db = db;
        }
        [HttpGet("all")]
        public List<TblstudentDetail > getStudents()
        {
            return db.TblstudentDetails.ToList();
        }
        [HttpGet("byid/{id}")]
        public  TblstudentDetail  getStudent(int id)
        {
            return db.TblstudentDetails.Find(id);
        }
        [HttpPost("add-student")]
        public TblstudentDetail addStudent(TblstudentDetail s)
        {
            db.TblstudentDetails.Add(s);
            db.SaveChanges();
            return s;
        }
    }
}
