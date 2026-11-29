namespace Epic.OnlineServices.Connect;

internal static class OnLinkAccountCallbackInternalImplementation
{
	private static OnLinkAccountCallbackInternal s_Delegate;

	public static OnLinkAccountCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnLinkAccountCallbackInternal))]
	public static void EntryPoint(ref LinkAccountCallbackInfoInternal data)
	{
	}
}
