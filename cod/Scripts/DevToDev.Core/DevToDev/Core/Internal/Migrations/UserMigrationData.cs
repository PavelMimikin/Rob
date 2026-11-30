using System.Collections.Generic;

namespace DevToDev.Core.Internal.Migrations
{
	internal sealed class UserMigrationData
	{
		public string UserId;

		public string PrevUserId;

		public long Level;

		public readonly List<long> TutorialSteps;

		public readonly Dictionary<string, object> UserCard;
	}
}
