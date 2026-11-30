namespace Epic.OnlineServices.KWS
{
	internal static class OnPermissionsUpdateReceivedCallbackInternalImplementation
	{
		private static OnPermissionsUpdateReceivedCallbackInternal s_Delegate;

		public static OnPermissionsUpdateReceivedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnPermissionsUpdateReceivedCallbackInternal))]
		public static void EntryPoint(ref PermissionsUpdateReceivedCallbackInfoInternal data)
		{
		}
	}
}
