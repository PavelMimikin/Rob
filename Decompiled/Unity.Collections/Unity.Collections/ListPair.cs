using System.Collections;

namespace Unity.Collections;

internal struct ListPair<Key, Value>(Key k, Value v) where Value : IList
{
	public Key key = default;

	public Value value = default;

	public override string ToString()
	{
		return null;
	}
}
