namespace Epic.OnlineServices.Sessions;

internal static class SessionSearchOnFindCallbackInternalImplementation
{
	private static SessionSearchOnFindCallbackInternal s_Delegate;

	public static SessionSearchOnFindCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(SessionSearchOnFindCallbackInternal))]
	public static void EntryPoint(ref SessionSearchFindCallbackInfoInternal data)
	{
	}
}
