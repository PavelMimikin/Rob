using System;

namespace Epic.OnlineServices.UI;

public struct MemoryMonitorCallbackInfo : ICallbackInfo
{
	public object ClientData { get; set; }

	public IntPtr SystemMemoryMonitorReport { get; set; }

	public object GetClientData()
	{
		return null;
	}

	public Result? GetResultCode()
	{
		return null;
	}
}
