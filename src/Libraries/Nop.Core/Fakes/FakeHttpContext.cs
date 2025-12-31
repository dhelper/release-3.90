using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.SessionState;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;


namespace Nop.Core.Fakes
{
    public class FakeHttpContext : HttpContext
    {
        private readonly HttpCookieCollection _cookies;
        private readonly NameValueCollection _formParams;
        private IPrincipal _principal;
        private readonly NameValueCollection _queryStringParams;
        private readonly string _relativeUrl;
        private readonly string _method;
        private readonly Dictionary<string, object> _sessionItems;
        private readonly NameValueCollection _serverVariables;
        private HttpResponseBase _response;
        private HttpRequestBase _request;
        private readonly IDictionary _items;
        private readonly IFeatureCollection _features;
        private readonly IServiceProvider _serviceProvider;

        public static FakeHttpContext Root()
        {
            return new FakeHttpContext("~/");
        }

        public FakeHttpContext(string relativeUrl, string method)
            : this(relativeUrl, method, null, null, null, null, null, null)
        {
        }

        public FakeHttpContext(string relativeUrl)
            : this(relativeUrl, null, null, null, null, null, null)
        {
        }

        public FakeHttpContext(string relativeUrl,
            IPrincipal principal, NameValueCollection formParams,
            NameValueCollection queryStringParams, HttpCookieCollection cookies,
            Dictionary<string, object> sessionItems, NameValueCollection serverVariables)
            : this(relativeUrl, null, principal, formParams, queryStringParams, cookies, sessionItems, serverVariables)
        {
        }

        public FakeHttpContext(string relativeUrl, string method,
            IPrincipal principal, NameValueCollection formParams,
            NameValueCollection queryStringParams, HttpCookieCollection cookies,
            Dictionary<string, object> sessionItems, NameValueCollection serverVariables)
        {
            _relativeUrl = relativeUrl;
            _method = method;
            _principal = principal;
            _formParams = formParams;
            _queryStringParams = queryStringParams;
            _cookies = cookies;
            _sessionItems = sessionItems;
            _serverVariables = serverVariables;

            _items = new Hashtable();
            _features = new FeatureCollection();
            _serviceProvider = null;
        }

        public override IFeatureCollection Features => _features;

        public override HttpRequest Request => throw new NotImplementedException("Use the Request property with HttpRequestBase type instead");

        public override HttpResponse Response => throw new NotImplementedException("Use the Response property with HttpResponseBase type instead");

        public override ConnectionInfo Connection => throw new NotImplementedException();

        public override WebSocketManager WebSockets => throw new NotImplementedException();

        public override ClaimsPrincipal User
        {
            get { return _principal as ClaimsPrincipal ?? new ClaimsPrincipal(_principal); }
            set { _principal = value; }
        }

        public override IDictionary<object, object> Items
        {
            get
            {
                var typedItems = new Dictionary<object, object>();
                foreach (DictionaryEntry entry in _items)
                {
                    typedItems[entry.Key] = entry.Value;
                }
                return typedItems;
            }
            set
            {
                _items.Clear();
                foreach (var item in value)
                {
                    _items[item.Key] = item.Value;
                }
            }
        }

        public override IServiceProvider RequestServices
        {
            get { return _serviceProvider; }
            set { }
        }

        public override CancellationToken RequestAborted { get; set; }

        public override string TraceIdentifier { get; set; }

        public override ISession Session { get; set; }

        public HttpRequestBase RequestBase
        {
            get
            {
                return _request ??
                       new FakeHttpRequest(_relativeUrl, _method, _formParams, _queryStringParams, _cookies, _serverVariables);
            }
        }

        public void SetRequest(HttpRequestBase request)
        {
            _request = request;
        }

        public HttpResponseBase ResponseBase
        {
            get
            {
                return _response ?? new FakeHttpResponse();
            }
        }

        public void SetResponse(HttpResponseBase response)
        {
            _response = response;
        }

        public HttpSessionStateBase SessionState
        {
            get { throw new NotImplementedException("SessionState requires FakeHttpSessionState to be updated for .NET 8 compatibility"); }
        }

        public bool SkipAuthorization { get; set; }

        public override void Abort()
        {
        }
    }
}
