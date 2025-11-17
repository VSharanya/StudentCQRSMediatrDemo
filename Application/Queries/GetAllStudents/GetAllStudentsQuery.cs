using MediatR;
using StudentCQRSMediatrDemo.Models;

namespace StudentCQRSMediatrDemo.Application.Queries.GetAllStudents
{
    public record GetAllStudentsQuery() : IRequest<IEnumerable<Student>>;
}
