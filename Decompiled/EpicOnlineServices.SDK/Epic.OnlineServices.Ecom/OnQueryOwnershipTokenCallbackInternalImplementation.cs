namespace Epic.OnlineServices.Ecom;

internal static class OnQueryOwnershipTokenCallbackInternalImplementation
{
	private static OnQueryOwnershipTokenCallbackInternal s_Delegate;

	public static OnQueryOwnershipTokenCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnQueryOwnershipTokenCallbackInternal))]
	public static void EntryPoint(ref QueryOwnershipTokenCallbackInfoInternal data)
	{
	}
}
