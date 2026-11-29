namespace Epic.OnlineServices.IntegratedPlatform;

internal static class OnUserLoginStatusChangedCallbackInternalImplementation
{
	private static OnUserLoginStatusChangedCallbackInternal s_Delegate;

	public static OnUserLoginStatusChangedCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnUserLoginStatusChangedCallbackInternal))]
	public static void EntryPoint(ref UserLoginStatusChangedCallbackInfoInternal data)
	{
	}
}
