using System.ComponentModel;

namespace UnityEngine.InputSystem.Interactions
{
	[DisplayName("Tap")]
	public class TapInteraction : IInputInteraction
	{
		public float duration;

		public float pressPoint;

		private double m_TapStartTime;

		private bool canceledFromTimerExpired;

		private float durationOrDefault
		{
			get
			{
				return 0f;
			}
		}

		private float pressPointOrDefault
		{
			get
			{
				return 0f;
			}
		}

		private float releasePointOrDefault
		{
			get
			{
				return 0f;
			}
		}

		public void Process(ref InputInteractionContext context)
		{
		}

		public void Reset()
		{
		}
	}
}
