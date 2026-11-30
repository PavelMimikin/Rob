namespace Epic.OnlineServices.UI
{
	internal static class OnShowReportPlayerCallbackInternalImplementation
	{
		private static OnShowReportPlayerCallbackInternal s_Delegate;

		public static OnShowReportPlayerCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnShowReportPlayerCallbackInternal))]
		public static void EntryPoint(ref OnShowReportPlayerCallbackInfoInternal data)
		{
		}
	}
}
