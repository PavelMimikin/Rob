namespace UnityEngine.EventSystems;

public class BaseInput : UIBehaviour
{
	public virtual string compositionString => null;

	public virtual IMECompositionMode imeCompositionMode
	{
		get
		{
			return (IMECompositionMode)0;
		}
		set
		{
		}
	}

	public virtual Vector2 compositionCursorPos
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

	public virtual bool mousePresent => false;

	public virtual Vector2 mousePosition
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public virtual Vector2 mouseScrollDelta
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public virtual float mouseScrollDeltaPerTick => 0f;

	public virtual bool touchSupported => false;

	public virtual int touchCount => 0;

	public virtual bool GetMouseButtonDown(int button)
	{
		return false;
	}

	public virtual bool GetMouseButtonUp(int button)
	{
		return false;
	}

	public virtual bool GetMouseButton(int button)
	{
		return false;
	}

	public virtual Touch GetTouch(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public virtual float GetAxisRaw(string axisName)
	{
		return 0f;
	}

	public virtual bool GetButtonDown(string buttonName)
	{
		return false;
	}
}
