namespace Models.References.ClanBattle
{
	public static class LocationClanConquestObjectsDescription
	{
		public const long UserCooldownTime = 30000L;

		public static bool IsPeriodIndexChanged(long now, long cooldownEndTs, long cooldownTime, long regionTsOffset)
		{
			return false;
		}
	}
}
