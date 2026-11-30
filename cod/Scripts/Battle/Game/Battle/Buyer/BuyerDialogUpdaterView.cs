using System;
using Game.Battle.Inventory;
using Game.Global.Components;
using Game.Global.ModalDialog.Button;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Buyer
{
	public class BuyerDialogUpdaterView : MonoBehaviour
	{
		public enum BonusState
		{
			Active = 0,
			None = 1
		}

		public enum ViewState
		{
			Buyer = 0,
			HangarWithoutBonus = 1,
			HangarWithBonus = 2
		}

		[SerializeField]
		private Image _bonusProgressImage;

		[SerializeField]
		private Animation _levelUpBonusAnimation;

		[SerializeField]
		private AnimationEventReceiver _levelUpBonusAnimationEventReceiver;

		[SerializeField]
		private EnumStateElement<BonusState> _bonusPanelView;

		[SerializeField]
		private EnumStateElement<BonusState> _bonusPercentView;

		[SerializeField]
		private EnumStateElement<BonusState> _bonusPercentIncomeView;

		private Action _levelChangeCallback;

		[field: Header("Header")]
		[field: SerializeField]
		public PointerButtonView TotalWorkbenchInfoButton { get; private set; }

		[field: Header("Bonus")]
		[field: SerializeField]
		public TextLabel<int> BonusPercent { get; private set; }

		[field: SerializeField]
		public TextLabel<int> BonusPercentIncome { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> DirtyBonusCashLabel { get; private set; }

		[field: Header("Money Income")]
		[field: SerializeField]
		public TextLabel<Money> DirtyCashLabel { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> DirtySumCashLabel { get; private set; }

		[field: Space]
		[field: SerializeField]
		public EnumStateElement<ViewState> RootView { get; private set; }

		[field: SerializeField]
		public ScrolledCellsUiView InventoryCells { get; private set; }

		[field: SerializeField]
		public ButtonView SubmitButton { get; private set; }

		public void SetVisibleBonusPanel(bool isVisible)
		{
		}

		public void SetBonusState(BonusState state)
		{
		}

		public void SetProgress(float value)
		{
		}

		public void LevelUp(Action levelChangeCallback)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void LevelUpBonusAnimationEventReceiverEventHandler()
		{
		}
	}
}
