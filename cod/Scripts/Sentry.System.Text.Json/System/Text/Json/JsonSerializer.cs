using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;

namespace System.Text.Json
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class JsonSerializer
	{
		[CompilerGenerated]
		private sealed class _003C_003CDeserializeAsyncEnumerableCore_003Eg__CreateAsyncEnumerable_007C90_0_003Ed<T> : IAsyncEnumerable<T>, IAsyncEnumerator<T>, IAsyncDisposable, IValueTaskSource<bool>, IValueTaskSource, IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncIteratorMethodBuilder _003C_003Et__builder;

			public ManualResetValueTaskSourceCore<bool> _003C_003Ev__promiseOfValueOrEnd;

			private T _003C_003E2__current;

			private bool _003C_003Ew__disposeMode;

			private CancellationTokenSource _003C_003Ex__combinedTokens;

			private int _003C_003El__initialThreadId;

			private JsonTypeInfo<Queue<T>> queueTypeInfo;

			public JsonTypeInfo<Queue<T>> _003C_003E3__queueTypeInfo;

			private Stream utf8Json;

			public Stream _003C_003E3__utf8Json;

			private CancellationToken cancellationToken;

			public CancellationToken _003C_003E3__cancellationToken;

			private ReadBufferState _003CbufferState_003E5__2;

			private ReadStack _003CreadStack_003E5__3;

			private JsonReaderState _003CjsonReaderState_003E5__4;

			private ConfiguredValueTaskAwaiter<ReadBufferState> _003C_003Eu__1;

			private Queue<T> _003Cqueue_003E5__5;

			T IAsyncEnumerator<T>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(T);
				}
			}

			[DebuggerHidden]
			public _003C_003CDeserializeAsyncEnumerableCore_003Eg__CreateAsyncEnumerable_007C90_0_003Ed(int _003C_003E1__state)
			{
			}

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

			[DebuggerHidden]
			IAsyncEnumerator<T> IAsyncEnumerable<T>.GetAsyncEnumerator(CancellationToken cancellationToken = default(CancellationToken))
			{
				return null;
			}

			[DebuggerHidden]
			ValueTask<bool> IAsyncEnumerator<T>.MoveNextAsync()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ValueTask<bool>);
			}

			[DebuggerHidden]
			bool IValueTaskSource<bool>.GetResult(short token)
			{
				return false;
			}

			[DebuggerHidden]
			ValueTaskSourceStatus IValueTaskSource<bool>.GetStatus(short token)
			{
				return (ValueTaskSourceStatus)0;
			}

			[DebuggerHidden]
			void IValueTaskSource<bool>.OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
			{
			}

			[DebuggerHidden]
			void IValueTaskSource.GetResult(short token)
			{
			}

			[DebuggerHidden]
			ValueTaskSourceStatus IValueTaskSource.GetStatus(short token)
			{
				return (ValueTaskSourceStatus)0;
			}

			[DebuggerHidden]
			void IValueTaskSource.OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
			{
			}

			[DebuggerHidden]
			ValueTask IAsyncDisposable.DisposeAsync()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ValueTask);
			}
		}

		internal const string SerializationUnreferencedCodeMessage = "JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.";

		internal const string SerializationRequiresDynamicCodeMessage = "JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.";

		[CompilerGenerated]
		private static readonly bool _003CIsReflectionEnabledByDefault_003Ek__BackingField;

		internal const string IdPropertyName = "$id";

		internal const string RefPropertyName = "$ref";

		internal const string TypePropertyName = "$type";

		internal const string ValuesPropertyName = "$values";

		private static readonly byte[] s_idPropertyName;

		private static readonly byte[] s_refPropertyName;

		private static readonly byte[] s_typePropertyName;

		private static readonly byte[] s_valuesPropertyName;

		internal static readonly JsonEncodedText s_metadataId;

		internal static readonly JsonEncodedText s_metadataRef;

		internal static readonly JsonEncodedText s_metadataType;

		internal static readonly JsonEncodedText s_metadataValues;

		internal const float FlushThreshold = 0.9f;

		public static bool IsReflectionEnabledByDefault
		{
			[CompilerGenerated]
			get
			{
				return _003CIsReflectionEnabledByDefault_003Ek__BackingField;
			}
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static TValue Deserialize<TValue>([Nullable(1)] this JsonDocument document, JsonSerializerOptions options = null)
		{
			return default(TValue);
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static object Deserialize(this JsonDocument document, Type returnType, [Nullable(2)] JsonSerializerOptions options = null)
		{
			return null;
		}

		public static TValue Deserialize<TValue>(this JsonDocument document, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		public static object Deserialize(this JsonDocument document, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static object Deserialize(this JsonDocument document, Type returnType, JsonSerializerContext context)
		{
			return null;
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static TValue Deserialize<TValue>(this JsonElement element, JsonSerializerOptions options = null)
		{
			return default(TValue);
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static object Deserialize(this JsonElement element, [Nullable(1)] Type returnType, JsonSerializerOptions options = null)
		{
			return null;
		}

		[NullableContext(2)]
		public static TValue Deserialize<TValue>(this JsonElement element, [Nullable(1)] JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		public static object Deserialize(this JsonElement element, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static object Deserialize(this JsonElement element, Type returnType, JsonSerializerContext context)
		{
			return null;
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static TValue Deserialize<TValue>(this JsonNode node, JsonSerializerOptions options = null)
		{
			return default(TValue);
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static object Deserialize(this JsonNode node, [Nullable(1)] Type returnType, JsonSerializerOptions options = null)
		{
			return null;
		}

		[NullableContext(2)]
		public static TValue Deserialize<TValue>(this JsonNode node, [Nullable(1)] JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		[NullableContext(2)]
		public static object Deserialize(this JsonNode node, [Nullable(1)] JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static object Deserialize([Nullable(2)] this JsonNode node, Type returnType, JsonSerializerContext context)
		{
			return null;
		}

		private static TValue ReadFromNode<TValue>(JsonNode node, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		private static object ReadFromNodeAsObject(JsonNode node, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static JsonDocument SerializeToDocument<TValue>(TValue value, [Nullable(2)] JsonSerializerOptions options = null)
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static JsonDocument SerializeToDocument([Nullable(2)] object value, Type inputType, [Nullable(2)] JsonSerializerOptions options = null)
		{
			return null;
		}

		public static JsonDocument SerializeToDocument<TValue>(TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return null;
		}

		public static JsonDocument SerializeToDocument([Nullable(2)] object value, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static JsonDocument SerializeToDocument([Nullable(2)] object value, Type inputType, JsonSerializerContext context)
		{
			return null;
		}

		private static JsonDocument WriteDocument<TValue>([In][IsReadOnly] ref TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return null;
		}

		private static JsonDocument WriteDocumentAsObject(object value, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static JsonElement SerializeToElement<TValue>([Nullable(1)] TValue value, JsonSerializerOptions options = null)
		{
			return default(JsonElement);
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static JsonElement SerializeToElement(object value, [Nullable(1)] Type inputType, JsonSerializerOptions options = null)
		{
			return default(JsonElement);
		}

		public static JsonElement SerializeToElement<TValue>(TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(JsonElement);
		}

		public static JsonElement SerializeToElement([Nullable(2)] object value, JsonTypeInfo jsonTypeInfo)
		{
			return default(JsonElement);
		}

		public static JsonElement SerializeToElement([Nullable(2)] object value, Type inputType, JsonSerializerContext context)
		{
			return default(JsonElement);
		}

		private static JsonElement WriteElement<TValue>([In][IsReadOnly] ref TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(JsonElement);
		}

		private static JsonElement WriteElementAsObject(object value, JsonTypeInfo jsonTypeInfo)
		{
			return default(JsonElement);
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static JsonNode SerializeToNode<TValue>([Nullable(1)] TValue value, JsonSerializerOptions options = null)
		{
			return null;
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static JsonNode SerializeToNode(object value, [Nullable(1)] Type inputType, JsonSerializerOptions options = null)
		{
			return null;
		}

		public static JsonNode SerializeToNode<TValue>(TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return null;
		}

		[NullableContext(2)]
		public static JsonNode SerializeToNode(object value, [Nullable(1)] JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static JsonNode SerializeToNode([Nullable(2)] object value, Type inputType, JsonSerializerContext context)
		{
			return null;
		}

		private static JsonNode WriteNode<TValue>([In][IsReadOnly] ref TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return null;
		}

		private static JsonNode WriteNodeAsObject(object value, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		private static JsonTypeInfo GetTypeInfo(JsonSerializerOptions options, Type inputType)
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		private static JsonTypeInfo<T> GetTypeInfo<T>(JsonSerializerOptions options)
		{
			return null;
		}

		private static JsonTypeInfo GetTypeInfo(JsonSerializerContext context, Type inputType)
		{
			return null;
		}

		private static void ValidateInputType(object value, Type inputType)
		{
		}

		internal static bool IsValidNumberHandlingValue(JsonNumberHandling handling)
		{
			return false;
		}

		internal static bool IsValidCreationHandlingValue(JsonObjectCreationHandling handling)
		{
			return false;
		}

		internal static bool IsValidUnmappedMemberHandlingValue(JsonUnmappedMemberHandling handling)
		{
			return false;
		}

		internal static T UnboxOnRead<T>(object value)
		{
			return default(T);
		}

		internal static T UnboxOnWrite<T>(object value)
		{
			return default(T);
		}

		internal static bool TryReadMetadata(JsonConverter converter, JsonTypeInfo jsonTypeInfo, ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
			return false;
		}

		internal static bool IsMetadataPropertyName(ReadOnlySpan<byte> propertyName, PolymorphicTypeResolver resolver)
		{
			return false;
		}

		internal static MetadataPropertyName GetMetadataPropertyName(ReadOnlySpan<byte> propertyName, PolymorphicTypeResolver resolver)
		{
			return MetadataPropertyName.None;
		}

		internal static bool TryHandleReferenceFromJsonElement(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state, JsonElement element, [NotNullWhen(true)] out object referenceValue)
		{
			referenceValue = null;
			return false;
		}

		internal static bool TryHandleReferenceFromJsonNode(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state, JsonNode jsonNode, [NotNullWhen(true)] out object referenceValue)
		{
			referenceValue = null;
			return false;
		}

		internal static void ValidateMetadataForObjectConverter(ref ReadStack state)
		{
		}

		internal static void ValidateMetadataForArrayConverter(JsonConverter converter, ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
		}

		internal static T ResolveReferenceId<T>(ref ReadStack state)
		{
			return default(T);
		}

		internal static JsonPropertyInfo LookupProperty(object obj, ReadOnlySpan<byte> unescapedPropertyName, ref ReadStack state, JsonSerializerOptions options, out bool useExtensionProperty, bool createExtensionProperty = true)
		{
			useExtensionProperty = default(bool);
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static ReadOnlySpan<byte> GetPropertyName([ScopedRef] ref ReadStack state, ref Utf8JsonReader reader)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<byte>);
		}

		internal static void CreateExtensionDataProperty(object obj, JsonPropertyInfo jsonPropertyInfo, JsonSerializerOptions options)
		{
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static TValue Deserialize<TValue>([Nullable(0)] ReadOnlySpan<byte> utf8Json, JsonSerializerOptions options = null)
		{
			return default(TValue);
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static object Deserialize([Nullable(0)] ReadOnlySpan<byte> utf8Json, [Nullable(1)] Type returnType, JsonSerializerOptions options = null)
		{
			return null;
		}

		[NullableContext(2)]
		public static TValue Deserialize<TValue>([Nullable(0)] ReadOnlySpan<byte> utf8Json, [Nullable(1)] JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		[NullableContext(0)]
		public static object Deserialize(ReadOnlySpan<byte> utf8Json, [Nullable(1)] JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static object Deserialize([Nullable(0)] ReadOnlySpan<byte> utf8Json, Type returnType, JsonSerializerContext context)
		{
			return null;
		}

		private static TValue ReadFromSpan<TValue>(ReadOnlySpan<byte> utf8Json, JsonTypeInfo<TValue> jsonTypeInfo, int? actualByteCount = null)
		{
			return default(TValue);
		}

		private static object ReadFromSpanAsObject(ReadOnlySpan<byte> utf8Json, JsonTypeInfo jsonTypeInfo, int? actualByteCount = null)
		{
			return null;
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static ValueTask<TValue> DeserializeAsync<TValue>([Nullable(1)] Stream utf8Json, JsonSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask<TValue>);
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static TValue Deserialize<TValue>([Nullable(1)] Stream utf8Json, JsonSerializerOptions options = null)
		{
			return default(TValue);
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static ValueTask<object> DeserializeAsync(Stream utf8Json, Type returnType, [Nullable(2)] JsonSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask<object>);
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static object Deserialize(Stream utf8Json, Type returnType, [Nullable(2)] JsonSerializerOptions options = null)
		{
			return null;
		}

		public static ValueTask<TValue> DeserializeAsync<TValue>(Stream utf8Json, JsonTypeInfo<TValue> jsonTypeInfo, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask<TValue>);
		}

		public static ValueTask<object> DeserializeAsync(Stream utf8Json, JsonTypeInfo jsonTypeInfo, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask<object>);
		}

		public static TValue Deserialize<TValue>(Stream utf8Json, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		public static object Deserialize(Stream utf8Json, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static ValueTask<object> DeserializeAsync(Stream utf8Json, Type returnType, JsonSerializerContext context, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask<object>);
		}

		public static object Deserialize(Stream utf8Json, Type returnType, JsonSerializerContext context)
		{
			return null;
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static IAsyncEnumerable<TValue> DeserializeAsyncEnumerable<TValue>([Nullable(1)] Stream utf8Json, JsonSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public static IAsyncEnumerable<TValue> DeserializeAsyncEnumerable<TValue>(Stream utf8Json, JsonTypeInfo<TValue> jsonTypeInfo, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		private static IAsyncEnumerable<T> DeserializeAsyncEnumerableCore<T>(Stream utf8Json, JsonTypeInfo<T> jsonTypeInfo, CancellationToken cancellationToken)
		{
			return null;
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static TValue Deserialize<TValue>([Nullable(1)][StringSyntax("Json")] string json, JsonSerializerOptions options = null)
		{
			return default(TValue);
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static TValue Deserialize<TValue>([Nullable(0)][StringSyntax("Json")] ReadOnlySpan<char> json, JsonSerializerOptions options = null)
		{
			return default(TValue);
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static object Deserialize([StringSyntax("Json")] string json, Type returnType, [Nullable(2)] JsonSerializerOptions options = null)
		{
			return null;
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static object Deserialize([Nullable(0)][StringSyntax("Json")] ReadOnlySpan<char> json, [Nullable(1)] Type returnType, JsonSerializerOptions options = null)
		{
			return null;
		}

		public static TValue Deserialize<TValue>([StringSyntax("Json")] string json, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		[NullableContext(2)]
		public static TValue Deserialize<TValue>([Nullable(0)][StringSyntax("Json")] ReadOnlySpan<char> json, [Nullable(1)] JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		public static object Deserialize([StringSyntax("Json")] string json, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		[NullableContext(0)]
		public static object Deserialize([StringSyntax("Json")] ReadOnlySpan<char> json, [Nullable(1)] JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static object Deserialize([StringSyntax("Json")] string json, Type returnType, JsonSerializerContext context)
		{
			return null;
		}

		public static object Deserialize([Nullable(0)][StringSyntax("Json")] ReadOnlySpan<char> json, Type returnType, JsonSerializerContext context)
		{
			return null;
		}

		private static TValue ReadFromSpan<TValue>(ReadOnlySpan<char> json, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		private static object ReadFromSpanAsObject(ReadOnlySpan<char> json, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static TValue Deserialize<TValue>(ref Utf8JsonReader reader, JsonSerializerOptions options = null)
		{
			return default(TValue);
		}

		[NullableContext(2)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static object Deserialize(ref Utf8JsonReader reader, [Nullable(1)] Type returnType, JsonSerializerOptions options = null)
		{
			return null;
		}

		[NullableContext(2)]
		public static TValue Deserialize<TValue>(ref Utf8JsonReader reader, [Nullable(1)] JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		public static object Deserialize(ref Utf8JsonReader reader, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static object Deserialize(ref Utf8JsonReader reader, Type returnType, JsonSerializerContext context)
		{
			return null;
		}

		private static TValue Read<TValue>(ref Utf8JsonReader reader, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return default(TValue);
		}

		private static object ReadAsObject(ref Utf8JsonReader reader, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		private static Utf8JsonReader GetReaderScopedToNextValue(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
			return default(Utf8JsonReader);
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static byte[] SerializeToUtf8Bytes<TValue>(TValue value, [Nullable(2)] JsonSerializerOptions options = null)
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static byte[] SerializeToUtf8Bytes([Nullable(2)] object value, Type inputType, [Nullable(2)] JsonSerializerOptions options = null)
		{
			return null;
		}

		public static byte[] SerializeToUtf8Bytes<TValue>(TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return null;
		}

		public static byte[] SerializeToUtf8Bytes([Nullable(2)] object value, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static byte[] SerializeToUtf8Bytes([Nullable(2)] object value, Type inputType, JsonSerializerContext context)
		{
			return null;
		}

		private static byte[] WriteBytes<TValue>([In][IsReadOnly] ref TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return null;
		}

		private static byte[] WriteBytesAsObject(object value, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		internal static MetadataPropertyName WriteMetadataForObject(JsonConverter jsonConverter, ref WriteStack state, Utf8JsonWriter writer)
		{
			return MetadataPropertyName.None;
		}

		internal static MetadataPropertyName WriteMetadataForCollection(JsonConverter jsonConverter, ref WriteStack state, Utf8JsonWriter writer)
		{
			return MetadataPropertyName.None;
		}

		internal static bool TryGetReferenceForValue(object currentValue, ref WriteStack state, Utf8JsonWriter writer)
		{
			return false;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static Task SerializeAsync<TValue>(Stream utf8Json, TValue value, [Nullable(2)] JsonSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static void Serialize<TValue>(Stream utf8Json, TValue value, [Nullable(2)] JsonSerializerOptions options = null)
		{
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static Task SerializeAsync(Stream utf8Json, [Nullable(2)] object value, Type inputType, [Nullable(2)] JsonSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static void Serialize(Stream utf8Json, [Nullable(2)] object value, Type inputType, [Nullable(2)] JsonSerializerOptions options = null)
		{
		}

		public static Task SerializeAsync<TValue>(Stream utf8Json, TValue value, JsonTypeInfo<TValue> jsonTypeInfo, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public static void Serialize<TValue>(Stream utf8Json, TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
		}

		public static Task SerializeAsync(Stream utf8Json, [Nullable(2)] object value, JsonTypeInfo jsonTypeInfo, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public static void Serialize(Stream utf8Json, [Nullable(2)] object value, JsonTypeInfo jsonTypeInfo)
		{
		}

		public static Task SerializeAsync(Stream utf8Json, [Nullable(2)] object value, Type inputType, JsonSerializerContext context, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public static void Serialize(Stream utf8Json, [Nullable(2)] object value, Type inputType, JsonSerializerContext context)
		{
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static string Serialize<TValue>(TValue value, [Nullable(2)] JsonSerializerOptions options = null)
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static string Serialize([Nullable(2)] object value, Type inputType, [Nullable(2)] JsonSerializerOptions options = null)
		{
			return null;
		}

		public static string Serialize<TValue>(TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return null;
		}

		public static string Serialize([Nullable(2)] object value, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		public static string Serialize([Nullable(2)] object value, Type inputType, JsonSerializerContext context)
		{
			return null;
		}

		private static string WriteString<TValue>([In][IsReadOnly] ref TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
			return null;
		}

		private static string WriteStringAsObject(object value, JsonTypeInfo jsonTypeInfo)
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static void Serialize<TValue>(Utf8JsonWriter writer, TValue value, [Nullable(2)] JsonSerializerOptions options = null)
		{
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static void Serialize(Utf8JsonWriter writer, [Nullable(2)] object value, Type inputType, [Nullable(2)] JsonSerializerOptions options = null)
		{
		}

		public static void Serialize<TValue>(Utf8JsonWriter writer, TValue value, JsonTypeInfo<TValue> jsonTypeInfo)
		{
		}

		public static void Serialize(Utf8JsonWriter writer, [Nullable(2)] object value, JsonTypeInfo jsonTypeInfo)
		{
		}

		public static void Serialize(Utf8JsonWriter writer, [Nullable(2)] object value, Type inputType, JsonSerializerContext context)
		{
		}
	}
}
