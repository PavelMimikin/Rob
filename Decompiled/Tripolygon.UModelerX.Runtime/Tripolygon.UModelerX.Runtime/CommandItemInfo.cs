namespace Tripolygon.UModelerX.Runtime;

internal struct CommandItemInfo(int index, string name)
{
	public string Name { get; set; } = null;

	public int Index { get; } = 0;

	public override string ToString()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}
