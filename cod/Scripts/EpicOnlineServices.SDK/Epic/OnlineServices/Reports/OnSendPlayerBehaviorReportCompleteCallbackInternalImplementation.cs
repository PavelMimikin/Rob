namespace Epic.OnlineServices.Reports
{
	internal static class OnSendPlayerBehaviorReportCompleteCallbackInternalImplementation
	{
		private static OnSendPlayerBehaviorReportCompleteCallbackInternal s_Delegate;

		public static OnSendPlayerBehaviorReportCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnSendPlayerBehaviorReportCompleteCallbackInternal))]
		public static void EntryPoint(ref SendPlayerBehaviorReportCompleteCallbackInfoInternal data)
		{
		}
	}
}
