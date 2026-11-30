using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Presence
{
	[StructLayout(LayoutKind.Explicit)]
	internal struct PresenceModificationSetTemplateDataOptionsValueInternal : ISettable<PresenceModificationSetTemplateDataOptionsValue>, IDisposable
	{
		[FieldOffset(0)]
		private int m_AsInt32;

		[FieldOffset(0)]
		private IntPtr m_AsStringId;

		public void Set(ref PresenceModificationSetTemplateDataOptionsValue other)
		{
		}

		public void Dispose()
		{
		}
	}
}
