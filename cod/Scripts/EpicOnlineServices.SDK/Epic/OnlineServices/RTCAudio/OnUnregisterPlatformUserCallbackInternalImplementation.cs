namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnUnregisterPlatformUserCallbackInternalImplementation
	{
		private static OnUnregisterPlatformUserCallbackInternal s_Delegate;

		public static OnUnregisterPlatformUserCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUnregisterPlatformUserCallbackInternal))]
		public static void EntryPoint(ref OnUnregisterPlatformUserCallbackInfoInternal data)
		{
		}
	}
}
