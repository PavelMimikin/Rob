namespace Epic.OnlineServices.RTCData;

internal static class OnUpdateSendingCallbackInternalImplementation
{
	private static OnUpdateSendingCallbackInternal s_Delegate;

	public static OnUpdateSendingCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnUpdateSendingCallbackInternal))]
	public static void EntryPoint(ref UpdateSendingCallbackInfoInternal data)
	{
	}
}
