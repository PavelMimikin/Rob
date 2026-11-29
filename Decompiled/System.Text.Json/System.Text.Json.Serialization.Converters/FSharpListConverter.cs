using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpListConverter<TList, TElement> : IEnumerableDefaultConverter<TList, TElement> where TList : IEnumerable<TElement>
{
	private readonly Func<IEnumerable<TElement>, TList> _listConstructor;

	internal override bool SupportsCreateObjectDelegate => false;

	internal sealed override bool IsConvertibleCollection => false;

	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpListConverter()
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
