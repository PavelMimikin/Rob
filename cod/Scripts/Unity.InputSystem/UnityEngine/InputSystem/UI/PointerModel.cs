using UnityEngine.EventSystems;

namespace UnityEngine.InputSystem.UI
{
	internal struct PointerModel
	{
		public struct ButtonState
		{
			private bool m_IsPressed;

			private PointerEventData.FramePressState m_FramePressState;

			private float m_PressTime;

			private RaycastResult m_PressRaycast;

			private GameObject m_PressObject;

			private GameObject m_RawPressObject;

			private GameObject m_LastPressObject;

			private GameObject m_DragObject;

			private Vector2 m_PressPosition;

			private float m_ClickTime;

			private int m_ClickCount;

			private bool m_Dragging;

			private bool m_ClickedOnSameGameObject;

			private bool m_IgnoreNextClick;

			public bool isPressed
			{
				get
				{
					return false;
				}
				set
				{
				}
			}

			public bool ignoreNextClick
			{
				get
				{
					return false;
				}
				set
				{
				}
			}

			public float pressTime
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public bool clickedOnSameGameObject
			{
				get
				{
					return false;
				}
				set
				{
				}
			}

			public bool wasPressedThisFrame
			{
				get
				{
					return false;
				}
			}

			public bool wasReleasedThisFrame
			{
				get
				{
					return false;
				}
			}

			public void CopyPressStateTo(PointerEventData eventData)
			{
			}

			public void CopyPressStateFrom(PointerEventData eventData)
			{
			}

			public void OnEndFrame()
			{
			}
		}

		public bool changedThisFrame;

		public ButtonState leftButton;

		public ButtonState rightButton;

		public ButtonState middleButton;

		public ExtendedPointerEventData eventData;

		private Vector2 m_ScreenPosition;

		private Vector2 m_ScrollDelta;

		private Vector3 m_WorldPosition;

		private Quaternion m_WorldOrientation;

		private float m_Pressure;

		private float m_AzimuthAngle;

		private float m_AltitudeAngle;

		private float m_Twist;

		private Vector2 m_Radius;

		public UIPointerType pointerType
		{
			get
			{
				return UIPointerType.None;
			}
		}

		public Vector2 screenPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public Vector3 worldPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public Quaternion worldOrientation
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Quaternion);
			}
			set
			{
			}
		}

		public Vector2 scrollDelta
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public float pressure
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float azimuthAngle
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float altitudeAngle
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float twist
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Vector2 radius
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public PointerModel(ExtendedPointerEventData eventData)
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			changedThisFrame = false;
			leftButton = default(ButtonState);
			rightButton = default(ButtonState);
			middleButton = default(ButtonState);
			this.eventData = null;
			m_ScreenPosition = default(Vector2);
			m_ScrollDelta = default(Vector2);
			m_WorldPosition = default(Vector3);
			m_WorldOrientation = default(Quaternion);
			m_Pressure = 0f;
			m_AzimuthAngle = 0f;
			m_AltitudeAngle = 0f;
			m_Twist = 0f;
			m_Radius = default(Vector2);
		}

		public void OnFrameFinished()
		{
		}

		public void CopyTouchOrPenStateFrom(PointerEventData eventData)
		{
		}
	}
}
