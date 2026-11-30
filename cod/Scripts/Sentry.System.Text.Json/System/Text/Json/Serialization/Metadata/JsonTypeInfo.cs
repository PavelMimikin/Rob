using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json.Serialization.Metadata
{
	internal sealed class JsonTypeInfo<T> : JsonTypeInfo
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDeserializeAsObjectAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncValueTaskMethodBuilder<object> _003C_003Et__builder;

			public JsonTypeInfo<T> _003C_003E4__this;

			public Stream utf8Json;

			public CancellationToken cancellationToken;

			private ConfiguredValueTaskAwaiter<T> _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDeserializeAsync_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncValueTaskMethodBuilder<T> _003C_003Et__builder;

			public JsonTypeInfo<T> _003C_003E4__this;

			public Stream utf8Json;

			public CancellationToken cancellationToken;

			private ReadBufferState _003CbufferState_003E5__2;

			private ReadStack _003CreadStack_003E5__3;

			private JsonReaderState _003CjsonReaderState_003E5__4;

			private ConfiguredValueTaskAwaiter<ReadBufferState> _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSerializeAsync_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public JsonTypeInfo<T> _003C_003E4__this;

			public T rootValue;

			public Stream utf8Json;

			public CancellationToken cancellationToken;

			public object rootValueBoxed;

			private PooledByteBufferWriter _003CbufferWriter_003E5__2;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private bool _003CisFinalBlock_003E5__3;

			private WriteStack _003Cstate_003E5__4;

			private Utf8JsonWriter _003Cwriter_003E5__5;

			private object _003C_003E7__wrap5;

			private int _003C_003E7__wrap6;

			private object _003C_003E7__wrap7;

			private int _003C_003E7__wrap8;

			private ConfiguredValueTaskAwaiter _003C_003Eu__2;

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

		internal JsonTypeInfo _asyncEnumerableQueueTypeInfo;

		private int _canUseSerializeHandlerInStreamingState;

		private const int MinSerializationsSampleSize = 10;

		private int _serializationCount;

		private Action<Utf8JsonWriter, T> _serialize;

		private Func<T> _typedCreateObject;

		[CompilerGenerated]
		private readonly JsonConverter<T> _003CEffectiveConverter_003Ek__BackingField;

		private bool CanUseSerializeHandlerInStreaming
		{
			get
			{
				return false;
			}
		}

		[Nullable(1)]
		internal JsonConverter<T> EffectiveConverter
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectiveConverter_003Ek__BackingField;
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public new Func<T> CreateObject
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1, 1 })]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Action<Utf8JsonWriter, T> SerializeHandler
		{
			get
			{
				return null;
			}
			internal set
			{
			}
		}

		internal T Deserialize(ref Utf8JsonReader reader, ref ReadStack state)
		{
			return default(T);
		}

		[AsyncStateMachine(typeof(JsonTypeInfo<>._003CDeserializeAsync_003Ed__1))]
		internal ValueTask<T> DeserializeAsync(Stream utf8Json, CancellationToken cancellationToken)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask<T>);
		}

		internal T Deserialize(Stream utf8Json)
		{
			return default(T);
		}

		internal sealed override object DeserializeAsObject(ref Utf8JsonReader reader, ref ReadStack state)
		{
			return null;
		}

		[AsyncStateMachine(typeof(JsonTypeInfo<>._003CDeserializeAsObjectAsync_003Ed__5))]
		internal sealed override ValueTask<object> DeserializeAsObjectAsync(Stream utf8Json, CancellationToken cancellationToken)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask<object>);
		}

		internal sealed override object DeserializeAsObject(Stream utf8Json)
		{
			return null;
		}

		internal T ContinueDeserialize(ref ReadBufferState bufferState, ref JsonReaderState jsonReaderState, ref ReadStack readStack)
		{
			return default(T);
		}

		internal void Serialize(Utf8JsonWriter writer, [In][IsReadOnly] ref T rootValue, object rootValueBoxed = null)
		{
		}

		[AsyncStateMachine(typeof(JsonTypeInfo<>._003CSerializeAsync_003Ed__9))]
		internal Task SerializeAsync(Stream utf8Json, T rootValue, CancellationToken cancellationToken, object rootValueBoxed = null)
		{
			return null;
		}

		internal void Serialize(Stream utf8Json, [In][IsReadOnly] ref T rootValue, object rootValueBoxed = null)
		{
		}

		internal sealed override void SerializeAsObject(Utf8JsonWriter writer, object rootValue)
		{
		}

		internal sealed override Task SerializeAsObjectAsync(Stream utf8Json, object rootValue, CancellationToken cancellationToken)
		{
			return null;
		}

		internal sealed override void SerializeAsObject(Stream utf8Json, object rootValue)
		{
		}

		private void OnRootLevelAsyncSerializationCompleted(long serializationSize)
		{
		}

		internal JsonTypeInfo(JsonConverter converter, JsonSerializerOptions options)
			: base(null, null, null)
		{
		}

		protected override void SetCreateObject(Delegate createObject)
		{
		}

		protected override JsonPropertyInfo CreatePropertyInfoForTypeInfo()
		{
			return null;
		}

		protected override JsonPropertyInfo CreateJsonPropertyInfo(JsonTypeInfo declaringTypeInfo, Type declaringType, JsonSerializerOptions options)
		{
			return null;
		}
	}
	[NullableContext(2)]
	[Nullable(0)]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal abstract class JsonTypeInfo
	{
		internal delegate T ParameterizedConstructorDelegate<T, TArg0, TArg1, TArg2, TArg3>(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3);

		private enum ConfigurationState : byte
		{
			NotConfigured = 0,
			Configuring = 1,
			Configured = 2
		}

		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		internal struct PropertyHierarchyResolutionState
		{
			[TupleElementNames(new string[] { null, "index" })]
			public Dictionary<string, ValueTuple<JsonPropertyInfo, int>> AddedProperties;

			public Dictionary<string, JsonPropertyInfo> IgnoredProperties;

			public bool IsPropertyOrderSpecified;

			public PropertyHierarchyResolutionState(JsonSerializerOptions options)
			{
				AddedProperties = null;
				IgnoredProperties = null;
				IsPropertyOrderSpecified = false;
			}
		}

		private sealed class ParameterLookupKey
		{
			[CompilerGenerated]
			private readonly string _003CName_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Type _003CType_003Ek__BackingField;

			public string Name
			{
				[CompilerGenerated]
				get
				{
					return _003CName_003Ek__BackingField;
				}
			}

			public Type Type
			{
				[CompilerGenerated]
				get
				{
					return _003CType_003Ek__BackingField;
				}
			}

			public ParameterLookupKey(string name, Type type)
			{
			}

			public override int GetHashCode()
			{
				return 0;
			}

			public override bool Equals([NotNullWhen(true)] object obj)
			{
				return false;
			}
		}

		private sealed class ParameterLookupValue
		{
			[CompilerGenerated]
			private readonly JsonPropertyInfo _003CJsonPropertyInfo_003Ek__BackingField;

			public string DuplicateName { get; set; }

			public JsonPropertyInfo JsonPropertyInfo
			{
				[CompilerGenerated]
				get
				{
					return _003CJsonPropertyInfo_003Ek__BackingField;
				}
			}

			public ParameterLookupValue(JsonPropertyInfo jsonPropertyInfo)
			{
			}
		}

		internal sealed class JsonPropertyInfoList : ConfigurationList<JsonPropertyInfo>
		{
			private readonly JsonTypeInfo _jsonTypeInfo;

			public override bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			public JsonPropertyInfoList(JsonTypeInfo jsonTypeInfo)
				: base((IEnumerable<JsonPropertyInfo>)null)
			{
			}

			protected override void OnCollectionModifying()
			{
			}

			protected override void ValidateAddedValue(JsonPropertyInfo item)
			{
			}

			public void SortProperties()
			{
			}

			public void AddPropertyWithConflictResolution(JsonPropertyInfo jsonPropertyInfo, ref PropertyHierarchyResolutionState state)
			{
			}
		}

		internal static readonly Type ObjectType;

		private const int PropertyNameKeyLength = 7;

		private const int ParameterNameCountCacheThreshold = 32;

		private const int PropertyNameCountCacheThreshold = 64;

		private ParameterRef[] _parameterRefsSorted;

		private PropertyRef[] _propertyRefsSorted;

		internal const string MetadataFactoryRequiresUnreferencedCode = "JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.";

		internal const string JsonObjectTypeName = "System.Text.Json.Nodes.JsonObject";

		private Action<object> _onSerializing;

		private Action<object> _onSerialized;

		private Action<object> _onDeserializing;

		private Action<object> _onDeserialized;

		protected Func<object> _createObject;

		private Func<JsonSerializerContext, JsonPropertyInfo[]> _sourceGenDelayedPropertyInitializer;

		private JsonPropertyInfoList _properties;

		protected JsonPolymorphismOptions _polymorphismOptions;

		[CompilerGenerated]
		private readonly Type _003CElementType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CKeyType_003Ek__BackingField;

		private JsonTypeInfo _elementTypeInfo;

		private JsonTypeInfo _keyTypeInfo;

		[CompilerGenerated]
		private readonly JsonSerializerOptions _003COptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonConverter _003CConverter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonPropertyInfo _003CPropertyInfoForTypeInfo_003Ek__BackingField;

		private JsonNumberHandling? _numberHandling;

		private JsonUnmappedMemberHandling? _unmappedMemberHandling;

		private JsonObjectCreationHandling? _preferredPropertyObjectCreationHandling;

		private IJsonTypeInfoResolver _originatingResolver;

		private ConfigurationState _configurationState;

		private ExceptionDispatchInfo _cachedConfigureError;

		private JsonTypeInfo _ancestorPolymorhicType;

		private bool _isAncestorPolymorphicTypeResolved;

		internal int ParameterCount { get; private set; }

		[Nullable(new byte[] { 2, 1 })]
		internal JsonPropertyDictionary<JsonParameterInfo> ParameterCache { get; private set; }

		internal bool UsesParameterizedConstructor
		{
			get
			{
				return false;
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		internal JsonPropertyDictionary<JsonPropertyInfo> PropertyCache { get; private set; }

		internal int NumberOfRequiredProperties { get; private set; }

		[Nullable(new byte[] { 2, 1 })]
		public Func<object> CreateObject
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		internal Func<object> CreateObjectForExtensionDataProperty { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		public Action<object> OnSerializing
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public Action<object> OnSerialized
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public Action<object> OnDeserializing
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public Action<object> OnDeserialized
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[Nullable(1)]
		public IList<JsonPropertyInfo> Properties
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal JsonPropertyInfoList PropertyList
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1, 1, 1 })]
		internal Func<JsonSerializerContext, JsonPropertyInfo[]> SourceGenDelayedPropertyInitializer
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public JsonPolymorphismOptions PolymorphismOptions
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool IsReadOnly { get; private set; }

		internal object CreateObjectWithArgs { get; set; }

		internal object AddMethodDelegate { get; set; }

		internal JsonPropertyInfo ExtensionDataProperty { get; private set; }

		internal PolymorphicTypeResolver PolymorphicTypeResolver { get; private set; }

		internal bool HasSerializeHandler { get; protected set; }

		internal bool CanUseSerializeHandler { get; private set; }

		internal bool PropertyMetadataSerializationNotSupported { get; set; }

		internal Type ElementType
		{
			[CompilerGenerated]
			get
			{
				return _003CElementType_003Ek__BackingField;
			}
		}

		internal Type KeyType
		{
			[CompilerGenerated]
			get
			{
				return _003CKeyType_003Ek__BackingField;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal JsonTypeInfo ElementTypeInfo
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal JsonTypeInfo KeyTypeInfo
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(1)]
		public JsonSerializerOptions Options
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003COptions_003Ek__BackingField;
			}
		}

		[Nullable(1)]
		public Type Type
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		[Nullable(1)]
		public JsonConverter Converter
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CConverter_003Ek__BackingField;
			}
		}

		public JsonTypeInfoKind Kind { get; private set; }

		[Nullable(1)]
		internal JsonPropertyInfo PropertyInfoForTypeInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CPropertyInfoForTypeInfo_003Ek__BackingField;
			}
		}

		public JsonNumberHandling? NumberHandling
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public JsonUnmappedMemberHandling? UnmappedMemberHandling
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal JsonUnmappedMemberHandling EffectiveUnmappedMemberHandling { get; private set; }

		public JsonObjectCreationHandling? PreferredPropertyObjectCreationHandling
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public IJsonTypeInfoResolver OriginatingResolver
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal bool IsCustomized { get; set; }

		internal bool IsConfigured
		{
			get
			{
				return false;
			}
		}

		internal bool IsConfigurationStarted
		{
			get
			{
				return false;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal JsonTypeInfo AncestorPolymorphicType
		{
			get
			{
				return null;
			}
		}

		private bool IsCompatibleWithCurrentOptions { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		internal JsonParameterInfoValues[] ParameterInfoValues { get; set; }

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal bool SupportsPolymorphicDeserialization
		{
			get
			{
				return false;
			}
		}

		[Nullable(1)]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string DebuggerDisplay
		{
			get
			{
				return null;
			}
		}

		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		internal JsonPropertyInfo CreatePropertyUsingReflection(Type propertyType, Type declaringType)
		{
			return null;
		}

		protected abstract JsonPropertyInfo CreateJsonPropertyInfo(JsonTypeInfo declaringTypeInfo, Type declaringType, JsonSerializerOptions options);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal JsonPropertyInfo GetProperty(ReadOnlySpan<byte> propertyName, ref ReadStackFrame frame, out byte[] utf8PropertyName)
		{
			utf8PropertyName = null;
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal JsonParameterInfo GetParameter(ReadOnlySpan<byte> propertyName, ref ReadStackFrame frame, out byte[] utf8PropertyName)
		{
			utf8PropertyName = null;
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsPropertyRefEqual([In][IsReadOnly] ref PropertyRef propertyRef, ReadOnlySpan<byte> propertyName, ulong key)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsParameterRefEqual([In][IsReadOnly] ref ParameterRef parameterRef, ReadOnlySpan<byte> parameterName, ulong key)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static ulong GetKey(ReadOnlySpan<byte> name)
		{
			return 0uL;
		}

		internal void UpdateSortedPropertyCache(ref ReadStackFrame frame)
		{
		}

		internal void UpdateSortedParameterCache(ref ReadStackFrame frame)
		{
		}

		internal JsonTypeInfo(Type type, JsonConverter converter, JsonSerializerOptions options)
		{
		}

		protected abstract void SetCreateObject(Delegate createObject);

		public void MakeReadOnly()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void ValidateCanBeUsedForPropertyMetadataSerialization()
		{
		}

		protected abstract JsonPropertyInfo CreatePropertyInfoForTypeInfo();

		internal void VerifyMutable()
		{
		}

		internal void EnsureConfigured()
		{
		}

		private void Configure()
		{
		}

		private void DetermineIsCompatibleWithCurrentOptions()
		{
		}

		internal bool DetermineUsesParameterizedConstructor()
		{
			return false;
		}

		[NullableContext(1)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static JsonTypeInfo<T> CreateJsonTypeInfo<T>(JsonSerializerOptions options)
		{
			return null;
		}

		[NullableContext(1)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public static JsonTypeInfo CreateJsonTypeInfo(Type type, JsonSerializerOptions options)
		{
			return null;
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		internal static JsonTypeInfo CreateJsonTypeInfo(Type type, JsonConverter converter, JsonSerializerOptions options)
		{
			return null;
		}

		[NullableContext(1)]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		public JsonPropertyInfo CreateJsonPropertyInfo(Type propertyType, string name)
		{
			return null;
		}

		internal abstract void SerializeAsObject(Utf8JsonWriter writer, object rootValue);

		internal abstract Task SerializeAsObjectAsync(Stream utf8Json, object rootValue, CancellationToken cancellationToken);

		internal abstract void SerializeAsObject(Stream utf8Json, object rootValue);

		internal abstract object DeserializeAsObject(ref Utf8JsonReader reader, ref ReadStack state);

		internal abstract ValueTask<object> DeserializeAsObjectAsync(Stream utf8Json, CancellationToken cancellationToken);

		internal abstract object DeserializeAsObject(Stream utf8Json);

		internal void ConfigureProperties()
		{
		}

		internal void ConfigureConstructorParameters()
		{
		}

		internal static void ValidateType(Type type)
		{
		}

		internal static bool IsInvalidForSerialization(Type type)
		{
			return false;
		}

		internal void PopulatePolymorphismMetadata()
		{
		}

		internal void MapInterfaceTypesToCallbacks()
		{
		}

		internal void SetCreateObjectIfCompatible(Delegate createObject)
		{
		}

		private static bool IsByRefLike(Type type)
		{
			return false;
		}

		internal static bool IsValidExtensionDataProperty(Type propertyType)
		{
			return false;
		}

		internal JsonPropertyDictionary<JsonPropertyInfo> CreatePropertyCache(int capacity)
		{
			return null;
		}

		private static JsonTypeInfoKind GetTypeInfoKind(Type type, JsonConverter converter)
		{
			return JsonTypeInfoKind.None;
		}
	}
}
