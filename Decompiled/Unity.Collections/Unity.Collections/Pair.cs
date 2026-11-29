namespace Unity.Collections;

internal struct Pair<Key, Value>(Key k, Value v)
{
	public Key key = default;

	public Value value = default;

	public override string ToString()
	{
		return null;
	}
}
