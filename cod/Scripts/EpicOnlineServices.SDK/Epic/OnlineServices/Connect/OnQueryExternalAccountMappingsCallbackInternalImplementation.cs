namespace Epic.OnlineServices.Connect
{
	internal static class OnQueryExternalAccountMappingsCallbackInternalImplementation
	{
		private static OnQueryExternalAccountMappingsCallbackInternal s_Delegate;

		public static OnQueryExternalAccountMappingsCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryExternalAccountMappingsCallbackInternal))]
		public static void EntryPoint(ref QueryExternalAccountMappingsCallbackInfoInternal data)
		{
		}
	}
}
