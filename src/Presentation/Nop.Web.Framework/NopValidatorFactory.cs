using System;
using FluentValidation;
using Nop.Core.Infrastructure;

namespace Nop.Web.Framework
{
    public class NopValidatorFactory : IValidatorFactory
    {
        public IValidator<T> GetValidator<T>()
        {
            return GetValidator(typeof(T)) as IValidator<T>;
        }

        public IValidator GetValidator(Type type)
        {
            if (type != null)
            {
                try
                {
                    // Attempt to resolve validator from the container
                    var validatorType = typeof(IValidator<>).MakeGenericType(type);
                    var instance = EngineContext.Current.ContainerManager.ResolveUnregistered(validatorType);
                    return instance as IValidator;
                }
                catch
                {
                    // If validator cannot be resolved, return null
                    return null;
                }
            }
            return null;
        }
    }
}
