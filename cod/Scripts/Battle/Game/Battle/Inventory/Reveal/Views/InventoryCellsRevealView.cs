using ColorTheme;
using Game.Global.Inventory.Reveal.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Inventory.Reveal.Views
{
	public class InventoryCellsRevealView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _selfRectTransform;

		[SerializeField]
		private Image _background;

		[field: SerializeField]
		public InventoryItemScanFxView ScanFxView { get; private set; }

		[field: SerializeField]
		public InventoryItemIconRevealFxView IconRevealFxView { get; private set; }

		[field: SerializeField]
		public InventoryItemCellShineFxView ShineFxView { get; private set; }

		public void SetTransform(Vector2 position, Vector2 size)
		{
		}

		public void ShowBackground(Sprite sprite, PaletteColor color)
		{
		}

		public void HideBackground()
		{
		}

		public void PreparePreview(InventoryRevealViewDescriptions viewDescriptions, InventoryRevealViewDescriptions.RevealViewDescription viewDescription)
		{
		}
	}
}
