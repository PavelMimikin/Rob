using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	[NullableContext(2)]
	[Nullable(0)]
	public class JsonSerializerSettings
	{
		internal const ReferenceLoopHandling DefaultReferenceLoopHandling = ReferenceLoopHandling.Error;

		internal const MissingMemberHandling DefaultMissingMemberHandling = MissingMemberHandling.Ignore;

		internal const NullValueHandling DefaultNullValueHandling = NullValueHandling.Include;

		internal const DefaultValueHandling DefaultDefaultValueHandling = DefaultValueHandling.Include;

		internal const ObjectCreationHandling DefaultObjectCreationHandling = ObjectCreationHandling.Auto;

		internal const PreserveReferencesHandling DefaultPreserveReferencesHandling = PreserveReferencesHandling.None;

		internal const ConstructorHandling DefaultConstructorHandling = ConstructorHandling.Default;

		internal const TypeNameHandling DefaultTypeNameHandling = TypeNameHandling.None;

		internal const MetadataPropertyHandling DefaultMetadataPropertyHandling = MetadataPropertyHandling.Default;

		internal static readonly StreamingContext DefaultContext;

		internal const Formatting DefaultFormatting = Formatting.None;

		internal const DateFormatHandling DefaultDateFormatHandling = DateFormatHandling.IsoDateFormat;

		internal const DateTimeZoneHandling DefaultDateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind;

		internal const DateParseHandling DefaultDateParseHandling = DateParseHandling.DateTime;

		internal const FloatParseHandling DefaultFloatParseHandling = FloatParseHandling.Double;

		internal const FloatFormatHandling DefaultFloatFormatHandling = FloatFormatHandling.String;

		internal const StringEscapeHandling DefaultStringEscapeHandling = StringEscapeHandling.Default;

		internal const TypeNameAssemblyFormatHandling DefaultTypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple;

		[Nullable(1)]
		internal static readonly CultureInfo DefaultCulture;

		internal const bool DefaultCheckAdditionalContent = false;

		[Nullable(1)]
		internal const string DefaultDateFormatString = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";

		internal const int DefaultMaxDepth = 64;

		internal Formatting? _formatting;

		internal DateFormatHandling? _dateFormatHandling;

		internal DateTimeZoneHandling? _dateTimeZoneHandling;

		internal DateParseHandling? _dateParseHandling;

		internal FloatFormatHandling? _floatFormatHandling;

		internal FloatParseHandling? _floatParseHandling;

		internal StringEscapeHandling? _stringEscapeHandling;

		internal CultureInfo _culture;

		internal bool? _checkAdditionalContent;

		internal int? _maxDepth;

		internal bool _maxDepthSet;

		internal string _dateFormatString;

		internal bool _dateFormatStringSet;

		internal TypeNameAssemblyFormatHandling? _typeNameAssemblyFormatHandling;

		internal DefaultValueHandling? _defaultValueHandling;

		internal PreserveReferencesHandling? _preserveReferencesHandling;

		internal NullValueHandling? _nullValueHandling;

		internal ObjectCreationHandling? _objectCreationHandling;

		internal MissingMemberHandling? _missingMemberHandling;

		internal ReferenceLoopHandling? _referenceLoopHandling;

		internal StreamingContext? _context;

		internal ConstructorHandling? _constructorHandling;

		internal TypeNameHandling? _typeNameHandling;

		internal MetadataPropertyHandling? _metadataPropertyHandling;

		public ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				return ReferenceLoopHandling.Error;
			}
			set
			{
			}
		}

		public MissingMemberHandling MissingMemberHandling
		{
			get
			{
				return MissingMemberHandling.Ignore;
			}
			set
			{
			}
		}

		public ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				return ObjectCreationHandling.Auto;
			}
			set
			{
			}
		}

		public NullValueHandling NullValueHandling
		{
			get
			{
				return NullValueHandling.Include;
			}
			set
			{
			}
		}

		public DefaultValueHandling DefaultValueHandling
		{
			get
			{
				return DefaultValueHandling.Include;
			}
			set
			{
			}
		}

		[Nullable(1)]
		[field: Nullable(1)]
		public IList<JsonConverter> Converters
		{
			[NullableContext(1)]
			get;
			[NullableContext(1)]
			set;
		}

		public PreserveReferencesHandling PreserveReferencesHandling
		{
			get
			{
				return PreserveReferencesHandling.None;
			}
			set
			{
			}
		}

		public TypeNameHandling TypeNameHandling
		{
			get
			{
				return TypeNameHandling.None;
			}
			set
			{
			}
		}

		public MetadataPropertyHandling MetadataPropertyHandling
		{
			get
			{
				return MetadataPropertyHandling.Default;
			}
			set
			{
			}
		}

		[Obsolete("TypeNameAssemblyFormat is obsolete. Use TypeNameAssemblyFormatHandling instead.")]
		public FormatterAssemblyStyle TypeNameAssemblyFormat
		{
			get
			{
				return FormatterAssemblyStyle.Simple;
			}
			set
			{
			}
		}

		public TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			get
			{
				return TypeNameAssemblyFormatHandling.Simple;
			}
			set
			{
			}
		}

		public ConstructorHandling ConstructorHandling
		{
			get
			{
				return ConstructorHandling.Default;
			}
			set
			{
			}
		}

		public IContractResolver ContractResolver { get; set; }

		public IEqualityComparer EqualityComparer { get; set; }

		[Obsolete("ReferenceResolver property is obsolete. Use the ReferenceResolverProvider property to set the IReferenceResolver: settings.ReferenceResolverProvider = () => resolver")]
		public IReferenceResolver ReferenceResolver
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Func<IReferenceResolver> ReferenceResolverProvider { get; set; }

		public ITraceWriter TraceWriter { get; set; }

		[Obsolete("Binder is obsolete. Use SerializationBinder instead.")]
		public SerializationBinder Binder
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ISerializationBinder SerializationBinder { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public EventHandler<ErrorEventArgs> Error
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public StreamingContext Context
		{
			get
			{
				return default(StreamingContext);
			}
			set
			{
			}
		}

		[Nullable(1)]
		public string DateFormatString
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
			[NullableContext(1)]
			set
			{
			}
		}

		public int? MaxDepth
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Formatting Formatting
		{
			get
			{
				return Formatting.None;
			}
			set
			{
			}
		}

		public DateFormatHandling DateFormatHandling
		{
			get
			{
				return DateFormatHandling.IsoDateFormat;
			}
			set
			{
			}
		}

		public DateTimeZoneHandling DateTimeZoneHandling
		{
			get
			{
				return DateTimeZoneHandling.Local;
			}
			set
			{
			}
		}

		public DateParseHandling DateParseHandling
		{
			get
			{
				return DateParseHandling.None;
			}
			set
			{
			}
		}

		public FloatFormatHandling FloatFormatHandling
		{
			get
			{
				return FloatFormatHandling.String;
			}
			set
			{
			}
		}

		public FloatParseHandling FloatParseHandling
		{
			get
			{
				return FloatParseHandling.Double;
			}
			set
			{
			}
		}

		public StringEscapeHandling StringEscapeHandling
		{
			get
			{
				return StringEscapeHandling.Default;
			}
			set
			{
			}
		}

		[Nullable(1)]
		public CultureInfo Culture
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
			[NullableContext(1)]
			set
			{
			}
		}

		public bool CheckAdditionalContent
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		static JsonSerializerSettings()
		{
		}

		[DebuggerStepThrough]
		public JsonSerializerSettings()
		{
		}

		[NullableContext(1)]
		public JsonSerializerSettings(JsonSerializerSettings original)
		{
		}
	}
}
