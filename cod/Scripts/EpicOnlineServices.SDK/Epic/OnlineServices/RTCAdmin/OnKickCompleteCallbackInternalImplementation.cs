namespace Epic.OnlineServices.RTCAdmin
{
	internal static class OnKickCompleteCallbackInternalImplementation
	{
		private static OnKickCompleteCallbackInternal s_Delegate;

		public static OnKickCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnKickCompleteCallbackInternal))]
		public static void EntryPoint(ref KickCompleteCallbackInfoInternal data)
		{
		}
	}
}
