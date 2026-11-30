using ColorTheme;
using Game.Battle.Inventory.Slot;
using Game.Global.UI;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Mail.Views
{
	public class MailDialogItemView : MonoBehaviour
	{
		public enum SizeState
		{
			Size1x1 = 0,
			Size2x1 = 1
		}

		public enum IconSizeState
		{
			Small = 0,
			Normal = 1,
			Big = 2
		}

		[SerializeField]
		private ImageExtend _icon;

		[SerializeField]
		private GraphicsPalette _iconPalette;

		private bool? _enabled;

		private PaletteColor _paletteColor;

		[field: SerializeField]
		public LineAndBackgroundRareView Rarity { get; private set; }

		[field: SerializeField]
		public InventoryItemCountView Count { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public EnumStateElement<MailDialogView.ReceivedState> ReceivedStateValue { get; private set; }

		[field: SerializeField]
		public EnumStateElement<SizeState> SizeStateValue { get; private set; }

		[field: SerializeField]
		public EnumStateElement<IconSizeState> IconSizeStateValue { get; private set; }

		public void SetIcon(Sprite sprite, PaletteColor paletteColor)
		{
		}

		public void SetEmpty()
		{
		}

		private void UpdateEnabled(bool value)
		{
		}
	}
}
