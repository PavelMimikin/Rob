namespace Epic.OnlineServices.Sanctions
{
	internal static class CreatePlayerSanctionAppealCallbackInternalImplementation
	{
		private static CreatePlayerSanctionAppealCallbackInternal s_Delegate;

		public static CreatePlayerSanctionAppealCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(CreatePlayerSanctionAppealCallbackInternal))]
		public static void EntryPoint(ref CreatePlayerSanctionAppealCallbackInfoInternal data)
		{
		}
	}
}
