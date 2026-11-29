namespace Epic.OnlineServices.Auth;

internal static class OnLoginStatusChangedCallbackInternalImplementation
{
	private static OnLoginStatusChangedCallbackInternal s_Delegate;

	public static OnLoginStatusChangedCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnLoginStatusChangedCallbackInternal))]
	public static void EntryPoint(ref LoginStatusChangedCallbackInfoInternal data)
	{
	}
}
