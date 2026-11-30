using UnityEngine;

namespace Utils.TweenAnimation
{
	public class PositionTweenAnimation : TransformTweenAnimation
	{
		[SerializeField]
		private bool _inLocal;

		protected override void SetValue(Vector3 value)
		{
		}
	}
}
