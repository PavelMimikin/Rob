using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Nodes
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class JsonValue : JsonNode
	{
		protected JsonValue(JsonNodeOptions? options)
		{
		}

		public abstract bool TryGetValue<T>([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T value);

		internal static JsonValue CreateFromElement([In][RequiresLocation] ref JsonElement element, JsonNodeOptions? options = null)
		{
			return null;
		}
	}
	[DebuggerDisplay("{ToJsonString(),nq}")]
	[DebuggerTypeProxy(typeof(JsonValue<>.DebugView))]
	internal abstract class JsonValue<TValue> : JsonValue
	{
		[ExcludeFromCodeCoverage]
		[DebuggerDisplay("{Json,nq}")]
		private sealed class DebugView
		{
		}

		internal readonly TValue Value;

		private static readonly JsonValueKind? s_valueKind;

		protected JsonValue(TValue value, JsonNodeOptions? options)
			: base(null)
		{
		}

		public override T GetValue<T>()
		{
			return default(T);
		}

		public override bool TryGetValue<T>([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T value)
		{
			value = default(T);
			return false;
		}

		private static JsonValueKind? DetermineValueKindForType(Type type)
		{
			return null;
		}
	}
}
