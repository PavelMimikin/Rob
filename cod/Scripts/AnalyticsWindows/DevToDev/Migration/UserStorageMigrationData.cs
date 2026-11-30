using System.Collections.Generic;

namespace DevToDev.Migration
{
	internal class UserStorageMigrationData
	{
		public string deviceId;

		public bool isCheater;

		public int level;

		public string prevDeviceId;

		public string prevUserId;

		public bool trackingAvailable;

		public string[] transactionIds;

		public int[] tutorCompletedSteps;

		public Dictionary<string, object> userCard;

		public string userId;
	}
}
