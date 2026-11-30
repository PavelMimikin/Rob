using Game.Global.Ui;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.BattlePass
{
	public class BattlePassCurrencyView : MonoBehaviour
	{
		[field: SerializeField]
		[field: TooltipIcon("Баланс очков «N/Max»: N жёлтый при полном балансе, «/Max» серый", null)]
		public TextLabel<Money, Money, bool> Balance { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Загрузка баланса: у очков батл пасса всегда загружено", null)]
		public EnumStateElement<MoneyView.LoadingState> LoadingStateElement { get; private set; }
	}
}
