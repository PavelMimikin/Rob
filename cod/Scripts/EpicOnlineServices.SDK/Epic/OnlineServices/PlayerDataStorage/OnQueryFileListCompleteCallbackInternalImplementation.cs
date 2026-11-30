namespace Epic.OnlineServices.PlayerDataStorage
{
	internal static class OnQueryFileListCompleteCallbackInternalImplementation
	{
		private static OnQueryFileListCompleteCallbackInternal s_Delegate;

		public static OnQueryFileListCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryFileListCompleteCallbackInternal))]
		public static void EntryPoint(ref QueryFileListCallbackInfoInternal data)
		{
		}
	}
}
