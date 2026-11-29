using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json.Nodes;

internal abstract class JsonNode
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CParseAsync_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<JsonNode> _003C_003Et__builder;

		public Stream utf8Json;

		public JsonDocumentOptions documentOptions;

		public CancellationToken cancellationToken;

		public JsonNodeOptions? nodeOptions;

		private ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private JsonNode _parent;

	private JsonNodeOptions? _options;

	public JsonNodeOptions? Options => null;

	public JsonNode? Parent
	{
		get
		{
			return null;
		}
		internal set
		{
		}
	}

	public JsonNode Root => null;

	public JsonNode? this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public JsonNode? this[string propertyName]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal JsonNode(JsonNodeOptions? options = null)
	{
	}

	public JsonArray AsArray()
	{
		return null;
	}

	public JsonObject AsObject()
	{
		return null;
	}

	public JsonValue AsValue()
	{
		return null;
	}

	public string GetPath()
	{
		return null;
	}

	internal abstract void GetPath(List<string> path, JsonNode child);

	public virtual T GetValue<T>() where T : notnull
	{
		return default;
	}

	public JsonNode DeepClone()
	{
		return null;
	}

	internal abstract JsonNode DeepCloneCore();

	public JsonValueKind GetValueKind()
	{
		return JsonValueKind.Undefined;
	}

	internal abstract JsonValueKind GetValueKindCore();

	public string GetPropertyName()
	{
		return null;
	}

	public int GetElementIndex()
	{
		return 0;
	}

	public static bool DeepEquals(JsonNode? node1, JsonNode? node2)
	{
		return false;
	}

	internal abstract bool DeepEqualsCore(JsonNode node);

	[RequiresUnreferencedCode("Creating JsonValue instances with non-primitive types is not compatible with trimming. It can result in non-primitive types being serialized, which may have their members trimmed.")]
	[RequiresDynamicCode("Creating JsonValue instances with non-primitive types requires generating code at runtime.")]
	public void ReplaceWith<T>(T value) where T : notnull
	{
	}

	internal void AssignParent(JsonNode parent)
	{
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	internal static JsonNode ConvertFromValue<T>(T value, JsonNodeOptions? options = null) where T : notnull
	{
		return null;
	}

	public static implicit operator JsonNode(bool value)
	{
		return null;
	}

	public static implicit operator JsonNode?(bool? value)
	{
		return null;
	}

	public static implicit operator JsonNode(byte value)
	{
		return null;
	}

	public static implicit operator JsonNode?(byte? value)
	{
		return null;
	}

	public static implicit operator JsonNode(char value)
	{
		return null;
	}

	public static implicit operator JsonNode?(char? value)
	{
		return null;
	}

	public static implicit operator JsonNode(DateTime value)
	{
		return null;
	}

	public static implicit operator JsonNode?(DateTime? value)
	{
		return null;
	}

	public static implicit operator JsonNode(DateTimeOffset value)
	{
		return null;
	}

	public static implicit operator JsonNode?(DateTimeOffset? value)
	{
		return null;
	}

	public static implicit operator JsonNode(decimal value)
	{
		return null;
	}

	public static implicit operator JsonNode?(decimal? value)
	{
		return null;
	}

	public static implicit operator JsonNode(double value)
	{
		return null;
	}

	public static implicit operator JsonNode?(double? value)
	{
		return null;
	}

	public static implicit operator JsonNode(Guid value)
	{
		return null;
	}

	public static implicit operator JsonNode?(Guid? value)
	{
		return null;
	}

	public static implicit operator JsonNode(short value)
	{
		return null;
	}

	public static implicit operator JsonNode?(short? value)
	{
		return null;
	}

	public static implicit operator JsonNode(int value)
	{
		return null;
	}

	public static implicit operator JsonNode?(int? value)
	{
		return null;
	}

	public static implicit operator JsonNode(long value)
	{
		return null;
	}

	public static implicit operator JsonNode?(long? value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static implicit operator JsonNode(sbyte value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static implicit operator JsonNode?(sbyte? value)
	{
		return null;
	}

	public static implicit operator JsonNode(float value)
	{
		return null;
	}

	public static implicit operator JsonNode?(float? value)
	{
		return null;
	}

	public static implicit operator JsonNode?(string? value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static implicit operator JsonNode(ushort value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static implicit operator JsonNode?(ushort? value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static implicit operator JsonNode(uint value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static implicit operator JsonNode?(uint? value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static implicit operator JsonNode(ulong value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static implicit operator JsonNode?(ulong? value)
	{
		return null;
	}

	public static explicit operator bool(JsonNode value)
	{
		return false;
	}

	public static explicit operator bool?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator byte(JsonNode value)
	{
		return 0;
	}

	public static explicit operator byte?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator char(JsonNode value)
	{
		return '\0';
	}

	public static explicit operator char?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator DateTime(JsonNode value)
	{
		return default;
	}

	public static explicit operator DateTime?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator DateTimeOffset(JsonNode value)
	{
		return default;
	}

	public static explicit operator DateTimeOffset?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator decimal(JsonNode value)
	{
		return 0m;
	}

	public static explicit operator decimal?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator double(JsonNode value)
	{
		return 0.0;
	}

	public static explicit operator double?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator Guid(JsonNode value)
	{
		return default;
	}

	public static explicit operator Guid?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator short(JsonNode value)
	{
		return 0;
	}

	public static explicit operator short?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator int(JsonNode value)
	{
		return 0;
	}

	public static explicit operator int?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator long(JsonNode value)
	{
		return 0L;
	}

	public static explicit operator long?(JsonNode? value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static explicit operator sbyte(JsonNode value)
	{
		return 0;
	}

	[CLSCompliant(false)]
	public static explicit operator sbyte?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator float(JsonNode value)
	{
		return 0f;
	}

	public static explicit operator float?(JsonNode? value)
	{
		return null;
	}

	public static explicit operator string?(JsonNode? value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static explicit operator ushort(JsonNode value)
	{
		return 0;
	}

	[CLSCompliant(false)]
	public static explicit operator ushort?(JsonNode? value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static explicit operator uint(JsonNode value)
	{
		return 0u;
	}

	[CLSCompliant(false)]
	public static explicit operator uint?(JsonNode? value)
	{
		return null;
	}

	[CLSCompliant(false)]
	public static explicit operator ulong(JsonNode value)
	{
		return 0uL;
	}

	[CLSCompliant(false)]
	public static explicit operator ulong?(JsonNode? value)
	{
		return null;
	}

	public static JsonNode? Parse(ref Utf8JsonReader reader, JsonNodeOptions? nodeOptions = null)
	{
		return null;
	}

	public static JsonNode Parse([StringSyntax("Json")] string json, JsonNodeOptions? nodeOptions = null, JsonDocumentOptions documentOptions = default(JsonDocumentOptions))
	{
		return null;
	}

	public static JsonNode Parse(ReadOnlySpan<byte> utf8Json, JsonNodeOptions? nodeOptions = null, JsonDocumentOptions documentOptions = default(JsonDocumentOptions))
	{
		return null;
	}

	public static JsonNode Parse(Stream utf8Json, JsonNodeOptions? nodeOptions = null, JsonDocumentOptions documentOptions = default(JsonDocumentOptions))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CParseAsync_003Ed__103))]
	public static Task<JsonNode> ParseAsync(Stream utf8Json, JsonNodeOptions? nodeOptions = null, JsonDocumentOptions documentOptions = default(JsonDocumentOptions), CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public string ToJsonString(JsonSerializerOptions? options = null)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public abstract void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions? options = null);

	internal PooledByteBufferWriter WriteToPooledBuffer(JsonSerializerOptions options = null, JsonWriterOptions writerOptions = default(JsonWriterOptions), int bufferSize = 16384)
	{
		return null;
	}
}
