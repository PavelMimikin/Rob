using System;
using System.Runtime.InteropServices;

namespace Framework.ENetCS.Interop.NativeStructs
{
	public struct ENetCallbacks
	{
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate IntPtr MallocCallback(UIntPtr size);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void FreeCallback(IntPtr memory);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void NoMemoryCallback();

		public IntPtr mallocCallback;

		public IntPtr freeCallback;

		public IntPtr noMemoryCallback;
	}
}
