namespace Epic.OnlineServices.Auth;

internal static class OnDeletePersistentAuthCallbackInternalImplementation
{
	private static OnDeletePersistentAuthCallbackInternal s_Delegate;

	public static OnDeletePersistentAuthCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnDeletePersistentAuthCallbackInternal))]
	public static void EntryPoint(ref DeletePersistentAuthCallbackInfoInternal data)
	{
	}
}
