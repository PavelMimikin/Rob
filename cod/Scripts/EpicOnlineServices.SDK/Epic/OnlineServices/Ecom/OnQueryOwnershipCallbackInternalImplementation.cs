namespace Epic.OnlineServices.Ecom
{
	internal static class OnQueryOwnershipCallbackInternalImplementation
	{
		private static OnQueryOwnershipCallbackInternal s_Delegate;

		public static OnQueryOwnershipCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryOwnershipCallbackInternal))]
		public static void EntryPoint(ref QueryOwnershipCallbackInfoInternal data)
		{
		}
	}
}
