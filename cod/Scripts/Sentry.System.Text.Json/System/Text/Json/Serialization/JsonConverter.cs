using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization
{
	[NullableContext(2)]
	[Nullable(0)]
	internal abstract class JsonConverter
	{
		private ConverterStrategy _converterStrategy;

		[CompilerGenerated]
		private readonly bool _003CConstructorIsParameterized_003Ek__BackingField;

		public abstract Type Type { get; }

		internal ConverterStrategy ConverterStrategy
		{
			get
			{
				return ConverterStrategy.None;
			}
			set
			{
			}
		}

		internal virtual bool SupportsCreateObjectDelegate
		{
			get
			{
				return false;
			}
		}

		internal virtual bool CanPopulate
		{
			get
			{
				return false;
			}
		}

		internal bool CanUseDirectReadOrWrite { get; set; }

		internal virtual bool CanHaveMetadata
		{
			get
			{
				return false;
			}
		}

		internal bool CanBePolymorphic { get; set; }

		internal bool RequiresReadAhead { get; set; }

		internal bool UsesDefaultHandleNull { get; protected set; }

		internal bool HandleNullOnRead { get; protected set; }

		internal bool HandleNullOnWrite { get; protected set; }

		internal virtual JsonConverter SourceConverterForCastingConverter
		{
			get
			{
				return null;
			}
		}

		internal abstract Type ElementType { get; }

		internal abstract Type KeyType { get; }

		internal bool IsValueType { get; set; }

		internal bool IsInternalConverter { get; set; }

		internal bool IsInternalConverterForNumberType { get; set; }

		internal virtual bool ConstructorIsParameterized
		{
			[CompilerGenerated]
			get
			{
				return _003CConstructorIsParameterized_003Ek__BackingField;
			}
		}

		internal ConstructorInfo ConstructorInfo { get; set; }

		internal JsonConverter()
		{
		}

		[NullableContext(1)]
		public abstract bool CanConvert(Type typeToConvert);

		protected abstract ConverterStrategy GetDefaultConverterStrategy();

		internal virtual void ReadElementAndSetProperty(object obj, string propertyName, ref Utf8JsonReader reader, JsonSerializerOptions options, [ScopedRef] ref ReadStack state)
		{
		}

		internal virtual JsonTypeInfo CreateJsonTypeInfo(JsonSerializerOptions options)
		{
			return null;
		}

		internal JsonConverter<TTarget> CreateCastingConverter<TTarget>()
		{
			return null;
		}

		internal static bool ShouldFlush(Utf8JsonWriter writer, ref WriteStack state)
		{
			return false;
		}

		internal abstract object ReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options);

		internal abstract bool OnTryReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out object value);

		internal abstract bool TryReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out object value);

		internal abstract object ReadAsPropertyNameAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options);

		internal abstract object ReadAsPropertyNameCoreAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options);

		internal abstract object ReadNumberWithCustomHandlingAsObject(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options);

		internal abstract void WriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options);

		internal abstract bool OnTryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state);

		internal abstract bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state);

		internal abstract void WriteAsPropertyNameAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options);

		internal abstract void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty);

		internal abstract void WriteNumberWithCustomHandlingAsObject(Utf8JsonWriter writer, object value, JsonNumberHandling handling);

		internal virtual void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options)
		{
		}

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
		internal virtual void ConfigureJsonTypeInfoUsingReflection(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options)
		{
		}

		internal JsonConverter ResolvePolymorphicConverter(JsonTypeInfo jsonTypeInfo, ref ReadStack state)
		{
			return null;
		}

		internal JsonConverter ResolvePolymorphicConverter(object value, JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options, ref WriteStack state)
		{
			return null;
		}

		internal bool TryHandleSerializedObjectReference(Utf8JsonWriter writer, object value, JsonSerializerOptions options, JsonConverter polymorphicConverter, ref WriteStack state)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool SingleValueReadWithReadAhead(bool requiresReadAhead, ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
			return false;
		}

		internal static bool DoSingleValueReadWithReadAhead(ref Utf8JsonReader reader)
		{
			return false;
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class JsonConverter<T> : JsonConverter
	{
		[CompilerGenerated]
		private readonly Type _003CType_003Ek__BackingField;

		private JsonConverter<T> _fallbackConverterForPropertyNameSerialization;

		[Nullable(2)]
		internal override Type KeyType
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		internal override Type ElementType
		{
			get
			{
				return null;
			}
		}

		public virtual bool HandleNull
		{
			get
			{
				return false;
			}
		}

		public sealed override Type Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		internal T ReadCore(ref Utf8JsonReader reader, JsonSerializerOptions options, ref ReadStack state)
		{
			return default(T);
		}

		internal bool WriteCore(Utf8JsonWriter writer, [In][IsReadOnly] ref T value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		protected internal JsonConverter()
		{
		}

		public override bool CanConvert(Type typeToConvert)
		{
			return false;
		}

		protected override ConverterStrategy GetDefaultConverterStrategy()
		{
			return ConverterStrategy.None;
		}

		internal sealed override JsonTypeInfo CreateJsonTypeInfo(JsonSerializerOptions options)
		{
			return null;
		}

		internal sealed override void WriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
		{
		}

		internal sealed override bool OnTryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		internal sealed override void WriteAsPropertyNameAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
		{
		}

		internal sealed override void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal sealed override void WriteNumberWithCustomHandlingAsObject(Utf8JsonWriter writer, object value, JsonNumberHandling handling)
		{
		}

		internal sealed override bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		internal virtual bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		internal virtual bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out T value)
		{
			value = default(T);
			return false;
		}

		public abstract T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options);

		internal bool TryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out T value, out bool isPopulatedValue)
		{
			value = default(T);
			isPopulatedValue = default(bool);
			return false;
		}

		internal sealed override bool OnTryReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out object value)
		{
			value = null;
			return false;
		}

		internal sealed override bool TryReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out object value)
		{
			value = null;
			return false;
		}

		internal sealed override object ReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal sealed override object ReadAsPropertyNameAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal sealed override object ReadAsPropertyNameCoreAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal sealed override object ReadNumberWithCustomHandlingAsObject(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return null;
		}

		private static bool IsNull(T value)
		{
			return false;
		}

		internal bool TryWrite(Utf8JsonWriter writer, [In][IsReadOnly] ref T value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		internal bool TryWriteDataExtensionProperty(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		internal void VerifyRead(JsonTokenType tokenType, int depth, long bytesConsumed, bool isValueConverter, ref Utf8JsonReader reader)
		{
		}

		internal void VerifyWrite(int originalDepth, Utf8JsonWriter writer)
		{
		}

		public abstract void Write(Utf8JsonWriter writer, [Nullable(0)] T value, JsonSerializerOptions options);

		public virtual T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(T);
		}

		internal virtual T ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(T);
		}

		public virtual void WriteAsPropertyName(Utf8JsonWriter writer, [DisallowNull] T value, JsonSerializerOptions options)
		{
		}

		internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, [DisallowNull] T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		private JsonConverter<T> GetFallbackConverterForPropertyNameSerialization(JsonSerializerOptions options)
		{
			return null;
		}

		internal virtual T ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return default(T);
		}

		internal virtual void WriteNumberWithCustomHandling(Utf8JsonWriter writer, T value, JsonNumberHandling handling)
		{
		}
	}
}
