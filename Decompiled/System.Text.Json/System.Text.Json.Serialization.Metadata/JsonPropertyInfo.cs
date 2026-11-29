using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace System.Text.Json.Serialization.Metadata;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
public abstract class JsonPropertyInfo
{
	internal static readonly JsonPropertyInfo s_missingProperty;

	private protected JsonConverter _effectiveConverter;

	private JsonConverter _customConverter;

	private protected Func<object, object> _untypedGet;

	private protected Action<object, object> _untypedSet;

	private bool _isUserSpecifiedSetter;

	private protected Func<object, object, bool> _shouldSerialize;

	private bool _isUserSpecifiedShouldSerialize;

	private JsonIgnoreCondition? _ignoreCondition;

	internal Func<ICustomAttributeProvider> AttributeProviderFactory;

	private ICustomAttributeProvider _attributeProvider;

	private JsonObjectCreationHandling? _objectCreationHandling;

	private bool _isGetNullable;

	private protected bool _isSetNullable;

	private bool _isExtensionDataProperty;

	private protected bool _isRequired;

	private string _name;

	private int _order;

	private JsonTypeInfo _jsonTypeInfo;

	private JsonNumberHandling? _numberHandling;

	private int _propertyIndex;

	internal JsonTypeInfo? DeclaringTypeInfo { get; private set; }

	internal JsonConverter EffectiveConverter => null;

	public JsonConverter? CustomConverter
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Func<object, object?>? Get => null;

	public Action<object, object?>? Set => null;

	public Func<object, object?, bool>? ShouldSerialize => null;

	internal JsonIgnoreCondition? IgnoreCondition
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ICustomAttributeProvider? AttributeProvider
	{
		set
		{
		}
	}

	public JsonObjectCreationHandling? ObjectCreationHandling
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal JsonObjectCreationHandling EffectiveObjectCreationHandling { get; private set; }

	internal string? MemberName { get; set; }

	internal MemberTypes MemberType { get; set; }

	internal bool IsVirtual { get; set; }

	public bool IsGetNullable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsSetNullable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsExtensionData
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsRequired
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public JsonParameterInfo? AssociatedParameter { get; internal set; }

	public Type DeclaringType { get; }

	public Type PropertyType { get; }

	private bool IsConfigured { set; }

	internal bool HasGetter => false;

	internal bool HasSetter => false;

	internal bool IgnoreNullTokensOnRead { get; private protected set; }

	internal bool IgnoreDefaultValuesOnWrite { get; private protected set; }

	internal bool IgnoreReadOnlyMember => false;

	internal bool IsForTypeInfo { get; set; }

	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal byte[] NameAsUtf8Bytes { get; private set; }

	internal byte[] EscapedNameSection { get; private set; }

	public JsonSerializerOptions Options { get; }

	public int Order
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal JsonTypeInfo JsonTypeInfo
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal bool IsPropertyTypeInfoConfigured => false;

	internal bool IsIgnored => false;

	internal bool CanSerialize { get; private set; }

	internal bool CanDeserialize { get; private set; }

	internal bool CanDeserializeOrPopulate { get; private set; }

	internal bool SrcGen_HasJsonInclude { get; set; }

	internal bool SrcGen_IsPublic { get; set; }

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

	internal JsonNumberHandling? EffectiveNumberHandling { get; private set; }

	internal abstract bool PropertyTypeCanBeNull { get; }

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal int PropertyIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private protected abstract void SetGetter(Delegate getter);

	private protected abstract void SetSetter(Delegate setter);

	private protected abstract void SetShouldSerialize(Delegate predicate);

	private protected abstract void ConfigureIgnoreCondition(JsonIgnoreCondition? ignoreCondition);

	internal JsonPropertyInfo(Type declaringType, Type propertyType, JsonTypeInfo declaringTypeInfo, JsonSerializerOptions options)
	{
	}

	internal static JsonPropertyInfo GetPropertyPlaceholder()
	{
		return null;
	}

	private protected void VerifyMutable()
	{
	}

	internal void Configure()
	{
	}

	private protected abstract void DetermineEffectiveConverter(JsonTypeInfo jsonTypeInfo);

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	internal abstract void DetermineReflectionPropertyAccessors(MemberInfo memberInfo, bool useNonPublicAccessors);

	private void ValidateAndCachePropertyName()
	{
	}

	private void DetermineIgnoreCondition()
	{
	}

	private void DetermineSerializationCapabilities()
	{
	}

	private void DetermineNumberHandlingForTypeInfo()
	{
	}

	private void DetermineNumberHandlingForProperty()
	{
	}

	private void DetermineEffectiveObjectCreationHandlingForProperty()
	{
	}

	private bool NumberHandingIsApplicable()
	{
		return false;
	}

	internal abstract void AddJsonParameterInfo(JsonParameterInfoValues parameterInfoValues);

	internal abstract bool GetMemberAndWriteJson(object obj, ref WriteStack state, Utf8JsonWriter writer);

	internal abstract bool GetMemberAndWriteJsonExtensionData(object obj, ref WriteStack state, Utf8JsonWriter writer);

	internal abstract object GetValueAsObject(object obj);

	internal bool ReadJsonAndAddExtensionProperty(object obj, scoped ref ReadStack state, ref Utf8JsonReader reader)
	{
		return false;
	}

	internal abstract bool ReadJsonAndSetMember(object obj, scoped ref ReadStack state, ref Utf8JsonReader reader);

	internal abstract bool ReadJsonAsObject(scoped ref ReadStack state, ref Utf8JsonReader reader, out object value);

	internal bool ReadJsonExtensionDataValue(scoped ref ReadStack state, ref Utf8JsonReader reader, out object value)
	{
		value = null;
		return false;
	}

	internal void EnsureChildOf(JsonTypeInfo parent)
	{
	}

	internal bool TryGetPrePopulatedValue(scoped ref ReadStack state)
	{
		return false;
	}

	internal bool IsOverriddenOrShadowedBy(JsonPropertyInfo other)
	{
		return false;
	}
}
internal sealed class JsonPropertyInfo<T> : JsonPropertyInfo
{
	private Func<object, T> _typedGet;

	private Action<object, T> _typedSet;

	private Func<object, T, bool> _shouldSerializeTyped;

	private JsonConverter<T> _typedEffectiveConverter;

	internal new Func<object, T> Get
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal new Action<object, T> Set
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal new Func<object, T, bool> ShouldSerialize
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal override bool PropertyTypeCanBeNull => false;

	internal new JsonConverter<T> EffectiveConverter => null;

	internal JsonPropertyInfo(Type declaringType, JsonTypeInfo declaringTypeInfo, JsonSerializerOptions options)
		: base(null, null, null, null)
	{
	}

	private protected override void SetGetter(Delegate getter)
	{
	}

	private protected override void SetSetter(Delegate setter)
	{
	}

	private protected override void SetShouldSerialize(Delegate predicate)
	{
	}

	internal override void AddJsonParameterInfo(JsonParameterInfoValues parameterInfoValues)
	{
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	internal override void DetermineReflectionPropertyAccessors(MemberInfo memberInfo, bool useNonPublicAccessors)
	{
	}

	private protected override void DetermineEffectiveConverter(JsonTypeInfo jsonTypeInfo)
	{
	}

	internal override object GetValueAsObject(object obj)
	{
		return null;
	}

	internal override bool GetMemberAndWriteJson(object obj, ref WriteStack state, Utf8JsonWriter writer)
	{
		return false;
	}

	internal override bool GetMemberAndWriteJsonExtensionData(object obj, ref WriteStack state, Utf8JsonWriter writer)
	{
		return false;
	}

	internal override bool ReadJsonAndSetMember(object obj, scoped ref ReadStack state, ref Utf8JsonReader reader)
	{
		return false;
	}

	internal override bool ReadJsonAsObject(scoped ref ReadStack state, ref Utf8JsonReader reader, out object value)
	{
		value = null;
		return false;
	}

	private protected override void ConfigureIgnoreCondition(JsonIgnoreCondition? ignoreCondition)
	{
	}

	private static bool IsDefaultValue(T value)
	{
		return false;
	}
}
