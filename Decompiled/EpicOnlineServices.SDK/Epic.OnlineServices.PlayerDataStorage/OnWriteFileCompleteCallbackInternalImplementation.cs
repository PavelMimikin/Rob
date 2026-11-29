namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnWriteFileCompleteCallbackInternalImplementation
{
	private static OnWriteFileCompleteCallbackInternal s_Delegate;

	public static OnWriteFileCompleteCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnWriteFileCompleteCallbackInternal))]
	public static void EntryPoint(ref WriteFileCallbackInfoInternal data)
	{
	}
}
