using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Global.ModalDialog.Button;
using Game.Realm.Map.Selection;
using Models.Models.RegionUserSettlement;
using Models.References.Location;

namespace Game.Realm.Map
{
	public class RealmLocationPointerUpdater : IUpdater
	{
		private readonly RegionUserSettlementModel _settlementModel;

		private readonly RealmModel _realmModel;

		private readonly RealmUiView _uiView;

		private readonly Dictionary<LocationDescription, ButtonView> _locationButtons;

		private RealmSelection _attentionSelection;

		private bool _isActive;

		public RealmLocationPointerUpdater(RegionUserSettlementModel settlementModel, RealmModel realmModel, RealmUiView uiView, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void HidePointer()
		{
		}

		private void UpdatePointer(RealmSelection attentionSelection)
		{
		}

		private void ShowPointer(ButtonView buttonView)
		{
		}
	}
}
