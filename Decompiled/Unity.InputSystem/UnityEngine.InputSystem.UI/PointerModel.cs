using UnityEngine.EventSystems;

namespace UnityEngine.InputSystem.UI;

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

		public bool wasPressedThisFrame => false;

		public bool wasReleasedThisFrame => false;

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

	public bool changedThisFrame = false;

	public ButtonState leftButton = default;

	public ButtonState rightButton = default;

	public ButtonState middleButton = default;

	public ExtendedPointerEventData eventData = null;

	private Vector2 m_ScreenPosition = default;

	private Vector2 m_ScrollDelta = default;

	private Vector3 m_WorldPosition = default;

	private Quaternion m_WorldOrientation = default;

	private float m_Pressure = 0f;

	private float m_AzimuthAngle = 0f;

	private float m_AltitudeAngle = 0f;

	private float m_Twist = 0f;

	private Vector2 m_Radius = default;

	public UIPointerType pointerType => UIPointerType.None;

	public Vector2 screenPosition
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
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
			return default;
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
			return default;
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
			return default;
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
			return default;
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
	}

	public void OnFrameFinished()
	{
	}

	public void CopyTouchOrPenStateFrom(PointerEventData eventData)
	{
	}
}
