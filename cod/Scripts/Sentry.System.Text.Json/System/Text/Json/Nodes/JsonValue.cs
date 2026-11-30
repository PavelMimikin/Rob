using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Nodes
{
	[NullableContext(2)]
	[Nullable(0)]
	internal abstract class JsonValue : JsonNode
	{
		internal const string CreateUnreferencedCodeMessage = "Creating JsonValue instances with non-primitive types is not compatible with trimming. It can result in non-primitive types being serialized, which may have their members trimmed.";

		internal const string CreateDynamicCodeMessage = "Creating JsonValue instances with non-primitive types requires generating code at runtime.";

		[NullableContext(1)]
		public static JsonValue Create(bool value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(bool? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(byte value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(byte? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(char value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(char? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(DateTime value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(DateTime? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(DateTimeOffset value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(DateTimeOffset? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(decimal value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(decimal? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(double value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(double? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(Guid value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(Guid? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(short value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(short? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(int value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(int? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(long value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(long? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		[CLSCompliant(false)]
		public static JsonValue Create(sbyte value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[CLSCompliant(false)]
		public static JsonValue Create(sbyte? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		public static JsonValue Create(float value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(float? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(string value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		[CLSCompliant(false)]
		public static JsonValue Create(ushort value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[CLSCompliant(false)]
		public static JsonValue Create(ushort? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		[CLSCompliant(false)]
		public static JsonValue Create(uint value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[CLSCompliant(false)]
		public static JsonValue Create(uint? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[NullableContext(1)]
		[CLSCompliant(false)]
		public static JsonValue Create(ulong value, JsonNodeOptions? options = null)
		{
			return null;
		}

		[CLSCompliant(false)]
		public static JsonValue Create(ulong? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(JsonElement value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create(JsonElement? value, JsonNodeOptions? options = null)
		{
			return null;
		}

		protected JsonValue(JsonNodeOptions? options = null)
		{
		}

		[RequiresUnreferencedCode("Creating JsonValue instances with non-primitive types is not compatible with trimming. It can result in non-primitive types being serialized, which may have their members trimmed. Use the overload that takes a JsonTypeInfo, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("Creating JsonValue instances with non-primitive types requires generating code at runtime.")]
		public static JsonValue Create<T>(T value, JsonNodeOptions? options = null)
		{
			return null;
		}

		public static JsonValue Create<T>(T value, [Nullable(1)] JsonTypeInfo<T> jsonTypeInfo, JsonNodeOptions? options = null)
		{
			return null;
		}

		internal override void GetPath(List<string> path, JsonNode child)
		{
		}

		public abstract bool TryGetValue<T>([NotNullWhen(true)] out T value);

		private static void VerifyJsonElementIsNotArrayOrObject(ref JsonElement element)
		{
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
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			public JsonValue<TValue> _node;

			public string Json
			{
				get
				{
					return null;
				}
			}

			public string Path
			{
				get
				{
					return null;
				}
			}

			public TValue Value
			{
				get
				{
					return default(TValue);
				}
			}

			public DebugView(JsonValue<TValue> node)
			{
			}
		}

		internal readonly TValue Value;

		protected JsonValue(TValue value, JsonNodeOptions? options = null)
		{
		}

		public override T GetValue<T>()
		{
			return default(T);
		}

		public override bool TryGetValue<T>([NotNullWhen(true)] out T value)
		{
			value = default(T);
			return false;
		}

		internal sealed override JsonValueKind GetValueKindCore()
		{
			return JsonValueKind.Undefined;
		}

		internal sealed override bool DeepEqualsCore(JsonNode otherNode)
		{
			return false;
		}

		internal TypeToConvert ConvertJsonElement<TypeToConvert>()
		{
			return default(TypeToConvert);
		}

		internal bool TryConvertJsonElement<TypeToConvert>([NotNullWhen(true)] out TypeToConvert result)
		{
			result = default(TypeToConvert);
			return false;
		}
	}
}
