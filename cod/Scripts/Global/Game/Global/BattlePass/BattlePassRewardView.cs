using Game.Battle.Inventory.Slot;
using Game.Global.UI;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardView : MonoBehaviour
	{
		public enum RewardState
		{
			Available = 0,
			Locked = 1,
			Obtained = 2
		}

		public enum SizeState
		{
			Size1x1 = 0,
			Size1x2 = 1
		}

		public enum IconFitState
		{
			Native = 0,
			Small = 1,
			Normal = 2,
			Big = 3
		}

		[SerializeField]
		[TooltipIcon("Иконка награды", null)]
		private ImageExtend _icon;

		[SerializeField]
		[TooltipIcon("Высветление под иконкой: только у финальной награды на баннере", null)]
		private GameObject _highlight;

		[SerializeField]
		[TooltipIcon("Крутилка загрузки: видна, пока иконка не загружена", null)]
		private GameObject _loadingIndicator;

		[SerializeField]
		[TooltipIcon("Вписывание иконки в ячейку: Native — свой размер спрайта у предметов 1×1, остальные — растянута по ячейке с отступом, пропорции сохраняются", null)]
		private EnumStateElement<IconFitState> _iconFit;

		[SerializeField]
		[TooltipIcon("Плашка цены награды в очках батл пасса", null)]
		private GameObject _price;

		[SerializeField]
		[TooltipIcon("Цена награды в очках батл пасса", null)]
		private TextLabel<Money> _priceLabel;

		private bool? _enabled;

		[field: SerializeField]
		[field: TooltipIcon("Фон и линия редкости награды", null)]
		public LineAndBackgroundRareView Rarity { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Количество предметов в награде", null)]
		public InventoryItemCountView Count { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Состояние награды: доступна, закрыта, получена", null)]
		public EnumStateElement<RewardState> RewardStateValue { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Размер ячейки: 1×1 или 1×2", null)]
		public EnumStateElement<SizeState> SizeStateValue { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Клик по награде выбирает её на экране наград, выбранная подсвечена рамкой", null)]
		public ChosenCompositeButtonView Button { get; private set; }

		public void SetIcon(Sprite sprite)
		{
		}

		public void SetEmpty()
		{
		}

		public void SetIconFit(IconFitState fit)
		{
		}

		public void SetHighlighted(bool isHighlighted)
		{
		}

		public void SetSelected(bool isSelected)
		{
		}

		public void SetPrice(Money price)
		{
		}

		public void HidePrice()
		{
		}

		private void UpdateEnabled(bool value)
		{
		}
	}
}
