namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnReadFileCompleteCallbackInternalImplementation
{
	private static OnReadFileCompleteCallbackInternal s_Delegate;

	public static OnReadFileCompleteCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnReadFileCompleteCallbackInternal))]
	public static void EntryPoint(ref ReadFileCallbackInfoInternal data)
	{
	}
}
