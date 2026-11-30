namespace Epic.OnlineServices.CustomInvites
{
	internal static class OnCustomInviteRejectedCallbackInternalImplementation
	{
		private static OnCustomInviteRejectedCallbackInternal s_Delegate;

		public static OnCustomInviteRejectedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnCustomInviteRejectedCallbackInternal))]
		public static void EntryPoint(ref CustomInviteRejectedCallbackInfoInternal data)
		{
		}
	}
}
