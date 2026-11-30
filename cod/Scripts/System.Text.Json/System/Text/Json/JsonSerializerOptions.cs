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

namespace System.Text.Json
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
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

			[CompilerGenerated]
			private readonly JsonSerializerOptions _003COptions_003Ek__BackingField;

			[CompilerGenerated]
			private readonly int _003CHashCode_003Ek__BackingField;

			public JsonSerializerOptions Options
			{
				[CompilerGenerated]
				get
				{
					return _003COptions_003Ek__BackingField;
				}
			}

			public int HashCode
			{
				[CompilerGenerated]
				get
				{
					return _003CHashCode_003Ek__BackingField;
				}
			}

			public CachingContext(JsonSerializerOptions options, int hashCode)
			{
			}

			public JsonTypeInfo GetOrAddTypeInfo(Type type, bool fallBackToNearestAncestorType = false)
			{
				return null;
			}

			public bool TryGetTypeInfo(Type type, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out JsonTypeInfo typeInfo)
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

			private static bool TryGetContext(JsonSerializerOptions options, int hashCode, out int firstUnpopulatedIndex, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out CachingContext result)
			{
				firstUnpopulatedIndex = default(int);
				result = null;
				return false;
			}
		}

		private sealed class EqualityComparer : IEqualityComparer<JsonSerializerOptions>
		{
			private struct HashCode
			{
				private int _hashCode;

				public void Add<T>(T value)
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
			[CompilerGenerated]
			private static readonly ConditionalWeakTable<JsonSerializerOptions, object> _003CAll_003Ek__BackingField;

			public static ConditionalWeakTable<JsonSerializerOptions, object> All
			{
				[CompilerGenerated]
				get
				{
					return _003CAll_003Ek__BackingField;
				}
			}
		}

		private sealed class ConverterList : ConfigurationList<JsonConverter>
		{
			private readonly JsonSerializerOptions _options;

			public override bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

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
		internal CachingContext CacheContext
		{
			get
			{
				return null;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal JsonTypeInfo ObjectTypeInfo
		{
			get
			{
				return null;
			}
		}

		public IList<JsonConverter> Converters
		{
			get
			{
				return null;
			}
		}

		public static JsonSerializerOptions Default
		{
			[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
			[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
			get
			{
				return Default__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public IJsonTypeInfoResolver TypeInfoResolver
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

		public int DefaultBufferSize
		{
			get
			{
				return 0;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public JavaScriptEncoder Encoder
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public JsonNamingPolicy DictionaryKeyPolicy
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get
			{
				return null;
			}
		}

		[Obsolete("JsonSerializerOptions.IgnoreNullValues is obsolete. To ignore null values when serializing, set DefaultIgnoreCondition to JsonIgnoreCondition.WhenWritingNull.", DiagnosticId = "SYSLIB0020", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool IgnoreNullValues
		{
			get
			{
				return false;
			}
		}

		public JsonIgnoreCondition DefaultIgnoreCondition
		{
			get
			{
				return JsonIgnoreCondition.Never;
			}
		}

		public JsonNumberHandling NumberHandling
		{
			get
			{
				return JsonNumberHandling.Strict;
			}
		}

		public JsonObjectCreationHandling PreferredObjectCreationHandling
		{
			get
			{
				return JsonObjectCreationHandling.Replace;
			}
		}

		public bool IgnoreReadOnlyProperties
		{
			get
			{
				return false;
			}
		}

		public bool IgnoreReadOnlyFields
		{
			get
			{
				return false;
			}
		}

		public bool IncludeFields
		{
			get
			{
				return false;
			}
		}

		internal int EffectiveMaxDepth { get; private set; }

		[System.Runtime.CompilerServices.Nullable(2)]
		public JsonNamingPolicy PropertyNamingPolicy
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get
			{
				return null;
			}
		}

		public bool PropertyNameCaseInsensitive
		{
			get
			{
				return false;
			}
		}

		public JsonCommentHandling ReadCommentHandling
		{
			get
			{
				return JsonCommentHandling.Disallow;
			}
		}

		public JsonUnknownTypeHandling UnknownTypeHandling
		{
			get
			{
				return JsonUnknownTypeHandling.JsonElement;
			}
		}

		public JsonUnmappedMemberHandling UnmappedMemberHandling
		{
			get
			{
				return JsonUnmappedMemberHandling.Skip;
			}
		}

		public bool WriteIndented
		{
			get
			{
				return false;
			}
		}

		public char IndentCharacter
		{
			get
			{
				return '\0';
			}
		}

		public int IndentSize
		{
			get
			{
				return 0;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public ReferenceHandler ReferenceHandler
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get
			{
				return null;
			}
		}

		public string NewLine
		{
			get
			{
				return null;
			}
		}

		public bool RespectNullableAnnotations
		{
			get
			{
				return false;
			}
		}

		public bool RespectRequiredConstructorParameters
		{
			get
			{
				return false;
			}
		}

		public bool AllowDuplicateProperties
		{
			get
			{
				return false;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal bool CanUseFastPathSerializationLogic
		{
			get
			{
				return false;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public JsonTypeInfo GetTypeInfo(Type type)
		{
			return null;
		}

		public bool TryGetTypeInfo(Type type, [System.Runtime.CompilerServices.Nullable(2)][System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out JsonTypeInfo typeInfo)
		{
			typeInfo = null;
			return false;
		}

		internal JsonTypeInfo GetTypeInfoInternal(Type type, bool ensureConfigured = true, bool? ensureNotNull = null, bool resolveIfMutable = false, bool fallBackToNearestAncestorType = false)
		{
			return null;
		}

		internal bool TryGetTypeInfoCached(Type type, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out JsonTypeInfo typeInfo)
		{
			typeInfo = null;
			return false;
		}

		internal JsonTypeInfo GetTypeInfoForRootType(Type type, bool fallBackToNearestAncestorType = false)
		{
			return null;
		}

		internal bool TryGetPolymorphicTypeInfoForRootType(object rootValue, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out JsonTypeInfo polymorphicTypeInfo)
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
			return default(JsonNodeOptions);
		}

		internal JsonReaderOptions GetReaderOptions()
		{
			return default(JsonReaderOptions);
		}

		internal JsonWriterOptions GetWriterOptions()
		{
			return default(JsonWriterOptions);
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
}
