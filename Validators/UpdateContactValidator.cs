using FluentValidation;
using ContactsApi.Dtos;
using ContactsApi.Services;

namespace ContactsApi.Validators
{
    public class UpdateContactValidator : AbstractValidator<UpdateContactDto>
    {
        public UpdateContactValidator(IContactService service, IHttpContextAccessor httpContextAccessor)
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(50)
                .Matches(@"^[A-Za-z\- ]+$");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(50)
                .Matches(@"^[A-Za-z\- ]+$");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MustAsync(async (dto, email, ct) =>
                {
                    var id = ExtractIdFromRoute(httpContextAccessor);
                    return !await service.EmailExistsAsync(email, id);
                })
                .WithMessage("Email is already in use.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .Matches(@"^\+998\d{9}$")
                .WithMessage("Phone number must be in +998XXXXXXXXX format.")
                .MustAsync(async (dto, phone, ct) =>
                {
                    var id = ExtractIdFromRoute(httpContextAccessor);
                    return !await service.PhoneNumberExistsAsync(phone, id);
                })
                .WithMessage("Phone number is already in use.");

            RuleFor(x => x.Address)
                .MinimumLength(5)
                .MaximumLength(200)
                .When(x => !string.IsNullOrEmpty(x.Address));
        }

        private Guid ExtractIdFromRoute(IHttpContextAccessor accessor)
        {
            var routeValue = accessor.HttpContext?.Request.RouteValues["id"]?.ToString();
            return Guid.TryParse(routeValue, out var id) ? id : Guid.Empty;
        }
    }
}
