using MediatR;

namespace StudentCQRSMediatrDemo.Application.Commands.UpdateStudent
{
    public record UpdateStudentCommand(int Id, string Name, int Age, string Course) : IRequest<bool>;
}
