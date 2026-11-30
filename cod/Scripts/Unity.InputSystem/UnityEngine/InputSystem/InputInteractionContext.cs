using System;

namespace UnityEngine.InputSystem
{
	public struct InputInteractionContext
	{
		[Flags]
		internal enum Flags
		{
			TimerHasExpired = 2
		}

		internal InputActionState m_State;

		internal Flags m_Flags;

		internal InputActionState.TriggerState m_TriggerState;

		public InputAction action
		{
			get
			{
				return null;
			}
		}

		public InputControl control
		{
			get
			{
				return null;
			}
		}

		public InputActionPhase phase
		{
			get
			{
				return InputActionPhase.Disabled;
			}
		}

		public double time
		{
			get
			{
				return 0.0;
			}
		}

		public double startTime
		{
			get
			{
				return 0.0;
			}
		}

		public bool timerHasExpired
		{
			get
			{
				return false;
			}
			internal set
			{
			}
		}

		public bool isWaiting
		{
			get
			{
				return false;
			}
		}

		public bool isStarted
		{
			get
			{
				return false;
			}
		}

		internal int mapIndex
		{
			get
			{
				return 0;
			}
		}

		internal int controlIndex
		{
			get
			{
				return 0;
			}
		}

		internal int bindingIndex
		{
			get
			{
				return 0;
			}
		}

		internal int interactionIndex
		{
			get
			{
				return 0;
			}
		}

		public float ComputeMagnitude()
		{
			return 0f;
		}

		public bool ControlIsActuated(float threshold = 0f)
		{
			return false;
		}

		public void Started()
		{
		}

		public void Performed()
		{
		}

		public void PerformedAndStayStarted()
		{
		}

		public void PerformedAndStayPerformed()
		{
		}

		public void Canceled()
		{
		}

		public void Waiting()
		{
		}

		public void SetTimeout(float seconds)
		{
		}

		public void SetTotalTimeoutCompletionTime(float seconds)
		{
		}

		public TValue ReadValue<TValue>() where TValue : struct
		{
			return default(TValue);
		}
	}
}
