using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class IReadOnlyDictionaryOfTKeyTValueConverter<TDictionary, TKey, TValue> : DictionaryDefaultConverter<TDictionary, TKey, TValue> where TDictionary : IReadOnlyDictionary<TKey, TValue>
	{
		private readonly bool _isDeserializable;

		internal override bool SupportsCreateObjectDelegate
		{
			get
			{
				return false;
			}
		}

		protected override void Add(TKey key, [In][IsReadOnly] ref TValue value, JsonSerializerOptions options, ref ReadStack state)
		{
		}

		protected override void CreateCollection(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
		}
	}
}
