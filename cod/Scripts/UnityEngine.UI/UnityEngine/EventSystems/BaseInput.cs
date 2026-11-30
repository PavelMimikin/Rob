namespace UnityEngine.EventSystems
{
	public class BaseInput : UIBehaviour
	{
		public virtual string compositionString
		{
			get
			{
				return null;
			}
		}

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
				return default(Vector2);
			}
			set
			{
			}
		}

		public virtual bool mousePresent
		{
			get
			{
				return false;
			}
		}

		public virtual Vector2 mousePosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public virtual Vector2 mouseScrollDelta
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public virtual float mouseScrollDeltaPerTick
		{
			get
			{
				return 0f;
			}
		}

		public virtual bool touchSupported
		{
			get
			{
				return false;
			}
		}

		public virtual int touchCount
		{
			get
			{
				return 0;
			}
		}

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
			return default(Touch);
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
}
