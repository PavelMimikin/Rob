using System;
using ColorTheme;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Global.Rare
{
	[Serializable]
	public class RareView
	{
		[SerializeField]
		private RareColorsViewDescription _rareColors;

		[SerializeField]
		private GraphicsPalette _graphicsPalette;

		[Range(0f, 1f)]
		[SerializeField]
		private float _alpha;

		[SerializeField]
		private bool _overrideRarityHeight;

		private RectTransform _rect;

		private RarityItem _lastRarity;

		public void SetRarity(RarityItem rarity)
		{
		}
	}
}
