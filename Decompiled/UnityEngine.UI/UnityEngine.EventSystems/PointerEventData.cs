using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.EventSystems;

public class PointerEventData : BaseEventData
{
	public enum InputButton
	{
		Left,
		Right,
		Middle
	}

	public enum FramePressState
	{
		Pressed,
		Released,
		PressedAndReleased,
		NotChanged
	}

	private GameObject m_PointerPress;

	public List<GameObject> hovered;

	public GameObject pointerEnter { get; set; }

	public GameObject lastPress { get; private set; }

	public GameObject rawPointerPress { get; set; }

	public GameObject pointerDrag { get; set; }

	public GameObject pointerClick { get; set; }

	public RaycastResult pointerCurrentRaycast { get; set; }

	public RaycastResult pointerPressRaycast { get; set; }

	public bool eligibleForClick { get; set; }

	public int displayIndex { get; set; }

	public int pointerId { get; set; }

	public Vector2 position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 delta
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 pressPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[Obsolete("Use either pointerCurrentRaycast.worldPosition or pointerPressRaycast.worldPosition")]
	public Vector3 worldPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[Obsolete("Use either pointerCurrentRaycast.worldNormal or pointerPressRaycast.worldNormal")]
	public Vector3 worldNormal
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float clickTime { get; set; }

	public int clickCount { get; set; }

	public Vector2 scrollDelta
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool useDragThreshold { get; set; }

	public bool dragging { get; set; }

	public InputButton button { get; set; }

	public float pressure { get; set; }

	public float tangentialPressure { get; set; }

	public float altitudeAngle { get; set; }

	public float azimuthAngle { get; set; }

	public float twist { get; set; }

	public Vector2 tilt
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public PenStatus penStatus
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 radius
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 radiusVariance
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool fullyExited { get; set; }

	public bool reentered { get; set; }

	public Camera enterEventCamera => null;

	public Camera pressEventCamera => null;

	public GameObject pointerPress
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public PointerEventData(EventSystem eventSystem)
		: base(null)
	{
	}

	public bool IsPointerMoving()
	{
		return false;
	}

	public bool IsScrolling()
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
