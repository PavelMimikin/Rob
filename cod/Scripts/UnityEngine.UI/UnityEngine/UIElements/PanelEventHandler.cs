using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace UnityEngine.UIElements
{
	[AddComponentMenu("UI Toolkit/Panel Event Handler (UI Toolkit)")]
	public class PanelEventHandler : UIBehaviour, IPointerMoveHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler, ISubmitHandler, ICancelHandler, IMoveHandler, IScrollHandler, ISelectHandler, IDeselectHandler, IPointerExitHandler, IPointerEnterHandler, IRuntimePanelComponent, IPointerClickHandler
	{
		private enum PointerEventType
		{
			Default = 0,
			Down = 1,
			Up = 2
		}

		private class PointerEvent : IPointerEvent
		{
			public int pointerId { get; private set; }

			public string pointerType { get; private set; }

			public bool isPrimary { get; private set; }

			public int button { get; private set; }

			public int pressedButtons { get; private set; }

			public Vector3 position { get; private set; }

			public Vector3 localPosition { get; private set; }

			public Vector3 deltaPosition { get; private set; }

			public float deltaTime { get; private set; }

			public int clickCount { get; private set; }

			public float pressure { get; private set; }

			public float tangentialPressure { get; private set; }

			public float altitudeAngle { get; private set; }

			public float azimuthAngle { get; private set; }

			public float twist { get; private set; }

			public Vector2 tilt { get; private set; }

			public PenStatus penStatus { get; private set; }

			public Vector2 radius { get; private set; }

			public Vector2 radiusVariance { get; private set; }

			public EventModifiers modifiers { get; private set; }

			public bool shiftKey
			{
				get
				{
					return false;
				}
			}

			public bool ctrlKey
			{
				get
				{
					return false;
				}
			}

			public bool commandKey
			{
				get
				{
					return false;
				}
			}

			public bool altKey
			{
				get
				{
					return false;
				}
			}

			public bool actionKey
			{
				get
				{
					return false;
				}
			}

			public Vector3 screenPosition { get; private set; }

			public Vector3 screenDelta { get; private set; }

			public Ray worldRay { get; private set; }

			public UIDocument document { get; private set; }

			public VisualElement elementTarget { get; private set; }

			public VisualElement elementUnderPointer { get; private set; }

			public void Read(PanelEventHandler self, PointerEventData eventData, PointerEventType eventType)
			{
			}

			public bool ComputeTarget(BaseRuntimePanel panel)
			{
				return false;
			}

			private Vector3 GetPanelPosition(VisualElement pickedElement, UIDocument document, Ray worldRay)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		private BaseRuntimePanel m_Panel;

		private readonly PointerEvent m_PointerEvent;

		private readonly List<PointerEventData> m_ContainedPointers;

		private float m_LastClickTime;

		private bool m_Selecting;

		private Event m_Event;

		private static EventModifiers s_Modifiers;

		public IPanel panel
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private GameObject selectableGameObject
		{
			get
			{
				return null;
			}
		}

		private EventSystem eventSystem
		{
			get
			{
				return null;
			}
		}

		private bool isCurrentFocusedPanel
		{
			get
			{
				return false;
			}
		}

		private Focusable currentFocusedElement
		{
			get
			{
				return null;
			}
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		private void RegisterCallbacks()
		{
		}

		private void UnregisterCallbacks()
		{
		}

		private void OnPanelDestroyed()
		{
		}

		private void OnElementFocus(FocusEvent e)
		{
		}

		private void OnElementBlur(BlurEvent e)
		{
		}

		public void OnSelect(BaseEventData eventData)
		{
		}

		public void OnDeselect(BaseEventData eventData)
		{
		}

		public void OnPointerMove(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}

		public void OnSubmit(BaseEventData eventData)
		{
		}

		public void OnCancel(BaseEventData eventData)
		{
		}

		public void OnMove(AxisEventData eventData)
		{
		}

		public void OnScroll(PointerEventData eventData)
		{
		}

		private void SendEvent(EventBase e, BaseEventData sourceEventData)
		{
		}

		private void SendEvent(EventBase e, Event sourceEvent)
		{
		}

		public void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void ProcessImguiEvents(Focusable target)
		{
		}

		private void ProcessKeyboardEvent(Event e, Focusable target)
		{
		}

		private void ProcessTabEvent(Event e, Focusable target)
		{
		}

		private void SendTabEvent(Event e, Direction direction, Focusable target)
		{
		}

		private void SendKeyUpEvent(Event e, Focusable target)
		{
		}

		private void SendKeyDownEvent(Event e, Focusable target)
		{
		}

		private bool ReadPointerData(PointerEvent pe, PointerEventData eventData, PointerEventType eventType = PointerEventType.Default)
		{
			return false;
		}

		private void UpdatePointerEventTarget<TPointerEvent>(TPointerEvent e, PointerEvent eventData) where TPointerEvent : PointerEventBase<TPointerEvent>, new()
		{
		}

		private NavigationDeviceType GetDeviceType(BaseEventData eventData)
		{
			return (NavigationDeviceType)0;
		}

		private void UpdateWorldSpacePointers()
		{
		}
	}
}
