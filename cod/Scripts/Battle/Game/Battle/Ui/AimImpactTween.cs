using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.Ui
{
	public class AimImpactTween : FloatTweenAnimation
	{
		[SerializeField]
		private RectTransform[] _lines;

		private float _factor;

		protected override void SetValue(float value)
		{
		}

		public void Play(float factor)
		{
		}
	}
}
