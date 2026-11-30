namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnAudioBeforeSendCallbackInternalImplementation
	{
		private static OnAudioBeforeSendCallbackInternal s_Delegate;

		public static OnAudioBeforeSendCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnAudioBeforeSendCallbackInternal))]
		public static void EntryPoint(ref AudioBeforeSendCallbackInfoInternal data)
		{
		}
	}
}
