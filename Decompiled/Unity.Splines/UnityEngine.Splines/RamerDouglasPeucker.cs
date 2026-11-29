using System.Collections.Generic;
using Unity.Mathematics;

namespace UnityEngine.Splines;

internal class RamerDouglasPeucker<T> where T : IList<float3>
{
	private struct Range
	{
		public int Start = 0;

		public int Count = 0;

		public int End => 0;

		public Range(int start, int count)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}

	private T m_Points;

	private bool[] m_Keep;

	private float m_Epsilon;

	private int m_KeepCount;

	public RamerDouglasPeucker(T points)
	{
	}

	public void Reduce(List<float3> results, float epsilon)
	{
	}

	private void Keep(int index)
	{
	}

	private void Discard(Range range)
	{
	}

	private void Reduce(Range range)
	{
	}

	private (int, float) FindFarthest(Range range)
	{
		return default;
	}
}
