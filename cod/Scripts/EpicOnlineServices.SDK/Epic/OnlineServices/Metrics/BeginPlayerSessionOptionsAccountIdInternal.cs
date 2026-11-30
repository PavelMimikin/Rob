using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Metrics
{
	[StructLayout(LayoutKind.Explicit)]
	internal struct BeginPlayerSessionOptionsAccountIdInternal : ISettable<BeginPlayerSessionOptionsAccountId>, IDisposable
	{
		[FieldOffset(0)]
		private IntPtr m_Epic;

		[FieldOffset(0)]
		private IntPtr m_External;

		public void Set(ref BeginPlayerSessionOptionsAccountId other)
		{
		}

		public void Dispose()
		{
		}
	}
}
