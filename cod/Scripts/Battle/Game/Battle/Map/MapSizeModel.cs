using Models.References.Location;
using UnityEngine;

namespace Game.Battle.Map
{
	public class MapSizeModel
	{
		private readonly LocationBorderExitDescription _locationBorderExitDescription;

		private readonly Vector2 _size;

		private readonly Vector2 _centerOffset;

		private readonly Vector2 _centerPosition;

		public Vector2 Size
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public MapSizeModel(LocationBorderExitDescription locationBorderExitDescription)
		{
		}

		public float GetCoverZoom(Vector2 containerSize, Vector2 visualMargin)
		{
			return 0f;
		}

		public Vector2 GetNormalizeContentPositionToWorld(Vector2 normalizedPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public Vector2 GetWorldToNormalizeContentPosition(Vector2 worldPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public Vector2 GetContentPositionToWorld(Vector2 value)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public bool IsInBounds(Vector2 worldPos)
		{
			return false;
		}
	}
}
