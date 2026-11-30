namespace Epic.OnlineServices.Lobby
{
	internal static class OnPromoteMemberCallbackInternalImplementation
	{
		private static OnPromoteMemberCallbackInternal s_Delegate;

		public static OnPromoteMemberCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnPromoteMemberCallbackInternal))]
		public static void EntryPoint(ref PromoteMemberCallbackInfoInternal data)
		{
		}
	}
}
