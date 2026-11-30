using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Battle.Ui.Look
{
	public class LookView : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
	{
		[SerializeField]
		private float _scale;

		[SerializeField]
		private bool _inversionX;

		[SerializeField]
		private bool _inversionY;

		private Vector2 _look;

		private Vector2 _modifier;

		public bool IsDragged { get; private set; }

		private void Start()
		{
		}

		void IDragHandler.OnDrag(PointerEventData eventData)
		{
		}

		void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
		{
		}

		void IEndDragHandler.OnEndDrag(PointerEventData eventData)
		{
		}

		private void LateUpdate()
		{
		}

		public Vector2 ReadValue()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
