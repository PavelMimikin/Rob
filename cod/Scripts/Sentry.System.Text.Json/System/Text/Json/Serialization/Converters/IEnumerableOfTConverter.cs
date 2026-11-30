using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class IEnumerableOfTConverter<TCollection, TElement> : IEnumerableDefaultConverter<TCollection, TElement> where TCollection : IEnumerable<TElement>
	{
		private readonly bool _isDeserializable;

		internal override bool SupportsCreateObjectDelegate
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
	}
}
