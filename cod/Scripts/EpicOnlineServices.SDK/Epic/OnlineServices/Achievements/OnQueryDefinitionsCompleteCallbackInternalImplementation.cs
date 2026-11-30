namespace Epic.OnlineServices.Achievements
{
	internal static class OnQueryDefinitionsCompleteCallbackInternalImplementation
	{
		private static OnQueryDefinitionsCompleteCallbackInternal s_Delegate;

		public static OnQueryDefinitionsCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryDefinitionsCompleteCallbackInternal))]
		public static void EntryPoint(ref OnQueryDefinitionsCompleteCallbackInfoInternal data)
		{
		}
	}
}
