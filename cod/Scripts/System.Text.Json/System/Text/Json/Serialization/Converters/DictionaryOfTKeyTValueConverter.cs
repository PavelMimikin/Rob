using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class DictionaryOfTKeyTValueConverter<TCollection, TKey, TValue> : DictionaryDefaultConverter<TCollection, TKey, TValue> where TCollection : Dictionary<TKey, TValue>
	{
		internal override bool CanPopulate
		{
			get
			{
				return false;
			}
		}

		protected override void Add(TKey key, [In][IsReadOnly] ref TValue value, JsonSerializerOptions options, ref ReadStack state)
		{
		}

		protected internal override bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}
	}
}
