using Models.References.Battle;

namespace Models.Models.DeathStreak
{
	public class DeathStreakModel
	{
		private readonly PlayerRoleDescription _role;

		private readonly int _maxRespawnCooldownIndex;

		private long _lastDeathTs;

		private int _deathStreakLength;

		public DeathStreakModel(PlayerRoleDescription role)
		{
		}

		public long GetRespawnCooldown()
		{
			return 0L;
		}

		public void Inc(long ts)
		{
		}
	}
}
