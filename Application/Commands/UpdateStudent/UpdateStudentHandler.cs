using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentCQRSMediatrDemo.Data;

namespace StudentCQRSMediatrDemo.Application.Commands.UpdateStudent
{
    public class UpdateStudentHandler
        : IRequestHandler<UpdateStudentCommand, bool>
    {
        private readonly AppDbContext _context;

        public UpdateStudentHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (student == null) return false;

            student.Name = request.Name;
            student.Age = request.Age;
            student.Course = request.Course;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
