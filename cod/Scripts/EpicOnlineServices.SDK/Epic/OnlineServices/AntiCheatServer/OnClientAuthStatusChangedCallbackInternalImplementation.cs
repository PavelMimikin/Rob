using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer
{
	internal static class OnClientAuthStatusChangedCallbackInternalImplementation
	{
		private static OnClientAuthStatusChangedCallbackInternal s_Delegate;

		public static OnClientAuthStatusChangedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnClientAuthStatusChangedCallbackInternal))]
		public static void EntryPoint(ref OnClientAuthStatusChangedCallbackInfoInternal data)
		{
		}
	}
}
