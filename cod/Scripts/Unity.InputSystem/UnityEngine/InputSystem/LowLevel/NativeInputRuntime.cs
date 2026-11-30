using System;

namespace UnityEngine.InputSystem.LowLevel
{
	internal class NativeInputRuntime : IInputRuntime
	{
		public static readonly NativeInputRuntime instance;

		private bool m_RunInBackground;

		private Action m_ShutdownMethod;

		private InputUpdateDelegate m_OnUpdate;

		private Action<InputUpdateType> m_OnBeforeUpdate;

		private Func<InputUpdateType, bool> m_OnShouldRunUpdate;

		private bool m_DidCallOnShutdown;

		private Action<bool> m_FocusChangedMethod;

		public InputUpdateDelegate onUpdate
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action<InputUpdateType> onBeforeUpdate
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Func<InputUpdateType, bool> onShouldRunUpdate
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action<int, string> onDeviceDiscovered
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action onShutdown
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action<bool> onPlayerFocusChanged
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool isPlayerFocused
		{
			get
			{
				return false;
			}
		}

		public float pollingFrequency
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public double currentTime
		{
			get
			{
				return 0.0;
			}
		}

		public double currentTimeForFixedUpdate
		{
			get
			{
				return 0.0;
			}
		}

		public double currentTimeOffsetToRealtimeSinceStartup
		{
			get
			{
				return 0.0;
			}
		}

		public float unscaledGameTime
		{
			get
			{
				return 0f;
			}
		}

		public bool runInBackground
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Vector2 screenSize
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public ScreenOrientation screenOrientation
		{
			get
			{
				return (ScreenOrientation)0;
			}
		}

		public bool normalizeScrollWheelDelta
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float scrollWheelDeltaPerTick
		{
			get
			{
				return 0f;
			}
		}

		public int AllocateDeviceId()
		{
			return 0;
		}

		public void Update(InputUpdateType updateType)
		{
		}

		public unsafe void QueueEvent(InputEvent* ptr)
		{
		}

		public unsafe long DeviceCommand(int deviceId, InputDeviceCommand* commandPtr)
		{
			return 0L;
		}

		private void OnShutdown()
		{
		}

		private bool OnWantsToShutdown()
		{
			return false;
		}

		private void OnFocusChanged(bool focus)
		{
		}
	}
}
