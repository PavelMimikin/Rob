using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class RedactedHeaders : IDictionary<string, string>, ICollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
	{
		private static readonly string[] SensitiveKeys;

		private readonly Dictionary<string, string> _inner;

		public string this[string key]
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

		public ICollection<string> Values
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

		private static string Redact(string key, string value)
		{
			return null;
		}

		public void Add(string key, string value)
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

		public bool TryGetValue(string key, out string value)
		{
			value = null;
			return false;
		}

		public void Add([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<string, string> item)
		{
		}

		public void Clear()
		{
		}

		public bool Contains([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<string, string> item)
		{
			return false;
		}

		public void CopyTo([Nullable(new byte[] { 1, 0, 1, 1 })] KeyValuePair<string, string>[] array, int arrayIndex)
		{
		}

		public bool Remove([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<string, string> item)
		{
			return false;
		}

		public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public static implicit operator RedactedHeaders(Dictionary<string, string> source)
		{
			return null;
		}
	}
}
