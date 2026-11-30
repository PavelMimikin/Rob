using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class FSharpOptionConverter<TOption, TElement> : JsonConverter<TOption> where TOption : class
	{
		private readonly JsonConverter<TElement> _elementConverter;

		private readonly Func<TOption, TElement> _optionValueGetter;

		private readonly Func<TElement, TOption> _optionConstructor;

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
		public FSharpOptionConverter(JsonConverter<TElement> elementConverter)
		{
		}

		internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out TOption value)
		{
			value = null;
			return false;
		}

		internal override bool OnTryWrite(Utf8JsonWriter writer, TOption value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		public override void Write(Utf8JsonWriter writer, TOption value, JsonSerializerOptions options)
		{
		}

		public override TOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}
	}
}
