namespace Epic.OnlineServices.Connect;

internal static class OnCreateDeviceIdCallbackInternalImplementation
{
	private static OnCreateDeviceIdCallbackInternal s_Delegate;

	public static OnCreateDeviceIdCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnCreateDeviceIdCallbackInternal))]
	public static void EntryPoint(ref CreateDeviceIdCallbackInfoInternal data)
	{
	}
}
