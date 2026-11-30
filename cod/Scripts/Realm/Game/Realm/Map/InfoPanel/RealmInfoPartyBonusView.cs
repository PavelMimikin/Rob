using Game.Global.UI;
using Kefir.InspectorAttributes;
using UnityEngine;
using Utils.UiState;

namespace Game.Realm.Map.InfoPanel
{
	public class RealmInfoPartyBonusView : RealmInfoModuleView
	{
		[field: TooltipIcon("Состояния панели по id бафа режима: hard_mode (соло), duo_mode (дуо)", null)]
		[field: SerializeField]
		public StateElementBase BuffState { get; private set; }

		[field: SerializeField]
		public PercentBuffView AuthorityBonus { get; private set; }

		[field: SerializeField]
		public PercentBuffView LootBonus { get; private set; }

		[field: SerializeField]
		public PercentBuffView CargoBonus { get; private set; }

		[field: SerializeField]
		public PercentBuffView SellingItemBonus { get; private set; }
	}
}
