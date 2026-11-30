using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class IEnumerableConverter<TCollection> : JsonCollectionConverter<TCollection, object> where TCollection : IEnumerable
	{
		private readonly bool _isDeserializable;

		internal override bool SupportsCreateObjectDelegate
		{
			get
			{
				return false;
			}
		}

		protected override void Add([In][IsReadOnly] ref object value, ref ReadStack state)
		{
		}

		protected override void CreateCollection(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected override bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}
	}
}
