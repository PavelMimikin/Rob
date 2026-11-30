using System;

namespace Epic.OnlineServices.Utils
{
	public static class EosUtils
	{
		public static IEosPlatformInterfaceProvider GetPlatformInterfaceProvider()
		{
			return null;
		}

		public static void AddNotification(ref ulong notificationId, Func<ulong> subscribeAction)
		{
		}

		public static void RemoveNotification(ref ulong notificationId, Action<ulong> unsubscribeAction)
		{
		}
	}
}
