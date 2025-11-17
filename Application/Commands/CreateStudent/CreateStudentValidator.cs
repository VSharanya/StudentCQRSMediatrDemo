using FluentValidation;

namespace StudentCQRSMediatrDemo.Application.Commands.CreateStudent
{
    public class CreateStudentValidator : AbstractValidator<CreateStudentCommand>
    {
        public CreateStudentValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Student name is required.")
                .MinimumLength(3).WithMessage("Name must be at least 3 characters long.");

            RuleFor(x => x.Age)
                .GreaterThan(0).WithMessage("Age must be greater than zero.");

            RuleFor(x => x.Course)
                .NotEmpty().WithMessage("Course is required.");
        }
    }
}
