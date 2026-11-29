namespace Epic.OnlineServices.Connect;

internal static class OnCreateUserCallbackInternalImplementation
{
	private static OnCreateUserCallbackInternal s_Delegate;

	public static OnCreateUserCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnCreateUserCallbackInternal))]
	public static void EntryPoint(ref CreateUserCallbackInfoInternal data)
	{
	}
}
