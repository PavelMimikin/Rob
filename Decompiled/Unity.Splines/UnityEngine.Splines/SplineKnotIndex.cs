using System;

namespace UnityEngine.Splines;

[Serializable]
public struct SplineKnotIndex(int spline, int knot) : IEquatable<SplineKnotIndex>
{
	public static SplineKnotIndex Invalid;

	public int Spline = 0;

	public int Knot = 0;

	public static bool operator ==(SplineKnotIndex indexA, SplineKnotIndex indexB)
	{
		return false;
	}

	public static bool operator !=(SplineKnotIndex indexA, SplineKnotIndex indexB)
	{
		return false;
	}

	public bool Equals(SplineKnotIndex otherIndex)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool IsValid()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
