using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmMarkerView : MonoBehaviour
	{
		[Space]
		[SerializeField]
		protected RectTransform _rectTransform;

		[Space]
		[SerializeField]
		[TooltipIcon("Скейл контейнера при максимальном приближении", null)]
		private float _closeScale;

		[SerializeField]
		[TooltipIcon("Скейл контейнера при максимальном отдалении", null)]
		private float _farScale;

		[SerializeField]
		[TooltipIcon("Сдвиг маркер от точки указания при максимальном приближении", null)]
		private Vector2 _closeOffset;

		[SerializeField]
		[TooltipIcon("Сдвиг маркер от точки указания при максимальном отдалении", null)]
		private Vector2 _farOffset;

		private float _lastZoom;

		public Vector2 PointOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public void SetPosition(Vector2 viewportPosition)
		{
		}

		public void SetZoom(float normalizedValue)
		{
		}
	}
}
