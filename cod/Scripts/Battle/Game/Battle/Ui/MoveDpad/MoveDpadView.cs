using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Battle.Ui.MoveDpad
{
	public class MoveDpadView : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
	{
		[SerializeField]
		private RectTransform _dpadArea;

		[SerializeField]
		private RectTransform _dpadHandle;

		[SerializeField]
		private float _range;

		[SerializeField]
		private bool _invertXOutputValue;

		[SerializeField]
		private bool _invertYOutputValue;

		[SerializeField]
		private GameObject _sprintTip;

		private Vector2 _firstTouch;

		private Vector2 _value;

		private Vector2 _startDpadAreaPosition;

		private bool _isSprintIntended;

		private float _sqrRange;

		private void Awake()
		{
		}

		void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
		{
		}

		void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
		{
		}

		void IDragHandler.OnDrag(PointerEventData eventData)
		{
		}

		private void OnDisable()
		{
		}

		private void MoveToZero()
		{
		}

		public void SetSprint(bool isSprinting)
		{
		}

		private void SetValue(Vector2 position)
		{
		}

		private Vector2 ApplyInversionFilter(Vector2 position)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private float InvertValue(float value)
		{
			return 0f;
		}

		public bool ReadSprint()
		{
			return false;
		}

		public Vector2 ReadValue()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
