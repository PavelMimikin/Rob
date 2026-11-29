namespace Epic.OnlineServices.RTCAudio;

internal static class OnUpdateReceivingVolumeCallbackInternalImplementation
{
	private static OnUpdateReceivingVolumeCallbackInternal s_Delegate;

	public static OnUpdateReceivingVolumeCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnUpdateReceivingVolumeCallbackInternal))]
	public static void EntryPoint(ref UpdateReceivingVolumeCallbackInfoInternal data)
	{
	}
}
