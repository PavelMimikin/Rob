namespace Epic.OnlineServices.RTCAudio;

internal static class OnAudioInputStateCallbackInternalImplementation
{
	private static OnAudioInputStateCallbackInternal s_Delegate;

	public static OnAudioInputStateCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnAudioInputStateCallbackInternal))]
	public static void EntryPoint(ref AudioInputStateCallbackInfoInternal data)
	{
	}
}
