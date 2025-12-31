using FluentValidation;

namespace Nop.Web.Framework.Validators
{
    public static class MyValidatorExtensions
    {
        public static IRuleBuilderOptions<T, string> IsCreditCard<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder.Custom((value, context) =>
            {
                var validator = new CreditCardPropertyValidator();
                var result = validator.IsValid(context);
                if (!result.IsValid)
                {
                    context.AddFailure(result.ErrorMessage);
                }
            });
        }

        public static IRuleBuilderOptions<T, decimal> IsDecimal<T>(this IRuleBuilder<T, decimal> ruleBuilder, decimal maxValue)
        {
            return ruleBuilder.Custom((value, context) =>
            {
                var validator = new DecimalPropertyValidator(maxValue);
                var result = validator.IsValid(context);
                if (!result.IsValid)
                {
                    context.AddFailure(result.ErrorMessage);
                }
            });
        }
    }
}
