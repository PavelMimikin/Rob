namespace Epic.OnlineServices.CustomInvites;

internal static class OnSendRequestToJoinCallbackInternalImplementation
{
	private static OnSendRequestToJoinCallbackInternal s_Delegate;

	public static OnSendRequestToJoinCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnSendRequestToJoinCallbackInternal))]
	public static void EntryPoint(ref SendRequestToJoinCallbackInfoInternal data)
	{
	}
}
