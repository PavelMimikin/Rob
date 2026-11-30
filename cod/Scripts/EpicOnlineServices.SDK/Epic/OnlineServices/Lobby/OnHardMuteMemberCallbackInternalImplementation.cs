namespace Epic.OnlineServices.Lobby
{
	internal static class OnHardMuteMemberCallbackInternalImplementation
	{
		private static OnHardMuteMemberCallbackInternal s_Delegate;

		public static OnHardMuteMemberCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnHardMuteMemberCallbackInternal))]
		public static void EntryPoint(ref HardMuteMemberCallbackInfoInternal data)
		{
		}
	}
}
