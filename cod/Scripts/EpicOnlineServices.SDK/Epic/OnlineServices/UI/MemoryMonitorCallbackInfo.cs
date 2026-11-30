using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct MemoryMonitorCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr SystemMemoryMonitorReport
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
