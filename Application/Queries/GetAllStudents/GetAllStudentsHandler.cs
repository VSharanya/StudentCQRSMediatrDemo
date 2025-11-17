using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentCQRSMediatrDemo.Data;
using StudentCQRSMediatrDemo.Models;

namespace StudentCQRSMediatrDemo.Application.Queries.GetAllStudents
{
    public class GetAllStudentsHandler
        : IRequestHandler<GetAllStudentsQuery, IEnumerable<Student>>
    {
        private readonly AppDbContext _context;

        public GetAllStudentsHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Students.AsNoTracking().ToListAsync(cancellationToken);
        }
    }
}
