using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text.Encodings.Web;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class JsonSerializerOptions
{
	internal sealed class CachingContext
	{
		private sealed class CacheEntry
		{
			public readonly bool HasResult;

			public readonly JsonTypeInfo TypeInfo;

			public readonly ExceptionDispatchInfo ExceptionDispatchInfo;

			public bool IsNearestAncestorResolved;

			public CacheEntry NearestAncestor;

			public CacheEntry(JsonTypeInfo typeInfo)
			{
			}

			public CacheEntry(ExceptionDispatchInfo exception)
			{
			}

			public JsonTypeInfo GetResult()
			{
				return null;
			}
		}

		private readonly ConcurrentDictionary<Type, CacheEntry> _cache;

		private readonly Func<Type, CacheEntry> _cacheEntryFactory;

		public JsonSerializerOptions Options { get; }

		public int HashCode { get; }

		public CachingContext(JsonSerializerOptions options, int hashCode)
		{
		}

		public JsonTypeInfo GetOrAddTypeInfo(Type type, bool fallBackToNearestAncestorType = false)
		{
			return null;
		}

		public bool TryGetTypeInfo(Type type, [NotNullWhen(true)] out JsonTypeInfo typeInfo)
		{
			typeInfo = null;
			return false;
		}

		public void Clear()
		{
		}

		private CacheEntry GetOrAddCacheEntry(Type type)
		{
			return null;
		}

		private static CacheEntry CreateCacheEntry(Type type, CachingContext context)
		{
			return null;
		}

		private JsonTypeInfo FallBackToNearestAncestor(Type type, CacheEntry entry)
		{
			return null;
		}

		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2070:UnrecognizedReflectionPattern", Justification = "We only need to examine the interface types that are supported by the underlying resolver.")]
		private CacheEntry DetermineNearestAncestor(Type type, CacheEntry entry)
		{
			return null;
		}
	}

	internal static class TrackedCachingContexts
	{
		private static readonly WeakReference<CachingContext>[] s_trackedContexts;

		private static readonly EqualityComparer s_optionsComparer;

		public static CachingContext GetOrCreate(JsonSerializerOptions options)
		{
			return null;
		}

		private static bool TryGetContext(JsonSerializerOptions options, int hashCode, out int firstUnpopulatedIndex, [NotNullWhen(true)] out CachingContext result)
		{
			firstUnpopulatedIndex = default;
			result = null;
			return false;
		}
	}

	private sealed class EqualityComparer : IEqualityComparer<JsonSerializerOptions>
	{
		private struct HashCode
		{
			private int _hashCode;

			public void Add<T>(T value) where T : notnull
			{
			}

			public int ToHashCode()
			{
				return 0;
			}
		}

		public bool Equals(JsonSerializerOptions left, JsonSerializerOptions right)
		{
			return false;
		}

		public int GetHashCode(JsonSerializerOptions options)
		{
			return 0;
		}
	}

	internal static class TrackedOptionsInstances
	{
		public static ConditionalWeakTable<JsonSerializerOptions, object> All { get; }
	}

	private sealed class ConverterList : ConfigurationList<JsonConverter>
	{
		private readonly JsonSerializerOptions _options;

		public override bool IsReadOnly => false;

		public ConverterList(JsonSerializerOptions options, IList<JsonConverter> source = null)
			: base((IEnumerable<JsonConverter>)null)
		{
		}

		protected override void OnCollectionModifying()
		{
		}
	}

	private sealed class OptionsBoundJsonTypeInfoResolverChain : JsonTypeInfoResolverChain
	{
		private JsonSerializerOptions _options;

		public void DetachFromOptions()
		{
		}
	}

	private CachingContext _cachingContext;

	private JsonTypeInfo _lastTypeInfo;

	private JsonTypeInfo _objectTypeInfo;

	private static JsonSerializerOptions Default__BackingField;

	private IJsonTypeInfoResolver _typeInfoResolver;

	private JsonNamingPolicy _dictionaryKeyPolicy;

	private JsonNamingPolicy _jsonPropertyNamingPolicy;

	private JsonCommentHandling _readCommentHandling;

	private ReferenceHandler _referenceHandler;

	private JavaScriptEncoder _encoder;

	private ConverterList _converters;

	private JsonIgnoreCondition _defaultIgnoreCondition;

	private JsonNumberHandling _numberHandling;

	private JsonObjectCreationHandling _preferredObjectCreationHandling;

	private JsonUnknownTypeHandling _unknownTypeHandling;

	private JsonUnmappedMemberHandling _unmappedMemberHandling;

	private int _defaultBufferSize;

	private int _maxDepth;

	private bool _allowOutOfOrderMetadataProperties;

	private bool _allowTrailingCommas;

	private bool _respectNullableAnnotations;

	private bool _respectRequiredConstructorParameters;

	private bool _ignoreNullValues;

	private bool _ignoreReadOnlyProperties;

	private bool _ignoreReadonlyFields;

	private bool _includeFields;

	private string _newLine;

	private bool _propertyNameCaseInsensitive;

	private bool _writeIndented;

	private char _indentCharacter;

	private int _indentSize;

	private bool _allowDuplicateProperties;

	private OptionsBoundJsonTypeInfoResolverChain _typeInfoResolverChain;

	private bool? _canUseFastPathSerializationLogic;

	internal JsonKnownReferenceHandler ReferenceHandlingStrategy;

	private bool _isReadOnly;

	private bool _isConfiguredForJsonSerializer;

	private IJsonTypeInfoResolver _effectiveJsonTypeInfoResolver;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal CachingContext CacheContext => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal JsonTypeInfo ObjectTypeInfo => null;

	public IList<JsonConverter> Converters => null;

	public static JsonSerializerOptions Default
	{
		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		get
		{
			return Default__BackingField;
		}
	}

	public IJsonTypeInfoResolver? TypeInfoResolver
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool AllowOutOfOrderMetadataProperties
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool AllowTrailingCommas
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int DefaultBufferSize => 0;

	public JavaScriptEncoder? Encoder => null;

	public JsonNamingPolicy? DictionaryKeyPolicy => null;

	[Obsolete("JsonSerializerOptions.IgnoreNullValues is obsolete. To ignore null values when serializing, set DefaultIgnoreCondition to JsonIgnoreCondition.WhenWritingNull.", DiagnosticId = "SYSLIB0020", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool IgnoreNullValues => false;

	public JsonIgnoreCondition DefaultIgnoreCondition => JsonIgnoreCondition.Never;

	public JsonNumberHandling NumberHandling => JsonNumberHandling.Strict;

	public JsonObjectCreationHandling PreferredObjectCreationHandling => JsonObjectCreationHandling.Replace;

	public bool IgnoreReadOnlyProperties => false;

	public bool IgnoreReadOnlyFields => false;

	public bool IncludeFields => false;

	internal int EffectiveMaxDepth { get; private set; }

	public JsonNamingPolicy? PropertyNamingPolicy => null;

	public bool PropertyNameCaseInsensitive => false;

	public JsonCommentHandling ReadCommentHandling => JsonCommentHandling.Disallow;

	public JsonUnknownTypeHandling UnknownTypeHandling => JsonUnknownTypeHandling.JsonElement;

	public JsonUnmappedMemberHandling UnmappedMemberHandling => JsonUnmappedMemberHandling.Skip;

	public bool WriteIndented => false;

	public char IndentCharacter => '\0';

	public int IndentSize => 0;

	public ReferenceHandler? ReferenceHandler => null;

	public string NewLine => null;

	public bool RespectNullableAnnotations => false;

	public bool RespectRequiredConstructorParameters => false;

	public bool AllowDuplicateProperties => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool CanUseFastPathSerializationLogic => false;

	public bool IsReadOnly => false;

	public JsonTypeInfo GetTypeInfo(Type type)
	{
		return null;
	}

	public bool TryGetTypeInfo(Type type, [NotNullWhen(true)] out JsonTypeInfo? typeInfo)
	{
		typeInfo = null;
		return false;
	}

	internal JsonTypeInfo GetTypeInfoInternal(Type type, bool ensureConfigured = true, bool? ensureNotNull = null, bool resolveIfMutable = false, bool fallBackToNearestAncestorType = false)
	{
		return null;
	}

	internal bool TryGetTypeInfoCached(Type type, [NotNullWhen(true)] out JsonTypeInfo typeInfo)
	{
		typeInfo = null;
		return false;
	}

	internal JsonTypeInfo GetTypeInfoForRootType(Type type, bool fallBackToNearestAncestorType = false)
	{
		return null;
	}

	internal bool TryGetPolymorphicTypeInfoForRootType(object rootValue, [NotNullWhen(true)] out JsonTypeInfo polymorphicTypeInfo)
	{
		polymorphicTypeInfo = null;
		return false;
	}

	internal JsonConverter GetConverterInternal(Type typeToConvert)
	{
		return null;
	}

	internal JsonConverter GetConverterFromList(Type typeToConvert)
	{
		return null;
	}

	internal JsonConverter ExpandConverterFactory(JsonConverter converter, Type typeToConvert)
	{
		return null;
	}

	internal static void CheckConverterNullabilityIsSameAsPropertyType(JsonConverter converter, Type propertyType)
	{
	}

	public JsonSerializerOptions()
	{
	}

	public JsonSerializerOptions(JsonSerializerOptions options)
	{
	}

	public JsonSerializerOptions(JsonSerializerDefaults defaults)
	{
	}

	private static void TrackOptionsInstance(JsonSerializerOptions options)
	{
	}

	public void MakeReadOnly()
	{
	}

	[RequiresUnreferencedCode("Populating unconfigured TypeInfoResolver properties with the reflection resolver requires unreferenced code.")]
	[RequiresDynamicCode("Populating unconfigured TypeInfoResolver properties with the reflection resolver requires runtime code generation.")]
	public void MakeReadOnly(bool populateMissingResolver)
	{
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	private void ConfigureForJsonSerializer()
	{
	}

	private JsonTypeInfo GetTypeInfoNoCaching(Type type)
	{
		return null;
	}

	internal JsonNodeOptions GetNodeOptions()
	{
		return default;
	}

	internal JsonReaderOptions GetReaderOptions()
	{
		return default;
	}

	internal JsonWriterOptions GetWriterOptions()
	{
		return default;
	}

	internal void VerifyMutable()
	{
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	private static JsonSerializerOptions GetOrCreateSingleton(ref JsonSerializerOptions location, JsonSerializerDefaults defaults)
	{
		return null;
	}
}
