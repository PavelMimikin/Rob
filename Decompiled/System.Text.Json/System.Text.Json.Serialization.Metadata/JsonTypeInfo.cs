using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace System.Text.Json.Serialization.Metadata;

public sealed class JsonTypeInfo<T> : JsonTypeInfo
{
	private Action<Utf8JsonWriter, T> _serialize;

	private Func<T> _typedCreateObject;

	internal JsonConverter<T> EffectiveConverter { get; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Action<Utf8JsonWriter, T>? SerializeHandler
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
		return default;
	}

	internal void Serialize(Utf8JsonWriter writer, in T rootValue, object rootValueBoxed = null)
	{
	}

	internal sealed override void SerializeAsObject(Utf8JsonWriter writer, object rootValue)
	{
	}

	internal JsonTypeInfo(JsonConverter converter, JsonSerializerOptions options)
		: base(null, null, null)
	{
	}

	private protected override void SetCreateObject(Delegate createObject)
	{
	}

	private protected override JsonPropertyInfo CreatePropertyInfoForTypeInfo()
	{
		return null;
	}

	private protected override JsonPropertyInfo CreateJsonPropertyInfo(JsonTypeInfo declaringTypeInfo, Type declaringType, JsonSerializerOptions options)
	{
		return null;
	}
}
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public abstract class JsonTypeInfo
{
	internal delegate T? ParameterizedConstructorDelegate<T, TArg0, TArg1, TArg2, TArg3>(TArg0? arg0, TArg1? arg1, TArg2? arg2, TArg3? arg3);

	private enum ConfigurationState : byte
	{
		NotConfigured,
		Configuring,
		Configured
	}

	internal ref struct PropertyHierarchyResolutionState(JsonSerializerOptions? options)
	{
		public Dictionary<string?, (JsonPropertyInfo?, int index)>? AddedProperties = null;

		public Dictionary<string?, JsonPropertyInfo?>? IgnoredProperties = null;

		public bool IsPropertyOrderSpecified = false;
	}

	private protected readonly struct ParameterLookupKey(Type? type, string? name) : IEquatable<ParameterLookupKey>
	{
		public Type? Type { get; } = null;

		public string? Name { get; } = null;

		public override int GetHashCode()
		{
			return 0;
		}

		public bool Equals(ParameterLookupKey other)
		{
			return false;
		}

		public override bool Equals([NotNullWhen(true)] object? obj)
		{
			return false;
		}
	}

	internal sealed class JsonPropertyInfoList : ConfigurationList<JsonPropertyInfo>
	{
		private readonly JsonTypeInfo? _jsonTypeInfo;

		public override bool IsReadOnly => false;

		public JsonPropertyInfoList(JsonTypeInfo? jsonTypeInfo)
			: base((IEnumerable<JsonPropertyInfo>)null)
		{
		}

		protected override void OnCollectionModifying()
		{
		}

		protected override void ValidateAddedValue(JsonPropertyInfo? item)
		{
		}

		public void SortProperties()
		{
		}

		public void AddPropertyWithConflictResolution(JsonPropertyInfo? jsonPropertyInfo, ref PropertyHierarchyResolutionState state)
		{
		}
	}

	internal static readonly Type? ObjectType;

	private JsonParameterInfo?[]? _parameterCache;

	private JsonPropertyInfo?[]? _propertyCache;

	private Dictionary<string?, JsonPropertyInfo?>? _propertyIndex;

	private PropertyRef[]? _utf8PropertyCache;

	private Action<object?>? _onSerializing;

	private Action<object?>? _onSerialized;

	private Action<object?>? _onDeserializing;

	private Action<object?>? _onDeserialized;

	private protected Func<object?>? _createObject;

	private Func<JsonSerializerContext?, JsonPropertyInfo?[]?>? _sourceGenDelayedPropertyInitializer;

	private JsonPropertyInfoList? _properties;

	private protected JsonPolymorphismOptions? _polymorphismOptions;

	private JsonTypeInfo? _elementTypeInfo;

	private JsonTypeInfo? _keyTypeInfo;

	private JsonNumberHandling? _numberHandling;

	private JsonUnmappedMemberHandling? _unmappedMemberHandling;

	private JsonObjectCreationHandling? _preferredPropertyObjectCreationHandling;

	private IJsonTypeInfoResolver? _originatingResolver;

	internal Func<ICustomAttributeProvider?>? ConstructorAttributeProviderFactory;

	private ICustomAttributeProvider? _constructorAttributeProvider;

	private ConfigurationState _configurationState;

	private ExceptionDispatchInfo? _cachedConfigureError;

	private JsonTypeInfo? _ancestorPolymorhicType;

	private bool _isAncestorPolymorphicTypeResolved;

	private protected Dictionary<ParameterLookupKey, JsonParameterInfoValues?>? _parameterInfoValuesIndex;

	internal int ParameterCount { get; private protected set; }

	internal ReadOnlySpan<JsonParameterInfo> ParameterCache => default;

	internal bool UsesParameterizedConstructor => false;

	internal ReadOnlySpan<JsonPropertyInfo> PropertyCache => default;

	internal Dictionary<string, JsonPropertyInfo> PropertyIndex => null;

	internal BitArray? OptionalPropertiesMask { get; private set; }

	internal bool ShouldTrackRequiredProperties => false;

	public Type? ElementType { get; }

	public Type? KeyType { get; }

	public Func<object>? CreateObject
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Func<object>? CreateObjectForExtensionDataProperty { get; set; }

	public Action<object>? OnSerializing
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Action<object>? OnSerialized
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Action<object>? OnDeserializing
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Action<object>? OnDeserialized
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IList<JsonPropertyInfo> Properties => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal JsonPropertyInfoList PropertyList => null;

	internal Func<JsonSerializerContext, JsonPropertyInfo[]>? SourceGenDelayedPropertyInitializer
	{
		set
		{
		}
	}

	public JsonPolymorphismOptions? PolymorphismOptions => null;

	public bool IsReadOnly { get; private set; }

	internal object? CreateObjectWithArgs { get; set; }

	internal object? AddMethodDelegate { get; set; }

	internal JsonPropertyInfo? ExtensionDataProperty { get; private set; }

	internal PolymorphicTypeResolver? PolymorphicTypeResolver { get; private set; }

	internal bool HasSerializeHandler { get; private protected set; }

	internal bool CanUseSerializeHandler { get; private set; }

	internal bool PropertyMetadataSerializationNotSupported { get; set; }

	internal bool IsNullable => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal JsonTypeInfo? ElementTypeInfo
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
	internal JsonTypeInfo? KeyTypeInfo
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public JsonSerializerOptions Options { get; }

	public Type Type { get; }

	public JsonConverter Converter { get; }

	public JsonTypeInfoKind Kind { get; }

	internal JsonPropertyInfo PropertyInfoForTypeInfo { get; }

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
	public IJsonTypeInfoResolver? OriginatingResolver
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal ICustomAttributeProvider? ConstructorAttributeProvider
	{
		set
		{
		}
	}

	internal bool IsCustomized { get; set; }

	internal bool IsConfigured => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal JsonTypeInfo? AncestorPolymorphicType => null;

	private bool IsCompatibleWithCurrentOptions { get; set; }

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool SupportsPolymorphicDeserialization => false;

	internal JsonPropertyInfo? GetProperty(ReadOnlySpan<byte> propertyName, ref ReadStackFrame frame, out byte[]? utf8PropertyName)
	{
		utf8PropertyName = null;
		return null;
	}

	internal void UpdateUtf8PropertyCache(ref ReadStackFrame frame)
	{
	}

	internal JsonTypeInfo(Type? type, JsonConverter? converter, JsonSerializerOptions? options)
	{
	}

	private protected abstract void SetCreateObject(Delegate? createObject);

	public void MakeReadOnly()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal void ValidateCanBeUsedForPropertyMetadataSerialization()
	{
	}

	private protected abstract JsonPropertyInfo? CreatePropertyInfoForTypeInfo();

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
	internal static JsonTypeInfo? CreateJsonTypeInfo(Type? type, JsonConverter? converter, JsonSerializerOptions? options)
	{
		return null;
	}

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal JsonPropertyInfo? CreatePropertyUsingReflection(Type? propertyType, Type? declaringType)
	{
		return null;
	}

	private protected abstract JsonPropertyInfo? CreateJsonPropertyInfo(JsonTypeInfo? declaringTypeInfo, Type? declaringType, JsonSerializerOptions? options);

	internal abstract void SerializeAsObject(Utf8JsonWriter? writer, object? rootValue);

	internal void ConfigureProperties()
	{
	}

	internal void PopulateParameterInfoValues(JsonParameterInfoValues?[]? parameterInfoValues)
	{
	}

	internal void ResolveMatchingParameterInfo(JsonPropertyInfo? propertyInfo)
	{
	}

	internal void ConfigureConstructorParameters()
	{
	}

	internal static void ValidateType(Type? type)
	{
	}

	internal static bool IsInvalidForSerialization(Type? type)
	{
		return false;
	}

	internal void PopulatePolymorphismMetadata()
	{
	}

	internal void MapInterfaceTypesToCallbacks()
	{
	}

	internal void SetCreateObjectIfCompatible(Delegate? createObject)
	{
	}

	private static bool IsByRefLike(Type? type)
	{
		return false;
	}

	internal static bool IsValidExtensionDataProperty(Type? propertyType)
	{
		return false;
	}

	private static JsonTypeInfoKind GetTypeInfoKind(Type? type, JsonConverter? converter)
	{
		return JsonTypeInfoKind.None;
	}
}
