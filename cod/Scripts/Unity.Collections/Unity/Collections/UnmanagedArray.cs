using System;
using System.Runtime.CompilerServices;

namespace Unity.Collections
{
	internal struct UnmanagedArray<[IsUnmanaged] T> : IDisposable where T : struct
	{
		private IntPtr m_pointer;

		private int m_length;

		private AllocatorManager.AllocatorHandle m_allocator;

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public ref T this[int index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		public UnmanagedArray(int length, AllocatorManager.AllocatorHandle allocator)
		{
			m_pointer = (IntPtr)0;
			m_length = 0;
			m_allocator = default(AllocatorManager.AllocatorHandle);
		}

		public void Dispose()
		{
		}

		public unsafe T* GetUnsafePointer()
		{
			return null;
		}
	}
}
