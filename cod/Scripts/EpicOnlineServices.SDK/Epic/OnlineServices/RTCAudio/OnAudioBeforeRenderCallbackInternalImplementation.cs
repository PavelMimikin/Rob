namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnAudioBeforeRenderCallbackInternalImplementation
	{
		private static OnAudioBeforeRenderCallbackInternal s_Delegate;

		public static OnAudioBeforeRenderCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnAudioBeforeRenderCallbackInternal))]
		public static void EntryPoint(ref AudioBeforeRenderCallbackInfoInternal data)
		{
		}
	}
}
