namespace Epic.OnlineServices.RTCAudio;

internal static class OnSetInputDeviceSettingsCallbackInternalImplementation
{
	private static OnSetInputDeviceSettingsCallbackInternal s_Delegate;

	public static OnSetInputDeviceSettingsCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnSetInputDeviceSettingsCallbackInternal))]
	public static void EntryPoint(ref OnSetInputDeviceSettingsCallbackInfoInternal data)
	{
	}
}
