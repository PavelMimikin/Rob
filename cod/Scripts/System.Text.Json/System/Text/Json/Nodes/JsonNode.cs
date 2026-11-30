using System.Runtime.CompilerServices;

namespace System.Text.Json.Nodes
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class JsonNode
	{
		protected static readonly JsonSerializerOptions s_defaultOptions;

		private JsonNode _parent;

		private JsonNodeOptions? _options;

		public JsonNodeOptions? Options
		{
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public JsonNode Parent
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get
			{
				return null;
			}
			internal set
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public JsonNode this[int index]
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get
			{
				return null;
			}
			[System.Runtime.CompilerServices.NullableContext(2)]
			set
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public JsonNode this[string propertyName]
		{
			get
			{
				return null;
			}
			[param: System.Runtime.CompilerServices.Nullable(2)]
			set
			{
			}
		}

		internal JsonNode(JsonNodeOptions? options = null)
		{
		}

		public JsonObject AsObject()
		{
			return null;
		}

		public virtual T GetValue<T>()
		{
			return default(T);
		}

		protected virtual JsonNode GetItem(int index)
		{
			return null;
		}

		protected virtual void SetItem(int index, JsonNode node)
		{
		}

		public JsonValueKind GetValueKind()
		{
			return JsonValueKind.Undefined;
		}

		protected abstract JsonValueKind GetValueKindCore();

		internal void AssignParent(JsonNode parent)
		{
		}

		public override string ToString()
		{
			return null;
		}

		public abstract void WriteTo(Utf8JsonWriter writer, [System.Runtime.CompilerServices.Nullable(2)] JsonSerializerOptions options = null);
	}
}
