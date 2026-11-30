namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnAudioOutputStateCallbackInternalImplementation
	{
		private static OnAudioOutputStateCallbackInternal s_Delegate;

		public static OnAudioOutputStateCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnAudioOutputStateCallbackInternal))]
		public static void EntryPoint(ref AudioOutputStateCallbackInfoInternal data)
		{
		}
	}
}
