namespace Epic.OnlineServices.Ecom
{
	internal static class OnQueryOwnershipBySandboxIdsCallbackInternalImplementation
	{
		private static OnQueryOwnershipBySandboxIdsCallbackInternal s_Delegate;

		public static OnQueryOwnershipBySandboxIdsCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryOwnershipBySandboxIdsCallbackInternal))]
		public static void EntryPoint(ref QueryOwnershipBySandboxIdsCallbackInfoInternal data)
		{
		}
	}
}
