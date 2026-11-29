namespace Epic.OnlineServices.AntiCheatClient;

internal static class OnMessageToServerCallbackInternalImplementation
{
	private static OnMessageToServerCallbackInternal s_Delegate;

	public static OnMessageToServerCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnMessageToServerCallbackInternal))]
	public static void EntryPoint(ref OnMessageToServerCallbackInfoInternal data)
	{
	}
}
