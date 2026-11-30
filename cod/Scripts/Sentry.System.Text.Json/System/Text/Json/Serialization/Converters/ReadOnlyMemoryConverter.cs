using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class ReadOnlyMemoryConverter<T> : JsonCollectionConverter<ReadOnlyMemory<T>, T>
	{
		internal override bool CanHaveMetadata
		{
			get
			{
				return false;
			}
		}

		public override bool HandleNull
		{
			get
			{
				return false;
			}
		}

		internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out ReadOnlyMemory<T> value)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			value = default(ReadOnlyMemory<T>);
			return false;
		}

		protected override void Add([In][IsReadOnly] ref T value, ref ReadStack state)
		{
		}

		protected override void CreateCollection(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected override bool OnWriteResume(Utf8JsonWriter writer, ReadOnlyMemory<T> value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		internal static bool OnWriteResume(Utf8JsonWriter writer, ReadOnlySpan<T> value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}
	}
}
