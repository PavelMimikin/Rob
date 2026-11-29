namespace Epic.OnlineServices.Sanctions;

internal static class OnQueryActivePlayerSanctionsCallbackInternalImplementation
{
	private static OnQueryActivePlayerSanctionsCallbackInternal s_Delegate;

	public static OnQueryActivePlayerSanctionsCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnQueryActivePlayerSanctionsCallbackInternal))]
	public static void EntryPoint(ref QueryActivePlayerSanctionsCallbackInfoInternal data)
	{
	}
}
