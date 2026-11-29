using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpMapConverter<TMap, TKey, TValue> : DictionaryDefaultConverter<TMap, TKey, TValue> where TMap : IEnumerable<KeyValuePair<TKey, TValue>>
{
	private readonly Func<IEnumerable<Tuple<TKey, TValue>>, TMap> _mapConstructor;

	internal override bool CanHaveMetadata => false;

	internal override bool SupportsCreateObjectDelegate => false;

	internal sealed override bool IsConvertibleCollection => false;

	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpMapConverter()
	{
	}

	protected override void Add(TKey key, in TValue value, JsonSerializerOptions options, ref ReadStack state)
	{
	}

	protected override void CreateCollection(ref Utf8JsonReader reader, scoped ref ReadStack state)
	{
	}

	protected override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
	{
	}
}
