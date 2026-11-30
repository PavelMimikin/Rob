using UnityEngine;

namespace Game.Global.UI.Map
{
	public class MapView : MonoBehaviour
	{
		[field: SerializeField]
		public ScrollRectClamp ScrollView { get; private set; }

		public float Zoom { get; private set; }

		public bool IsScrolling
		{
			get
			{
				return false;
			}
		}

		public void SetSize(Vector2 sizeDelta)
		{
		}

		public void SetViewportSize(Vector2 sizeDelta)
		{
		}

		public void SetZoom(float zoom)
		{
		}

		public void SetAnchor(MapPosition position)
		{
		}

		public void SetPosition(MapPosition position)
		{
		}

		public Vector2 GetMapNormalizedPosition(MapPosition position)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private Vector2 GetMapNormalizedPositionFromMapPosition(MapPosition.MapContentPosition mapContentPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private Vector2 GetMapNormalizedPositionFromViewPortNormalizedPosition(Vector2 viewPortNormalizedPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private Vector2 GetMapNormalizedPositionFromScreenPosition(Vector2 screenPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public Vector2 GetScreenPositionFromMapNormalizedPosition(Vector2 normalizedPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
