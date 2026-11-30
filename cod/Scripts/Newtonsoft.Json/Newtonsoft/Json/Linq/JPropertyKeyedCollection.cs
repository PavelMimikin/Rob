using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Linq
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	internal class JPropertyKeyedCollection : Collection<JToken>
	{
		private static readonly IEqualityComparer<string> Comparer;

		[Nullable(new byte[] { 2, 1, 1 })]
		private Dictionary<string, JToken> _dictionary;

		public JToken this[string key]
		{
			get
			{
				return null;
			}
		}

		public ICollection<string> Keys
		{
			get
			{
				return null;
			}
		}

		public ICollection<JToken> Values
		{
			get
			{
				return null;
			}
		}

		private void AddKey(string key, JToken item)
		{
		}

		protected void ChangeItemKey(JToken item, string newKey)
		{
		}

		protected override void ClearItems()
		{
		}

		public bool Contains(string key)
		{
			return false;
		}

		private bool ContainsItem(JToken item)
		{
			return false;
		}

		private void EnsureDictionary()
		{
		}

		private string GetKeyForItem(JToken item)
		{
			return null;
		}

		protected override void InsertItem(int index, JToken item)
		{
		}

		public bool Remove(string key)
		{
			return false;
		}

		protected override void RemoveItem(int index)
		{
		}

		private void RemoveKey(string key)
		{
		}

		protected override void SetItem(int index, JToken item)
		{
		}

		public bool TryGetValue(string key, [Nullable(2)][NotNullWhen(true)] out JToken value)
		{
			value = null;
			return false;
		}

		public int IndexOfReference(JToken t)
		{
			return 0;
		}

		public bool Compare(JPropertyKeyedCollection other)
		{
			return false;
		}
	}
}
