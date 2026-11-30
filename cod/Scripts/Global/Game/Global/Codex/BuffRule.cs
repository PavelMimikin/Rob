using Framework.Core.Now;
using Models.References.RobberAuthority;

namespace Game.Global.Codex
{
	public static class BuffRule
	{
		private const int SoloPartySize = 1;

		private const int DuoPartySize = 2;

		public static float CalculateProgress(long duration, long endTs, bool isIncrease, INow now)
		{
			return 0f;
		}

		public static bool TryGetPartyBuff(int partySize, out CodexBuffsDescription buff, out RobberAuthorityLevelDescription authorityLevel)
		{
			buff = null;
			authorityLevel = null;
			return false;
		}
	}
}
