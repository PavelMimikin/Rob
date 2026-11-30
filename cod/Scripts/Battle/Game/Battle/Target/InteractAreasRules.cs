using System.Numerics;

namespace Game.Battle.Target
{
	public static class InteractAreasRules
	{
		public static int RegularGridCellSize;

		public static float PlayerRadius;

		public static bool CheckInside(Vector3 pivot, InteractAreasTargetObject targetObject)
		{
			return false;
		}

		public static void SetNear(InteractAreasNearPlayerModel nearModel, int id)
		{
		}

		public static void UnsetNear(InteractAreasNearPlayerModel nearModel, int id)
		{
		}

		public static int GenerateGridId(InteractAreasNearPlayerModel nearModel)
		{
			return 0;
		}
	}
}
