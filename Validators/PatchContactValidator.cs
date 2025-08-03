using ContactsApi.Dtos;
using ContactsApi.Services;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace ContactsApi.Validators
{
    public class PatchContactValidator : AbstractValidator<PatchContactDto>
    {
        public PatchContactValidator(IContactService service, IHttpContextAccessor httpContextAccessor)
        {
            RuleFor(x => x.FirstName)
                .MinimumLength(2)
                .MaximumLength(50)
                .Matches(@"^[A-Za-z\- ]+$")
                .When(x => x.FirstName != null);

            RuleFor(x => x.LastName)
                .MinimumLength(2)
                .MaximumLength(50)
                .Matches(@"^[A-Za-z\- ]+$")
                .When(x => x.LastName != null);

            RuleFor(x => x.Email)
                .EmailAddress()
                .When(x => x.Email != null)
                .MustAsync(async (dto, email, ct) =>
                {
                    var id = ExtractIdFromRoute(httpContextAccessor);
                    return !await service.EmailExistsAsync(email, id);
                })
                .WithMessage("Email is already in use.");

            RuleFor(x => x.PhoneNumber)
                .Matches(@"^\+998\d{9}$")
                .WithMessage("Phone number must be in +998XXXXXXXXX format.")
                .When(x => x.PhoneNumber != null)
                .MustAsync(async (dto, phone, ct) =>
                {
                    var id = ExtractIdFromRoute(httpContextAccessor);
                    return !await service.PhoneNumberExistsAsync(phone, id);
                })
                .WithMessage("Phone number is already in use.");

            RuleFor(x => x.Address)
                .MinimumLength(5)
                .MaximumLength(200)
                .When(x => x.Address != null);
        }

        private Guid ExtractIdFromRoute(IHttpContextAccessor accessor)
        {
            var routeValue = accessor.HttpContext?.Request.RouteValues["id"]?.ToString();
            return Guid.TryParse(routeValue, out var id) ? id : Guid.Empty;
        }
    }
}
