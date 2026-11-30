using UnityEngine;

namespace Utils.TweenAnimation
{
	public class RealtimeLightColorTweenAnimation : TweenAnimation
	{
		[SerializeField]
		private Light _light;

		[SerializeField]
		private Gradient _gradient;

		protected override void SetAnimationProgress(float progress)
		{
		}

		private void SetValue(Color color)
		{
		}
	}
}
