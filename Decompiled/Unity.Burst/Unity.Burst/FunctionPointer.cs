using System;
using System.Diagnostics;
using Unity.Collections.LowLevel.Unsafe;

namespace Unity.Burst;

public readonly struct FunctionPointer<T>(IntPtr ptr) : IFunctionPointer
{
	[NativeDisableUnsafePtrRestriction]
	private readonly IntPtr _ptr = (IntPtr)0;

	public IntPtr Value => (IntPtr)0;

	public T Invoke => default;

	public bool IsCreated => false;

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckIsCreated()
	{
	}

	IFunctionPointer IFunctionPointer.FromIntPtr(IntPtr ptr)
	{
		return null;
	}
}
