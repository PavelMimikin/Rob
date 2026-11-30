namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnRegisterPlatformUserCallbackInternalImplementation
	{
		private static OnRegisterPlatformUserCallbackInternal s_Delegate;

		public static OnRegisterPlatformUserCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRegisterPlatformUserCallbackInternal))]
		public static void EntryPoint(ref OnRegisterPlatformUserCallbackInfoInternal data)
		{
		}
	}
}
