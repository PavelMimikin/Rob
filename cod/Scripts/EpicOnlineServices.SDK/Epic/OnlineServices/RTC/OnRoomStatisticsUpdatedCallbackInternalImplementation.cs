namespace Epic.OnlineServices.RTC
{
	internal static class OnRoomStatisticsUpdatedCallbackInternalImplementation
	{
		private static OnRoomStatisticsUpdatedCallbackInternal s_Delegate;

		public static OnRoomStatisticsUpdatedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRoomStatisticsUpdatedCallbackInternal))]
		public static void EntryPoint(ref RoomStatisticsUpdatedInfoInternal data)
		{
		}
	}
}
