namespace Epic.OnlineServices.Connect;

internal static class OnQueryProductUserIdMappingsCallbackInternalImplementation
{
	private static OnQueryProductUserIdMappingsCallbackInternal s_Delegate;

	public static OnQueryProductUserIdMappingsCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnQueryProductUserIdMappingsCallbackInternal))]
	public static void EntryPoint(ref QueryProductUserIdMappingsCallbackInfoInternal data)
	{
	}
}
