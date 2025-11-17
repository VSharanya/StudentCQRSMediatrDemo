using MediatR;

namespace StudentCQRSMediatrDemo.Application.Commands.CreateStudent
{
    public record CreateStudentCommand(string Name, int Age, string Course) : IRequest<int>;
}
