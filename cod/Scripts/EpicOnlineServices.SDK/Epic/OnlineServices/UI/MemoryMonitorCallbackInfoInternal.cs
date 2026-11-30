using System;

namespace Epic.OnlineServices.UI
{
	internal struct MemoryMonitorCallbackInfoInternal : ICallbackInfoInternal, IGettable<MemoryMonitorCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_SystemMemoryMonitorReport;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out MemoryMonitorCallbackInfo other)
		{
			other = default(MemoryMonitorCallbackInfo);
		}
	}
}
