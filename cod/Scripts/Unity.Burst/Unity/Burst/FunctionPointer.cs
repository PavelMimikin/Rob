using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections.LowLevel.Unsafe;

namespace Unity.Burst
{
	[IsReadOnly]
	public struct FunctionPointer<T> : IFunctionPointer
	{
		[NativeDisableUnsafePtrRestriction]
		private readonly IntPtr _ptr;

		public IntPtr Value
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public T Invoke
		{
			get
			{
				return default(T);
			}
		}

		public bool IsCreated
		{
			get
			{
				return false;
			}
		}

		public FunctionPointer(IntPtr ptr)
		{
			_ptr = (IntPtr)0;
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckIsCreated()
		{
		}

		IFunctionPointer IFunctionPointer.FromIntPtr(IntPtr ptr)
		{
			return null;
		}
	}
}
