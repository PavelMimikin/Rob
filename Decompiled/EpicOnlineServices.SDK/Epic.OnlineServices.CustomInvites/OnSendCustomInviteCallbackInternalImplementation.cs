namespace Epic.OnlineServices.CustomInvites;

internal static class OnSendCustomInviteCallbackInternalImplementation
{
	private static OnSendCustomInviteCallbackInternal s_Delegate;

	public static OnSendCustomInviteCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnSendCustomInviteCallbackInternal))]
	public static void EntryPoint(ref SendCustomInviteCallbackInfoInternal data)
	{
	}
}
