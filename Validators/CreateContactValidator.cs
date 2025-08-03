using FluentValidation;
using ContactsApi.Dtos;
using ContactsApi.Services;

public class CreateContactValidator : AbstractValidator<CreateContactDto>
{
    public CreateContactValidator(IContactService service)
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().MinimumLength(2).MaximumLength(50)
            .Matches("^[A-Za-z\\-\\s]+$").WithMessage("Only letters, hyphens and spaces allowed.");

        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress()
            .MustAsync(async (email, _) => !(await service.EmailExistsAsync(email)))
            .WithMessage("Email is already in use.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"^\+998\d{9}$").WithMessage("Phone number must be in +998XXXXXXXXX format.")
            .MustAsync(async (phone, _) => !(await service.PhoneExistsAsync(phone)))
            .WithMessage("Phone number already exists.");
    }
}
