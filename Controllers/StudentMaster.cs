using CRUDE_Project.DB;
using CRUDE_Project.DTOs;
using CRUDE_Project.Model;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUDE_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("CorsPolicy")]
    public class StudentMaster : ControllerBase
    {
        private readonly StudentDbContext _studentDbContext;
        public StudentMaster(StudentDbContext studentDbContext)
        {
            _studentDbContext = studentDbContext;
        }


        [HttpGet]

        public async Task<IActionResult> GetStudent()
        {
            //var student1 = _studentDbContext.Students.ToList();

            var student = await (from st in _studentDbContext.Students
                                  join d in _studentDbContext.District on st.DistrictId equals d.DistrictID
                                  join dv in _studentDbContext.Division on st.DivisionId equals dv.DivisionID
                                  select new
                                  {
                                      d.DistrictID,
                                      d.DistrictName,
                                      dv.DivisionID,
                                      dv.DivisionName,
                                      st.StudentId,
                                      st.StudentName,
                                      st.MobileNo,
                                      st.Email,
                                      st.Address,
                                  }).ToListAsync();

            return Ok(student);
        }

        [HttpPost]

        public IActionResult SaveStudent(StudentDto student)
        {

            var studentEntity = new Student();

            studentEntity.StudentName = student.StudentName;
            studentEntity.Email = student.Email;
            studentEntity.DivisionId = student.DivisionId;
            studentEntity.DistrictId = student.DistrictId;
            studentEntity.Address = student.Address;
            //studentEntity.Pincode = student.Pincode;
            studentEntity.MobileNo = student.MobileNo;



            _studentDbContext.Students.Add(studentEntity);
            _studentDbContext.SaveChanges();

            return Ok(student);
        }

        [HttpPut("{id}")]

        public IActionResult UpdateStudent(int id, [FromBody] Student student)

        {
            var record = _studentDbContext.Students.Find(id);

            if (id != record.StudentId)
                return BadRequest();

            if (record == null) {

                var NotFoundResponse = new
                {
                    StatusCode = "404",
                    Message = "Student Record Not Found"
                };

                return Ok(NotFoundResponse);
            }
            else
            {
                record.StudentName = student.StudentName;
                record.DivisionId = student.DivisionId;
                record.DistrictId = student.DistrictId;
                record.Email = student.Email;
                record.MobileNo = student.MobileNo;
                record.Address = student.Address;

                _studentDbContext.SaveChanges();

                return Ok(record);
            }
        }

        [HttpDelete("{id}")]

        public IActionResult DeleteStudent(int id) {

            var record = _studentDbContext.Students.Find(id);

            if(record != null)
            {
                _studentDbContext.Students.Remove(record);
                _studentDbContext.SaveChanges();

                return Ok(record);
            }
            else
            {
                return NotFound();
            }
        
        }

        




    }

    
}
