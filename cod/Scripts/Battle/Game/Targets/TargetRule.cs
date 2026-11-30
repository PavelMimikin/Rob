using System.Numerics;
using Framework.Core.Collections;
using Game.Battle.EntityModel.Player;
using Models.Models.Vehicle;

namespace Game.Targets
{
	public class TargetRule
	{
		public static bool ComparePriorityAndDistance(float oldDistance, ITargetProvider oldTarget, float distance, ITargetProvider target)
		{
			return false;
		}

		public static Vector3 GetSourcePosition(PlayerEntityModel player, ReadOnly.Dictionary<int, VehicleModel> vehicles)
		{
			return default(Vector3);
		}
	}
}
