namespace Epic.OnlineServices.KWS
{
	internal static class OnQueryAgeGateCallbackInternalImplementation
	{
		private static OnQueryAgeGateCallbackInternal s_Delegate;

		public static OnQueryAgeGateCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryAgeGateCallbackInternal))]
		public static void EntryPoint(ref QueryAgeGateCallbackInfoInternal data)
		{
		}
	}
}
