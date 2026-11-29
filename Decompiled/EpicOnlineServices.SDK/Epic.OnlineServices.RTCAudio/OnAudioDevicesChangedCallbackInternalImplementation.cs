namespace Epic.OnlineServices.RTCAudio;

internal static class OnAudioDevicesChangedCallbackInternalImplementation
{
	private static OnAudioDevicesChangedCallbackInternal s_Delegate;

	public static OnAudioDevicesChangedCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnAudioDevicesChangedCallbackInternal))]
	public static void EntryPoint(ref AudioDevicesChangedCallbackInfoInternal data)
	{
	}
}
