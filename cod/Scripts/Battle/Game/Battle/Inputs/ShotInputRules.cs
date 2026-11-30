using ClientCore.Time;
using UnityEngine;

namespace Game.Battle.Inputs
{
	public static class ShotInputRules
	{
		public const long ActiveShotCooldownIntentionWindowTime = 45L;

		public static int GetShotLookOffset(TimeModel timeModel, Vector3 previousTickStartLookDirection, Vector3 currentLookDirection, Vector3 shotLookDirection)
		{
			return 0;
		}

		public static int GetShotSimulatedTimeOffset(TimeModel timeModel)
		{
			return 0;
		}

		public static int GetShotPlayerTimeOffset(TimeModel timeModel, long shotPlayerTs)
		{
			return 0;
		}
	}
}
