using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Nodes
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[DebuggerDisplay("JsonArray[{List.Count}]")]
	[DebuggerTypeProxy(typeof(DebugView))]
	public sealed class JsonArray : JsonNode, IList<JsonNode>, ICollection<JsonNode>, IEnumerable<JsonNode>, IEnumerable
	{
		[ExcludeFromCodeCoverage]
		private sealed class DebugView
		{
		}

		private JsonElement? _jsonElement;

		private List<JsonNode> _list;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 2 })]
		private List<JsonNode> List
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

		bool ICollection<JsonNode>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public JsonArray(JsonNodeOptions options, [ParamCollection][ScopedRef][System.Runtime.CompilerServices.Nullable(new byte[] { 0, 2 })] ReadOnlySpan<JsonNode> items)
		{
		}

		protected override JsonValueKind GetValueKindCore()
		{
			return JsonValueKind.Undefined;
		}

		private void InitializeFromSpan(ReadOnlySpan<JsonNode> items)
		{
		}

		internal JsonArray(JsonElement element, JsonNodeOptions? options = null)
		{
		}

		protected override JsonNode GetItem(int index)
		{
			return null;
		}

		protected override void SetItem(int index, JsonNode value)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override void WriteTo(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] JsonSerializerOptions options = null)
		{
		}

		private List<JsonNode> InitializeList()
		{
			return null;
		}

		private void GetUnderlyingRepresentation(out List<JsonNode> list, out JsonElement? jsonElement)
		{
			list = null;
			jsonElement = null;
		}

		public void Add(JsonNode item)
		{
		}

		public void Clear()
		{
		}

		public bool Contains(JsonNode item)
		{
			return false;
		}

		public int IndexOf(JsonNode item)
		{
			return 0;
		}

		public void Insert(int index, JsonNode item)
		{
		}

		public bool Remove(JsonNode item)
		{
			return false;
		}

		public void RemoveAt(int index)
		{
		}

		void ICollection<JsonNode>.CopyTo(JsonNode[] array, int index)
		{
		}

		public IEnumerator<JsonNode> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private static void DetachParent(JsonNode item)
		{
		}
	}
}
