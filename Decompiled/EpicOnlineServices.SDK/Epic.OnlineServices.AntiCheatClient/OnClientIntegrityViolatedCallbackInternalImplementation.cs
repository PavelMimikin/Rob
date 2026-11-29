namespace Epic.OnlineServices.AntiCheatClient;

internal static class OnClientIntegrityViolatedCallbackInternalImplementation
{
	private static OnClientIntegrityViolatedCallbackInternal s_Delegate;

	public static OnClientIntegrityViolatedCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnClientIntegrityViolatedCallbackInternal))]
	public static void EntryPoint(ref OnClientIntegrityViolatedCallbackInfoInternal data)
	{
	}
}
