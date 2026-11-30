using Game.Realm.Sectors;
using UnityEngine;

namespace Utils.ColliderDesigner.Scripts.Realm
{
	public static class SectorUtils
	{
		public const float OutlineUVOffset = 0.04f;

		public const float CellSize = 0.585f;

		public const float InnerRadiusScale = 0.86605f;

		public const float OuterRadius = 0.585f;

		public const float InnerRadius = 0.50663924f;

		public static readonly Vector2 GridScale;

		public static Vector2Int PositionToCoords(Vector3 position)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		public static Vector3 CoordsToPosition(Vector2Int coords, float y = 0f)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static int CoordsToIndex(int gridSizeX, Vector2Int coords)
		{
			return 0;
		}

		public static Vector2Int IndexToCoords(int gridSizeX, int index)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		public static bool CheckCoordsOnGrid(int gridSizeX, int gridSizeZ, Vector2Int coords)
		{
			return false;
		}

		public static Vector2Int GetNeighborCoords(Vector2Int coords, HexSides side)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}
	}
}
