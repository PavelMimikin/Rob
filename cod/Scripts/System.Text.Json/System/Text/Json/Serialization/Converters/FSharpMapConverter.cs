using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class FSharpMapConverter<TMap, TKey, TValue> : DictionaryDefaultConverter<TMap, TKey, TValue> where TMap : IEnumerable<KeyValuePair<TKey, TValue>>
	{
		private readonly Func<IEnumerable<Tuple<TKey, TValue>>, TMap> _mapConstructor;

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

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public FSharpMapConverter()
		{
		}

		protected override void Add(TKey key, [In][IsReadOnly] ref TValue value, JsonSerializerOptions options, ref ReadStack state)
		{
		}

		protected override void CreateCollection(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
		}

		protected override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
		{
		}
	}
}
