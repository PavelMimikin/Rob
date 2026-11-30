using UnityEngine;

namespace Utils.TweenAnimation
{
	public abstract class FloatTweenAnimation : TweenAnimation
	{
		[Space]
		[Header("Object")]
		[SerializeField]
		private float _from;

		[SerializeField]
		private float _to;

		protected override void SetAnimationProgress(float progress)
		{
		}

		protected abstract void SetValue(float value);
	}
}
