namespace UMX3rdParty.Clipper2Lib;

public struct Rect64
{
	public long left = 0L;

	public long top = 0L;

	public long right = 0L;

	public long bottom = 0L;

	public long Width
	{
		readonly get
		{
			return 0L;
		}
		set
		{
		}
	}

	public long Height
	{
		readonly get
		{
			return 0L;
		}
		set
		{
		}
	}

	public Rect64(long l, long t, long r, long b)
	{
	}

	public Rect64(bool isValid)
	{
	}

	public Rect64(Rect64 rec)
	{
	}

	public readonly bool IsEmpty()
	{
		return false;
	}

	public readonly bool IsValid()
	{
		return false;
	}

	public readonly Point64 MidPoint()
	{
		return default;
	}

	public readonly bool Contains(Point64 pt)
	{
		return false;
	}

	public readonly bool Contains(Rect64 rec)
	{
		return false;
	}

	public readonly bool Intersects(Rect64 rec)
	{
		return false;
	}

	public readonly Path64 AsPath()
	{
		return null;
	}
}
