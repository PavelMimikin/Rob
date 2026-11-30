using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Nodes
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[DebuggerDisplay("JsonObject[{Count}]")]
	[DebuggerTypeProxy(typeof(DebugView))]
	public sealed class JsonObject : JsonNode, IDictionary<string, JsonNode>, ICollection<KeyValuePair<string, JsonNode>>, IEnumerable<KeyValuePair<string, JsonNode>>, IEnumerable, IList<KeyValuePair<string, JsonNode>>
	{
		[ExcludeFromCodeCoverage]
		private sealed class DebugView
		{
		}

		private JsonElement? _jsonElement;

		private OrderedDictionary<string, JsonNode> _dictionary;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 1, 2 })]
		private OrderedDictionary<string, JsonNode> Dictionary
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

		ICollection<string> IDictionary<string, JsonNode>.Keys
		{
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 2 })]
		ICollection<JsonNode> IDictionary<string, JsonNode>.Values
		{
			get
			{
				return null;
			}
		}

		bool ICollection<KeyValuePair<string, JsonNode>>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 2 })]
		KeyValuePair<string, JsonNode> IList<KeyValuePair<string, JsonNode>>.this[int index]
		{
			get
			{
				return default(KeyValuePair<string, JsonNode>);
			}
			set
			{
			}
		}

		public JsonObject(JsonNodeOptions? options = null)
		{
		}

		internal JsonObject(JsonElement element, JsonNodeOptions? options = null)
		{
		}

		protected override JsonNode GetItem(int index)
		{
			return null;
		}

		protected override void SetItem(int index, JsonNode value)
		{
		}

		public bool TryGetPropertyValue(string propertyName, [System.Runtime.CompilerServices.Nullable(2)] out JsonNode jsonNode)
		{
			jsonNode = null;
			return false;
		}

		public bool TryGetPropertyValue(string propertyName, [System.Runtime.CompilerServices.Nullable(2)] out JsonNode jsonNode, out int index)
		{
			jsonNode = null;
			index = default(int);
			return false;
		}

		public override void WriteTo(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] JsonSerializerOptions options = null)
		{
		}

		protected override JsonValueKind GetValueKindCore()
		{
			return JsonValueKind.Undefined;
		}

		internal JsonNode GetItem(string propertyName)
		{
			return null;
		}

		internal void SetItem(string propertyName, JsonNode value)
		{
		}

		private void DetachParent(JsonNode item)
		{
		}

		public void Add(string propertyName, [System.Runtime.CompilerServices.Nullable(2)] JsonNode value)
		{
		}

		public bool TryAdd(string propertyName, [System.Runtime.CompilerServices.Nullable(2)] JsonNode value)
		{
			return false;
		}

		public bool TryAdd(string propertyName, [System.Runtime.CompilerServices.Nullable(2)] JsonNode value, out int index)
		{
			index = default(int);
			return false;
		}

		public void Add([System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 2 })] KeyValuePair<string, JsonNode> property)
		{
		}

		public void Clear()
		{
		}

		public bool ContainsKey(string propertyName)
		{
			return false;
		}

		public bool Remove(string propertyName)
		{
			return false;
		}

		bool ICollection<KeyValuePair<string, JsonNode>>.Contains(KeyValuePair<string, JsonNode> item)
		{
			return false;
		}

		void ICollection<KeyValuePair<string, JsonNode>>.CopyTo(KeyValuePair<string, JsonNode>[] array, int index)
		{
		}

		public IEnumerator<KeyValuePair<string, JsonNode>> GetEnumerator()
		{
			return null;
		}

		bool ICollection<KeyValuePair<string, JsonNode>>.Remove(KeyValuePair<string, JsonNode> item)
		{
			return false;
		}

		bool IDictionary<string, JsonNode>.TryGetValue(string propertyName, out JsonNode jsonNode)
		{
			jsonNode = null;
			return false;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private OrderedDictionary<string, JsonNode> InitializeDictionary()
		{
			return null;
		}

		private static OrderedDictionary<string, JsonNode> CreateDictionary(JsonNodeOptions? options, int capacity = 0)
		{
			return null;
		}

		private void GetUnderlyingRepresentation(out OrderedDictionary<string, JsonNode> dictionary, out JsonElement? jsonElement)
		{
			dictionary = null;
			jsonElement = null;
		}

		public KeyValuePair<string, JsonNode> GetAt(int index)
		{
			return default(KeyValuePair<string, JsonNode>);
		}

		public void SetAt(int index, string propertyName, [System.Runtime.CompilerServices.Nullable(2)] JsonNode value)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		public void SetAt(int index, JsonNode value)
		{
		}

		public void Insert(int index, string propertyName, [System.Runtime.CompilerServices.Nullable(2)] JsonNode value)
		{
		}

		public void RemoveAt(int index)
		{
		}

		int IList<KeyValuePair<string, JsonNode>>.IndexOf(KeyValuePair<string, JsonNode> item)
		{
			return 0;
		}

		void IList<KeyValuePair<string, JsonNode>>.Insert(int index, KeyValuePair<string, JsonNode> item)
		{
		}

		void IList<KeyValuePair<string, JsonNode>>.RemoveAt(int index)
		{
		}
	}
}
