using System;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class InventoryKeys
	{
		[field: SerializeField]
		public LocalizedString SliderItemMinMaxValueText { get; private set; }

		[field: SerializeField]
		public LocalizedString SliderCashMinMaxValueText { get; private set; }

		[field: SerializeField]
		public LocalizedString SliderSimpleMinMaxValueText { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotOpenInventory { get; private set; }

		[field: SerializeField]
		public LocalizedString UnsetItemTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString UnsetItemDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString ToolTipTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString ToolTipDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipMiniImprovementsTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipMiniImprovementsDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipMiniImprovementsAdditionalRewardChance { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipMiniImprovementsSpeedUp { get; private set; }

		[field: SerializeField]
		public Text<float> TooltipMiniBonusValue { get; private set; }

		[field: SerializeField]
		public LocalizedString CashWithdrawalModalDialogConfirm { get; private set; }

		[field: SerializeField]
		public LocalizedString CashWithdrawalModalDialogTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString CashWithdrawalModalDialogDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString RouletteExchangeChipsDialogBuyTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString RouletteExchangeChipsDialogSellTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString RouletteExchangeChipsDialogDescription { get; private set; }
	}
}
