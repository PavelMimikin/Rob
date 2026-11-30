using UnityEngine;

namespace Utils.TweenAnimation
{
	public abstract class Vector2TweenAnimation : TweenAnimation
	{
		[Space]
		[Header("Object")]
		[SerializeField]
		private Vector2 _from;

		[SerializeField]
		private Vector2 _to;

		protected override void SetAnimationProgress(float progress)
		{
		}

		protected abstract void SetValue(Vector2 value);
	}
}
