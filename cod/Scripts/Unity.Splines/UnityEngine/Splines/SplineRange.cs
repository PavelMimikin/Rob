using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.Splines
{
	[Serializable]
	public struct SplineRange : IEnumerable<int>, IEnumerable
	{
		public struct SplineRangeEnumerator : IEnumerator<int>, IEnumerator, IDisposable
		{
			private int m_Index;

			private int m_Start;

			private int m_End;

			private int m_Count;

			private bool m_Reverse;

			public int Current
			{
				get
				{
					return 0;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}

			public SplineRangeEnumerator(SplineRange range)
			{
				m_Index = 0;
				m_Start = 0;
				m_End = 0;
				m_Count = 0;
				m_Reverse = false;
			}

			public void Dispose()
			{
			}
		}

		[SerializeField]
		private int m_Start;

		[SerializeField]
		private int m_Count;

		[SerializeField]
		private SliceDirection m_Direction;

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

		public int End
		{
			get
			{
				return 0;
			}
		}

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

		public int this[int index]
		{
			get
			{
				return 0;
			}
		}

		public SplineRange(int start, int count)
		{
			m_Start = 0;
			m_Count = 0;
			m_Direction = SliceDirection.Forward;
		}

		public SplineRange(int start, int count, SliceDirection direction)
		{
			m_Start = 0;
			m_Count = 0;
			m_Direction = SliceDirection.Forward;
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
}
