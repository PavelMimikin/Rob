using System.Collections.Generic;

namespace DevToDev.Core.Internal.Migrations
{
	internal sealed class DeviceMigrationData
	{
		public string DeviceId;

		public string PrevDeviceId;

		public bool TrackingDisabled;

		public string ActiveUserId;

		public readonly List<string> TransactionIds;

		public readonly List<UserMigrationData> Users;
	}
}
