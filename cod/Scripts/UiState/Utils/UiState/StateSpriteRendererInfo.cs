using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateSpriteRendererInfo : StateInfo<SpriteRenderer>
	{
		[SerializeField]
		private Sprite _sprite;

		[SerializeField]
		private Color _color;

		public override void Apply(SpriteRenderer target)
		{
		}

		public override void Take(SpriteRenderer target)
		{
		}
	}
}
