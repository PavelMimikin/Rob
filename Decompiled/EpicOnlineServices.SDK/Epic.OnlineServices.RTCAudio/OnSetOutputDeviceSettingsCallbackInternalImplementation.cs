namespace Epic.OnlineServices.RTCAudio;

internal static class OnSetOutputDeviceSettingsCallbackInternalImplementation
{
	private static OnSetOutputDeviceSettingsCallbackInternal s_Delegate;

	public static OnSetOutputDeviceSettingsCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnSetOutputDeviceSettingsCallbackInternal))]
	public static void EntryPoint(ref OnSetOutputDeviceSettingsCallbackInfoInternal data)
	{
	}
}
