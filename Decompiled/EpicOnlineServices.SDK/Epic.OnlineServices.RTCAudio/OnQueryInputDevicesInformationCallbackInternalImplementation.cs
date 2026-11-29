namespace Epic.OnlineServices.RTCAudio;

internal static class OnQueryInputDevicesInformationCallbackInternalImplementation
{
	private static OnQueryInputDevicesInformationCallbackInternal s_Delegate;

	public static OnQueryInputDevicesInformationCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnQueryInputDevicesInformationCallbackInternal))]
	public static void EntryPoint(ref OnQueryInputDevicesInformationCallbackInfoInternal data)
	{
	}
}
