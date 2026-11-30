using Game.Global.UI;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Realm.BuySettlement
{
	public class BuySettlementView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<string, string> _settlementName;

		[SerializeField]
		private TextLabel<int, int> _limitOfPurchases;

		[SerializeField]
		private StateElementBase _limitOfPurchasesActive;

		[field: SerializeField]
		public CompositeButtonView Close { get; private set; }

		[field: SerializeField]
		public ClickButtonView BgClose { get; private set; }

		[field: SerializeField]
		public ClickableButtonWithLoadingView BuyButton { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent TaxesBenefits { get; private set; }

		[field: SerializeField]
		public ConditionDescriptionView[] ConditionDescriptions { get; private set; }

		[field: SerializeField]
		public ConditionItemView[] ConditionItems { get; private set; }

		public void SetOwnCount(int count, int maxCount)
		{
		}

		public void SetSettlementName(string name, string number)
		{
		}
	}
}
