namespace Epic.OnlineServices.Lobby;

internal static class OnKickMemberCallbackInternalImplementation
{
	private static OnKickMemberCallbackInternal s_Delegate;

	public static OnKickMemberCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnKickMemberCallbackInternal))]
	public static void EntryPoint(ref KickMemberCallbackInfoInternal data)
	{
	}
}
