using UnityEngine;
using UnityEngine.UI;

namespace Utils.TweenAnimation
{
	public class ColorTweenAnimation : TweenAnimation
	{
		[Space]
		[Header("Object")]
		[SerializeField]
		private Graphic _graphic;

		[SerializeField]
		private Color _from;

		[SerializeField]
		private Color _to;

		protected override void SetAnimationProgress(float progress)
		{
		}

		private void SetValue(Color color)
		{
		}
	}
}
