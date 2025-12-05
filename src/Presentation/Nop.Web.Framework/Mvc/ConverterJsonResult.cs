using System;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Nop.Core;
using Microsoft.AspNetCore.Mvc;


namespace Nop.Web.Framework.Mvc
{
    /// <summary>
    /// Represents custom JsonResult with using Json converters
    /// </summary>
    public class ConverterJsonResult : JsonResult
    {
        #region Fields

        private readonly JsonConverter[] _converters;

        #endregion

        #region Ctor

        public ConverterJsonResult(object value, params JsonConverter[] converters) : base(value)
        {
            _converters = converters;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Enables processing of the result of an action method
        /// </summary>
        /// <param name="context">The context within which the result is executed</param>
        public override async Task ExecuteResultAsync(ActionContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            if (context.HttpContext == null || context.HttpContext.Response == null)
                return;

            context.HttpContext.Response.ContentType = !string.IsNullOrEmpty(ContentType) ? ContentType : MimeTypes.ApplicationJson;

            //serialize data with any converters
            if (Value != null)
            {
                var json = JsonConvert.SerializeObject(Value, _converters);
                var bytes = Encoding.UTF8.GetBytes(json);
                await context.HttpContext.Response.Body.WriteAsync(bytes, 0, bytes.Length);
            }
        }

        #endregion
    }
}
