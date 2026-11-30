using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal class ImmutableEnumerableOfTConverter<TCollection, TElement> : IEnumerableDefaultConverter<TCollection, TElement> where TCollection : IEnumerable<TElement>
	{
		internal sealed override bool CanHaveMetadata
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

		protected sealed override void Add([In][IsReadOnly] ref TElement value, ref ReadStack state)
		{
		}

		protected sealed override void CreateCollection(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected sealed override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
		{
		}
	}
}
