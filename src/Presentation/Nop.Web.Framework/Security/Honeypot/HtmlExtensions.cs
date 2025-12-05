using System;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core.Domain.Security;
using Nop.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.ViewFeatures;


namespace Nop.Web.Framework.Security.Honeypot
{
    public static class HtmlExtensions
    {
        public static HtmlString GenerateHoneypotInput(this HtmlHelper helper)
        {
            var sb = new StringBuilder();

            sb.AppendFormat("<div style=\"display:none;\">");
            sb.Append(Environment.NewLine);

            var securitySettings = EngineContext.Current.Resolve<SecuritySettings>();
            IHtmlContent hpInput = helper.TextBox(securitySettings.HoneypotInputName);
            sb.Append(hpInput.ToString());

            sb.Append(Environment.NewLine);
            sb.Append("</div>");

            return new HtmlString(sb.ToString());

            //var hpInput = helper.TextBox(securitySettings.HoneypotInputName, "", new { @class = "hp" });
            //var hpInput = helper.Hidden(securitySettings.HoneypotInputName);
            //return hpInput;
        }
    }
}
