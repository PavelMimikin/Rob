namespace Epic.OnlineServices.UI;

internal static class OnDisplaySettingsUpdatedCallbackInternalImplementation
{
	private static OnDisplaySettingsUpdatedCallbackInternal s_Delegate;

	public static OnDisplaySettingsUpdatedCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnDisplaySettingsUpdatedCallbackInternal))]
	public static void EntryPoint(ref OnDisplaySettingsUpdatedCallbackInfoInternal data)
	{
	}
}
