using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

internal static class OnPeerActionRequiredCallbackInternalImplementation
{
	private static OnPeerActionRequiredCallbackInternal s_Delegate;

	public static OnPeerActionRequiredCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnPeerActionRequiredCallbackInternal))]
	public static void EntryPoint(ref OnClientActionRequiredCallbackInfoInternal data)
	{
	}
}
