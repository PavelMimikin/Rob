namespace UMX3rdParty.Clipper2Lib;

internal readonly struct LocalMinima(Vertex vertex, PathType polytype, bool isOpen = false)
{
	public readonly Vertex vertex = null;

	public readonly PathType polytype = PathType.Subject;

	public readonly bool isOpen = false;

	public static bool operator ==(LocalMinima lm1, LocalMinima lm2)
	{
		return false;
	}

	public static bool operator !=(LocalMinima lm1, LocalMinima lm2)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
