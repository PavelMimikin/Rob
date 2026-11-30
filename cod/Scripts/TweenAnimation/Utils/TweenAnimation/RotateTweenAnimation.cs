using UnityEngine;

namespace Utils.TweenAnimation
{
	public class RotateTweenAnimation : TransformTweenAnimation
	{
		[SerializeField]
		private bool _inLocal;

		protected override void SetValue(Vector3 value)
		{
		}
	}
}
