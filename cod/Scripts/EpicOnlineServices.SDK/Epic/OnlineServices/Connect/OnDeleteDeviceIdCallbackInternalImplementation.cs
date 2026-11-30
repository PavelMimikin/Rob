namespace Epic.OnlineServices.Connect
{
	internal static class OnDeleteDeviceIdCallbackInternalImplementation
	{
		private static OnDeleteDeviceIdCallbackInternal s_Delegate;

		public static OnDeleteDeviceIdCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnDeleteDeviceIdCallbackInternal))]
		public static void EntryPoint(ref DeleteDeviceIdCallbackInfoInternal data)
		{
		}
	}
}
