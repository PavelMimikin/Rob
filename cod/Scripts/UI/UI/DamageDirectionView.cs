using UnityEngine;
using Utils.TweenAnimation;

namespace UI
{
	public class DamageDirectionView : MonoBehaviour
	{
		[SerializeField]
		private TweenAnimation _animation;

		[field: SerializeField]
		public float Duration { get; private set; }

		public float TweenDuration
		{
			get
			{
				return 0f;
			}
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		public void Stop()
		{
		}

		public void SetMaxProgress()
		{
		}

		public void SetMinRrogress()
		{
		}

		public void SetRotation(float rotation)
		{
		}
	}
}
