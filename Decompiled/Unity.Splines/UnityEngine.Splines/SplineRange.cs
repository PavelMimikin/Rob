using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.Splines;

[Serializable]
public struct SplineRange : IEnumerable<int>, IEnumerable
{
	public struct SplineRangeEnumerator : IEnumerator<int>, IEnumerator, IDisposable
	{
		private int m_Index = 0;

		private int m_Start = 0;

		private int m_End = 0;

		private int m_Count = 0;

		private bool m_Reverse = false;

		public int Current => 0;

		object IEnumerator.Current => null;

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		public SplineRangeEnumerator(SplineRange range)
		{
		}

		public void Dispose()
		{
		}
	}

	[SerializeField]
	private int m_Start = 0;

	[SerializeField]
	private int m_Count = 0;

	[SerializeField]
	private SliceDirection m_Direction = SliceDirection.Forward;

	public int Start
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int End => 0;

	public int Count
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public SliceDirection Direction
	{
		get
		{
			return SliceDirection.Forward;
		}
		set
		{
		}
	}

	public int this[int index] => 0;

	public SplineRange(int start, int count)
	{
	}

	public SplineRange(int start, int count, SliceDirection direction)
	{
	}

	public IEnumerator<int> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
