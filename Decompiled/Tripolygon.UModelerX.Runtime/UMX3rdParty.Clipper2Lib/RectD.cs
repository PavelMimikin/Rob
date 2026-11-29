namespace UMX3rdParty.Clipper2Lib;

public struct RectD
{
	public double left = 0.0;

	public double top = 0.0;

	public double right = 0.0;

	public double bottom = 0.0;

	public double Width
	{
		readonly get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public double Height
	{
		readonly get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public RectD(double l, double t, double r, double b)
	{
	}

	public RectD(RectD rec)
	{
	}

	public RectD(bool isValid)
	{
	}

	public readonly bool IsEmpty()
	{
		return false;
	}

	public readonly PointD MidPoint()
	{
		return default;
	}

	public readonly bool Contains(PointD pt)
	{
		return false;
	}

	public readonly bool Contains(RectD rec)
	{
		return false;
	}

	public readonly bool Intersects(RectD rec)
	{
		return false;
	}

	public readonly PathD AsPath()
	{
		return null;
	}
}
