namespace Epic.OnlineServices.KWS
{
	internal static class OnRequestPermissionsCallbackInternalImplementation
	{
		private static OnRequestPermissionsCallbackInternal s_Delegate;

		public static OnRequestPermissionsCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRequestPermissionsCallbackInternal))]
		public static void EntryPoint(ref RequestPermissionsCallbackInfoInternal data)
		{
		}
	}
}
