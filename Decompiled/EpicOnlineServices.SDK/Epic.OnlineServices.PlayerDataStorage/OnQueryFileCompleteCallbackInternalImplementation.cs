namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnQueryFileCompleteCallbackInternalImplementation
{
	private static OnQueryFileCompleteCallbackInternal s_Delegate;

	public static OnQueryFileCompleteCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnQueryFileCompleteCallbackInternal))]
	public static void EntryPoint(ref QueryFileCallbackInfoInternal data)
	{
	}
}
