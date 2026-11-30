using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	[NullableContext(1)]
	[Nullable(0)]
	public class JsonSerializer
	{
		internal TypeNameHandling _typeNameHandling;

		internal TypeNameAssemblyFormatHandling _typeNameAssemblyFormatHandling;

		internal PreserveReferencesHandling _preserveReferencesHandling;

		internal ReferenceLoopHandling _referenceLoopHandling;

		internal MissingMemberHandling _missingMemberHandling;

		internal ObjectCreationHandling _objectCreationHandling;

		internal NullValueHandling _nullValueHandling;

		internal DefaultValueHandling _defaultValueHandling;

		internal ConstructorHandling _constructorHandling;

		internal MetadataPropertyHandling _metadataPropertyHandling;

		[Nullable(2)]
		internal JsonConverterCollection _converters;

		internal IContractResolver _contractResolver;

		[Nullable(2)]
		internal ITraceWriter _traceWriter;

		[Nullable(2)]
		internal IEqualityComparer _equalityComparer;

		internal ISerializationBinder _serializationBinder;

		internal StreamingContext _context;

		[Nullable(2)]
		private IReferenceResolver _referenceResolver;

		private Formatting? _formatting;

		private DateFormatHandling? _dateFormatHandling;

		private DateTimeZoneHandling? _dateTimeZoneHandling;

		private DateParseHandling? _dateParseHandling;

		private FloatFormatHandling? _floatFormatHandling;

		private FloatParseHandling? _floatParseHandling;

		private StringEscapeHandling? _stringEscapeHandling;

		private CultureInfo _culture;

		private int? _maxDepth;

		private bool _maxDepthSet;

		private bool? _checkAdditionalContent;

		[Nullable(2)]
		private string _dateFormatString;

		private bool _dateFormatStringSet;

		[Nullable(2)]
		public virtual IReferenceResolver ReferenceResolver
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		[Obsolete("Binder is obsolete. Use SerializationBinder instead.")]
		public virtual SerializationBinder Binder
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual ISerializationBinder SerializationBinder
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(2)]
		public virtual ITraceWriter TraceWriter
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		[Nullable(2)]
		public virtual IEqualityComparer EqualityComparer
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		public virtual TypeNameHandling TypeNameHandling
		{
			get
			{
				return TypeNameHandling.None;
			}
			set
			{
			}
		}

		[Obsolete("TypeNameAssemblyFormat is obsolete. Use TypeNameAssemblyFormatHandling instead.")]
		public virtual FormatterAssemblyStyle TypeNameAssemblyFormat
		{
			get
			{
				return FormatterAssemblyStyle.Simple;
			}
			set
			{
			}
		}

		public virtual TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			get
			{
				return TypeNameAssemblyFormatHandling.Simple;
			}
			set
			{
			}
		}

		public virtual PreserveReferencesHandling PreserveReferencesHandling
		{
			get
			{
				return PreserveReferencesHandling.None;
			}
			set
			{
			}
		}

		public virtual ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				return ReferenceLoopHandling.Error;
			}
			set
			{
			}
		}

		public virtual MissingMemberHandling MissingMemberHandling
		{
			get
			{
				return MissingMemberHandling.Ignore;
			}
			set
			{
			}
		}

		public virtual NullValueHandling NullValueHandling
		{
			get
			{
				return NullValueHandling.Include;
			}
			set
			{
			}
		}

		public virtual DefaultValueHandling DefaultValueHandling
		{
			get
			{
				return DefaultValueHandling.Include;
			}
			set
			{
			}
		}

		public virtual ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				return ObjectCreationHandling.Auto;
			}
			set
			{
			}
		}

		public virtual ConstructorHandling ConstructorHandling
		{
			get
			{
				return ConstructorHandling.Default;
			}
			set
			{
			}
		}

		public virtual MetadataPropertyHandling MetadataPropertyHandling
		{
			get
			{
				return MetadataPropertyHandling.Default;
			}
			set
			{
			}
		}

		public virtual JsonConverterCollection Converters
		{
			get
			{
				return null;
			}
		}

		public virtual IContractResolver ContractResolver
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual StreamingContext Context
		{
			get
			{
				return default(StreamingContext);
			}
			set
			{
			}
		}

		public virtual Formatting Formatting
		{
			get
			{
				return Formatting.None;
			}
			set
			{
			}
		}

		public virtual DateFormatHandling DateFormatHandling
		{
			get
			{
				return DateFormatHandling.IsoDateFormat;
			}
			set
			{
			}
		}

		public virtual DateTimeZoneHandling DateTimeZoneHandling
		{
			get
			{
				return DateTimeZoneHandling.Local;
			}
			set
			{
			}
		}

		public virtual DateParseHandling DateParseHandling
		{
			get
			{
				return DateParseHandling.None;
			}
			set
			{
			}
		}

		public virtual FloatParseHandling FloatParseHandling
		{
			get
			{
				return FloatParseHandling.Double;
			}
			set
			{
			}
		}

		public virtual FloatFormatHandling FloatFormatHandling
		{
			get
			{
				return FloatFormatHandling.String;
			}
			set
			{
			}
		}

		public virtual StringEscapeHandling StringEscapeHandling
		{
			get
			{
				return StringEscapeHandling.Default;
			}
			set
			{
			}
		}

		public virtual string DateFormatString
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual CultureInfo Culture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual int? MaxDepth
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual bool CheckAdditionalContent
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public virtual event EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> Error
		{
			[CompilerGenerated]
			[param: Nullable(new byte[] { 2, 1 })]
			add
			{
			}
			[CompilerGenerated]
			[param: Nullable(new byte[] { 2, 1 })]
			remove
			{
			}
		}

		internal bool IsCheckAdditionalContentSet()
		{
			return false;
		}

		public static JsonSerializer Create()
		{
			return null;
		}

		public static JsonSerializer Create([Nullable(2)] JsonSerializerSettings settings)
		{
			return null;
		}

		public static JsonSerializer CreateDefault()
		{
			return null;
		}

		public static JsonSerializer CreateDefault([Nullable(2)] JsonSerializerSettings settings)
		{
			return null;
		}

		private static void ApplySerializerSettings(JsonSerializer serializer, JsonSerializerSettings settings)
		{
		}

		[DebuggerStepThrough]
		public void Populate(TextReader reader, object target)
		{
		}

		[DebuggerStepThrough]
		public void Populate(JsonReader reader, object target)
		{
		}

		internal virtual void PopulateInternal(JsonReader reader, object target)
		{
		}

		[DebuggerStepThrough]
		public object Deserialize(JsonReader reader)
		{
			return null;
		}

		[DebuggerStepThrough]
		public object Deserialize(TextReader reader, Type objectType)
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public T Deserialize<T>([Nullable(1)] JsonReader reader)
		{
			return default(T);
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public object Deserialize([Nullable(1)] JsonReader reader, Type objectType)
		{
			return null;
		}

		[NullableContext(2)]
		internal virtual object DeserializeInternal([Nullable(1)] JsonReader reader, Type objectType)
		{
			return null;
		}

		[NullableContext(2)]
		internal void SetupReader([Nullable(1)] JsonReader reader, out CultureInfo previousCulture, out DateTimeZoneHandling? previousDateTimeZoneHandling, out DateParseHandling? previousDateParseHandling, out FloatParseHandling? previousFloatParseHandling, out int? previousMaxDepth, out string previousDateFormatString)
		{
			previousCulture = null;
			previousDateTimeZoneHandling = null;
			previousDateParseHandling = null;
			previousFloatParseHandling = null;
			previousMaxDepth = null;
			previousDateFormatString = null;
		}

		[NullableContext(2)]
		private void ResetReader([Nullable(1)] JsonReader reader, CultureInfo previousCulture, DateTimeZoneHandling? previousDateTimeZoneHandling, DateParseHandling? previousDateParseHandling, FloatParseHandling? previousFloatParseHandling, int? previousMaxDepth, string previousDateFormatString)
		{
		}

		public void Serialize(TextWriter textWriter, [Nullable(2)] object value)
		{
		}

		[NullableContext(2)]
		public void Serialize([Nullable(1)] JsonWriter jsonWriter, object value, Type objectType)
		{
		}

		public void Serialize(TextWriter textWriter, [Nullable(2)] object value, Type objectType)
		{
		}

		public void Serialize(JsonWriter jsonWriter, [Nullable(2)] object value)
		{
		}

		private TraceJsonReader CreateTraceJsonReader(JsonReader reader)
		{
			return null;
		}

		[NullableContext(2)]
		internal virtual void SerializeInternal([Nullable(1)] JsonWriter jsonWriter, object value, Type objectType)
		{
		}

		internal IReferenceResolver GetReferenceResolver()
		{
			return null;
		}

		internal JsonConverter GetMatchingConverter(Type type)
		{
			return null;
		}

		internal static JsonConverter GetMatchingConverter([Nullable(new byte[] { 2, 1 })] IList<JsonConverter> converters, Type objectType)
		{
			return null;
		}

		internal void OnError(Newtonsoft.Json.Serialization.ErrorEventArgs e)
		{
		}
	}
}
