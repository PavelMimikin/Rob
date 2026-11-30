using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal class ImmutableDictionaryOfTKeyTValueConverter<TDictionary, TKey, TValue> : DictionaryDefaultConverter<TDictionary, TKey, TValue> where TDictionary : IReadOnlyDictionary<TKey, TValue>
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

		protected sealed override void Add(TKey key, [In][IsReadOnly] ref TValue value, JsonSerializerOptions options, ref ReadStack state)
		{
		}

		protected sealed override void CreateCollection(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
		}

		protected sealed override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
		{
		}
	}
}
