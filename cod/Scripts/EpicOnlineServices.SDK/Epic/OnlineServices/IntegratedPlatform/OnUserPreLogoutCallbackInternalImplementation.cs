namespace Epic.OnlineServices.IntegratedPlatform
{
	internal static class OnUserPreLogoutCallbackInternalImplementation
	{
		private static OnUserPreLogoutCallbackInternal s_Delegate;

		public static OnUserPreLogoutCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUserPreLogoutCallbackInternal))]
		public static IntegratedPlatformPreLogoutAction EntryPoint(ref UserPreLogoutCallbackInfoInternal data)
		{
			return IntegratedPlatformPreLogoutAction.ProcessLogoutImmediately;
		}
	}
}
