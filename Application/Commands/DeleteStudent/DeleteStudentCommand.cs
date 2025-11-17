using MediatR;

namespace StudentCQRSMediatrDemo.Application.Commands.DeleteStudent
{
    public record DeleteStudentCommand(int Id) : IRequest<bool>;
}
