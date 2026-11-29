namespace Epic.OnlineServices.Stats;

internal static class OnIngestStatCompleteCallbackInternalImplementation
{
	private static OnIngestStatCompleteCallbackInternal s_Delegate;

	public static OnIngestStatCompleteCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnIngestStatCompleteCallbackInternal))]
	public static void EntryPoint(ref IngestStatCompleteCallbackInfoInternal data)
	{
	}
}
