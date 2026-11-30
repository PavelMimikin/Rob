namespace Epic.OnlineServices.KWS
{
	internal static class OnQueryPermissionsCallbackInternalImplementation
	{
		private static OnQueryPermissionsCallbackInternal s_Delegate;

		public static OnQueryPermissionsCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryPermissionsCallbackInternal))]
		public static void EntryPoint(ref QueryPermissionsCallbackInfoInternal data)
		{
		}
	}
}
