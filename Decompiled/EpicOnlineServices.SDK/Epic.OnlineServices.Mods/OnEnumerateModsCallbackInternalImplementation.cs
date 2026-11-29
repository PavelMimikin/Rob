namespace Epic.OnlineServices.Mods;

internal static class OnEnumerateModsCallbackInternalImplementation
{
	private static OnEnumerateModsCallbackInternal s_Delegate;

	public static OnEnumerateModsCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnEnumerateModsCallbackInternal))]
	public static void EntryPoint(ref EnumerateModsCallbackInfoInternal data)
	{
	}
}
