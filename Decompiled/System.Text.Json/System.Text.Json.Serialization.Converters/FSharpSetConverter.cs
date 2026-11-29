using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpSetConverter<TSet, TElement> : IEnumerableDefaultConverter<TSet, TElement> where TSet : IEnumerable<TElement>
{
	private readonly Func<IEnumerable<TElement>, TSet> _setConstructor;

	internal override bool SupportsCreateObjectDelegate => false;

	internal sealed override bool IsConvertibleCollection => false;

	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpSetConverter()
	{
	}

	protected override void Add(in TElement value, ref ReadStack state)
	{
	}

	protected override void CreateCollection(ref Utf8JsonReader reader, scoped ref ReadStack state, JsonSerializerOptions options)
	{
	}

	protected override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
	{
	}
}
