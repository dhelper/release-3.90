using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Web;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc.ViewFeatures;


namespace Nop.Web.Framework.UI
{
    public static class DataListExtensions
    {
        public static IHtmlContent DataList<T>(this HtmlHelper helper, IEnumerable<T> items, int columns,
            Func<T, IHtmlContent> template)
            where T : class
        {
            if (items == null)
                return new Microsoft.AspNetCore.Html.HtmlString("");

            var sb = new StringBuilder();
            sb.Append("<table>");

            int cellIndex = 0;

            foreach (T item in items)
            {
                if (cellIndex == 0)
                    sb.Append("<tr>");

                sb.Append("<td");
                sb.Append(">");

                var htmlContent = template(item);
using (var writer = new StringWriter())
                {
                    htmlContent.WriteTo(writer, HtmlEncoder.Default);
                    sb.Append(writer.ToString());
                }
                sb.Append("</td>");

                cellIndex++;

                if (cellIndex == columns)
                {
                    cellIndex = 0;
                    sb.Append("</tr>");
                }
            }

            if (cellIndex != 0)
            {
                for (; cellIndex < columns; cellIndex++)
                {
                    sb.Append("<td>&nbsp;</td>");
                }

                sb.Append("</tr>");
            }

            sb.Append("</table>");

            return new Microsoft.AspNetCore.Html.HtmlString(sb.ToString());
        }
    }
}
