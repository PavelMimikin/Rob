namespace UMX3rdParty.Clipper2Lib;

public struct PointD
{
	public double x = 0.0;

	public double y = 0.0;

	public int vertexIndex = 0;

	public PointD(PointD pt)
	{
	}

	public PointD(Point64 pt)
	{
	}

	public PointD(PointD pt, double scale)
	{
	}

	public PointD(Point64 pt, double scale)
	{
	}

	public PointD(long x, long y)
	{
	}

	public PointD(double x, double y, int index = -1)
	{
	}

	public readonly string ToString(int precision = 2)
	{
		return null;
	}

	public static bool operator ==(PointD lhs, PointD rhs)
	{
		return false;
	}

	public static bool operator !=(PointD lhs, PointD rhs)
	{
		return false;
	}

	public override readonly bool Equals(object? obj)
	{
		return false;
	}

	public void Negate()
	{
	}

	public override readonly int GetHashCode()
	{
		return 0;
	}
}
