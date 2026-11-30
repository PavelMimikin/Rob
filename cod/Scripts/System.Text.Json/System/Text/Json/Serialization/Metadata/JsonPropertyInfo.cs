using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	public abstract class JsonPropertyInfo
	{
		internal static readonly JsonPropertyInfo s_missingProperty;

		protected JsonConverter _effectiveConverter;

		private JsonConverter _customConverter;

		protected Func<object, object> _untypedGet;

		protected Action<object, object> _untypedSet;

		private bool _isUserSpecifiedSetter;

		protected Func<object, object, bool> _shouldSerialize;

		private bool _isUserSpecifiedShouldSerialize;

		private JsonIgnoreCondition? _ignoreCondition;

		internal Func<ICustomAttributeProvider> AttributeProviderFactory;

		private ICustomAttributeProvider _attributeProvider;

		private JsonObjectCreationHandling? _objectCreationHandling;

		private bool _isGetNullable;

		protected bool _isSetNullable;

		private bool _isExtensionDataProperty;

		protected bool _isRequired;

		[CompilerGenerated]
		private readonly Type _003CDeclaringType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CPropertyType_003Ek__BackingField;

		[CompilerGenerated]
		private bool _003CIsConfigured_003Ek__BackingField;

		private string _name;

		[CompilerGenerated]
		private readonly JsonSerializerOptions _003COptions_003Ek__BackingField;

		private int _order;

		private JsonTypeInfo _jsonTypeInfo;

		private JsonNumberHandling? _numberHandling;

		private int _propertyIndex;

		[System.Runtime.CompilerServices.Nullable(2)]
		internal JsonTypeInfo DeclaringTypeInfo { get; private set; }

		internal JsonConverter EffectiveConverter
		{
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public JsonConverter CustomConverter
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

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 2 })]
		public Func<object, object> Get
		{
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 2 })]
		public Action<object, object> Set
		{
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 2 })]
		public Func<object, object, bool> ShouldSerialize
		{
			get
			{
				return null;
			}
		}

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

		[System.Runtime.CompilerServices.Nullable(2)]
		public ICustomAttributeProvider AttributeProvider
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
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

		[System.Runtime.CompilerServices.Nullable(2)]
		internal string MemberName { get; set; }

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

		[System.Runtime.CompilerServices.Nullable(2)]
		public JsonParameterInfo AssociatedParameter
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get;
			internal set; }

		public Type DeclaringType
		{
			[CompilerGenerated]
			get
			{
				return _003CDeclaringType_003Ek__BackingField;
			}
		}

		public Type PropertyType
		{
			[CompilerGenerated]
			get
			{
				return _003CPropertyType_003Ek__BackingField;
			}
		}

		private bool IsConfigured
		{
			[CompilerGenerated]
			set
			{
				_003CIsConfigured_003Ek__BackingField = value;
			}
		}

		internal bool HasGetter
		{
			get
			{
				return false;
			}
		}

		internal bool HasSetter
		{
			get
			{
				return false;
			}
		}

		internal bool IgnoreNullTokensOnRead { get; protected set; }

		internal bool IgnoreDefaultValuesOnWrite { get; protected set; }

		internal bool IgnoreReadOnlyMember
		{
			get
			{
				return false;
			}
		}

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

		public JsonSerializerOptions Options
		{
			[CompilerGenerated]
			get
			{
				return _003COptions_003Ek__BackingField;
			}
		}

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

		internal bool IsPropertyTypeInfoConfigured
		{
			get
			{
				return false;
			}
		}

		internal bool IsIgnored
		{
			get
			{
				return false;
			}
		}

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

		protected abstract void SetGetter(Delegate getter);

		protected abstract void SetSetter(Delegate setter);

		protected abstract void SetShouldSerialize(Delegate predicate);

		protected abstract void ConfigureIgnoreCondition(JsonIgnoreCondition? ignoreCondition);

		internal JsonPropertyInfo(Type declaringType, Type propertyType, JsonTypeInfo declaringTypeInfo, JsonSerializerOptions options)
		{
		}

		internal static JsonPropertyInfo GetPropertyPlaceholder()
		{
			return null;
		}

		protected void VerifyMutable()
		{
		}

		internal void Configure()
		{
		}

		protected abstract void DetermineEffectiveConverter(JsonTypeInfo jsonTypeInfo);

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

		internal bool ReadJsonAndAddExtensionProperty(object obj, [ScopedRef] ref ReadStack state, ref Utf8JsonReader reader)
		{
			return false;
		}

		internal abstract bool ReadJsonAndSetMember(object obj, [ScopedRef] ref ReadStack state, ref Utf8JsonReader reader);

		internal abstract bool ReadJsonAsObject([ScopedRef] ref ReadStack state, ref Utf8JsonReader reader, out object value);

		internal bool ReadJsonExtensionDataValue([ScopedRef] ref ReadStack state, ref Utf8JsonReader reader, out object value)
		{
			value = null;
			return false;
		}

		internal void EnsureChildOf(JsonTypeInfo parent)
		{
		}

		internal bool TryGetPrePopulatedValue([ScopedRef] ref ReadStack state)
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

		internal override bool PropertyTypeCanBeNull
		{
			get
			{
				return false;
			}
		}

		internal new JsonConverter<T> EffectiveConverter
		{
			get
			{
				return null;
			}
		}

		internal JsonPropertyInfo(Type declaringType, JsonTypeInfo declaringTypeInfo, JsonSerializerOptions options)
			: base(null, null, null, null)
		{
		}

		protected override void SetGetter(Delegate getter)
		{
		}

		protected override void SetSetter(Delegate setter)
		{
		}

		protected override void SetShouldSerialize(Delegate predicate)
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

		protected override void DetermineEffectiveConverter(JsonTypeInfo jsonTypeInfo)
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

		internal override bool ReadJsonAndSetMember(object obj, [ScopedRef] ref ReadStack state, ref Utf8JsonReader reader)
		{
			return false;
		}

		internal override bool ReadJsonAsObject([ScopedRef] ref ReadStack state, ref Utf8JsonReader reader, out object value)
		{
			value = null;
			return false;
		}

		protected override void ConfigureIgnoreCondition(JsonIgnoreCondition? ignoreCondition)
		{
		}

		private static bool IsDefaultValue(T value)
		{
			return false;
		}
	}
}
