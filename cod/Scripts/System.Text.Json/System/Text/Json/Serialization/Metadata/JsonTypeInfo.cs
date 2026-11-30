using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Metadata
{
	public sealed class JsonTypeInfo<T> : JsonTypeInfo
	{
		private Action<Utf8JsonWriter, T> _serialize;

		private Func<T> _typedCreateObject;

		[CompilerGenerated]
		private readonly JsonConverter<T> _003CEffectiveConverter_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(1)]
		internal JsonConverter<T> EffectiveConverter
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectiveConverter_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1 })]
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

		internal void Serialize(Utf8JsonWriter writer, [In][IsReadOnly] ref T rootValue, object rootValueBoxed = null)
		{
		}

		internal sealed override void SerializeAsObject(Utf8JsonWriter writer, object rootValue)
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
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	public abstract class JsonTypeInfo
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

		[IsReadOnly]
		protected struct ParameterLookupKey : IEquatable<ParameterLookupKey>
		{
			[CompilerGenerated]
			private readonly Type _003CType_003Ek__BackingField;

			[CompilerGenerated]
			private readonly string _003CName_003Ek__BackingField;

			public Type Type
			{
				[CompilerGenerated]
				get
				{
					return _003CType_003Ek__BackingField;
				}
			}

			public string Name
			{
				[CompilerGenerated]
				get
				{
					return _003CName_003Ek__BackingField;
				}
			}

			public ParameterLookupKey(Type type, string name)
			{
				_003CType_003Ek__BackingField = null;
				_003CName_003Ek__BackingField = null;
			}

			public override int GetHashCode()
			{
				return 0;
			}

			public bool Equals(ParameterLookupKey other)
			{
				return false;
			}

			public override bool Equals([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] object obj)
			{
				return false;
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

		private JsonParameterInfo[] _parameterCache;

		private JsonPropertyInfo[] _propertyCache;

		private Dictionary<string, JsonPropertyInfo> _propertyIndex;

		private PropertyRef[] _utf8PropertyCache;

		private Action<object> _onSerializing;

		private Action<object> _onSerialized;

		private Action<object> _onDeserializing;

		private Action<object> _onDeserialized;

		[CompilerGenerated]
		private readonly Type _003CElementType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CKeyType_003Ek__BackingField;

		protected Func<object> _createObject;

		private Func<JsonSerializerContext, JsonPropertyInfo[]> _sourceGenDelayedPropertyInitializer;

		private JsonPropertyInfoList _properties;

		protected JsonPolymorphismOptions _polymorphismOptions;

		private JsonTypeInfo _elementTypeInfo;

		private JsonTypeInfo _keyTypeInfo;

		[CompilerGenerated]
		private readonly JsonSerializerOptions _003COptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonConverter _003CConverter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonTypeInfoKind _003CKind_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonPropertyInfo _003CPropertyInfoForTypeInfo_003Ek__BackingField;

		private JsonNumberHandling? _numberHandling;

		private JsonUnmappedMemberHandling? _unmappedMemberHandling;

		private JsonObjectCreationHandling? _preferredPropertyObjectCreationHandling;

		private IJsonTypeInfoResolver _originatingResolver;

		internal Func<ICustomAttributeProvider> ConstructorAttributeProviderFactory;

		private ICustomAttributeProvider _constructorAttributeProvider;

		private ConfigurationState _configurationState;

		private ExceptionDispatchInfo _cachedConfigureError;

		private JsonTypeInfo _ancestorPolymorhicType;

		private bool _isAncestorPolymorphicTypeResolved;

		protected Dictionary<ParameterLookupKey, JsonParameterInfoValues> _parameterInfoValuesIndex;

		internal int ParameterCount { get; protected set; }

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		internal ReadOnlySpan<JsonParameterInfo> ParameterCache
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<JsonParameterInfo>);
			}
		}

		internal bool UsesParameterizedConstructor
		{
			get
			{
				return false;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		internal ReadOnlySpan<JsonPropertyInfo> PropertyCache
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<JsonPropertyInfo>);
			}
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		internal Dictionary<string, JsonPropertyInfo> PropertyIndex
		{
			get
			{
				return null;
			}
		}

		internal BitArray OptionalPropertiesMask { get; private set; }

		internal bool ShouldTrackRequiredProperties
		{
			get
			{
				return false;
			}
		}

		public Type ElementType
		{
			[CompilerGenerated]
			get
			{
				return _003CElementType_003Ek__BackingField;
			}
		}

		public Type KeyType
		{
			[CompilerGenerated]
			get
			{
				return _003CKeyType_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public Func<object> CreateObject
		{
			get
			{
				return null;
			}
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		internal Func<object> CreateObjectForExtensionDataProperty { get; set; }

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public Action<object> OnSerializing
		{
			get
			{
				return null;
			}
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public Action<object> OnSerialized
		{
			get
			{
				return null;
			}
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public Action<object> OnDeserializing
		{
			get
			{
				return null;
			}
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public Action<object> OnDeserialized
		{
			get
			{
				return null;
			}
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		public IList<JsonPropertyInfo> Properties
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal JsonPropertyInfoList PropertyList
		{
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1, 1 })]
		internal Func<JsonSerializerContext, JsonPropertyInfo[]> SourceGenDelayedPropertyInitializer
		{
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
		}

		public bool IsReadOnly { get; private set; }

		internal object CreateObjectWithArgs { get; set; }

		internal object AddMethodDelegate { get; set; }

		internal JsonPropertyInfo ExtensionDataProperty { get; private set; }

		internal PolymorphicTypeResolver PolymorphicTypeResolver { get; private set; }

		internal bool HasSerializeHandler { get; protected set; }

		internal bool CanUseSerializeHandler { get; private set; }

		internal bool PropertyMetadataSerializationNotSupported { get; set; }

		internal bool IsNullable
		{
			get
			{
				return false;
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

		[System.Runtime.CompilerServices.Nullable(1)]
		public JsonSerializerOptions Options
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003COptions_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		public Type Type
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		public JsonConverter Converter
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CConverter_003Ek__BackingField;
			}
		}

		public JsonTypeInfoKind Kind
		{
			[CompilerGenerated]
			get
			{
				return _003CKind_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(1)]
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

		internal ICustomAttributeProvider ConstructorAttributeProvider
		{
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

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal JsonTypeInfo AncestorPolymorphicType
		{
			get
			{
				return null;
			}
		}

		private bool IsCompatibleWithCurrentOptions { get; set; }

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal bool SupportsPolymorphicDeserialization
		{
			get
			{
				return false;
			}
		}

		internal JsonPropertyInfo GetProperty(ReadOnlySpan<byte> propertyName, ref ReadStackFrame frame, out byte[] utf8PropertyName)
		{
			utf8PropertyName = null;
			return null;
		}

		internal void UpdateUtf8PropertyCache(ref ReadStackFrame frame)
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

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		internal static JsonTypeInfo CreateJsonTypeInfo(Type type, JsonConverter converter, JsonSerializerOptions options)
		{
			return null;
		}

		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		internal JsonPropertyInfo CreatePropertyUsingReflection(Type propertyType, Type declaringType)
		{
			return null;
		}

		protected abstract JsonPropertyInfo CreateJsonPropertyInfo(JsonTypeInfo declaringTypeInfo, Type declaringType, JsonSerializerOptions options);

		internal abstract void SerializeAsObject(Utf8JsonWriter writer, object rootValue);

		internal void ConfigureProperties()
		{
		}

		internal void PopulateParameterInfoValues(JsonParameterInfoValues[] parameterInfoValues)
		{
		}

		internal void ResolveMatchingParameterInfo(JsonPropertyInfo propertyInfo)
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

		private static JsonTypeInfoKind GetTypeInfoKind(Type type, JsonConverter converter)
		{
			return JsonTypeInfoKind.None;
		}
	}
}
