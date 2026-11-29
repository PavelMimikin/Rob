using System.Collections.Concurrent;

namespace System.Text.Json.Serialization.Converters;

internal sealed class ConcurrentStackOfTConverter<TCollection, TElement> : IEnumerableDefaultConverter<TCollection, TElement> where TCollection : ConcurrentStack<TElement>
{
	internal override bool CanPopulate => false;

	protected override void Add(in TElement value, ref ReadStack state)
	{
	}
}
