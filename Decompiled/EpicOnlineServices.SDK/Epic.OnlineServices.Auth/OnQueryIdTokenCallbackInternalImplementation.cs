namespace Epic.OnlineServices.Auth;

internal static class OnQueryIdTokenCallbackInternalImplementation
{
	private static OnQueryIdTokenCallbackInternal s_Delegate;

	public static OnQueryIdTokenCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnQueryIdTokenCallbackInternal))]
	public static void EntryPoint(ref QueryIdTokenCallbackInfoInternal data)
	{
	}
}
