using System.Numerics;
using Cinemachine;

namespace Game.Battle.Entities.Car
{
	public static class CarUtils
	{
		private static readonly Vector3 _carBoundsIncrease;

		public static bool TryGetCarBoundedTopThreshold(IBattleEntitiesModel battleEntitiesModel, Cinemachine3rdPersonFollow cameraFollow, float nextCameraPitch, float nextCameraYaw, out float boundedTopThreshold)
		{
			boundedTopThreshold = default(float);
			return false;
		}
	}
}
