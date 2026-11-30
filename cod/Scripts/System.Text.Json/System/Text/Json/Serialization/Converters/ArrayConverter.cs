using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class ArrayConverter<TCollection, TElement> : IEnumerableDefaultConverter<TElement[], TElement>
	{
		internal override bool CanHaveMetadata
		{
			get
			{
				return false;
			}
		}

		internal override bool SupportsCreateObjectDelegate
		{
			get
			{
				return false;
			}
		}

		internal sealed override bool IsConvertibleCollection
		{
			get
			{
				return false;
			}
		}

		protected override void Add([In][IsReadOnly] ref TElement value, ref ReadStack state)
		{
		}

		protected override void CreateCollection(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected override bool OnWriteResume(Utf8JsonWriter writer, TElement[] array, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}
	}
}
