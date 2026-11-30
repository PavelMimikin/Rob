using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	public struct ListBuffer<[IsUnmanaged] T> where T : struct
	{
		private unsafe T* m_BufferPtr;

		private int m_Capacity;

		private unsafe int* m_CountPtr;

		internal unsafe T* BufferPtr
		{
			get
			{
				return null;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public int Capacity
		{
			get
			{
				return 0;
			}
		}

		public ref T this[[In][IsReadOnly] ref int index]
		{
			get
			{
				throw null;
			}
		}

		public unsafe ListBuffer(T* bufferPtr, int* countPtr, int capacity)
		{
			m_BufferPtr = null;
			m_Capacity = 0;
			m_CountPtr = null;
		}

		public ref T GetUnchecked([In][IsReadOnly] ref int index)
		{
			throw null;
		}

		public bool TryAdd([In][IsReadOnly] ref T value)
		{
			return false;
		}

		public unsafe void CopyTo(T* dstBuffer, int startDstIndex, int copyCount)
		{
		}

		public bool TryCopyTo(ListBuffer<T> other)
		{
			return false;
		}

		public unsafe bool TryCopyFrom(T* srcPtr, int count)
		{
			return false;
		}
	}
}
