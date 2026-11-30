using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer
{
	internal static class OnClientActionRequiredCallbackInternalImplementation
	{
		private static OnClientActionRequiredCallbackInternal s_Delegate;

		public static OnClientActionRequiredCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnClientActionRequiredCallbackInternal))]
		public static void EntryPoint(ref OnClientActionRequiredCallbackInfoInternal data)
		{
		}
	}
}
