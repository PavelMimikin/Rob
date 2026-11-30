using UnityEngine;

namespace Utils.TweenAnimation
{
	public class AnchoredPositionTweenAnimation : TweenAnimation
	{
		[Space]
		[Header("Object")]
		[SerializeField]
		private Vector2 _from;

		[SerializeField]
		private Vector2 _to;

		private RectTransform _transform;

		public RectTransform Transform
		{
			get
			{
				return null;
			}
		}

		protected override void SetAnimationProgress(float progress)
		{
		}

		private void SetValue(Vector2 value)
		{
		}
	}
}
