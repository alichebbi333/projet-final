using Application.Common.Constants;
using Application.Common.Validator;
using Application.Features.SmartphoneFeature.Commands;
using FluentValidation;

namespace Application.Features.SmartphoneFeature.Validators
{
    public class AddSmartphoneCommandValidator : ValidatorBase<AddSmartphoneCommand>
    {
        public AddSmartphoneCommandValidator()
        {
            RuleFor(v => v.Price).NotEmpty()
                .WithMessage(ValidationConstants.PriceMustHasValue);



            RuleFor(v => v.Brand).NotEmpty()
               .WithMessage(ValidationConstants.BrandMustHasValue);

        }


    }
}
