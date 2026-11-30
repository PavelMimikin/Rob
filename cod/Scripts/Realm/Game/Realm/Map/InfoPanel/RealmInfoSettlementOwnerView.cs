using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Realm.Map.InfoPanel
{
	public class RealmInfoSettlementOwnerView : RealmInfoModuleView
	{
		public enum SettlementOwnerState
		{
			HasNoOwner = 0,
			HasOwner = 1
		}

		[SerializeField]
		private TextLabel<string, string> _settlementOwner;

		[field: SerializeField]
		public CompositeButtonView SettlementButton { get; private set; }

		[field: SerializeField]
		public EnumStateElement<SettlementOwnerState> OwnerState { get; private set; }

		public void SetSettlementOwner(string tag, string name)
		{
		}
	}
}
