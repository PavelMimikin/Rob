namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnUpdateReceivingCallbackInternalImplementation
	{
		private static OnUpdateReceivingCallbackInternal s_Delegate;

		public static OnUpdateReceivingCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateReceivingCallbackInternal))]
		public static void EntryPoint(ref UpdateReceivingCallbackInfoInternal data)
		{
		}
	}
}
