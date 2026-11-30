using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class FSharpValueOptionConverter<TValueOption, TElement> : JsonConverter<TValueOption> where TValueOption : struct, IEquatable<TValueOption>
	{
		private readonly JsonConverter<TElement> _elementConverter;

		private readonly FSharpCoreReflectionProxy.StructGetter<TValueOption, TElement> _optionValueGetter;

		private readonly Func<TElement, TValueOption> _optionConstructor;

		internal override Type ElementType
		{
			get
			{
				return null;
			}
		}

		internal override JsonConverter NullableElementConverter
		{
			get
			{
				return null;
			}
		}

		public override bool HandleNull
		{
			get
			{
				return false;
			}
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public FSharpValueOptionConverter(JsonConverter<TElement> elementConverter)
		{
		}

		internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out TValueOption value)
		{
			value = default(TValueOption);
			return false;
		}

		internal override bool OnTryWrite(Utf8JsonWriter writer, TValueOption value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		public override void Write(Utf8JsonWriter writer, TValueOption value, JsonSerializerOptions options)
		{
		}

		public override TValueOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(TValueOption);
		}
	}
}
