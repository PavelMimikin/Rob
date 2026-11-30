using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
	public class SwipeView : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		[SerializeField]
		private float _threshold;

		[SerializeField]
		private RectTransform _area;

		private Vector2 _startPosition;

		public bool IsDragging { get; private set; }

		public float Offset { get; private set; }

		public int Direction { get; private set; }

		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		public void OnEndDrag(PointerEventData eventData)
		{
		}

		private Vector2 GetLocalPosition(PointerEventData eventData)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}
	}
}
