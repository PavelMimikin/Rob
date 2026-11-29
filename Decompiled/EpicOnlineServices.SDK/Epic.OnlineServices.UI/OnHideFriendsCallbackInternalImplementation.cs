namespace Epic.OnlineServices.UI;

internal static class OnHideFriendsCallbackInternalImplementation
{
	private static OnHideFriendsCallbackInternal s_Delegate;

	public static OnHideFriendsCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnHideFriendsCallbackInternal))]
	public static void EntryPoint(ref HideFriendsCallbackInfoInternal data)
	{
	}
}
