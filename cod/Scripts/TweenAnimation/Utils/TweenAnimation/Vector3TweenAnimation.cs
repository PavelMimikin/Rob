using UnityEngine;

namespace Utils.TweenAnimation
{
	public abstract class Vector3TweenAnimation : TweenAnimation
	{
		[Space]
		[Header("Object")]
		[SerializeField]
		private Vector3 _from;

		[SerializeField]
		private Vector3 _to;

		protected override void SetAnimationProgress(float progress)
		{
		}

		protected abstract void SetValue(Vector3 value);
	}
}
