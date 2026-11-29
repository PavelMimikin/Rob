namespace Epic.OnlineServices.Friends;

internal static class OnAcceptInviteCallbackInternalImplementation
{
	private static OnAcceptInviteCallbackInternal s_Delegate;

	public static OnAcceptInviteCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnAcceptInviteCallbackInternal))]
	public static void EntryPoint(ref AcceptInviteCallbackInfoInternal data)
	{
	}
}
