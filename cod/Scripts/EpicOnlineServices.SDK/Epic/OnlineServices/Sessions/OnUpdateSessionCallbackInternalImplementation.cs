namespace Epic.OnlineServices.Sessions
{
	internal static class OnUpdateSessionCallbackInternalImplementation
	{
		private static OnUpdateSessionCallbackInternal s_Delegate;

		public static OnUpdateSessionCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateSessionCallbackInternal))]
		public static void EntryPoint(ref UpdateSessionCallbackInfoInternal data)
		{
		}
	}
}
