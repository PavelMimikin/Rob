using System;
using System.Runtime.InteropServices;

namespace Framework.ENetCS.Interop.NativeStructs
{
	public struct ENetCompressor
	{
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate UIntPtr CompressCallback(IntPtr context, IntPtr inBuffers, UIntPtr inBufferCount, UIntPtr inLimit, IntPtr outData, UIntPtr outLimit);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate UIntPtr DecompressCallback(IntPtr context, IntPtr inData, UIntPtr inLimit, IntPtr outData, UIntPtr outLimit);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void DestroyCallback(IntPtr context);

		public IntPtr context;

		public IntPtr compressCallback;

		public IntPtr decompressCallback;

		public IntPtr destroyCallback;
	}
}
