using UnityEngine;

namespace Utils.TweenAnimation
{
	[RequireComponent(typeof(SpriteRenderer))]
	public class AlphaSpriteRendererTweenAnimation : FloatTweenAnimation
	{
		private SpriteRenderer _sprite;

		private SpriteRenderer Sprite
		{
			get
			{
				return null;
			}
		}

		protected override void SetValue(float value)
		{
		}
	}
}
