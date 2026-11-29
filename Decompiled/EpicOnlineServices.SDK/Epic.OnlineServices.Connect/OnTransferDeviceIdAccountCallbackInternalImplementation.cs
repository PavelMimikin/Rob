namespace Epic.OnlineServices.Connect;

internal static class OnTransferDeviceIdAccountCallbackInternalImplementation
{
	private static OnTransferDeviceIdAccountCallbackInternal s_Delegate;

	public static OnTransferDeviceIdAccountCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnTransferDeviceIdAccountCallbackInternal))]
	public static void EntryPoint(ref TransferDeviceIdAccountCallbackInfoInternal data)
	{
	}
}
