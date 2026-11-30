using System.Runtime.CompilerServices;

namespace UnityEngine.InputSystem.Haptics
{
	internal struct DualMotorRumble
	{
		public float lowFrequencyMotorSpeed
		{
			[IsReadOnly]
			get;
			private set; }

		public float highFrequencyMotorSpeed
		{
			[IsReadOnly]
			get;
			private set; }

		public bool isRumbling
		{
			get
			{
				return false;
			}
		}

		public void PauseHaptics(InputDevice device)
		{
		}

		public void ResumeHaptics(InputDevice device)
		{
		}

		public void ResetHaptics(InputDevice device)
		{
		}

		public void SetMotorSpeeds(InputDevice device, float lowFrequency, float highFrequency)
		{
		}
	}
}
