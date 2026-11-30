using ColorTheme;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Global.UI
{
	public class LineAndBackgroundRareView : MonoBehaviour, IItemRareView
	{
		[SerializeField]
		private GraphicsPalette _rarityLinePalette;

		[SerializeField]
		private GraphicsPalette _rarityBackgroundPalette;

		[SerializeField]
		private RareSpritesViewDescriptions _rareSpritesViewDescriptions;

		public void SetRarity(RarityItem rareItem)
		{
		}
	}
}
