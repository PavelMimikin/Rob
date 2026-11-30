using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
	public class PointerButtonView : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
	{
		private const float _clickDelay = 0.2f;

		private const float _clickTime = 0.2f;

		[SerializeField]
		private bool _isPlayHoverSound;

		private bool _isConsumed;

		private bool _isHover;

		protected bool _isInteractable;

		protected float _startPointerDownTime;

		protected PointerEventData.InputButton _pointerDownInputButton;

		private float _pointerHoverTime;

		private float _lastClickTime;

		private GameObject _clickedObject;

		public bool IsHover
		{
			get
			{
				return false;
			}
		}

		public bool IsTouch { get; private set; }

		public bool IsClicked { get; private set; }

		public bool IsClickedEvent { get; private set; }

		public int ClickCount { get; private set; }

		public Vector2 PressPosition { get; private set; }

		public Vector3 WorldPressPosition { get; private set; }

		public Vector2 CursorPosition { get; private set; }

		public Vector3 WorldCursorPosition { get; private set; }

		public PointerEventData.InputButton InputButton { get; private set; }

		public float TimePressed
		{
			get
			{
				return 0f;
			}
		}

		public float HoverTime
		{
			get
			{
				return 0f;
			}
		}

		public PointerEventData.InputButton FirstClickButton { get; private set; }

		public bool Consume()
		{
			return false;
		}

		public void SetInteractable(bool isInteractable)
		{
		}

		public bool NeedWaitForClick(int clickCount)
		{
			return false;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void ResetClicked()
		{
		}

		private void OnDisable()
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		private void StartHover()
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnPointerMove(PointerEventData eventData)
		{
		}

		private void SetCursorPosition(PointerEventData eventData)
		{
		}
	}
}
