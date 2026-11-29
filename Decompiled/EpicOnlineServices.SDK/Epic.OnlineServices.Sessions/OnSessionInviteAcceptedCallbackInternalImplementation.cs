namespace Epic.OnlineServices.Sessions;

internal static class OnSessionInviteAcceptedCallbackInternalImplementation
{
	private static OnSessionInviteAcceptedCallbackInternal s_Delegate;

	public static OnSessionInviteAcceptedCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnSessionInviteAcceptedCallbackInternal))]
	public static void EntryPoint(ref SessionInviteAcceptedCallbackInfoInternal data)
	{
	}
}
