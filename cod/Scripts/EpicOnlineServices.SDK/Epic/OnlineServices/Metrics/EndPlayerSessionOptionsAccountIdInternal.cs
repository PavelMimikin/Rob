using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Metrics
{
	[StructLayout(LayoutKind.Explicit)]
	internal struct EndPlayerSessionOptionsAccountIdInternal : ISettable<EndPlayerSessionOptionsAccountId>, IDisposable
	{
		[FieldOffset(0)]
		private IntPtr m_Epic;

		[FieldOffset(0)]
		private IntPtr m_External;

		public void Set(ref EndPlayerSessionOptionsAccountId other)
		{
		}

		public void Dispose()
		{
		}
	}
}
