namespace Epic.OnlineServices.UI;

internal static class OnMemoryMonitorCallbackInternalImplementation
{
	private static OnMemoryMonitorCallbackInternal s_Delegate;

	public static OnMemoryMonitorCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnMemoryMonitorCallbackInternal))]
	public static void EntryPoint(ref MemoryMonitorCallbackInfoInternal data)
	{
	}
}
