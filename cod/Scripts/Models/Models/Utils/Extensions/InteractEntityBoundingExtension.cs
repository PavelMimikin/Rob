using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.Models.InteractEntity;
using Models.Models.PositionModel;

namespace Models.Utils.Extensions
{
	public static class InteractEntityBoundingExtension
	{
		public static float CalculateBoundingRadius(this IInteractEntityModel interactEntityModel, IPositionModel observeCenter)
		{
			return 0f;
		}

		private static float CalculateAreasReach(IReadOnlyList<OBB> areas, Vector3 rotationCenter)
		{
			return 0f;
		}
	}
}
