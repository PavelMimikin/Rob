namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnUpdateReceivingVolumeCallbackInternalImplementation
	{
		private static OnUpdateReceivingVolumeCallbackInternal s_Delegate;

		public static OnUpdateReceivingVolumeCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateReceivingVolumeCallbackInternal))]
		public static void EntryPoint(ref UpdateReceivingVolumeCallbackInfoInternal data)
		{
		}
	}
}
