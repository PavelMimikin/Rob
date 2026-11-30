using Models.References.RobberAuthority;

namespace Models.Models.RobberAuthority
{
	public static class RobberAuthorityRules
	{
		public static RobberAuthorityLevelDescription CalculateLevel(int points, out int pointsWithinLevel)
		{
			pointsWithinLevel = default(int);
			return null;
		}

		public static bool CheckRequiredLevel(RobberAuthorityLevelDescription currentLevel, RobberAuthorityLevelDescription requiredLevel)
		{
			return false;
		}

		public static void SetStartPoints(RobberAuthorityModel model, int partySize)
		{
		}

		private static int GetLevelStartPoints(RobberAuthorityLevelDescription level)
		{
			return 0;
		}
	}
}
