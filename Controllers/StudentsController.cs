using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentCQRSMediatrDemo.Application.Commands.CreateStudent;
using StudentCQRSMediatrDemo.Application.Commands.DeleteStudent;
using StudentCQRSMediatrDemo.Application.Commands.UpdateStudent;
using StudentCQRSMediatrDemo.Application.Queries.GetAllStudents;

namespace StudentCQRSMediatrDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new { StudentId = id });
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateStudentCommand command)
        {
            var result = await _mediator.Send(command);
            return result ? Ok("Updated Successfully") : NotFound("Student not found");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteStudentCommand(id));
            return result ? Ok("Deleted Successfully") : NotFound("Student not found");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _mediator.Send(new GetAllStudentsQuery());
            return Ok(students);
        }
    }
}
