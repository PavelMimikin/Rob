using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Explicit)]
	internal struct LogEventParamPairParamValueInternal : ISettable<LogEventParamPairParamValue>, IDisposable
	{
		[FieldOffset(0)]
		private IntPtr m_ClientHandle;

		[FieldOffset(0)]
		private IntPtr m_String;

		[FieldOffset(0)]
		private uint m_UInt32;

		[FieldOffset(0)]
		private int m_Int32;

		[FieldOffset(0)]
		private ulong m_UInt64;

		[FieldOffset(0)]
		private long m_Int64;

		[FieldOffset(0)]
		private Vec3fInternal m_Vec3f;

		[FieldOffset(0)]
		private QuatInternal m_Quat;

		[FieldOffset(0)]
		private float m_Float;

		public void Set(ref LogEventParamPairParamValue other)
		{
		}

		public void Dispose()
		{
		}
	}
}
