namespace Epic.OnlineServices.RTCData;

internal static class OnDataReceivedCallbackInternalImplementation
{
	private static OnDataReceivedCallbackInternal s_Delegate;

	public static OnDataReceivedCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnDataReceivedCallbackInternal))]
	public static void EntryPoint(ref DataReceivedCallbackInfoInternal data)
	{
	}
}
