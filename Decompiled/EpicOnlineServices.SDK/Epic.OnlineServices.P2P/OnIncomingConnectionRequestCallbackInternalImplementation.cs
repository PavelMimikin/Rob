namespace Epic.OnlineServices.P2P;

internal static class OnIncomingConnectionRequestCallbackInternalImplementation
{
	private static OnIncomingConnectionRequestCallbackInternal s_Delegate;

	public static OnIncomingConnectionRequestCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnIncomingConnectionRequestCallbackInternal))]
	public static void EntryPoint(ref OnIncomingConnectionRequestInfoInternal data)
	{
	}
}
