using UnityEngine;
using Utils.RealtimeLights;

namespace Utils.TweenAnimation
{
	public class RealtimeLightIntensityTweenAnimation : FloatTweenAnimation
	{
		[SerializeField]
		private RealtimeLight _realtimeLight;

		[SerializeField]
		private Light _light;

		protected override void SetValue(float value)
		{
		}
	}
}
