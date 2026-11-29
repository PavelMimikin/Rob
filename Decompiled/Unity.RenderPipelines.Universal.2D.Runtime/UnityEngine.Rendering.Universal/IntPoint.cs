namespace UnityEngine.Rendering.Universal;

internal struct IntPoint
{
	public long N = 0L;

	public long X = 0L;

	public long Y = 0L;

	public long D = 0L;

	public double NX = 0.0;

	public double NY = 0.0;

	public IntPoint(long X, long Y)
	{
	}

	public IntPoint(double x, double y)
	{
	}

	public IntPoint(IntPoint pt)
	{
	}

	public static bool operator ==(IntPoint a, IntPoint b)
	{
		return false;
	}

	public static bool operator !=(IntPoint a, IntPoint b)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
