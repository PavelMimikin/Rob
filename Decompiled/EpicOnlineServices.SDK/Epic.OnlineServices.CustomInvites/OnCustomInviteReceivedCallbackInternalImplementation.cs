namespace Epic.OnlineServices.CustomInvites;

internal static class OnCustomInviteReceivedCallbackInternalImplementation
{
	private static OnCustomInviteReceivedCallbackInternal s_Delegate;

	public static OnCustomInviteReceivedCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnCustomInviteReceivedCallbackInternal))]
	public static void EntryPoint(ref OnCustomInviteReceivedCallbackInfoInternal data)
	{
	}
}
