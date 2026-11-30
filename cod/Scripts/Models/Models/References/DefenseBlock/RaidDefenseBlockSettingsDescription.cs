namespace Models.References.DefenseBlock
{
	public static class RaidDefenseBlockSettingsDescription
	{
		public const long InitialRaidLockTime = 420000L;

		public const long AdditionalRaidLockTime = 180000L;

		public const long RepairDefenseBlockTime = 7000L;

		public static int GetDefenseBlockPublicModelEntityId(int defenseBlockPrivateModelEntityId)
		{
			return 0;
		}

		public static long CalculateRaidLockTime(long now, long raidLockTs)
		{
			return 0L;
		}
	}
}
