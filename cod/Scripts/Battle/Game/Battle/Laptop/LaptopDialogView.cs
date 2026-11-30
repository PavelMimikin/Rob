using Game.Battle.Inventory;
using Game.Battle.Laptop.ShopBuy;
using Game.Global.UI;
using Game.Global.Ui;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Battle.Laptop
{
	public class LaptopDialogView : MonoBehaviour
	{
		public enum BonusType
		{
			None = -1,
			Weapon = 0,
			Equipment = 1
		}

		public enum DialogType
		{
			Laptop = 0,
			Lenny = 1,
			Npc = 2
		}

		[SerializeField]
		private LocalizeStringEvent _title;

		[SerializeField]
		private LocalizeStringEvent[] _backgroundTitles;

		[field: SerializeField]
		public TraderShowcaseView TraderShowcaseView { get; private set; }

		[field: SerializeField]
		public GameObject SellDropAreaView { get; private set; }

		[field: SerializeField]
		public ChosenCompositeButtonView[] Tabs { get; private set; }

		[field: SerializeField]
		public ChosenCompositeButtonView[] SubTabs { get; private set; }

		[field: SerializeField]
		public TextLabel<int> BonusText { get; private set; }

		[field: SerializeField]
		public StateImage BonusIconState { get; private set; }

		[field: SerializeField]
		public MoneyView DirtyCashView { get; private set; }

		[field: SerializeField]
		public EnumStateElement<DialogType> DialogState { get; private set; }

		[field: SerializeField]
		public InventoryUiView InventoryUIView { get; private set; }

		public void SetTitle(LocalizedString title)
		{
		}

		public void SetBonus(float bonus, BonusType bonusType)
		{
		}
	}
}
