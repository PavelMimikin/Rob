using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient
{
	internal static class OnPeerAuthStatusChangedCallbackInternalImplementation
	{
		private static OnPeerAuthStatusChangedCallbackInternal s_Delegate;

		public static OnPeerAuthStatusChangedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnPeerAuthStatusChangedCallbackInternal))]
		public static void EntryPoint(ref OnClientAuthStatusChangedCallbackInfoInternal data)
		{
		}
	}
}
