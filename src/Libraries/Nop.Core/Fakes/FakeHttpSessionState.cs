using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Microsoft.AspNetCore.SystemWebAdapters;
using System.Web.SessionState;

namespace Nop.Core.Fakes
{
    public class FakeHttpSessionState : HttpSessionStateBase
    {
        private readonly Dictionary<string, object> _sessionItems;
        private readonly NameValueCollection _keysCollection;

        public FakeHttpSessionState(Dictionary<string, object> sessionItems)
        {
            _sessionItems = sessionItems ?? new Dictionary<string, object>();
            _keysCollection = new NameValueCollection();
            foreach (var key in _sessionItems.Keys)
            {
                _keysCollection.Add(key, null);
            }
        }

        public override int Count
        {
            get { return _sessionItems.Count; }
        }

        public override NameObjectCollectionBase.KeysCollection Keys
        {
            get { return _keysCollection.Keys; }
        }

        public override object this[string name]
        {
            get
            {
                _sessionItems.TryGetValue(name, out var value);
                return value;
            }
            set
            {
                _sessionItems[name] = value;
                if (!_keysCollection.AllKeys.Contains(name))
                {
                    _keysCollection.Add(name, null);
                }
            }
        }

        public bool Exists(string key)
        {
            return _sessionItems.ContainsKey(key) && _sessionItems[key] != null;
        }

        public override void Add(string name, object value)
        {
            _sessionItems[name] = value;
            if (!_keysCollection.AllKeys.Contains(name))
            {
                _keysCollection.Add(name, null);
            }
        }

        public override void Remove(string name)
        {
            _sessionItems.Remove(name);
            _keysCollection.Remove(name);
        }
    }
}
