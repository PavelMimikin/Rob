using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Protocol;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class SentryContexts : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, ISentryJsonSerializable
	{
		private readonly ConcurrentDictionary<string, object> _innerDictionary;

		public App App
		{
			get
			{
				return null;
			}
		}

		public Browser Browser
		{
			get
			{
				return null;
			}
		}

		public Device Device
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		public SentryFeedback Feedback
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		public OperatingSystem OperatingSystem
		{
			get
			{
				return null;
			}
		}

		public Response Response
		{
			get
			{
				return null;
			}
		}

		public Runtime Runtime
		{
			get
			{
				return null;
			}
		}

		public Gpu Gpu
		{
			get
			{
				return null;
			}
		}

		public Trace Trace
		{
			get
			{
				return null;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public object this[string key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ICollection<string> Keys
		{
			get
			{
				return null;
			}
		}

		public ICollection<object> Values
		{
			get
			{
				return null;
			}
		}

		internal SentryContexts Clone()
		{
			return null;
		}

		internal void CopyTo(SentryContexts to)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static SentryContexts FromJson(JsonElement json)
		{
			return null;
		}

		[NullableContext(2)]
		internal void ReplaceWith(SentryContexts contexts)
		{
		}

		[NullableContext(2)]
		internal SentryContexts NullIfEmpty()
		{
			return null;
		}

		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Add([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<string, object> item)
		{
		}

		public void Clear()
		{
		}

		public bool Contains([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<string, object> item)
		{
			return false;
		}

		public void CopyTo([Nullable(new byte[] { 1, 0, 1, 1 })] KeyValuePair<string, object>[] array, int arrayIndex)
		{
		}

		public bool Remove([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<string, object> item)
		{
			return false;
		}

		public void Add(string key, object value)
		{
		}

		public bool ContainsKey(string key)
		{
			return false;
		}

		public bool Remove(string key)
		{
			return false;
		}

		public bool TryGetValue(string key, out object value)
		{
			value = null;
			return false;
		}
	}
}
