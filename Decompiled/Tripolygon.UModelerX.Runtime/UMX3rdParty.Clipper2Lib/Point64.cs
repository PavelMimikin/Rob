namespace UMX3rdParty.Clipper2Lib;

public struct Point64
{
	public long X = 0L;

	public long Y = 0L;

	public int vertexIndex = 0;

	public Point64(Point64 pt)
	{
	}

	public Point64(long x, long y, int vertexIndex = -1, int loopIndex = -1)
	{
	}

	public Point64(double x, double y, int vertexIndex = -1, int loopIndex = -1)
	{
	}

	public Point64(PointD pt)
	{
	}

	public Point64(Point64 pt, double scale)
	{
	}

	public Point64(PointD pt, double scale)
	{
	}

	public static bool operator ==(Point64 lhs, Point64 rhs)
	{
		return false;
	}

	public static bool operator !=(Point64 lhs, Point64 rhs)
	{
		return false;
	}

	public static Point64 operator +(Point64 lhs, Point64 rhs)
	{
		return default;
	}

	public static Point64 operator -(Point64 lhs, Point64 rhs)
	{
		return default;
	}

	public override readonly string ToString()
	{
		return null;
	}

	public override readonly bool Equals(object? obj)
	{
		return false;
	}

	public override readonly int GetHashCode()
	{
		return 0;
	}
}
