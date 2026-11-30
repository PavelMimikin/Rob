using Models.References.Grenade;

namespace Game.Battle.Entities.Grenade.Models
{
	public static class GrenadeRules
	{
		public static long PredictSmokescreenDurationSinceGrenadeWasTriggered(GrenadeDescription description, long now, long sourceTs)
		{
			return 0L;
		}
	}
}
