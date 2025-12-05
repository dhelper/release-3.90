using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;


namespace Nop.Web.Framework.Mvc
{
    public class NopModelBinder : IModelBinder
    {
        private readonly IModelBinder _baseBinder;

        public NopModelBinder(IModelBinder baseBinder)
        {
            _baseBinder = baseBinder;
        }

        public async Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
            {
                throw new ArgumentNullException(nameof(bindingContext));
            }

            await _baseBinder.BindModelAsync(bindingContext);

            if (!bindingContext.Result.IsModelSet)
            {
                return;
            }

            var model = bindingContext.Result.Model;

            if (model != null)
            {
                var modelType = model.GetType();
                var properties = modelType.GetProperties();

                foreach (var property in properties)
                {
                    if (property.PropertyType == typeof(string) && property.CanWrite)
                    {
                        var propertyDescriptor = TypeDescriptor.GetProperties(modelType)[property.Name];
                        if (propertyDescriptor != null)
                        {
                            //developers can mark properties to be excluded from trimming with [NoTrim] attribute
                            if (propertyDescriptor.Attributes.Cast<object>().All(a => a.GetType() != typeof(NoTrimAttribute)))
                            {
                                var stringValue = property.GetValue(model) as string;
                                if (stringValue != null)
                                {
                                    var trimmedValue = string.IsNullOrEmpty(stringValue) ? stringValue : stringValue.Trim();
                                    property.SetValue(model, trimmedValue);
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
